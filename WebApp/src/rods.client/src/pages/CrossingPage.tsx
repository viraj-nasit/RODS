import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import { useOutletContext, useParams } from 'react-router-dom'
import { crossingFields, crossingLocationFields, getCrossingLookups, getCrossingScreen, saveCrossingScreen,
  type Crossing, type CrossingField, type CrossingFieldDefinition, type CrossingLocation, type CrossingLookupName, type CrossingScreen } from '../api/crossing'
import type { TrackLookup } from '../api/track'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { TSBIntegerInput } from '../components/TSB/TSBIntegerInput'
import { CrossingLookupDrawer } from './CrossingLookupDrawer'
import '../components/TSB/Section.css'
import './CrossingPage.css'

type Action = 'cancel' | 'refresh'
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey => reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const focus = (field: string) => { document.getElementById(`crossing-${field}`)?.focus() }
const mandatoryFields: Record<string, CrossingField | 'street' | 'xingTcNo' | undefined> = {
  txtNumTracks: 'noTracks', rcbCrossingType: 'xingTypeId', rcbImpactType: 'xingImpactTypeId', rcbCrossingLocation: 'xingLocationId',
  txtStreetName: 'street', txtTCNo: 'xingTcNo',
}

export const CrossingPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <CrossingForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const CrossingForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, formatMessage, language } = useLanguage()
  const mandatory = useOccurrenceMandatory(), refreshMandatory = mandatory?.refresh
  const outlet = useOutletContext<{ refreshLastUpdate?: () => void } | undefined>()
  const [model, setModel] = useState<CrossingScreen | null>(null)
  const [original, setOriginal] = useState<Crossing | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<CrossingLookupName, TrackLookup[]>>>({})
  const [loading, setLoading] = useState(true), [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null), [saved, setSaved] = useState(false)
  const [showAll, setShowAll] = useState(false)
  const [touched, setTouched] = useState<Partial<Record<CrossingField, boolean>>>({})
  const [pending, setPending] = useState<Action | null>(null), [lookupOpen, setLookupOpen] = useState(false)
  const mounted = useRef(true), inFlight = useRef(false)
  const apply = useCallback((data: CrossingScreen) => {
    setModel(data); setOriginal(structuredClone(data.crossing)); setTouched({}); setShowAll(false)
    void refreshMandatory?.(data.crossing.occId)
  }, [refreshMandatory])
  const load = useCallback(async (signal: AbortSignal) => {
    const [data, lists] = await Promise.all([getCrossingScreen(userId, occNo, signal), getCrossingLookups(signal)])
    if (!mounted.current || signal.aborted) return
    apply(data); setLookups(lists)
  }, [apply, occNo, userId])
  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => { if (!controller.signal.aborted) setError(errorKey(reason, 'crossing_load_failed')) })
      .finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => { if (saved) { const timer = window.setTimeout(() => setSaved(false), 5000); return () => window.clearTimeout(timer) } }, [saved])

  const crossing = model?.crossing
  const disabled = loading || busy || lookupOpen || !model?.canWrite
  const dirty = Boolean(model?.canWrite && crossing && original && JSON.stringify(crossing) !== JSON.stringify(original))
  const validation: Partial<Record<CrossingField, MessageKey>> = {}
  for (const { field, lookup, indicator, min, max } of crossing ? crossingFields : []) {
    const text = String(crossing?.[field] ?? '').trim(), value = Number(text)
    if (!text) continue
    if (lookup) {
      const row = lookups[lookup]?.find(item => item.id === value)
      if (!row || (row.status !== 0 && original?.[field] !== value)) validation[field] = 'crossing_invalid_lookup'
    } else if (indicator) {
      if (value !== 0 && value !== 1) validation[field] = 'crossing_invalid_lookup'
    } else if (!/^\d+$/.test(text) || !Number.isSafeInteger(value)) validation[field] = 'crossing_invalid_number'
    else if (value < (min ?? 0) || value > (max ?? 0)) validation[field] = 'tie_out_of_range'
  }
  const update = (changes: Partial<Crossing>) => { setSaved(false); setModel(data => data ? { ...data, crossing: { ...data.crossing, ...changes } } : data) }
  const discard = () => {
    if (original) setModel(data => data ? { ...data, crossing: structuredClone(original) } : data)
    setTouched({}); setShowAll(false); setError(null); setSaved(false)
  }
  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !crossing || loading || inFlight.current || lookupOpen) return false
    setShowAll(true)
    const first = crossingFields.find(({ field }) => validation[field])
    if (first) { focus(first.field); return false }
    inFlight.current = true; setBusy(true); setSaved(false); setError(null)
    try {
      const data = await saveCrossingScreen(userId, occNo, crossing)
      if (mounted.current) { apply(data); setSaved(true); outlet?.refreshLastUpdate?.() }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'crossing_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setSaved(false); setError(null)
    try { await load(new AbortController().signal) }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'crossing_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const requestAction = (action: Action) => {
    if (busy || loading || lookupOpen) return
    if (dirty) setPending(action)
    else if (action === 'refresh') void refresh()
    else discard()
  }
  const checkMandatory = async () => {
    setShowAll(true)
    if (model?.canWrite && dirty && !await save()) return
    await refreshMandatory?.(crossing?.occId)
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(model ? () => { void save() } : null, !disabled)
  useRegisterOccurrenceCancel(model ? () => requestAction('cancel') : null, dirty && !disabled)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !loading && !busy && !lookupOpen)
  useRegisterOccurrenceMandatory(model ? () => { void checkMandatory() } : null, !loading && !busy && !lookupOpen)
  const mandatoryItems = (mandatory?.crossingMissingItems ?? []).filter(item => {
    const field = mandatoryFields[item.webControlId ?? '']
    if (!field || !crossing) return true
    if ((field === 'street' || field === 'xingTcNo') && crossing.xingTypeId != null && ![1, 2].includes(Number(crossing.xingTypeId))) return false
    return !String(crossing[field] ?? '').trim() || (field !== 'street' && field !== 'xingTcNo' && Boolean(validation[field]))
  })
  const requiredFields = (model?.requiredFields ?? []).flatMap(control => {
    const field = mandatoryFields[control]
    if (!field || !crossing) return []
    if ((field === 'street' || field === 'xingTcNo') && crossing.xingTypeId != null && ![1, 2].includes(Number(crossing.xingTypeId))) return []
    return !String(crossing[field] ?? '').trim() || (field !== 'street' && field !== 'xingTcNo' && Boolean(validation[field])) ? [field] : []
  })
  const isMandatory = (field: string) => requiredFields.some(required => required === field) || mandatoryItems.some(item => mandatoryFields[item.webControlId ?? ''] === field)
  const summary: ValidationSummaryItem[] = crossingFields.flatMap(({ field, label, min, max }) => {
    const message = (showAll || touched[field]) && validation[field]
    return message ? [{ key: field, label: translate(label), message: message === 'tie_out_of_range'
      ? formatMessage(message, min ?? 0, max ?? 0) : translate(message), href: `#crossing-${field}`, onSelect: () => focus(field) }] : []
  })
  for (const item of mandatoryItems) {
    const field = mandatoryFields[item.webControlId ?? '']
    summary.push({ key: `mandatory-${item.conditionId}`, message: item.message || translate('notification_required'), label: item.field,
      href: field ? `#crossing-${field}` : '#crossing-main-title', onSelect: () => focus(field ?? 'lookup-button') })
  }
  for (const field of requiredFields) {
    if (mandatoryItems.some(item => mandatoryFields[item.webControlId ?? ''] === field)) continue
    const definition = [...crossingFields, ...crossingLocationFields].find(item => item.field === field)
    if (definition) summary.push({ key: `required-${field}`, label: translate(definition.label), message: translate('notification_required'),
      href: `#crossing-${field}`, onSelect: () => focus(field) })
  }
  const renderField = ({ field, label, lookup, indicator, max }: CrossingFieldDefinition) => {
    const value = crossing?.[field] ?? null
    const invalid = Boolean(((showAll || touched[field]) && validation[field]) || isMandatory(field))
    const options = lookup ? (lookups[lookup] ?? []).filter(row => row.status === 0 || row.id === original?.[field])
      .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
      .sort((a, b) => a.Display.localeCompare(b.Display, language)) : [{ ID: 0, Display: translate('btn_no') }, { ID: 1, Display: translate('btn_yes') }]
    return <div key={field} onBlur={() => setTouched(previous => ({ ...previous, [field]: true }))}
      ref={lookup || indicator ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}>
      <TSBField label={translate(label)} fieldId={`crossing-${field}-field`} validationState={invalid ? 'error' : 'none'} className={invalid ? 'tsb-field-invalid' : undefined}>
        {lookup || indicator ? <TSBDropdown id={`crossing-${field}`} value={value === null ? null : Number(value)} options={options}
          disabled={disabled} searchable placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
          onChange={next => update({ [field]: next === null ? null : Number(next) })} /> :
          <TSBIntegerInput id={`crossing-${field}`} value={value} disabled={disabled} aria-invalid={invalid}
            maxLength={field === 'noTracks' ? 2 : String(max ?? 0).length + 1} onChange={next => update({ [field]: next })} />}
      </TSBField>
    </div>
  }
  const column = (start: number, end: number) => <div className="crossing-fields">{crossingFields.slice(start, end).map(renderField)}</div>
  const closeLookup = () => { setLookupOpen(false); window.requestAnimationFrame(() => focus('lookup-button')) }
  const selectLocation = (row: CrossingLocation) => {
    update({ xingTcNo: row.tcXingNo, street: row.streetName, xingSubdName: row.tcSubdName, xingSubdMileage: row.subdMileage,
      xingSpurName: row.spurName, xingSpurMileage: row.spurMileage, xingRoadSpeed: row.roadSpeed, noXingTrainsDaily: row.noOfTrainsDaily,
      noXingVehicleDaily: row.noOfVehiclesDaily, noXingSwitchMovementsDaily: row.noOfSwitchMovementsDaily })
    closeLookup()
  }
  return <section className="crossing-page" aria-label={translate('nav_crossing')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}{' '}
      <Button onClick={() => requestAction('refresh')} disabled={loading || busy}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('crossing_saved')}</MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}
      <Button onClick={() => { void refreshMandatory?.(crossing?.occId) }}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'track_saving' : 'crossing_loading')} />}
    {model && crossing && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('track_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <section className="occurrence-form-section" aria-labelledby="crossing-main-title">
        <h2 className="section-head" id="crossing-main-title">{translate('nav_crossing')}</h2>
        <div className="crossing-grid occurrence-form-section-body">{column(0, 2)}{column(2, 4)}</div>
      </section>
      <section className="occurrence-form-section" aria-labelledby="crossing-lookup-title">
        <h2 className="section-head" id="crossing-lookup-title">
          <span>{translate('crossing_five_mile')}</span>
          <Button id="crossing-lookup-button" className="occurrence-primary-action" appearance="primary" disabled={disabled}
            onClick={() => setLookupOpen(true)}>{translate('crossing_lookup')}</Button>
        </h2>
        <div className="occurrence-form-section-body">
          <div className="crossing-grid">{[0, 3].map(start => <div key={start} className="crossing-fields">
            {crossingLocationFields.slice(start, start + 3).map(({ field, label }) => <TSBField key={field} label={translate(label)} fieldId={`crossing-${field}-field`}
              validationState={isMandatory(field) ? 'error' : 'none'} className={isMandatory(field) ? 'tsb-field-invalid' : undefined}>
              <Input id={`crossing-${field}`} disabled appearance="filled-darker" value={typeof crossing[field] === 'number' ? Number(crossing[field]).toFixed(2) : String(crossing[field] ?? '')} />
            </TSBField>)}
          </div>)}</div>
        </div>
      </section>
      <section className="occurrence-form-section" aria-labelledby="crossing-details-title">
        <h2 className="section-head" id="crossing-details-title">{translate('crossing_details')}</h2>
        <div className="crossing-grid occurrence-form-section-body">{column(4, 10)}{column(10, 16)}</div>
      </section>
    </>}
    {lookupOpen && model && <CrossingLookupDrawer userId={userId} occNo={occNo} screen={model} onSelect={selectLocation} onClose={closeLookup} />}
    <UnsavedChangesDialog open={pending !== null} busy={busy} onCancel={() => setPending(null)}
      onYes={() => { void (async () => { const action = pending; if (await save()) { setPending(null); if (action === 'refresh') void refresh() } })() }}
      onNo={() => { const action = pending; setPending(null); discard(); if (action === 'refresh') void refresh() }} />
  </section>
}
