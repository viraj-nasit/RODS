import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Checkbox, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { getRail, getRailLookups, saveRail, type RailDateField, type RailLookupName,
  type RailNumberField, type RailRecord } from '../api/rail'
import type { TrackLookup } from '../api/track'
import { openOccurrence } from '../api/occurrenceSearch'
import { TSBDatePickerV9 } from '../components/TSB/TSBDatePickerV9'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { parseTsbDate } from '../utils/dateTime'
import './RailPage.css'

const wholeNumber = /^\d+$/
const wholeNumberWhileTyping = /^\d{0,3}$/
const temperatureWhileTyping = /^-?\d{0,3}$/

// Close-out rules 88–91. An ordinary save still allows these to be blank.
const closeoutFields: Partial<Record<number, keyof RailRecord>> = {
  88: 'RAIL_WT',
  89: 'RAIL_TYPE_ID',
  90: 'RAIL_MANUFACTURER_ID',
  91: 'RAIL_MANUFACTURED_DT',
}

const fieldLabels: Record<string, MessageKey> = {
  RAIL_WT: 'rail_weight',
  RAIL_TYPE_ID: 'rail_type',
  RAIL_INSTALLED_ID: 'rail_installed',
  RAIL_INSTALLED_DT: 'rail_installed_date',
  RAIL_MANUFACTURER_ID: 'rail_manufacturer',
  RAIL_MANUFACTURED_DT: 'rail_manufactured_date',
  METALLURGY_ID: 'rail_metallurgy',
  RAIL_INSTALL_TEMP_C: 'rail_install_temperature',
  RAIL_DESTRESSED_IND: 'rail_destressed',
  RAIL_THERM_ADJ_IND: 'rail_thermal_adjustment',
  RAIL_THERM_TEMP: 'rail_thermal_temperature',
  FLANGE_WEAR_MM: 'rail_flange_wear',
  HEAD_WEAR_MM: 'rail_head_wear',
  INTERNAL_RAIL_DEFECTS_IND: 'rail_internal_defects',
  DEFECTS_KNOWN_IND: 'rail_defects_known',
  DEFECTS_KNOWN_DT: 'rail_defects_known_date',
  OLD_BREAK_PCT: 'rail_old_break',
}

const toIsoDate = (date: Date) => {
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}`
}

const errorKey = (reason: unknown): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'rail_load_failed'

const focusControl = (field: string) => {
  const target = document.getElementById(`rail-${field}`)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  const control = target?.matches('input,button,[tabindex]')
    ? target
    : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  control?.focus({ preventScroll: true })
}

export const RailPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()

  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? '')) {
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  }

  return <RailForm key={`${user.userId}:${occNo}`} userId={user.userId} username={user.username || user.userId} occNo={occNo} />
}

const RailForm = ({ userId, username, occNo }: { userId: string; username: string; occNo: string }) => {
  const { translate, language } = useLanguage()
  const mandatory = useOccurrenceMandatory()
  const refreshMandatory = mandatory?.refresh
  const [rail, setRail] = useState<RailRecord | null>(null)
  const [savedRail, setSavedRail] = useState<RailRecord | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<RailLookupName, TrackLookup[]>>>({})
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showAll, setShowAll] = useState(false)
  const [dateText, setDateText] = useState<Partial<Record<RailDateField, string>>>({})
  const [pendingAction, setPendingAction] = useState<'cancel' | 'refresh' | null>(null)
  const inFlight = useRef(false)
  const mounted = useRef(true)

  const apply = useCallback((data: RailRecord) => {
    setRail(structuredClone(data))
    setSavedRail(structuredClone(data))
    setDateText({})
    setShowAll(false)
    void refreshMandatory?.(data.OCC_ID)
  }, [refreshMandatory])

  const load = useCallback(async (signal: AbortSignal) => {
    const occurrence = await openOccurrence(userId, occNo, signal)
    const [data, lists] = await Promise.all([
      getRail(occurrence.occId, occurrence.occNo, signal),
      getRailLookups(signal),
    ])
    if (!mounted.current || signal.aborted) return
    apply(data)
    setLookups(lists)
  }, [apply, userId, occNo])

  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(errorKey(reason))
    }).finally(() => {
      if (!controller.signal.aborted) setLoading(false)
    })
    return () => {
      mounted.current = false
      controller.abort()
    }
  }, [load])

  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  const dirty = Boolean(rail && savedRail && JSON.stringify(rail) !== JSON.stringify(savedRail))
  const formDisabled = loading || busy
  const hasInternalDefects = rail?.INTERNAL_RAIL_DEFECTS_IND === 1
  const defectsKnown = hasInternalDefects && rail?.DEFECTS_KNOWN_IND === 1

  const numberError = (field: RailNumberField): MessageKey | undefined => {
    const value = rail?.[field].trim() ?? ''
    if (!value) return undefined

    const temperature = field === 'RAIL_INSTALL_TEMP_C' || field === 'RAIL_THERM_TEMP'
    if (temperature) {
      if (!/^-?\d+$/.test(value)) return 'rail_invalid_number'
    } else if (!wholeNumber.test(value)) return 'rail_invalid_number'

    const amount = Number(value)
    if (field === 'OLD_BREAK_PCT' && (amount < 0 || amount > 100)) return 'rail_old_break_range'
    if ((field === 'FLANGE_WEAR_MM' || field === 'HEAD_WEAR_MM') && amount < 0) return 'rail_wear_min'
    if (amount < -999 || amount > 999) return 'rail_invalid_number'
    return undefined
  }

  const dateError = (field: RailDateField): MessageKey | undefined => {
    const typed = dateText[field]
    const parsed = typed !== undefined && typed.trim() !== '' ? parseTsbDate(typed) : null
    if (typed !== undefined && typed.trim() !== '' && !parsed) return 'rail_invalid_date'

    const value = parsed ? toIsoDate(parsed) : rail?.[field] ?? null
    const cannotBeFuture = field === 'RAIL_MANUFACTURED_DT' || field === 'DEFECTS_KNOWN_DT'
    if (cannotBeFuture && value && value > toIsoDate(new Date())) return 'rail_future_date'
    if (field === 'DEFECTS_KNOWN_DT' && rail?.DEFECTS_KNOWN_IND === 1 && !value) return 'rail_date_required'
    return undefined
  }

  const changeRail = (field: keyof RailRecord, value: string | number | null) => {
    setSaved(false)

    const turningOffKnown = field === 'DEFECTS_KNOWN_IND' && value !== 1
    if (turningOffKnown) setDateText(current => ({ ...current, DEFECTS_KNOWN_DT: '' }))

    setRail(current => {
      if (!current) return current
      const next = { ...current, [field]: value }
      // Date Defect Known is cleared only when Defects Known is turned off.
      // The other defect fields stay as entered and become disabled.
      if (turningOffKnown) next.DEFECTS_KNOWN_DT = null
      return next
    })
  }

  const changeNumber = (field: RailNumberField, raw: string) => {
    const temperature = field === 'RAIL_INSTALL_TEMP_C' || field === 'RAIL_THERM_TEMP'
    const allowed = temperature ? temperatureWhileTyping : wholeNumberWhileTyping
    if (allowed.test(raw)) changeRail(field, raw)
  }

  const discard = () => {
    if (savedRail) apply(savedRail)
    setError(null)
    setSaved(false)
  }

  const firstInvalidField = () => {
    const numbers: RailNumberField[] = [
      'RAIL_WT', 'RAIL_INSTALL_TEMP_C', 'RAIL_THERM_TEMP', 'FLANGE_WEAR_MM', 'HEAD_WEAR_MM', 'OLD_BREAK_PCT',
    ]
    for (const field of numbers) {
      if (numberError(field)) return field
    }

    const dates: RailDateField[] = ['RAIL_INSTALLED_DT', 'RAIL_MANUFACTURED_DT', 'DEFECTS_KNOWN_DT']
    for (const field of dates) {
      if (dateError(field)) return field
    }
    return undefined
  }

  const save = async (): Promise<boolean> => {
    if (!rail || loading || inFlight.current) return false
    setShowAll(true)

    const invalid = firstInvalidField()
    if (invalid) {
      focusControl(invalid)
      return false
    }

    const lastUpdateUser = username.replace(/^TSB\\/i, '').slice(0, 10).toUpperCase()
    inFlight.current = true
    setBusy(true)
    setError(null)
    setSaved(false)
    try {
      await saveRail(rail, lastUpdateUser)
      const data = await getRail(rail.OCC_ID, rail.OCC_NO)
      if (mounted.current) {
        apply(data)
        setSaved(true)
      }
      return true
    } catch (reason) {
      if (mounted.current) {
        const key = errorKey(reason)
        setError(key === 'rail_load_failed' ? 'rail_save_failed' : key)
      }
      return false
    } finally {
      inFlight.current = false
      if (mounted.current) setBusy(false)
    }
  }

  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true)
    setError(null)
    setSaved(false)
    try {
      await load(new AbortController().signal)
    } catch (reason) {
      if (mounted.current) setError(errorKey(reason))
    } finally {
      if (mounted.current) setLoading(false)
    }
  }

  const requestAction = (action: 'cancel' | 'refresh') => {
    if (busy || loading) return
    if (dirty) setPendingAction(action)
    else if (action === 'refresh') void refresh()
    else discard()
  }

  const acceptPending = async () => {
    const action = pendingAction
    if (!await save()) return
    setPendingAction(null)
    if (action === 'refresh') await refresh()
  }

  const declinePending = () => {
    const action = pendingAction
    setPendingAction(null)
    discard()
    if (action === 'refresh') void refresh()
  }

  const checkMandatory = async () => {
    setShowAll(true)
    if (dirty && !await save()) return
    await refreshMandatory?.(rail?.OCC_ID)
  }

  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(rail ? () => { void save() } : null, Boolean(rail) && !busy && !loading)
  useRegisterOccurrenceCancel(rail ? () => requestAction('cancel') : null, dirty && !busy && !loading)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !busy && !loading)
  useRegisterOccurrenceMandatory(rail ? () => { void checkMandatory() } : null, !busy && !loading)

  const summary: ValidationSummaryItem[] = []
  if (showAll) {
    const reported: (RailNumberField | RailDateField)[] = [
      'RAIL_WT', 'RAIL_INSTALL_TEMP_C', 'RAIL_THERM_TEMP', 'FLANGE_WEAR_MM', 'HEAD_WEAR_MM', 'OLD_BREAK_PCT',
      'RAIL_INSTALLED_DT', 'RAIL_MANUFACTURED_DT', 'DEFECTS_KNOWN_DT',
    ]
    for (const field of reported) {
      const message = field === 'RAIL_INSTALLED_DT' || field === 'RAIL_MANUFACTURED_DT' || field === 'DEFECTS_KNOWN_DT'
        ? dateError(field)
        : numberError(field)
      if (!message) continue
      summary.push({
        key: field,
        label: translate(fieldLabels[field]),
        message: translate(message),
        href: `#rail-${field}`,
        onSelect: () => focusControl(field),
      })
    }
  }
  for (const condition of mandatory?.railMissingConditions ?? []) {
    const field = closeoutFields[condition]
    const label = field ? fieldLabels[field] : undefined
    const empty = field && (rail?.[field] === null || rail?.[field] === '')
    if (!field || !label || !empty) continue
    summary.push({
      key: `mandatory-${condition}`,
      label: translate(label),
      message: translate('rail_closeout_required'),
      href: `#rail-${field}`,
      onSelect: () => focusControl(field),
    })
  }

  const lookupOptions = (name: RailLookupName, selected: number | null) => (lookups[name] ?? [])
    .filter(row => row.status === 0 || row.id === selected)
    .map(row => ({
      ID: row.id,
      Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}`,
    }))
    .sort((left, right) => left.Display.localeCompare(right.Display, language))

  const shownNumberError = (field: RailNumberField) => showAll ? numberError(field) : undefined
  const shownDateError = (field: RailDateField) => showAll ? dateError(field) : undefined

  return (
    <section className="rail-page" aria-label={translate('nav_rail')} aria-busy={loading || busy}>
      {error && (
        <MessageBar intent="error">
          <MessageBarBody role="alert">
            {translate(error)}{' '}
            <Button onClick={() => requestAction('refresh')} disabled={loading || busy}>{translate('search_retry')}</Button>
          </MessageBarBody>
        </MessageBar>
      )}
      {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('rail_saved')}</MessageBarBody></MessageBar>}
      {mandatory?.error && (
        <MessageBar intent="warning">
          <MessageBarBody>
            {translate('track_mandatory_load_failed')}{' '}
            <Button onClick={() => { void refreshMandatory?.(rail?.OCC_ID) }}>{translate('search_retry')}</Button>
          </MessageBarBody>
        </MessageBar>
      )}
      {(loading || busy) && <Spinner label={translate(busy ? 'rail_saving' : 'rail_loading')} />}
      {rail && (
        <>
          <ValidationSummaryBanner items={summary} />
          <section className="rail-panel" aria-labelledby="rail-characteristics-title">
            <h2 id="rail-characteristics-title" className="section-head">{translate('rail_characteristics')}</h2>
            <div className="rail-grid rail-fields">
              <TSBField label={translate('rail_weight')} fieldId="rail-RAIL_WT-field"
                validationState={shownNumberError('RAIL_WT') ? 'error' : 'none'} className={shownNumberError('RAIL_WT') ? 'tsb-field-invalid' : undefined}>
                <Input id="rail-RAIL_WT" value={rail.RAIL_WT} disabled={formDisabled} inputMode="numeric" maxLength={3}
                  onChange={(_, data) => changeNumber('RAIL_WT', data.value)} />
              </TSBField>
              <TSBField label={translate('rail_type')} fieldId="rail-RAIL_TYPE_ID-field">
                <TSBDropdown id="rail-RAIL_TYPE_ID" value={rail.RAIL_TYPE_ID} options={lookupOptions('railType', rail.RAIL_TYPE_ID)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeRail('RAIL_TYPE_ID', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('rail_installed')} fieldId="rail-RAIL_INSTALLED_ID-field">
                <TSBDropdown id="rail-RAIL_INSTALLED_ID" value={rail.RAIL_INSTALLED_ID} options={lookupOptions('railInstalled', rail.RAIL_INSTALLED_ID)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeRail('RAIL_INSTALLED_ID', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('rail_installed_date')} fieldId="rail-RAIL_INSTALLED_DT-field"
                validationState={shownDateError('RAIL_INSTALLED_DT') ? 'error' : 'none'} className={shownDateError('RAIL_INSTALLED_DT') ? 'tsb-field-invalid' : undefined}>
                <TSBDatePickerV9 id="rail-RAIL_INSTALLED_DT" value={rail.RAIL_INSTALLED_DT} disabled={formDisabled}
                  ariaLabel={translate('rail_installed_date')} pickerAriaLabel={translate('rail_calendar')}
                  textField={{ onChange: (_, value) => setDateText(current => ({ ...current, RAIL_INSTALLED_DT: value ?? '' })),
                    invalid: Boolean(shownDateError('RAIL_INSTALLED_DT')), errorMessage: '' }}
                  onChange={value => { setDateText(current => ({ ...current, RAIL_INSTALLED_DT: '' })); changeRail('RAIL_INSTALLED_DT', value) }} />
              </TSBField>
              <TSBField label={translate('rail_manufacturer')} fieldId="rail-RAIL_MANUFACTURER_ID-field">
                <TSBDropdown id="rail-RAIL_MANUFACTURER_ID" value={rail.RAIL_MANUFACTURER_ID} options={lookupOptions('railManufacturer', rail.RAIL_MANUFACTURER_ID)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeRail('RAIL_MANUFACTURER_ID', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('rail_manufactured_date')} fieldId="rail-RAIL_MANUFACTURED_DT-field"
                validationState={shownDateError('RAIL_MANUFACTURED_DT') ? 'error' : 'none'} className={shownDateError('RAIL_MANUFACTURED_DT') ? 'tsb-field-invalid' : undefined}>
                <TSBDatePickerV9 id="rail-RAIL_MANUFACTURED_DT" value={rail.RAIL_MANUFACTURED_DT} disabled={formDisabled} maxDate={new Date()}
                  ariaLabel={translate('rail_manufactured_date')} pickerAriaLabel={translate('rail_calendar')}
                  textField={{ onChange: (_, value) => setDateText(current => ({ ...current, RAIL_MANUFACTURED_DT: value ?? '' })),
                    invalid: Boolean(shownDateError('RAIL_MANUFACTURED_DT')), errorMessage: '' }}
                  onChange={value => { setDateText(current => ({ ...current, RAIL_MANUFACTURED_DT: '' })); changeRail('RAIL_MANUFACTURED_DT', value) }} />
              </TSBField>
              <TSBField label={translate('rail_metallurgy')} fieldId="rail-METALLURGY_ID-field">
                <TSBDropdown id="rail-METALLURGY_ID" value={rail.METALLURGY_ID} options={lookupOptions('metallurgy', rail.METALLURGY_ID)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeRail('METALLURGY_ID', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('rail_install_temperature')} fieldId="rail-RAIL_INSTALL_TEMP_C-field"
                validationState={shownNumberError('RAIL_INSTALL_TEMP_C') ? 'error' : 'none'} className={shownNumberError('RAIL_INSTALL_TEMP_C') ? 'tsb-field-invalid' : undefined}>
                <Input id="rail-RAIL_INSTALL_TEMP_C" value={rail.RAIL_INSTALL_TEMP_C} disabled={formDisabled} inputMode="numeric" maxLength={4} contentAfter="°C"
                  onChange={(_, data) => changeNumber('RAIL_INSTALL_TEMP_C', data.value)} />
              </TSBField>
              <Checkbox id="rail-RAIL_DESTRESSED_IND" className="rail-check" label={translate('rail_destressed')}
                checked={rail.RAIL_DESTRESSED_IND === 1} disabled={formDisabled}
                onChange={(_, data) => changeRail('RAIL_DESTRESSED_IND', data.checked ? 1 : 0)} />
              <TSBField label={translate('rail_flange_wear')} fieldId="rail-FLANGE_WEAR_MM-field"
                validationState={shownNumberError('FLANGE_WEAR_MM') ? 'error' : 'none'} className={shownNumberError('FLANGE_WEAR_MM') ? 'tsb-field-invalid' : undefined}>
                <Input id="rail-FLANGE_WEAR_MM" value={rail.FLANGE_WEAR_MM} disabled={formDisabled} inputMode="numeric" maxLength={3} contentAfter="mm"
                  onChange={(_, data) => changeNumber('FLANGE_WEAR_MM', data.value)} />
              </TSBField>
              <Checkbox id="rail-RAIL_THERM_ADJ_IND" className="rail-check" label={translate('rail_thermal_adjustment')}
                checked={rail.RAIL_THERM_ADJ_IND === 1} disabled={formDisabled}
                onChange={(_, data) => changeRail('RAIL_THERM_ADJ_IND', data.checked ? 1 : 0)} />
              <TSBField label={translate('rail_head_wear')} fieldId="rail-HEAD_WEAR_MM-field"
                validationState={shownNumberError('HEAD_WEAR_MM') ? 'error' : 'none'} className={shownNumberError('HEAD_WEAR_MM') ? 'tsb-field-invalid' : undefined}>
                <Input id="rail-HEAD_WEAR_MM" value={rail.HEAD_WEAR_MM} disabled={formDisabled} inputMode="numeric" maxLength={3} contentAfter="mm"
                  onChange={(_, data) => changeNumber('HEAD_WEAR_MM', data.value)} />
              </TSBField>
              <TSBField label={translate('rail_thermal_temperature')} fieldId="rail-RAIL_THERM_TEMP-field"
                validationState={shownNumberError('RAIL_THERM_TEMP') ? 'error' : 'none'} className={shownNumberError('RAIL_THERM_TEMP') ? 'tsb-field-invalid' : undefined}>
                <Input id="rail-RAIL_THERM_TEMP" value={rail.RAIL_THERM_TEMP} disabled={formDisabled} inputMode="numeric" maxLength={4} contentAfter="°C"
                  onChange={(_, data) => changeNumber('RAIL_THERM_TEMP', data.value)} />
              </TSBField>
            </div>
          </section>
          <section className="rail-panel" aria-labelledby="rail-defects-title">
            <h2 id="rail-defects-title" className="section-head">{translate('rail_defects')}</h2>
            <div className="rail-fields rail-defect-fields">
              <Checkbox id="rail-INTERNAL_RAIL_DEFECTS_IND" className="rail-check" label={translate('rail_internal_defects')}
                checked={rail.INTERNAL_RAIL_DEFECTS_IND === 1} disabled={formDisabled}
                onChange={(_, data) => changeRail('INTERNAL_RAIL_DEFECTS_IND', data.checked ? 1 : 0)} />
              <Checkbox id="rail-DEFECTS_KNOWN_IND" className="rail-check" label={translate('rail_defects_known')}
                checked={rail.DEFECTS_KNOWN_IND === 1} disabled={formDisabled || !hasInternalDefects}
                onChange={(_, data) => changeRail('DEFECTS_KNOWN_IND', data.checked ? 1 : 0)} />
              <TSBField label={translate('rail_defects_known_date')} fieldId="rail-DEFECTS_KNOWN_DT-field"
                validationState={shownDateError('DEFECTS_KNOWN_DT') ? 'error' : 'none'} className={shownDateError('DEFECTS_KNOWN_DT') ? 'tsb-field-invalid' : undefined}>
                <TSBDatePickerV9 id="rail-DEFECTS_KNOWN_DT" value={rail.DEFECTS_KNOWN_DT} disabled={formDisabled || !defectsKnown} maxDate={new Date()}
                  ariaLabel={translate('rail_defects_known_date')} pickerAriaLabel={translate('rail_calendar')}
                  textField={{ onChange: (_, value) => setDateText(current => ({ ...current, DEFECTS_KNOWN_DT: value ?? '' })),
                    invalid: Boolean(shownDateError('DEFECTS_KNOWN_DT')), errorMessage: '' }}
                  onChange={value => { setDateText(current => ({ ...current, DEFECTS_KNOWN_DT: '' })); changeRail('DEFECTS_KNOWN_DT', value) }} />
              </TSBField>
              <TSBField label={translate('rail_old_break')} fieldId="rail-OLD_BREAK_PCT-field"
                validationState={shownNumberError('OLD_BREAK_PCT') ? 'error' : 'none'} className={shownNumberError('OLD_BREAK_PCT') ? 'tsb-field-invalid' : undefined}>
                <Input id="rail-OLD_BREAK_PCT" value={rail.OLD_BREAK_PCT} disabled={formDisabled || !hasInternalDefects} inputMode="numeric" maxLength={3}
                  onChange={(_, data) => changeNumber('OLD_BREAK_PCT', data.value)} />
              </TSBField>
            </div>
          </section>
        </>
      )}
      <UnsavedChangesDialog
        open={pendingAction !== null}
        busy={busy}
        onCancel={() => setPendingAction(null)}
        onYes={() => { void acceptPending() }}
        onNo={declinePending}
      />
    </section>
  )
}
