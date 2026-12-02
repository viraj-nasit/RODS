import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import { Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle,
  Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField, type DropdownOption } from '@tsb/common-components'
import { ChevronLeftRegular, ChevronRightRegular } from '@fluentui/react-icons'
import { useParams, useSearchParams } from 'react-router-dom'
import { getTrainLookups, getTrainScreen, removeTrain, saveTrainScreen, trainFields, trainFieldValue,
  type TrainDetails, type TrainField, type TrainFieldDefinition, type TrainLookupName, type TrainScreen } from '../api/train'
import type { TrackLookup } from '../api/track'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { TrainCreateDrawer } from './TrainCreateDrawer'
import { TSBIntegerInput } from '../components/TSB/TSBIntegerInput'
import { TSBVirtualizedDropdown } from '../components/TSB/TSBVirtualizedDropdown'
import { clearStationsCache, getStations } from '../api/stations'
import '../components/TSB/Section.css'
import './TrainPage.css'

type PendingAction = { kind: 'select'; sequence: number } | { kind: 'new' | 'cancel' | 'refresh' | 'remove' | 'mandatory' }
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const focusControl = (id: string) => {
  const target = document.getElementById(id)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  const control = target?.matches('input,button,[tabindex]') ? target : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  ;(control as HTMLElement | null)?.focus({ preventScroll: true })
}
const mandatoryControls: Record<string, TrainField | undefined> = {
  txtTrainNoName: 'TRAIN_NO_NAME', rcbTrainType: 'TRAIN_TYPE_ID', rcbTrainOperator: 'TRAIN_OPERATOR_ID',
  rcbTimetableDirection: 'TIMETABLE_DIR_ID', txtNumCars: 'NO_CARS', txtNumLocomotives: 'NO_LOCOMOTIVES',
  lblNoOfCarsLocomotives: 'NO_CARS', txtLength: 'TRAIN_LENGTH_FT', txtTonnage: 'TRAIN_TONNAGE',
  txtMaxSpeed: 'MaxSubdSpeed', txtApproxSpeed: 'ApproxTrainSpeed', rcbMethodTrainControl: 'TrainControlId',
}

export const TrainPage = () => {
  const { occNo = '' } = useParams()
  const [query] = useSearchParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  const requestedSequence = Number(query.get('train')) || 0
  return <TrainForm key={`${user.userId}:${occNo}:${requestedSequence}`} userId={user.userId} occNo={occNo} initialSequence={requestedSequence} />
}

const TrainForm = ({ userId, occNo, initialSequence }: { userId: string; occNo: string; initialSequence: number }) => {
  const { translate, formatMessage, language } = useLanguage()
  const mandatory = useOccurrenceMandatory()
  const refreshMandatory = mandatory?.refresh
  const [model, setModel] = useState<TrainScreen | null>(null)
  const [draft, setDraft] = useState<TrainDetails | null>(null)
  const [original, setOriginal] = useState<TrainDetails | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<TrainLookupName, TrackLookup[]>>>({})
  const [stations, setStations] = useState<TrackLookup[] | null>(null)
  const [stationsLoading, setStationsLoading] = useState(true)
  const [stationsError, setStationsError] = useState(false)
  const [stationsRevision, setStationsRevision] = useState(0)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showAll, setShowAll] = useState(false)
  const [touched, setTouched] = useState<Partial<Record<TrainField, boolean>>>({})
  const [pendingAction, setPendingAction] = useState<PendingAction | null>(null)
  const [confirmRemove, setConfirmRemove] = useState<number | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const inFlight = useRef(false)
  const mounted = useRef(true)
  const currentModel = useRef<TrainScreen | null>(null)
  // null requests the Legacy initial/default selection; 0 is an explicit
  // empty selection chosen by the user and must survive a refresh.
  const currentSequence = useRef<number | null>(initialSequence || null)
  const select = useCallback((data: TrainScreen, sequence: number) => {
    const item = data.trains.find(t => t.train.TRAIN_SEQ === sequence) ?? null
    currentSequence.current = item?.train.TRAIN_SEQ ?? 0
    setDraft(item ? structuredClone(item) : null); setOriginal(item ? structuredClone(item) : null); setTouched({}); setShowAll(false)
    setSaved(false); setError(null)
  }, [])
  const apply = useCallback((data: TrainScreen, preferred: number | null) => {
    currentModel.current = data; setModel(data)
    const sequence = data.savedTrainSeq ?? (preferred === 0 ? 0 : data.trains.find(t => t.train.TRAIN_SEQ === preferred)?.train.TRAIN_SEQ ?? data.trains[0]?.train.TRAIN_SEQ ?? 0)
    select(data, sequence)
    void refreshMandatory?.(data.occId)
  }, [refreshMandatory, select])
  const load = useCallback(async (signal: AbortSignal) => {
    const [data, lists] = await Promise.all([getTrainScreen(userId, occNo, signal), getTrainLookups(signal)])
    if (!mounted.current || signal.aborted) return
    apply(data, currentSequence.current); setLookups(lists)
  }, [apply, userId, occNo])
  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(errorKey(reason, 'train_load_failed'))
    }).finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  // Station loading is independent of the Train form and the smaller lookups.
  useEffect(() => {
    const controller = new AbortController()
    void getStations(controller.signal).then(rows => {
      if (!controller.signal.aborted) setStations(rows)
    }).catch(() => {
      if (!controller.signal.aborted) setStationsError(true)
    }).finally(() => { if (!controller.signal.aborted) setStationsLoading(false) })
    return () => controller.abort()
  }, [stationsRevision])
  const reloadStations = () => {
    clearStationsCache(); setStationsLoading(true); setStationsError(false); setStationsRevision(previous => previous + 1)
  }
  const originId = original?.train.TRAIN_ORIGIN_ID
  const destinationId = original?.train.TRAIN_DESTINATION_ID
  const stationLists = useMemo(() => {
    const byId = new Map((stations ?? []).map(row => [row.id, row]))
    const option = (row: TrackLookup): DropdownOption => ({ ID: row.id,
      Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` })
    const compare = (a: DropdownOption, b: DropdownOption) => a.Display.localeCompare(b.Display, language)
    const active = (stations ?? []).filter(row => row.status === 0).map(option).sort(compare)
    const includingSaved = (id: string | number | null | undefined) => {
      const saved = byId.get(Number(id))
      return saved && saved.status !== 0 ? [...active, option(saved)].sort(compare) : active
    }
    return { byId, origin: includingSaved(originId), destination: includingSaved(destinationId) }
  }, [stations, language, translate, originId, destinationId])

  const disabled = loading || busy || createOpen || !model?.canWrite
  const dirty = Boolean(model?.canWrite && draft && original && JSON.stringify(draft) !== JSON.stringify(original))
  const validation: Partial<Record<TrainField, MessageKey>> = {}
  for (const definition of draft ? trainFields : []) {
    const { field, lookup, max } = definition
    const text = String(trainFieldValue(draft, definition) ?? '').trim()
    if (!text) { if (field === 'TRAIN_NO_NAME') validation[field] = 'train_name_required'; continue }
    if (lookup) {
      // Existing station IDs remain valid while reference data is loading or
      // temporarily unavailable; the API continues to validate them on save.
      if (lookup === 'station' && !stations && trainFieldValue(original, definition) === Number(text)) continue
      const selected = lookup === 'station' ? stationLists.byId.get(Number(text)) : lookups[lookup]?.find(row => row.id === Number(text))
      if (!selected || (selected.status !== 0 && trainFieldValue(original, definition) !== Number(text))) validation[field] = 'train_invalid_lookup'
    } else if (max !== undefined) {
      if (!/^[+-]?\d+$/.test(text) || !Number.isSafeInteger(Number(text))) validation[field] = 'train_invalid_number'
      else if (Number(text) < 0 || Number(text) > max) validation[field] = 'train_out_of_range'
    } else if (field === 'LEAD_LOCOMOTIVE_NO' && !/^[a-zA-Z]{2,4} [0-9]{1,6}$/.test(text)) validation[field] = 'train_lead_invalid'
    else if (field === 'TRAIN_NO_NAME' && text.length > 30) validation[field] = 'train_name_too_long'
  }
  const update = (definition: TrainFieldDefinition, value: string | number | null) => {
    const key = definition.operation ? 'operation' : 'train'
    setSaved(false); setDraft(data => data ? { ...data, [key]: { ...data[key], [definition.field]: value } } : data)
  }
  const discard = () => {
    if (original) setDraft(structuredClone(original))
    setTouched({}); setShowAll(false); setError(null); setSaved(false)
  }
  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !draft || loading || inFlight.current) return false
    setShowAll(true)
    const first = trainFields.find(({ field }) => validation[field])
    if (first) { focusControl(`train-${first.field}`); return false }
    inFlight.current = true; setBusy(true); setError(null); setSaved(false)
    try {
      const data = await saveTrainScreen(userId, occNo, draft)
      if (mounted.current) { apply(data, draft.train.TRAIN_SEQ); setSaved(true) }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'train_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    reloadStations()
    setLoading(true); setError(null); setSaved(false)
    try { await load(new AbortController().signal) }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'train_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const runAction = (action: PendingAction) => {
    const data = currentModel.current
    if (!data) return
    if (action.kind === 'select') select(data, action.sequence)
    else if (action.kind === 'new') setCreateOpen(true)
    else if (action.kind === 'refresh') void refresh()
    else if (action.kind === 'mandatory') { setShowAll(true); void refreshMandatory?.(data.occId) }
    else if (action.kind === 'remove') setConfirmRemove(currentSequence.current)
    else discard()
  }
  const requestAction = (action: PendingAction) => {
    if (busy || loading || createOpen) return
    if (dirty) setPendingAction(action)
    else runAction(action)
  }
  const deleteSelected = async () => {
    if (confirmRemove === null || !model?.canWrite || inFlight.current) return
    inFlight.current = true; setBusy(true); setError(null)
    try {
      const data = await removeTrain(userId, occNo, confirmRemove)
      if (mounted.current) { apply(data, null); setConfirmRemove(null) }
    } catch (reason) { if (mounted.current) { setConfirmRemove(null); setError(errorKey(reason, 'train_save_failed')) } }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(draft ? () => { void save() } : null, !disabled && Boolean(draft))
  useRegisterOccurrenceCancel(draft ? () => requestAction({ kind: 'cancel' }) : null, !busy && !loading && !createOpen && dirty)
  useRegisterOccurrenceRefresh(() => requestAction({ kind: 'refresh' }), !busy && !loading && !createOpen)
  useRegisterOccurrenceMandatory(model ? () => requestAction({ kind: 'mandatory' }) : null, !busy && !loading && !createOpen)

  const fieldError = (field: TrainField) => showAll || touched[field] ? validation[field] : undefined
  const summary: ValidationSummaryItem[] = trainFields.flatMap(({ field, label, max }) => {
    const message = fieldError(field)
    return message ? [{ key: field, label: translate(label),
      message: message === 'train_out_of_range' ? formatMessage(message, max ?? 0) : translate(message),
      href: `#train-${field}`, onSelect: () => focusControl(`train-${field}`) }] : []
  })
  const mandatoryItems = draft ? (mandatory?.trainMissingItems ?? []).filter(item => item.trainSeq === undefined || item.trainSeq === draft.train.TRAIN_SEQ) : []
  for (const item of mandatoryItems) {
    const field = mandatoryControls[item.webControlId ?? '']
    const definition = trainFields.find(f => f.field === field)
    summary.push({ key: `mandatory-${item.conditionId}-${item.trainSeq ?? 'occ'}`, label: definition ? translate(definition.label) : item.field ?? translate('nav_train'),
      message: item.message || translate('train_closeout_required'), href: field ? `#train-${field}` : '#train-selector',
      onSelect: () => focusControl(field ? `train-${field}` : 'train-selector') })
  }
  const mandatoryField = (field: TrainField) => mandatoryItems.some(item => mandatoryControls[item.webControlId ?? ''] === field)
  const renderField = (definition: TrainFieldDefinition) => {
    const { field, label, lookup, max, maxLength } = definition
    const indicator = field === 'CABOOSE_PRESENT_IND'
    const value = trainFieldValue(draft, definition)
    const id = `train-${field}`
    const invalid = Boolean(fieldError(field) || mandatoryField(field))
    const options = lookup && lookup !== 'station' ? (lookups[lookup] ?? []).filter(row => row.status === 0 || row.id === Number(trainFieldValue(original, definition)))
      .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
      .sort((a, b) => a.Display.localeCompare(b.Display, language)) : []
    return <div key={field} ref={lookup || indicator ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}
      onBlur={() => setTouched(previous => ({ ...previous, [field]: true }))}>
      <TSBField label={translate(label)} fieldId={`${id}-field`} validationState={invalid ? 'error' : 'none'}
        className={invalid ? 'tsb-field-invalid' : undefined}>
        {indicator ? <TSBDropdown id={id} value={value === null ? null : Number(value)} clearable searchable={false} disabled={disabled}
          options={[{ ID: 1, Display: translate('btn_yes') }, { ID: 0, Display: translate('btn_no') }]}
          placeholder={translate('search_select')} onChange={next => update(definition, next === null ? null : Number(next))} /> :
          lookup === 'station' ? <TSBVirtualizedDropdown key={`${field}:${draft?.train.TRAIN_SEQ}:${language}`} id={id}
          value={value === null ? null : Number(value)} options={field === 'TRAIN_ORIGIN_ID' ? stationLists.origin : stationLists.destination}
          loading={stationsLoading} disabled={disabled || (stationsError && !stations)} invalid={invalid}
          onChange={next => update(definition, next === null ? null : Number(next))} /> : lookup ? <TSBDropdown id={id} value={value === null ? null : Number(value)} options={options} searchable disabled={disabled}
          placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
          onChange={next => update(definition, next === null ? null : Number(next))} /> :
          definition.groupThousands ? <TSBIntegerInput id={id} value={value} disabled={disabled} maxLength={maxLength}
            aria-invalid={invalid} onChange={next => update(definition, next)} /> :
          <Input id={id} value={String(value ?? '')} disabled={disabled} inputMode={max === undefined ? 'text' : 'numeric'} maxLength={maxLength}
            aria-required={field === 'TRAIN_NO_NAME'} aria-invalid={invalid}
            onChange={(_, data) => { if (max !== undefined && !/^\d*$/.test(data.value)) return; update(definition, data.value) }} />}
      </TSBField>
    </div>
  }
  const column = (start: number, end: number) => <div className="train-fields">{trainFields.slice(start, end).map(renderField)}</div>
  const selectedTrainName = String(draft?.train.TRAIN_NO_NAME ?? '').toUpperCase()
  // Show the live name without changing saved records or the sequence used to switch trains.
  const trainOptions = model?.trains.map(item => ({ ID: item.train.TRAIN_SEQ,
    Display: item.train.TRAIN_SEQ === draft?.train.TRAIN_SEQ ? selectedTrainName : String(item.train.TRAIN_NO_NAME).toUpperCase() })) ?? []
  // Match the shared dropdown's display order, including natural number sorting.
  const orderedTrains = [...trainOptions].sort((a, b) => a.Display.localeCompare(b.Display, undefined, { numeric: true, sensitivity: 'base' }))
  const selectedTrainIndex = orderedTrains.findIndex(item => item.ID === draft?.train.TRAIN_SEQ)
  const navigateTrain = (offset: -1 | 1) => {
    const target = orderedTrains[selectedTrainIndex + offset]
    if (target) requestAction({ kind: 'select', sequence: target.ID })
  }
  return <section className="train-page" aria-label={translate('nav_train')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}{' '}
      <Button onClick={() => requestAction({ kind: 'refresh' })} disabled={loading || busy}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('train_saved')}</MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}
      <Button onClick={() => { void refreshMandatory?.(model?.occId) }}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'train_saving' : 'train_loading')} />}
    {model && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('train_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <div className="train-record-bar">
        <div className="train-record-picker">
          <div className="train-record-selector" ref={element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') }}>
            <TSBField label={translate('train_selected')} fieldId="train-selector-field">
              <TSBDropdown id="train-selector" value={draft?.train.TRAIN_SEQ ?? null} searchable clearable disabled={loading || busy || createOpen || !model.trains.length}
                options={trainOptions}
                placeholder={translate('search_select')} onChange={value => { if (Number(value) !== (draft?.train.TRAIN_SEQ ?? 0)) requestAction({ kind: 'select', sequence: value === null ? 0 : Number(value) }) }} />
            </TSBField>
          </div>
          <div className="train-record-navigation" role="group" aria-label={translate('train_selected')}>
            <Button icon={<ChevronLeftRegular />} disabled={loading || busy || createOpen || selectedTrainIndex <= 0}
              onClick={() => navigateTrain(-1)}>{translate('occurrences_previous')}</Button>
            <Button icon={<ChevronRightRegular />} disabled={loading || busy || createOpen || !orderedTrains.length || selectedTrainIndex >= orderedTrains.length - 1}
              onClick={() => navigateTrain(1)}>{translate('occurrences_next')}</Button>
          </div>
        </div>
          <div className="occurrence-section-actions">
            <Button appearance="primary" disabled={disabled} onClick={() => requestAction({ kind: 'new' })}>{translate('train_add')}</Button>
            <Button appearance="primary" disabled={disabled || !draft} onClick={() => {
              if (draft?.hasRollingStock) setError('train_remove_rolling_stock')
              else requestAction({ kind: 'remove' })
            }}>{translate('train_remove')}</Button>
          </div>
      </div>
      <section className="train-group occurrence-form-section" aria-labelledby="train-section-title">
        <h2 className="section-head" id="train-section-title">{translate('nav_train')}{draft ? ` - ${selectedTrainName}` : ''}</h2>
        <div className="train-grid occurrence-form-section-body">
          {draft && column(0, 1)}
        </div>
      </section>
      {!draft && <MessageBar intent="info"><MessageBarBody>{translate(model.trains.length ? 'train_no_selection' : 'train_no_records')}</MessageBarBody></MessageBar>}
      {draft && <>
      <section className="train-group occurrence-form-section" aria-labelledby="train-information-title">
        <h2 className="section-head" id="train-information-title">{translate('train_information')}</h2>
        <div className="train-grid occurrence-form-section-body">{column(1, 4)}{column(4, 8)}</div>
      </section>
      <section className="train-group occurrence-form-section" aria-labelledby="train-consist-title">
        <h2 className="section-head" id="train-consist-title">{translate('train_consist')}</h2>
        <div className="train-grid occurrence-form-section-body">{column(8, 12)}{column(12, 16)}</div>
      </section>
      <section className="train-group occurrence-form-section" aria-labelledby="train-equipment-title">
        <h2 className="section-head" id="train-equipment-title">{translate('train_equipment')}</h2>
        <div className="train-grid occurrence-form-section-body">{column(16, 19)}{column(19, 22)}</div>
      </section>
      <section className="train-group occurrence-form-section" aria-labelledby="train-service-title">
        <h2 className="section-head" id="train-service-title">{translate('train_service')}</h2>
        <div className="occurrence-form-section-body">
          {stationsError && <MessageBar intent="error"><MessageBarBody>{translate('train_stations_load_failed')}{' '}
            <Button onClick={reloadStations} disabled={stationsLoading}>{translate('search_retry')}</Button>
          </MessageBarBody></MessageBar>}
          <div className="train-grid">{column(22, 23)}{column(23, 24)}</div>
        </div>
      </section>
      </>}
    </>}
    {model && createOpen && <TrainCreateDrawer userId={userId} occId={model.occId} occNo={model.occNo} canWrite={model.canWrite}
      onSaved={data => { apply(data, null); setSaved(true) }} onClose={() => setCreateOpen(false)} />}
    <UnsavedChangesDialog open={pendingAction !== null} busy={busy} onCancel={() => setPendingAction(null)}
      onYes={() => { void (async () => { const action = pendingAction; if (action && await save()) { setPendingAction(null); runAction(action) } })() }}
      onNo={() => { const action = pendingAction; setPendingAction(null); discard(); if (action) runAction(action) }} />
    <Dialog open={confirmRemove !== null} onOpenChange={(_, data) => { if (!data.open && !busy) setConfirmRemove(null) }}>
      <DialogSurface><DialogBody><DialogTitle>{translate('train_remove')}</DialogTitle><DialogContent>{translate('train_remove_confirm')}</DialogContent>
        <DialogActions><Button appearance="primary" disabled={busy} onClick={() => { void deleteSelected() }}>{translate('train_remove')}</Button>
          <Button disabled={busy} onClick={() => setConfirmRemove(null)}>{translate('lbl_cancel')}</Button></DialogActions>
      </DialogBody></DialogSurface>
    </Dialog>
  </section>
}
