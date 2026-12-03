import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField, type DropdownOption } from '@tsb/common-components'
import { useOutletContext, useParams, useSearchParams } from 'react-router-dom'
import { getTrainOperationLookups, getTrainScreen, saveTrainOperationScreen, type OperationAttribute, type TrainDetails, type TrainScreen } from '../api/train'
import { trainOperationFields, type OperationFieldDefinition, type OperationLookup } from '../api/trainOperation'
import { clearStationsCache, getStations } from '../api/stations'
import type { TrackLookup } from '../api/track'
import { TrainSelector } from '../components/TrainSelector'
import { TSBIntegerInput } from '../components/TSB/TSBIntegerInput'
import { TSBVirtualizedDropdown } from '../components/TSB/TSBVirtualizedDropdown'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useTrainSelection } from '../contexts/TrainSelectionContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import '../components/TSB/Section.css'
import './TrainPage.css'

type Action = { kind: 'select'; sequence: number } | { kind: 'cancel' | 'refresh' | 'mandatory' }
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey => reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const focus = (field: string) => document.getElementById(`operation-${field}`)?.focus()

export const TrainOperationPage = () => {
  const { occNo = '' } = useParams(), [query] = useSearchParams()
  const { user, isLoading, error } = useCurrentUser(), { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  const sequence = Number(query.get('train')) || 0
  return <OperationForm key={`${user.userId}:${occNo}:${sequence}`} userId={user.userId} occNo={occNo} initialSequence={sequence} />
}

const OperationForm = ({ userId, occNo, initialSequence }: { userId: string; occNo: string; initialSequence: number }) => {
  const { translate, language, formatMessage } = useLanguage()
  const mandatory = useOccurrenceMandatory(), refreshMandatory = mandatory?.refresh
  const selection = useTrainSelection(), rememberTrain = selection?.selectTrain
  const outlet = useOutletContext<{ refreshLastUpdate?: () => void } | undefined>()
  const [model, setModel] = useState<TrainScreen | null>(null), [draft, setDraft] = useState<TrainDetails | null>(null)
  const [original, setOriginal] = useState<TrainDetails | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<OperationLookup, TrackLookup[]>>>({})
  const [stations, setStations] = useState<TrackLookup[] | null>(null), [stationsLoading, setStationsLoading] = useState(true)
  const [stationsError, setStationsError] = useState(false), [stationRevision, setStationRevision] = useState(0)
  const [loading, setLoading] = useState(true), [busy, setBusy] = useState(false), [saved, setSaved] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null), [showAll, setShowAll] = useState(false)
  const [touched, setTouched] = useState<Partial<Record<OperationAttribute, boolean>>>({}), [pending, setPending] = useState<Action | null>(null)
  const mounted = useRef(true), inFlight = useRef(false), currentModel = useRef<TrainScreen | null>(null)
  const currentSequence = useRef<number | null>(initialSequence || (selection?.sequence ?? null))
  const select = useCallback((data: TrainScreen, sequence: number) => {
    const row = data.trains.find(item => item.train.TRAIN_SEQ === sequence) ?? null
    currentSequence.current = row?.train.TRAIN_SEQ ?? 0; rememberTrain?.(currentSequence.current)
    setDraft(row ? structuredClone(row) : null); setOriginal(row ? structuredClone(row) : null)
    setTouched({}); setShowAll(false); setSaved(false); setError(null)
  }, [rememberTrain])
  const apply = useCallback((data: TrainScreen) => {
    currentModel.current = data; setModel(data)
    const preferred = data.savedTrainSeq ?? currentSequence.current
    select(data, preferred === 0 ? 0 : data.trains.find(item => item.train.TRAIN_SEQ === preferred)?.train.TRAIN_SEQ ?? data.trains[0]?.train.TRAIN_SEQ ?? 0)
    void refreshMandatory?.(data.occId)
  }, [refreshMandatory, select])
  const load = useCallback(async (signal: AbortSignal) => {
    const [data, lists] = await Promise.all([getTrainScreen(userId, occNo, signal), getTrainOperationLookups(signal)])
    if (!mounted.current || signal.aborted) return
    apply(data); setLookups(lists)
  }, [apply, occNo, userId])
  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => { if (!controller.signal.aborted) setError(errorKey(reason, 'train_load_failed')) })
      .finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => {
    const controller = new AbortController()
    void getStations(controller.signal).then(rows => { if (!controller.signal.aborted) setStations(rows) })
      .catch(() => { if (!controller.signal.aborted) setStationsError(true) })
      .finally(() => { if (!controller.signal.aborted) setStationsLoading(false) })
    return () => controller.abort()
  }, [stationRevision])
  useEffect(() => { if (saved) { const timer = window.setTimeout(() => setSaved(false), 5000); return () => window.clearTimeout(timer) } }, [saved])
  const reloadStations = () => { clearStationsCache(); setStationsLoading(true); setStationsError(false); setStationRevision(value => value + 1) }
  const stationLists = useMemo(() => {
    const byId = new Map((stations ?? []).map(row => [row.id, row]))
    const option = (row: TrackLookup): DropdownOption => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` })
    const compare = (a: DropdownOption, b: DropdownOption) => a.Display.localeCompare(b.Display, language)
    const active = (stations ?? []).filter(row => row.status === 0).map(option).sort(compare)
    const including = (value: string | number | null | undefined) => {
      const row = byId.get(Number(value)); return row && row.status !== 0 ? [...active, option(row)].sort(compare) : active
    }
    return { byId, origin: including(original?.operation.CrewOriginId), destination: including(original?.operation.CrewDestinationId) }
  }, [stations, language, translate, original?.operation.CrewOriginId, original?.operation.CrewDestinationId])
  const disabled = loading || busy || !model?.canWrite
  const dirty = Boolean(model?.canWrite && draft && original && JSON.stringify(draft.operation) !== JSON.stringify(original.operation))
  const validation: Partial<Record<OperationAttribute, MessageKey>> = {}
  for (const { field, speed, indicator, lookup } of draft ? trainOperationFields : []) {
    const text = String(draft?.operation[field] ?? '').trim(), value = Number(text)
    if (!text) continue
    if (speed && (!/^\d+$/.test(text) || !Number.isSafeInteger(value) || value < 0 || value > 999)) validation[field] = 'train_operation_speed_invalid'
    if (indicator && value !== 0 && value !== 1) validation[field] = 'train_operation_indicator_invalid'
    if (lookup) {
      if (lookup === 'station' && !stations && original?.operation[field] === value) continue
      const row = lookup === 'station' ? stationLists.byId.get(value) : lookups[lookup]?.find(item => item.id === value)
      if (!row || (row.status !== 0 && original?.operation[field] !== value)) validation[field] = 'train_invalid_lookup'
    }
  }
  const update = (field: OperationAttribute, value: string | number | null) => {
    setSaved(false); setDraft(data => data ? { ...data, operation: { ...data.operation, [field]: value } } : data)
  }
  const discard = () => { if (original) setDraft(structuredClone(original)); setTouched({}); setShowAll(false); setError(null); setSaved(false) }
  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !draft || loading || inFlight.current) return false
    setShowAll(true)
    const first = trainOperationFields.find(({ field }) => validation[field])
    if (first) { focus(first.field); return false }
    inFlight.current = true; setBusy(true); setError(null); setSaved(false)
    try {
      const data = await saveTrainOperationScreen(userId, occNo, draft.operation)
      if (mounted.current) { apply(data); setSaved(true); outlet?.refreshLastUpdate?.() }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'train_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setError(null); setSaved(false)
    try { await load(new AbortController().signal) }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'train_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const runAction = (action: Action) => {
    const data = currentModel.current
    if (!data) return
    if (action.kind === 'select') select(data, action.sequence)
    else if (action.kind === 'refresh') { reloadStations(); void refresh() }
    else if (action.kind === 'mandatory') { setShowAll(true); void refreshMandatory?.(data.occId) }
    else discard()
  }
  const requestAction = (action: Action) => { if (busy || loading) return; if (dirty) setPending(action); else runAction(action) }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(draft ? () => { void save() } : null, !disabled && Boolean(draft))
  useRegisterOccurrenceCancel(draft ? () => requestAction({ kind: 'cancel' }) : null, dirty && !disabled)
  useRegisterOccurrenceRefresh(() => requestAction({ kind: 'refresh' }), !loading && !busy)
  useRegisterOccurrenceMandatory(model ? () => requestAction({ kind: 'mandatory' }) : null, !loading && !busy)
  const summary: ValidationSummaryItem[] = trainOperationFields.flatMap(({ field, label }) => (showAll || touched[field]) && validation[field]
    ? [{ key: field, label: translate(label), message: translate(validation[field]!), href: `#operation-${field}`, onSelect: () => focus(field) }] : [])
  const renderField = ({ field, label, speed, indicator, lookup }: OperationFieldDefinition) => {
    const value = draft?.operation[field] ?? null, invalid = Boolean((showAll || touched[field]) && validation[field])
    const options = lookup && lookup !== 'station' ? (lookups[lookup] ?? []).filter(row => row.status === 0 || row.id === original?.operation[field])
      .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
      .sort((a, b) => a.Display.localeCompare(b.Display, language)) : [{ ID: 1, Display: translate('btn_yes') }, { ID: 0, Display: translate('btn_no') }]
    return <div key={field} onBlur={() => setTouched(previous => ({ ...previous, [field]: true }))}
      ref={!speed ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}>
      <TSBField label={translate(label)} fieldId={`operation-${field}-field`} validationState={invalid ? 'error' : 'none'} className={invalid ? 'tsb-field-invalid' : undefined}>
        {speed ? <TSBIntegerInput id={`operation-${field}`} value={value} maxLength={3} disabled={disabled} aria-invalid={invalid} onChange={next => update(field, next)} /> :
          lookup === 'station' ? <TSBVirtualizedDropdown key={`${field}:${draft?.train.TRAIN_SEQ}:${language}`} id={`operation-${field}`} value={value === null ? null : Number(value)}
            options={field === 'CrewOriginId' ? stationLists.origin : stationLists.destination} loading={stationsLoading} disabled={disabled || (stationsError && !stations)} invalid={invalid}
            onChange={next => update(field, next === null ? null : Number(next))} /> :
          <TSBDropdown id={`operation-${field}`} value={value === null ? null : Number(value)} options={options} clearable searchable={!indicator} disabled={disabled}
            placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')} onChange={next => update(field, next === null ? null : Number(next))} />}
      </TSBField>
    </div>
  }
  const column = (start: number, end: number) => <div className="train-fields">{trainOperationFields.slice(start, end).map(renderField)}</div>
  return <section className="train-page" aria-label={translate('nav_operation')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}{' '}<Button disabled={loading || busy} onClick={() => requestAction({ kind: 'refresh' })}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('train_operation_saved')}</MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}<Button onClick={() => { void refreshMandatory?.(model?.occId) }}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'train_saving' : 'train_loading')} />}
    {model && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('train_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <TrainSelector trains={model.trains} sequence={draft?.train.TRAIN_SEQ ?? null} disabled={loading || busy} onSelect={sequence => requestAction({ kind: 'select', sequence })}
        actions={<span className="train-record-count">{formatMessage('train_operation_train_count', model.trains.length)}</span>} />
      {!draft && <MessageBar intent="info"><MessageBarBody>{translate(model.trains.length ? 'train_no_selection' : 'train_no_records')}</MessageBarBody></MessageBar>}
      {draft && <>
        <section className="occurrence-form-section" aria-labelledby="operation-speed-title"><h2 className="section-head" id="operation-speed-title">{translate('train_operation_authorized_speed')}</h2>
          <div className="train-grid occurrence-form-section-body">{column(0, 4)}{column(4, 6)}</div></section>
        <section className="occurrence-form-section" aria-labelledby="operation-control-title"><h2 className="section-head" id="operation-control-title">{translate('train_operation_operations')}</h2>
          <div className="train-grid occurrence-form-section-body">{column(6, 8)}{column(8, 13)}</div></section>
        <section className="occurrence-form-section" aria-labelledby="operation-crew-title"><h2 className="section-head" id="operation-crew-title">{translate('train_operation_crew')}</h2>
          {stationsError && <MessageBar intent="error"><MessageBarBody>{translate('train_stations_load_failed')}{' '}<Button disabled={stationsLoading} onClick={reloadStations}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
          <div className="train-grid occurrence-form-section-body">{column(13, 14)}{column(14, 15)}</div></section>
      </>}
    </>}
    <UnsavedChangesDialog open={pending !== null} busy={busy} onCancel={() => setPending(null)}
      onYes={() => { void (async () => { const action = pending; if (action && await save()) { setPending(null); runAction(action) } })() }}
      onNo={() => { const action = pending; setPending(null); discard(); if (action) runAction(action) }} />
  </section>
}
