import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle, Input,
  MessageBar, MessageBarBody, Spinner, Tooltip, createTableColumn } from '@fluentui/react-components'
import { DeleteRegular, EditRegular } from '@fluentui/react-icons'
import { TSBDataGrid, TSBDropdown, TSBField } from '@tsb/common-components'
import { useOutletContext, useParams, useSearchParams } from 'react-router-dom'
import { blankWayside, getSignalLookups, getSignalsScreen, saveSignalsScreen, signalFields, waysideFields,
  type Signal, type SignalField, type SignalLookupName, type SignalsScreen, type SignalTrain, type Wayside } from '../api/trainSignals'
import type { TrackLookup } from '../api/track'
import { TrainSelector } from '../components/TrainSelector'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { useTrainSelection } from '../contexts/TrainSelectionContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { formatInteger } from '../utils/numberFormat'
import { WaysideEditorDrawer } from './WaysideEditorDrawer'
import '../components/TSB/Section.css'
import './TrainPage.css'

type Action = { kind: 'select'; sequence: number } | { kind: 'new' | 'cancel' | 'refresh' | 'mandatory' } | { kind: 'edit' | 'delete'; row: Wayside }
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey => reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const focus = (field: string) => {
  const target = document.getElementById(`signals-${field}`)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' }); target?.focus({ preventScroll: true })
}

export const TrainSignalsPage = () => {
  const { occNo = '' } = useParams(), [query] = useSearchParams(), { user, isLoading, error } = useCurrentUser(), { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  const sequence = Number(query.get('train')) || 0
  return <SignalsForm key={`${user.userId}:${occNo}:${sequence}`} userId={user.userId} occNo={occNo} initialSequence={sequence} />
}

const SignalsForm = ({ userId, occNo, initialSequence }: { userId: string; occNo: string; initialSequence: number }) => {
  const { translate, formatMessage, language } = useLanguage(), mandatory = useOccurrenceMandatory(), refreshMandatory = mandatory?.refresh
  const selection = useTrainSelection(), rememberTrain = selection?.selectTrain
  const outlet = useOutletContext<{ refreshLastUpdate?: () => void } | undefined>()
  const [model, setModel] = useState<SignalsScreen | null>(null), [draft, setDraft] = useState<SignalTrain | null>(null), [original, setOriginal] = useState<Signal | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<SignalLookupName, TrackLookup[]>>>({})
  const [loading, setLoading] = useState(true), [busy, setBusy] = useState(false), [success, setSuccess] = useState<MessageKey | null>(null)
  const [error, setError] = useState<MessageKey | null>(null), [showAll, setShowAll] = useState(false), [touched, setTouched] = useState<Partial<Record<SignalField, boolean>>>({})
  const [pending, setPending] = useState<Action | null>(null), [editor, setEditor] = useState<Wayside | null>(null), [remove, setRemove] = useState<Wayside | null>(null)
  const [selectedWayside, setSelectedWayside] = useState<number | null>(null)
  const mounted = useRef(true), inFlight = useRef(false), currentModel = useRef<SignalsScreen | null>(null)
  const currentSequence = useRef<number | null>(initialSequence || (selection?.sequence ?? null))
  const select = useCallback((data: SignalsScreen, sequence: number) => {
    const row = data.trains.find(item => item.train.TRAIN_SEQ === sequence) ?? null
    currentSequence.current = row?.train.TRAIN_SEQ ?? 0; rememberTrain?.(currentSequence.current)
    setDraft(row ? structuredClone(row) : null); setOriginal(row ? structuredClone(row.signal) : null)
    setTouched({}); setShowAll(false); setSuccess(null); setError(null); setSelectedWayside(row?.waysides[0]?.WAYSIDE_EQUIPMENT_SEQ ?? null)
  }, [rememberTrain])
  const apply = useCallback((data: SignalsScreen) => {
    currentModel.current = data; setModel(data)
    const preferred = data.savedTrainSeq ?? currentSequence.current
    select(data, preferred === 0 ? 0 : data.trains.find(row => row.train.TRAIN_SEQ === preferred)?.train.TRAIN_SEQ ?? data.trains[0]?.train.TRAIN_SEQ ?? 0)
    void refreshMandatory?.(data.occId)
  }, [refreshMandatory, select])
  const load = useCallback(async (signal: AbortSignal) => {
    const [data, lists] = await Promise.all([getSignalsScreen(userId, occNo, signal), getSignalLookups(signal)])
    if (!mounted.current || signal.aborted) return
    apply(data); setLookups(lists)
  }, [apply, userId, occNo])
  useEffect(() => {
    mounted.current = true; const controller = new AbortController()
    void load(controller.signal).catch(reason => { if (!controller.signal.aborted) setError(errorKey(reason, 'signals_load_failed')) })
      .finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => { if (success) { const timer = window.setTimeout(() => setSuccess(null), 5000); return () => window.clearTimeout(timer) } }, [success])
  const disabled = loading || busy || editor !== null || remove !== null || !model?.canWrite
  const dirty = Boolean(model?.canWrite && draft && original && JSON.stringify(draft.signal) !== JSON.stringify(original))
  const validation: Partial<Record<SignalField, MessageKey>> = {}
  for (const { field, lookup } of draft ? signalFields : []) {
    const value = draft?.signal[field], text = String(value ?? '').trim()
    if (!text) continue
    if (field === 'SIGNAL_NO') {
      if (String(value).length > 510) validation[field] = 'signals_number_length'
      else if (value !== original?.SIGNAL_NO && !/^[A-Za-z0-9 .-]+$/.test(text)) validation[field] = 'signals_number_format'
      else if (text.length > 10 && model?.requiresDatabaseUpdate) validation[field] = 'signals_database_update_required'
    } else if (lookup) {
      const row = lookups[lookup]?.find(row => row.id === Number(value))
      if (!row || (row.status !== 0 && original?.[field] !== Number(value))) validation[field] = 'train_invalid_lookup'
    } else if (Number(value) !== 0 && Number(value) !== 1) validation[field] = 'train_operation_indicator_invalid'
  }
  const discard = () => { if (original) setDraft(data => data ? { ...data, signal: structuredClone(original) } : data); setTouched({}); setShowAll(false); setError(null); setSuccess(null) }
  const persist = async (wayside?: Wayside, action?: 'insert' | 'update' | 'delete') => {
    if (!model?.canWrite || !draft || loading || inFlight.current) throw new Error('signals_invalid_value')
    const first = signalFields.find(({ field }) => validation[field])
    if (first) { setShowAll(true); focus(first.field); throw new Error(validation[first.field]) }
    inFlight.current = true; setBusy(true); setSuccess(null); setError(null)
    try {
      const data = await saveSignalsScreen(userId, occNo, draft.signal, wayside, action)
      if (mounted.current) { apply(data); setSuccess(action === 'delete' ? 'signals_deleted' : wayside ? 'signals_wayside_saved' : 'signals_saved'); outlet?.refreshLastUpdate?.() }
    } finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const save = async (): Promise<boolean> => {
    setShowAll(true)
    const first = signalFields.find(({ field }) => validation[field])
    if (first) { focus(first.field); return false }
    try { await persist(); return true } catch (reason) { if (mounted.current) setError(errorKey(reason, 'signals_save_failed')); return false }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setError(null); setSuccess(null)
    try { await load(new AbortController().signal) } catch (reason) { if (mounted.current) setError(errorKey(reason, 'signals_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const runAction = (action: Action) => {
    const data = currentModel.current
    if (!data) return
    if (action.kind === 'select') select(data, action.sequence)
    else if (action.kind === 'refresh') void refresh()
    else if (action.kind === 'mandatory') { setShowAll(true); void refreshMandatory?.(data.occId) }
    else if (action.kind === 'cancel') discard()
    else if (action.kind === 'new' && draft) setEditor(blankWayside(draft.signal))
    else if (action.kind === 'edit') setEditor(structuredClone(action.row))
    else if (action.kind === 'delete') setRemove(action.row)
  }
  const requestAction = (action: Action) => { if (busy || loading || editor || remove) return; if (dirty) setPending(action); else runAction(action) }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(draft ? () => { void save() } : null, !disabled && Boolean(draft))
  useRegisterOccurrenceCancel(draft ? () => requestAction({ kind: 'cancel' }) : null, !disabled && dirty)
  useRegisterOccurrenceRefresh(() => requestAction({ kind: 'refresh' }), !loading && !busy && !editor && !remove)
  useRegisterOccurrenceMandatory(model ? () => requestAction({ kind: 'mandatory' }) : null, !loading && !busy && !editor && !remove)
  const summary: ValidationSummaryItem[] = signalFields.flatMap(({ field, label }) => (showAll || touched[field]) && validation[field]
    ? [{ key: field, label: translate(label), message: translate(validation[field]!), href: `#signals-${field}`, onSelect: () => focus(field) }] : [])
  const installationName = (row: Wayside) => {
    const item = lookups.waysideInstallType?.find(item => item.id === row.WAYSIDE_INSTALL_TYPE_ID)
    return item ? `${item.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? item.descFre || item.descEng : item.descEng}` : ''
  }
  const columns = [createTableColumn<Wayside>({ columnId: 'WAYSIDE_INSTALL_TYPE_ID', renderHeaderCell: () => translate('signals_installation_type'),
    renderCell: installationName, compare: (a, b) => installationName(a).localeCompare(installationName(b), language) }),
    ...waysideFields.slice(1).map(({ field, label }) => createTableColumn<Wayside>({ columnId: field,
      renderHeaderCell: () => translate(label), compare: (a, b) => Number(a[field] ?? -1) - Number(b[field] ?? -1), renderCell: row => row[field] === null ? '' :
        field === 'WAYSIDE_SIGNAL_MILES' ? Number(row[field]).toFixed(2) : field === 'WAYSIDE_READINGS' ? formatInteger(String(row[field])) : translate(Number(row[field]) === 1 ? 'btn_yes' : 'btn_no') })),
    createTableColumn<Wayside>({ columnId: 'actions', renderHeaderCell: () => '', renderCell: row => <div className="occurrence-grid-actions" role="group" aria-label={translate('signals_actions')}>
      <Tooltip content={translate('signals_edit')} relationship="label"><Button appearance="subtle" icon={<EditRegular />} aria-label={translate('signals_edit')}
        disabled={disabled} onClick={event => { event.stopPropagation(); requestAction({ kind: 'edit', row }) }} /></Tooltip>
      <Tooltip content={translate('signals_delete')} relationship="label"><Button appearance="subtle" icon={<DeleteRegular />} aria-label={translate('signals_delete')}
        disabled={disabled} onClick={event => { event.stopPropagation(); requestAction({ kind: 'delete', row }) }} /></Tooltip>
    </div> })]
  const renderSignalField = ({ field, label, lookup }: typeof signalFields[number]) => {
    const value = draft?.signal[field] ?? null, invalid = Boolean((showAll || touched[field]) && validation[field])
    const options = lookup ? (lookups[lookup] ?? []).filter(row => row.status === 0 || row.id === original?.[field])
      .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
      .sort((a, b) => a.Display.localeCompare(b.Display, language)) : [{ ID: 1, Display: translate('btn_yes') }, { ID: 0, Display: translate('btn_no') }]
    return <div key={field} onBlur={() => setTouched(previous => ({ ...previous, [field]: true }))}
      ref={field !== 'SIGNAL_NO' ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}>
      <TSBField label={translate(label)} fieldId={`signals-${field}-field`} validationState={invalid ? 'error' : 'none'} className={invalid ? 'tsb-field-invalid' : undefined}>
        {field === 'SIGNAL_NO' ? <Input id={`signals-${field}`} maxLength={510} value={String(value ?? '')} disabled={disabled} aria-invalid={invalid}
          onChange={(_, data) => { setSuccess(null); setDraft(row => row ? { ...row, signal: { ...row.signal, [field]: data.value } } : row) }} /> :
          <TSBDropdown id={`signals-${field}`} value={value === null ? null : Number(value)} options={options} clearable searchable={Boolean(lookup)} disabled={disabled}
            placeholder={translate('search_select')} onChange={next => { setSuccess(null); setDraft(row => row ? { ...row, signal: { ...row.signal, [field]: next === null ? null : Number(next) } } : row) }} />}
      </TSBField>
    </div>
  }
  return <section className="train-page" aria-label={translate('nav_signals')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}{' '}<Button disabled={loading || busy} onClick={() => requestAction({ kind: 'refresh' })}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {success && <MessageBar intent="success"><MessageBarBody role="status">{translate(success)}</MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}<Button onClick={() => { void refreshMandatory?.(model?.occId) }}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'signals_saving' : 'signals_loading')} />}
    {model && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('train_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <TrainSelector trains={model.trains} sequence={draft?.train.TRAIN_SEQ ?? null} disabled={loading || busy || Boolean(editor) || Boolean(remove)}
        onSelect={sequence => requestAction({ kind: 'select', sequence })} actions={<span className="train-record-count">{formatMessage('train_operation_train_count', model.trains.length)}</span>} />
      {!draft && <MessageBar intent="info"><MessageBarBody>{translate(model.trains.length ? 'train_no_selection' : 'train_no_records')}</MessageBarBody></MessageBar>}
      {draft && <>
        <section className="occurrence-form-section" aria-labelledby="signals-information-title"><h2 className="section-head" id="signals-information-title">{translate('signals_information')}</h2>
          <div className="train-grid occurrence-form-section-body"><div className="train-fields">{signalFields.slice(0, 3).map(renderSignalField)}</div><div className="train-fields">{signalFields.slice(3).map(renderSignalField)}</div></div>
        </section>
        <section className="occurrence-form-section" aria-labelledby="signals-waysides-title"><h2 className="section-head" id="signals-waysides-title"><span>{translate('signals_waysides')}</span>
          <span className="occurrence-section-actions"><Button appearance="primary" disabled={disabled} onClick={() => requestAction({ kind: 'new' })}>{translate('signals_add')}</Button></span></h2>
          <div className="occurrence-form-section-body occurrence-grid-body">
            <TSBDataGrid<Wayside> key={draft.train.TRAIN_SEQ} columns={columns} items={draft.waysides} rowId="WAYSIDE_EQUIPMENT_SEQ" selectedKeyField="WAYSIDE_EQUIPMENT_SEQ"
              selectedKeys={selectedWayside === null ? [] : [selectedWayside]} onRowClicked={row => setSelectedWayside(row.WAYSIDE_EQUIPMENT_SEQ)}
              onRefresh={() => requestAction({ kind: 'refresh' })} perPageLabel={translate('search_results_per_page')} itemLabel={translate('signals_waysides')} refreshLabel={translate('btn_refresh')} />
            {!draft.waysides.length && <p role="status">{translate('signals_no_records')}</p>}
          </div>
        </section>
      </>}
    </>}
    {editor && <WaysideEditorDrawer key={`${editor.TRAIN_SEQ}:${editor.WAYSIDE_EQUIPMENT_SEQ}`} initial={editor} installationTypes={lookups.waysideInstallType ?? []} canWrite={Boolean(model?.canWrite)}
      onClose={() => setEditor(null)} onSave={async row => { await persist(row, row.WAYSIDE_EQUIPMENT_SEQ ? 'update' : 'insert'); if (mounted.current) setEditor(null) }} />}
    <Dialog open={remove !== null} onOpenChange={(_, data) => { if (!data.open && !busy) setRemove(null) }}>
      <DialogSurface><DialogBody><DialogTitle>{translate('signals_delete')}</DialogTitle><DialogContent>{translate('signals_delete_confirm')}</DialogContent><DialogActions>
        <Button disabled={busy} onClick={() => setRemove(null)}>{translate('lbl_cancel')}</Button>
        <Button appearance="primary" disabled={busy} onClick={() => { if (remove) void persist(remove, 'delete').then(() => setRemove(null)).catch(reason => { setRemove(null); setError(errorKey(reason, 'signals_save_failed')) }) }}>{translate('btn_delete')}</Button>
      </DialogActions></DialogBody></DialogSurface>
    </Dialog>
    <UnsavedChangesDialog open={pending !== null} busy={busy} onCancel={() => setPending(null)}
      onYes={() => { void (async () => { const action = pending; if (action && await save()) { setPending(null); runAction(action) } })() }}
      onNo={() => { const action = pending; setPending(null); discard(); if (action) runAction(action) }} />
  </section>
}
