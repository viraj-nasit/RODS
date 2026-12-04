import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import { useOutletContext, useParams } from 'react-router-dom'
import { awdFields, getAwdLookups, getAwdScreen, saveAwdScreen, type Awd, type AwdField, type AwdFieldDefinition, type AwdLookupName, type AwdScreen } from '../api/awd'
import type { TrackLookup } from '../api/track'
import { TSBDatePickerV9 } from '../components/TSB/TSBDatePickerV9'
import { TSBIntegerInput } from '../components/TSB/TSBIntegerInput'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { parseTsbDate, toLocalDate } from '../utils/dateTime'
import '../components/TSB/Section.css'
import './CrossingPage.css'

type Action = 'cancel' | 'refresh'
const dateOnly = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey => reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const focus = (field: string) => {
  const target = document.getElementById(`awd-${field}`)
  const control = target?.matches('input,button,[tabindex]') ? target : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  ;(control as HTMLElement | undefined)?.focus()
}

export const AwdPage = () => {
  const { occNo = '' } = useParams(), { user, isLoading, error } = useCurrentUser(), { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <AwdForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const AwdForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, formatMessage, language } = useLanguage()
  const mandatory = useOccurrenceMandatory(), refreshMandatory = mandatory?.refresh
  const outlet = useOutletContext<{ refreshLastUpdate?: () => void } | undefined>()
  const [model, setModel] = useState<AwdScreen | null>(null), [original, setOriginal] = useState<Awd | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<AwdLookupName, TrackLookup[]>>>({})
  const [loading, setLoading] = useState(true), [busy, setBusy] = useState(false), [saved, setSaved] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null), [pending, setPending] = useState<Action | null>(null)
  const [showAll, setShowAll] = useState(false)
  const [touched, setTouched] = useState<Partial<Record<AwdField, boolean>>>({}), [dateText, setDateText] = useState<string | null>(null)
  const mounted = useRef(true), inFlight = useRef(false)
  const apply = useCallback((data: AwdScreen) => {
    setModel(data); setOriginal(structuredClone(data.awd)); setDateText(null); setTouched({}); setShowAll(false)
    void refreshMandatory?.(data.awd.occId)
  }, [refreshMandatory])
  const load = useCallback(async (signal: AbortSignal) => {
    const [data, lists] = await Promise.all([getAwdScreen(userId, occNo, signal), getAwdLookups(signal)])
    if (!mounted.current || signal.aborted) return
    apply(data); setLookups(lists)
  }, [apply, occNo, userId])
  useEffect(() => {
    mounted.current = true; const controller = new AbortController()
    void load(controller.signal).catch(reason => { if (!controller.signal.aborted) setError(errorKey(reason, 'awd_load_failed')) })
      .finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => { if (saved) { const timer = window.setTimeout(() => setSaved(false), 5000); return () => window.clearTimeout(timer) } }, [saved])
  const awd = model?.awd, disabled = loading || busy || !model?.canWrite
  const dirty = Boolean(model?.canWrite && awd && original && (JSON.stringify(awd) !== JSON.stringify(original) || dateText !== null))
  const parsedDate = dateText === null ? null : parseTsbDate(dateText)
  const testDate = dateText === null ? awd?.awdTestDt ?? '' : parsedDate ? dateOnly(parsedDate) : ''
  const occurrenceDate = model?.occDt.slice(0, 10) ?? ''
  const messageText = (key: MessageKey) => key === 'awd_date_after_occurrence' ? formatMessage(key, occurrenceDate) : translate(key)
  const validation: Partial<Record<AwdField, MessageKey>> = {}
  for (const { field, lookup, indicator } of awd ? awdFields : []) {
    const text = String(field === 'awdTestDt' ? dateText ?? testDate : awd?.[field] ?? '').trim(), value = Number(text)
    if (!text) continue
    if (lookup) {
      const row = lookups[lookup]?.find(item => item.id === value)
      if (!row || (row.status !== 0 && original?.[field] !== value)) validation[field] = 'crossing_invalid_lookup'
    } else if (indicator) {
      if (value !== 0 && value !== 1) validation[field] = 'awd_indicator_invalid'
    } else if (field === 'awdDesignSpeed') {
      if (!/^\d+$/.test(text) || !Number.isSafeInteger(value) || value < 0 || value > 999) validation[field] = 'awd_speed_invalid'
    } else if (!testDate || testDate < '1800-01-01') validation[field] = 'awd_invalid_date'
    else if (testDate > occurrenceDate) validation[field] = 'awd_date_after_occurrence'
  }
  const update = (field: AwdField, value: string | number | null) => {
    setSaved(false)
    if (field === 'awdTypeId' && value === null) {
      setDateText(null)
      setModel(data => data ? { ...data, awd: { ...data.awd, awdTypeId: null, awdWorkInd: null, awdAlignmentInd: null, awdTimeOkInd: null, awdFeatureId: null, awdDesignSpeed: null, awdTestDt: null } } : data)
    } else setModel(data => data ? { ...data, awd: { ...data.awd, [field]: value } } : data)
  }
  const discard = () => { if (original) setModel(data => data ? { ...data, awd: structuredClone(original) } : data); setDateText(null); setTouched({}); setShowAll(false); setError(null); setSaved(false) }
  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !awd || loading || inFlight.current) return false
    setShowAll(true)
    const first = awdFields.find(({ field }) => validation[field])
    if (first) { focus(first.field); return false }
    inFlight.current = true; setBusy(true); setSaved(false); setError(null)
    try {
      const data = await saveAwdScreen(userId, occNo, { ...awd, awdTestDt: testDate || null })
      if (mounted.current) { apply(data); setSaved(true); outlet?.refreshLastUpdate?.() }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'awd_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setSaved(false); setError(null)
    try { await load(new AbortController().signal) }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'awd_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const requestAction = (action: Action) => { if (busy || loading) return; if (dirty) setPending(action); else if (action === 'refresh') void refresh(); else discard() }
  const checkMandatory = async () => { setShowAll(true); if (dirty && !await save()) return; await refreshMandatory?.(awd?.occId) }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(model ? () => { void save() } : null, !disabled)
  useRegisterOccurrenceCancel(model ? () => requestAction('cancel') : null, dirty && !disabled)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !loading && !busy)
  useRegisterOccurrenceMandatory(model ? () => { void checkMandatory() } : null, !loading && !busy)
  const mandatoryItems = (mandatory?.awdMissingItems ?? []).filter(item =>
    item.webControlId !== 'rcbAWDType' || awd?.awdTypeId == null || Boolean(validation.awdTypeId))
  const typeMandatory = (model?.awdTypeRequired === true && awd?.awdTypeId == null) || mandatoryItems.some(item => item.webControlId === 'rcbAWDType')
  const summary: ValidationSummaryItem[] = awdFields.flatMap(({ field, label }) => (showAll || touched[field]) && validation[field]
    ? [{ key: field, label: translate(label), message: messageText(validation[field]!), href: `#awd-${field}`, onSelect: () => focus(field) }] : [])
  for (const item of mandatoryItems) {
    const field = item.webControlId === 'rcbAWDType' ? 'awdTypeId' : 'title'
    summary.push({ key: `mandatory-${item.conditionId}`, label: item.field, message: item.message || translate('notification_required'), href: `#awd-${field}`, onSelect: () => focus(field) })
  }
  if (typeMandatory && !mandatoryItems.some(item => item.webControlId === 'rcbAWDType')) {
    summary.push({ key: 'mandatory-169', label: translate('awd_type'), message: translate('notification_required'), href: '#awd-awdTypeId', onSelect: () => focus('awdTypeId') })
  }
  const renderField = ({ field, label, lookup, indicator }: AwdFieldDefinition) => {
    const value = awd?.[field] ?? null
    const fieldDisabled = disabled || (field !== 'awdTypeId' && awd?.awdTypeId == null)
    const invalid = Boolean(((showAll || touched[field]) && validation[field]) || (field === 'awdTypeId' && typeMandatory))
    const options = lookup ? (lookups[lookup] ?? []).filter(row => row.status === 0 || row.id === original?.[field])
      .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
      .sort((a, b) => a.Display.localeCompare(b.Display, language)) : [{ ID: 1, Display: translate('btn_yes') }, { ID: 0, Display: translate('btn_no') }]
    return <div key={field} onBlur={() => setTouched(previous => ({ ...previous, [field]: true }))}
      ref={lookup || indicator ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}>
      <TSBField label={translate(label)} fieldId={`awd-${field}-field`} validationState={invalid ? 'error' : 'none'} className={invalid ? 'tsb-field-invalid' : undefined}>
        {lookup || indicator ? <TSBDropdown id={`awd-${field}`} value={value === null ? null : Number(value)} options={options} clearable searchable={!indicator} disabled={fieldDisabled}
          placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')} onChange={next => update(field, next === null ? null : Number(next))} /> :
          field === 'awdTestDt' ? <TSBDatePickerV9 id={`awd-${field}`} value={value === null ? null : String(value)} disabled={fieldDisabled}
            minDate={new Date(1800, 0, 1)} maxDate={toLocalDate(model?.occDt)} ariaLabel={translate(label)} pickerAriaLabel={translate('track_calendar')}
            onAfterMenuDismiss={() => setDateText(null)} onChange={next => {
              if (dateText?.trim() && next === null) return
              if (validation.awdTestDt && next?.slice(0, 10) === String(value ?? '').slice(0, 10)) return
              update(field, next); setDateText(null)
            }} textField={{ ...(dateText === null ? {} : { value: dateText }), onChange: (_, text) => { setDateText(text ?? ''); setSaved(false) }, invalid, errorMessage: '' }} /> :
          <TSBIntegerInput id={`awd-${field}`} value={value} disabled={fieldDisabled} maxLength={3} aria-invalid={invalid} onChange={next => update(field, next)} />}
      </TSBField>
    </div>
  }
  return <section className="crossing-page" aria-label={translate('nav_awd')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{messageText(error)}{' '}<Button disabled={loading || busy} onClick={() => requestAction('refresh')}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('awd_saved')}</MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}<Button onClick={() => { void refreshMandatory?.(awd?.occId) }}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'track_saving' : 'awd_loading')} />}
    {model && awd && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('track_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <section className="occurrence-form-section" aria-labelledby="awd-title"><h2 className="section-head" id="awd-title" tabIndex={-1}>{translate('awd_title')}</h2>
        <div className="crossing-grid occurrence-form-section-body"><div className="crossing-fields">{awdFields.slice(0, 4).map(renderField)}</div><div className="crossing-fields">{awdFields.slice(4).map(renderField)}</div></div>
      </section>
    </>}
    <UnsavedChangesDialog open={pending !== null} busy={busy} onCancel={() => setPending(null)}
      onYes={() => { void (async () => { const action = pending; if (await save()) { setPending(null); if (action === 'refresh') void refresh() } })() }}
      onNo={() => { const action = pending; setPending(null); discard(); if (action === 'refresh') void refresh() }} />
  </section>
}
