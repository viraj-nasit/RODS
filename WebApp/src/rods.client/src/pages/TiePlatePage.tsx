import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { getTiePlateLookups, getTiePlateScreen, saveTiePlateScreen, tieFields,
  type TieField, type TieFieldDefinition, type TieLookupName, type TiePlate, type TiePlateScreen } from '../api/tiePlate'
import type { TrackLookup } from '../api/track'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import { TSBDatePickerV9 } from '../components/TSB/TSBDatePickerV9'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { parseTsbDate, toLocalDate } from '../utils/dateTime'
import '../components/TSB/Section.css'
import './TiePlatePage.css'

const dateOnly = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
const focusControl = (id: string) => {
  const target = document.getElementById(id)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  const control = target?.matches('input,button,[tabindex]') ? target : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  ;(control as HTMLElement | null)?.focus({ preventScroll: true })
}
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback

const formatTieSizeInput = (text: string, previous: string): string | null => {
  const value = text.replace(/[X×]/g, 'x').replace(/\s/g, '').replace(/x{2,}/g, 'x')
  const adding = value.length > previous.length
  // Legacy compact input uses two height digits, two width digits, and three length digits.
  if (/^\d*$/.test(value)) {
    if (value.length > 7) return null
    let formatted = value.slice(0, 2)
    if (value.length > 2) formatted += `x${value.slice(2, 4)}`
    if (value.length > 4) formatted += `x${value.slice(4)}`
    if (adding && (value.length === 2 || value.length === 4)) formatted += 'x'
    return formatted
  }
  // Explicit separators also support the one-digit dimensions used in 7x9x102.
  if (/^\d{1,2}x\d{0,5}$/.test(value)) {
    const [height, remainder] = value.split('x')
    let formatted = `${height}x${remainder.slice(0, 2)}`
    if (remainder.length > 2) formatted += `x${remainder.slice(2)}`
    else if (adding && remainder.length === 2) formatted += 'x'
    return formatted
  }
  return /^\d{1,2}x\d{1,2}x\d{0,3}$/.test(value) ? value : null
}

export const TiePlatePage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <TiePlateForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const TiePlateForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, formatMessage, language } = useLanguage()
  const mandatory = useOccurrenceMandatory()
  const refreshMandatory = mandatory?.refresh
  const [model, setModel] = useState<TiePlateScreen | null>(null)
  const [original, setOriginal] = useState<TiePlateScreen | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<TieLookupName, TrackLookup[]>>>({})
  const [dateText, setDateText] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showAll, setShowAll] = useState(false)
  const [touched, setTouched] = useState<Partial<Record<TieField, boolean>>>({})
  const [pendingAction, setPendingAction] = useState<'cancel' | 'refresh' | null>(null)
  const inFlight = useRef(false)
  const mounted = useRef(true)
  const apply = useCallback((data: TiePlateScreen) => {
    setModel(structuredClone(data)); setOriginal(structuredClone(data))
    setDateText(null); setTouched({}); setShowAll(false)
    void refreshMandatory?.(data.tiePlate.OCC_ID)
  }, [refreshMandatory])
  const load = useCallback(async (signal: AbortSignal) => {
    const [data, lists] = await Promise.all([getTiePlateScreen(userId, occNo, signal), getTiePlateLookups(signal)])
    if (!mounted.current || signal.aborted) return
    apply(data); setLookups(lists)
  }, [apply, userId, occNo])
  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(errorKey(reason, 'tie_load_failed'))
    }).finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  const tie = model?.tiePlate
  const disabled = loading || busy || !model?.canWrite || Boolean(model.requiresDatabaseUpdate)
  const dirty = Boolean(model?.canWrite && original && tie &&
    (JSON.stringify(tie) !== JSON.stringify(original.tiePlate) || dateText !== null))
  const parsedDate = dateText === null ? null : parseTsbDate(dateText)
  const installationDate = dateText === null ? String(tie?.TURNOUT_INSTALL_DT ?? '').slice(0, 10) : parsedDate ? dateOnly(parsedDate) : ''
  const occurrenceDate = model?.occDt?.slice(0, 10) ?? ''
  const messageText = (message: MessageKey) => message === 'tie_date_after_occurrence'
    ? formatMessage(message, occurrenceDate) : translate(message)
  const validation: Partial<Record<TieField, MessageKey>> = {}
  for (const definition of tieFields) {
    const { field, optional, lookup, min, max, integer } = definition
    const value = field === 'TURNOUT_INSTALL_DT' ? dateText ?? installationDate : tie?.[field]
    const text = String(value ?? '').trim()
    if (!text) {
      if (!optional) validation[field] = lookup ? 'tie_select_required' : 'tie_required'
      continue
    }
    if (lookup) {
      const selected = lookups[lookup]?.find(row => row.id === Number(value))
      if (!selected || (selected.status !== 0 && original?.tiePlate[field] !== Number(value))) validation[field] = 'tie_select_required'
    } else if (min !== undefined && max !== undefined) {
      if (!(integer ? /^[+-]?\d+$/ : /^[+-]?(?:\d+(?:\.\d{1,8})?|\.\d{1,8})$/).test(text) || !Number.isFinite(Number(text)))
        validation[field] = 'tie_invalid_number'
      else if (Number(text) < min || Number(text) > max) validation[field] = 'tie_out_of_range'
    } else if (field === 'TIE_SIZE_IN' && !/^\d{1,2}x\d{1,2}x\d{3}$/.test(text)) validation[field] = 'tie_invalid_size'
    else if (field === 'TURNOUT_INSTALL_DT') {
      if (!installationDate || installationDate < '1800-01-01') validation[field] = 'tie_invalid_date'
      else if (installationDate > occurrenceDate) validation[field] = 'tie_date_after_occurrence'
    }
  }
  const invalid = Object.keys(validation).length > 0
  const update = (field: TieField, value: string | number | null) => {
    setSaved(false); setModel(data => data ? { ...data, tiePlate: { ...data.tiePlate, [field]: value } } : data)
  }
  const discard = () => { if (original) apply(original); setError(null); setSaved(false) }
  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !tie || loading || inFlight.current) return false
    if (model.requiresDatabaseUpdate) { setError('tie_database_update_required'); return false }
    setShowAll(true)
    if (invalid) {
      const first = tieFields.find(item => validation[item.field])
      if (first) focusControl(`tie-${first.field}`)
      return false
    }
    const input: TiePlate = { ...tie, TURNOUT_INSTALL_DT: installationDate }
    for (const { field, lookup, min } of tieFields) {
      if (lookup || min !== undefined) input[field] = String(tie[field] ?? '').trim() === '' ? null : Number(tie[field])
      else if (field !== 'TURNOUT_INSTALL_DT') input[field] = String(tie[field] ?? '').trim() || null
    }
    inFlight.current = true; setBusy(true); setError(null); setSaved(false)
    try {
      const data = await saveTiePlateScreen(userId, occNo, input)
      if (mounted.current) { apply(data); setSaved(true) }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'tie_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setError(null); setSaved(false)
    try { await load(new AbortController().signal) }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'tie_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const requestAction = (action: 'cancel' | 'refresh') => {
    if (busy || loading) return
    if (dirty) setPendingAction(action)
    else if (action === 'refresh') void refresh()
    else discard()
  }
  const checkMandatory = async () => {
    setShowAll(true)
    // Match Legacy's save-before-Missing-Mandatory workflow when the entered data is valid.
    if (model?.canWrite && dirty) { if (!await save()) return }
    await refreshMandatory?.(tie?.OCC_ID)
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(model ? () => { void save() } : null, !disabled)
  useRegisterOccurrenceCancel(model ? () => requestAction('cancel') : null, dirty && !busy && !loading)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !busy && !loading)
  useRegisterOccurrenceMandatory(model ? () => { void checkMandatory() } : null, !busy && !loading)

  const fieldError = (field: TieField) => showAll || touched[field] ||
    (field === 'TURNOUT_INSTALL_DT' && Boolean(tie?.TURNOUT_INSTALL_DT)) ? validation[field] : undefined
  const summary: ValidationSummaryItem[] = tieFields.flatMap(({ field, label, min, max }) => {
    const message = fieldError(field)
    if (!message) return []
    return [{ key: field, label: translate(label),
      message: message === 'tie_out_of_range' && min !== undefined && max !== undefined
        ? formatMessage(message, min, max) : messageText(message), href: `#tie-${field}`,
      onSelect: () => focusControl(`tie-${field}`) }]
  })
  const plateMandatory = mandatory?.tiePlateMissingConditions.includes(189) && !String(tie?.TIE_PLATE_SIZE ?? '').trim()
  if (plateMandatory) summary.push({ key: 'plate-closeout', label: translate('tie_plate_size'),
    message: translate('tie_closeout_plate_required'), href: '#tie-TIE_PLATE_SIZE', onSelect: () => focusControl('tie-TIE_PLATE_SIZE') })

  const renderField = (definition: TieFieldDefinition) => {
    const { field, label, lookup, optional, min, maxLength } = definition
    const id = `tie-${field}`
    const message = fieldError(field)
    const selected = tie?.[field] ?? null
    const options = lookup ? (lookups[lookup] ?? []).filter(row => row.status === 0 || row.id === Number(original?.tiePlate[field]))
      .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
      .sort((a, b) => a.Display.localeCompare(b.Display, language)) : []
    // The shared dropdown does not expose native input attributes. Disable browser
    // autofill only on lookup inputs, preserving search and the other field types.
    return <div key={field}
      ref={lookup ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}
      onBlur={() => {
      setTouched(value => ({ ...value, [field]: true }))
      if (field === 'TIE_SIZE_IN' && /^\d{1,2}x\d{1,2}x\d{3}$/.test(String(selected ?? ''))) {
        const [height, width, length] = String(selected).split('x')
        const formatted = `${Number(height)}x${Number(width)}x${length}`
        if (formatted !== selected) update(field, formatted)
      }
    }}>
      <TSBField label={translate(label)} fieldId={`${id}-field`} required={!optional}
        tooltip={field === 'TIE_SIZE_IN' ? translate('tie_size_help') : undefined}
        validationState={message ? 'error' : 'none'}
        className={message ? 'tsb-field-invalid' : undefined}>
        {lookup ? <TSBDropdown id={id} value={selected === null ? null : Number(selected)} options={options} searchable
          ariaRequired={!optional} disabled={disabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
          onChange={value => update(field, value === null ? null : Number(value))} /> : field === 'TURNOUT_INSTALL_DT' ?
          <TSBDatePickerV9 id={id} value={selected === null ? null : String(selected)} disabled={disabled}
            minDate={new Date(1800, 0, 1)} maxDate={toLocalDate(model?.occDt)} ariaLabel={translate(label)} pickerAriaLabel={translate('track_calendar')}
            onAfterMenuDismiss={() => setDateText(null)}
            onChange={value => {
              if (dateText?.trim() && value === null) return
              if (validation.TURNOUT_INSTALL_DT && value?.slice(0, 10) === String(selected ?? '').slice(0, 10)) return
              update(field, value); setDateText(null)
            }} textField={{ ...(dateText === null ? {} : { value: dateText }),
              onChange: (_, value) => { setDateText(value ?? ''); setSaved(false) },
              'aria-required': true, invalid: Boolean(message), errorMessage: '' }} /> :
          <Input id={id} value={String(selected ?? '')} disabled={disabled} aria-required={!optional}
            aria-invalid={Boolean(message)}
            inputMode={min !== undefined ? definition.integer ? 'numeric' : 'decimal' : 'text'}
            maxLength={field === 'TIE_SIZE_IN' ? undefined : maxLength}
            placeholder={field === 'TIE_SIZE_IN' ? '7x9x102' : undefined}
            onChange={(_, data) => {
              if (min !== undefined && !(definition.integer ? /^\d*$/ : /^\d*(?:\.\d{0,8})?$/).test(data.value)) return
              const value = field === 'TIE_SIZE_IN' ? formatTieSizeInput(data.value, String(selected ?? '')) : data.value
              if (value !== null) update(field, value)
            }} />}
      </TSBField>
    </div>
  }
  const column = (start: number, end: number) => <div className="tie-fields">{tieFields.slice(start, end).map(renderField)}</div>
  return <section className="tie-page" aria-label={translate('tie_screen')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{messageText(error)}{' '}
      <Button onClick={() => requestAction('refresh')} disabled={loading || busy}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('tie_saved')}</MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}
      <Button onClick={() => { void refreshMandatory?.(tie?.OCC_ID) }}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'track_saving' : 'track_loading')} />}
    {model && <>
      {model.requiresDatabaseUpdate && <MessageBar intent="warning"><MessageBarBody>
        {translate('tie_database_update_required')}
      </MessageBarBody></MessageBar>}
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('track_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <section className="occurrence-form-section" aria-labelledby="tie-section-title"><h2 id="tie-section-title" className="section-head">{translate('tie_section')}</h2>
        <div className="tie-grid occurrence-form-section-body">{column(0, 3)}{column(3, 7)}</div>
      </section>
      <section className="occurrence-form-section" aria-labelledby="tie-turnouts-title"><h2 id="tie-turnouts-title" className="section-head">{translate('tie_turnouts')}</h2>
        <div className="tie-grid occurrence-form-section-body">{column(7, 13)}{column(13, 16)}</div>
      </section>
    </>}
    <UnsavedChangesDialog open={pendingAction !== null} busy={busy} onCancel={() => setPendingAction(null)}
      onYes={() => { void (async () => { const action = pendingAction; if (await save()) {
        setPendingAction(null); if (action === 'refresh') void refresh()
      } })() }}
      onNo={() => { const action = pendingAction; setPendingAction(null); discard(); if (action === 'refresh') void refresh() }} />
  </section>
}
