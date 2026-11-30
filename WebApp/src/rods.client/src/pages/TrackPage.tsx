import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle, Input,
  MessageBar, MessageBarBody, Spinner, Tooltip, createTableColumn } from '@fluentui/react-components'
import { AddRegular, DeleteRegular, EditRegular } from '@fluentui/react-icons'
import { TSBDataGrid, TSBDrawer, TSBDropdown, TSBField, type DropdownOption } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { deleteTrackInspection, getTrackLookups, getTrackScreen, saveTrackInspection, saveTrackScreen,
  type Track, type TrackInspection, type TrackLookup, type TrackLookupName, type TrackScreen } from '../api/track'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import { TSBDatePickerV9 } from '../components/TSB/TSBDatePickerV9'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { parseTsbDate } from '../utils/dateTime'
import '../components/TSB/Section.css'
import './TrackPage.css'

type InspectionRow = TrackInspection & Record<string, unknown>
type LookupField = 'TRACK_TYPE_ID' | 'TRACK_OWNER_ID' | 'YARD_TYPE_ID' | 'YARD_OWNER_ID' | 'YARD_NAME_ID'
type TrackField = 'TRACK_NO_NAME' | 'NO_TRACKS_INVOLVED' | LookupField
const lookupFields: [LookupField, TrackLookupName, MessageKey][] = [
  ['TRACK_TYPE_ID', 'trackType', 'track_type'], ['YARD_TYPE_ID', 'yardType', 'track_yard_type'],
  ['YARD_OWNER_ID', 'yardOwner', 'track_yard_owner'], ['YARD_NAME_ID', 'yardName', 'track_yard_name'],
  ['TRACK_OWNER_ID', 'trackOwner', 'track_owner'],
]
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const dateOnly = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
const focusControl = (id: string) => {
  const target = document.getElementById(id)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  const control = target?.matches('input,button,[tabindex]') ? target : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  ;(control as HTMLElement | null)?.focus({ preventScroll: true })
}

export const TrackPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <TrackForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const TrackForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, language } = useLanguage()
  const mandatory = useOccurrenceMandatory()
  const refreshMandatory = mandatory?.refresh
  const [model, setModel] = useState<TrackScreen | null>(null)
  const [original, setOriginal] = useState<TrackScreen | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<TrackLookupName, TrackLookup[]>>>({})
  const [count, setCount] = useState('')
  const [draft, setDraft] = useState<TrackInspection | null>(null)
  const [initialDraft, setInitialDraft] = useState<TrackInspection | null>(null)
  const [dateText, setDateText] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [validateDraft, setValidateDraft] = useState(false)
  const [showMandatory, setShowMandatory] = useState(true)
  const [pendingDelete, setPendingDelete] = useState<TrackInspection | null>(null)
  const [pendingAction, setPendingAction] = useState<'close' | 'cancel' | 'refresh' | null>(null)
  const inFlight = useRef(false)
  const mounted = useRef(true)
  const apply = useCallback((data: TrackScreen) => {
    setModel(structuredClone(data)); setOriginal(structuredClone(data))
    setCount(data.track.NO_TRACKS_INVOLVED?.toString() ?? '')
    setDraft(null); setInitialDraft(null); setDateText(null); setValidateDraft(false)
    void refreshMandatory?.(data.track.OCC_ID)
  }, [refreshMandatory])
  const load = useCallback(async (signal?: AbortSignal) => {
    const [data, lists] = await Promise.all([getTrackScreen(userId, occNo, signal),
      getTrackLookups(signal ?? new AbortController().signal)])
    if (!mounted.current || signal?.aborted) return
    apply(data); setLookups(lists)
  }, [apply, userId, occNo])
  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(errorKey(reason, 'track_load_failed'))
    }).finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  const countInvalid = count !== '' && (!/^\d{1,2}$/.test(count) || Number(count) > 99)
  const parsedDate = dateText === null ? null : parseTsbDate(dateText)
  const inspectionDate = dateText === null ? draft?.TRACK_INSPECT_DT?.slice(0, 10) ?? null
    : parsedDate ? dateOnly(parsedDate) : null
  const dateInvalid = Boolean(dateText?.trim() && !parsedDate) || Boolean(inspectionDate &&
    (inspectionDate < '1800-01-01' || inspectionDate > dateOnly(new Date())))
  const track = model?.track
  const currentTrack = track ? { ...track, NO_TRACKS_INVOLVED: count === '' ? null : Number(count) } : null
  const trackDirty = Boolean(model?.canWrite && original && track &&
    (JSON.stringify(track) !== JSON.stringify(original.track) || count !== (original.track.NO_TRACKS_INVOLVED?.toString() ?? '')))
  const inspectionDirty = Boolean(draft && (draft.TRACK_INSPECT_SEQ === 0 || dateText !== null ||
    JSON.stringify(draft) !== JSON.stringify(initialDraft)))
  const dirty = trackDirty || inspectionDirty
  const disabled = loading || busy || !model?.canWrite
  const maintenanceDisabled = disabled || track?.TRACK_INSPECT_IND !== 1
  // Legacy close-out rules 80–87 and 93. Incomplete values are allowed on ordinary Save.
  const inspectionMandatory = Boolean(model?.inspectionRequired && track?.TRACK_INSPECT_IND === 1)
  const requiredFields = new Set<TrackField>()
  const mandatoryErrors: Partial<Record<TrackField, MessageKey>> = {}
  if (model?.trackRequired && track) {
    requiredFields.add('TRACK_NO_NAME'); requiredFields.add('NO_TRACKS_INVOLVED')
    if (!track.TRACK_NO_NAME?.trim()) mandatoryErrors.TRACK_NO_NAME = 'notification_required'
    if (!count || Number(count) <= 0) mandatoryErrors.NO_TRACKS_INVOLVED = 'track_count_required'
    if (track.TRACK_TYPE_ID === 3) {
      for (const field of ['YARD_TYPE_ID', 'YARD_OWNER_ID', 'YARD_NAME_ID'] as const) {
        requiredFields.add(field)
        if (track[field] === null) mandatoryErrors[field] = 'notification_required'
      }
    }
    if (track.TRACK_TYPE_ID === 2) {
      requiredFields.add('TRACK_OWNER_ID')
      if (track.TRACK_OWNER_ID === null) mandatoryErrors.TRACK_OWNER_ID = 'notification_required'
    }
    if (model.requiredTrackTypes.length) {
      requiredFields.add('TRACK_TYPE_ID')
      if (!model.requiredTrackTypes.includes(track.TRACK_TYPE_ID ?? 0)) mandatoryErrors.TRACK_TYPE_ID = 'track_type_required'
    }
  }
  const fieldError = (field: TrackField) => field === 'NO_TRACKS_INVOLVED' && countInvalid
    ? 'track_count_invalid' : showMandatory ? mandatoryErrors[field] : undefined
  const fieldValidation = (field: TrackField) => {
    const message = fieldError(field)
    return { required: requiredFields.has(field), validationState: message ? 'error' as const : 'none' as const,
      className: message ? 'tsb-field-invalid' : undefined }
  }
  const draftTypeError = inspectionMandatory && (showMandatory || validateDraft) && !draft?.TRACK_INSPECT_TYPE_ID
  const draftDateError = (showMandatory || validateDraft) && (dateInvalid || (inspectionMandatory && !inspectionDate))
  const localized = useCallback((row: TrackLookup) => language === 'fr' ? row.descFre || row.descEng : row.descEng, [language])
  const options = (name: TrackLookupName, selected: number | null): DropdownOption[] => (lookups[name] ?? [])
    .filter(row => row.status === 0 || row.id === selected)
    .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${localized(row)}` }))
    .sort((a, b) => a.Display.localeCompare(b.Display, language))
  const update = <K extends keyof Track>(key: K, value: Track[K]) => {
    setSaved(false); setModel(data => data ? { ...data, track: { ...data.track, [key]: value } } : data)
  }
  const discard = () => { if (original) apply(original); setError(null); setSaved(false) }
  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !currentTrack || loading || inFlight.current) return false
    setShowMandatory(true)
    setValidateDraft(true)
    if (countInvalid || (draft && dateInvalid)) return false
    inFlight.current = true; setBusy(true); setError(null); setSaved(false)
    try {
      const data = draft ? await saveTrackInspection(userId, occNo, currentTrack, { ...draft, TRACK_INSPECT_DT: inspectionDate })
        : await saveTrackScreen(userId, occNo, currentTrack)
      if (mounted.current) { apply(data); setSaved(true) }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'track_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setError(null); setSaved(false)
    try { await load() }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'track_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const performAction = (action: 'close' | 'cancel' | 'refresh') => {
    if (action === 'refresh') void refresh()
    else if (action === 'cancel') discard()
    else { setDraft(null); setInitialDraft(null); setDateText(null); setValidateDraft(false) }
  }
  const requestAction = (action: 'close' | 'cancel' | 'refresh') => {
    if (busy || loading) return
    if (action === 'close' ? inspectionDirty : dirty) setPendingAction(action)
    else performAction(action)
  }
  const openInspection = (inspection?: TrackInspection) => {
    if (maintenanceDisabled || !track) return
    const value = inspection ?? { OCC_ID: track.OCC_ID, OCC_NO: track.OCC_NO,
      TRACK_INSPECT_SEQ: 0, TRACK_INSPECT_TYPE_ID: null, TRACK_INSPECT_DT: null }
    setDraft({ ...value }); setInitialDraft({ ...value }); setDateText(null); setValidateDraft(false); setError(null)
  }
  const confirmDelete = async () => {
    if (!pendingDelete || !currentTrack || maintenanceDisabled || inFlight.current || countInvalid) return
    inFlight.current = true; setBusy(true); setError(null); setSaved(false)
    try {
      const data = await deleteTrackInspection(userId, occNo, currentTrack, pendingDelete.TRACK_INSPECT_SEQ)
      if (mounted.current) { apply(data); setPendingDelete(null); setSaved(true) }
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'track_save_failed')) }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const checkMandatory = async () => {
    if (loading || inFlight.current) return
    // Legacy's MissingMandatoryCalled handler saves Track before evaluating its requirements.
    if (model?.canWrite) await save()
    else setShowMandatory(true)
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(model ? () => { void save() } : null, !disabled)
  useRegisterOccurrenceCancel(model ? () => requestAction('cancel') : null, dirty && !busy && !loading)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !busy && !loading)
  useRegisterOccurrenceMandatory(model ? () => { void checkMandatory() } : null, !busy && !loading)

  const columns = [
    createTableColumn<InspectionRow>({ columnId: 'type', renderHeaderCell: () => translate('track_inspection_type'),
      renderCell: row => {
        const item = lookups.trackInspectType?.find(option => option.id === row.TRACK_INSPECT_TYPE_ID)
        return item ? localized(item) : ''
      } }),
    createTableColumn<InspectionRow>({ columnId: 'date', renderHeaderCell: () => translate('track_inspection_date'),
      renderCell: row => row.TRACK_INSPECT_DT?.slice(0, 10) ?? '' }),
    createTableColumn<InspectionRow>({ columnId: 'actions', renderHeaderCell: () => <span className="track-sr-only">{translate('track_actions')}</span>,
      renderCell: row => <div className="track-row-actions">
        <Tooltip content={translate('track_edit_inspection')} relationship="label"><Button appearance="subtle" icon={<EditRegular />}
          aria-label={`${translate('track_edit_inspection')} ${row.TRACK_INSPECT_DT?.slice(0, 10) ?? row.TRACK_INSPECT_SEQ}`}
          disabled={maintenanceDisabled} onClick={() => openInspection(row)} /></Tooltip>
        <Tooltip content={translate('track_delete_inspection')} relationship="label"><Button appearance="subtle" icon={<DeleteRegular />}
          aria-label={`${translate('track_delete_inspection')} ${row.TRACK_INSPECT_DT?.slice(0, 10) ?? row.TRACK_INSPECT_SEQ}`}
          disabled={maintenanceDisabled} onClick={() => { setError(null); setPendingDelete(row) }} /></Tooltip>
      </div> }),
  ]
  const inspectionRows: InspectionRow[] = (model?.inspections ?? []).map(row => ({ ...row })).sort((a, b) =>
    (b.TRACK_INSPECT_DT ?? '').localeCompare(a.TRACK_INSPECT_DT ?? '') || b.TRACK_INSPECT_SEQ - a.TRACK_INSPECT_SEQ)
  const detailFields: [TrackField, string, MessageKey][] = [
    ['TRACK_NO_NAME', 'track-name', 'track_name'], ['NO_TRACKS_INVOLVED', 'track-count', 'track_count'],
    ...lookupFields.map(([field, name, label]): [TrackField, string, MessageKey] => [field, `track-${name}`, label]),
  ]
  const mandatoryItems: ValidationSummaryItem[] = detailFields.flatMap(([field, id, label]) => {
    const message = fieldError(field)
    return message ? [{ key: field, label: translate(label), message: translate(message), href: `#${id}`,
      onSelect: () => focusControl(id) }] : []
  })
  if (showMandatory && inspectionMandatory) {
    if (!inspectionRows.length) mandatoryItems.push({ key: 'history', label: translate('track_history'),
      message: translate('track_history_required'), href: '#track-history', onSelect: () => focusControl('track-history') })
    for (const row of inspectionRows) {
      for (const [field, id, label] of [
        ['TRACK_INSPECT_TYPE_ID', 'inspection-type', 'track_inspection_type'],
        ['TRACK_INSPECT_DT', 'inspection-date', 'track_inspection_date'],
      ] as const) {
        if (row[field] !== null) continue
        mandatoryItems.push({ key: `${row.TRACK_INSPECT_SEQ}-${field}`,
          label: `${translate('track_history')} (#${row.TRACK_INSPECT_SEQ}) — ${translate(label)}`,
          message: translate('notification_required'), href: '#track-history', onSelect: () => {
            if (maintenanceDisabled) focusControl('track-history')
            else { openInspection(row); window.requestAnimationFrame(() => focusControl(id)) }
          } })
      }
    }
  }

  return <section className="track-page" aria-label={translate('nav_track')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}{' '}
      {!model && <Button onClick={() => void refresh()} disabled={loading}>{translate('search_retry')}</Button>}
    </MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>
      {translate('track_mandatory_load_failed')}{' '}
      <Button onClick={() => { void refreshMandatory?.(track?.OCC_ID) }}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">
      {translate('track_saved')}
    </MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'track_saving' : 'track_loading')} />}
    {model && track && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('track_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={mandatoryItems} intent={countInvalid ? 'error' : 'warning'} />
      <section className="occurrence-form-section" aria-labelledby="track-details-title">
        <h2 id="track-details-title" className="section-head">{translate('track_details')}</h2>
        <div className="track-details-grid occurrence-form-section-body">
          <div className="track-fields">
            <TSBField label={translate('track_name')} fieldId="track-name-field" {...fieldValidation('TRACK_NO_NAME')}><Input id="track-name" maxLength={20}
              aria-required={requiredFields.has('TRACK_NO_NAME')} aria-invalid={Boolean(fieldError('TRACK_NO_NAME'))}
              value={track.TRACK_NO_NAME ?? ''} disabled={disabled} onChange={(_, data) => update('TRACK_NO_NAME', data.value)} /></TSBField>
            {lookupFields.map(([field, name, label]) => <TSBField key={field} label={translate(label)} fieldId={`track-${name}-field`} {...fieldValidation(field)}>
              <TSBDropdown id={`track-${name}`} value={track[field]} options={options(name, track[field])} searchable
                ariaRequired={requiredFields.has(field)}
                disabled={disabled || (field.startsWith('YARD_') && track.TRACK_TYPE_ID === null)}
                placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                onChange={value => update(field, value === null ? null : Number(value))} />
            </TSBField>)}
          </div>
          <div className="track-count"><TSBField label={translate('track_count')} fieldId="track-count-field"
            {...fieldValidation('NO_TRACKS_INVOLVED')}><Input id="track-count" value={count} inputMode="numeric"
              maxLength={2} disabled={disabled} aria-required={requiredFields.has('NO_TRACKS_INVOLVED')}
              aria-invalid={Boolean(fieldError('NO_TRACKS_INVOLVED'))}
              onChange={(_, data) => { setCount(data.value); setSaved(false) }} /></TSBField></div>
        </div>
      </section>
      <section id="track-history" tabIndex={-1} className="occurrence-form-section" aria-labelledby="track-history-title">
        <h2 id="track-history-title" className="section-head">{translate('track_history')} ({model.inspections.length})</h2>
        <div className="track-history-body occurrence-form-section-body">
          <div className="track-history-toolbar">
            <TSBField label={translate('track_inspected')} fieldId="track-inspected"><TSBDropdown value={track.TRACK_INSPECT_IND}
              options={[{ ID: 1, Display: translate('btn_yes') }, { ID: 0, Display: translate('btn_no') }]}
              disabled={disabled} placeholder={translate('search_select')}
              onChange={value => update('TRACK_INSPECT_IND', value === null ? null : Number(value))} /></TSBField>
            <Button className="occurrence-primary-action" icon={<AddRegular />} appearance="primary" disabled={maintenanceDisabled} onClick={() => openInspection()}>
              {translate('track_add_inspection')}</Button>
          </div>
          {inspectionRows.length ? <TSBDataGrid<InspectionRow> columns={columns} items={inspectionRows} rowId="TRACK_INSPECT_SEQ"
            getRowClassName={row => showMandatory && inspectionMandatory &&
              (row.TRACK_INSPECT_TYPE_ID === null || row.TRACK_INSPECT_DT === null) ? 'track-inspection-incomplete' : ''}
            onRefresh={() => requestAction('refresh')} refreshLabel={translate('btn_refresh')}
            perPageLabel={translate('track_inspections_per_page')} itemLabel={translate('track_inspections')} /> :
            <div className="track-empty" role="status">{translate('track_empty')}</div>}
        </div>
      </section>
    </>}
    <TSBDrawer title={translate(draft?.TRACK_INSPECT_SEQ ? 'track_edit_inspection' : 'track_inspection_details')}
      isOpen={draft !== null} onClose={() => requestAction('close')} onSave={() => { void save() }}
      saveDisabled={busy || maintenanceDisabled || countInvalid}>
      {draft && <div className="track-inspection-form">
        {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
        <ValidationSummaryBanner intent={dateInvalid ? 'error' : 'warning'} items={[
          ...(draftTypeError ? [{ key: 'type', label: translate('track_inspection_type'), message: translate('notification_required'),
            href: '#inspection-type', onSelect: () => focusControl('inspection-type') }] : []),
          ...(draftDateError ? [{ key: 'date', label: translate('track_inspection_date'),
            message: translate(dateInvalid ? 'track_date_invalid' : 'notification_required'),
            href: '#inspection-date', onSelect: () => focusControl('inspection-date') }] : []),
        ]} />
        <TSBField label={translate('track_inspection_type')} fieldId="inspection-type-field" required={inspectionMandatory}
          className={draftTypeError ? 'tsb-field-invalid' : undefined} validationState={draftTypeError ? 'error' : 'none'}><TSBDropdown id="inspection-type" ariaRequired={inspectionMandatory}
          value={draft.TRACK_INSPECT_TYPE_ID} options={options('trackInspectType', draft.TRACK_INSPECT_TYPE_ID)}
          disabled={busy} placeholder={translate('search_select')}
          onChange={value => setDraft(row => row ? { ...row, TRACK_INSPECT_TYPE_ID: value === null ? null : Number(value) } : row)} /></TSBField>
        <TSBField label={translate('track_inspection_date')} fieldId="inspection-date-field" required={inspectionMandatory}
          className={draftDateError ? 'tsb-field-invalid' : undefined} validationState={draftDateError ? 'error' : 'none'}>
          <TSBDatePickerV9 id="inspection-date" value={draft.TRACK_INSPECT_DT} disabled={busy} minDate={new Date(1800, 0, 1)} maxDate={new Date()}
            ariaLabel={translate('track_inspection_date')} pickerAriaLabel={translate('track_calendar')}
            onChange={value => {
              if (dateInvalid && value?.slice(0, 10) === draft.TRACK_INSPECT_DT?.slice(0, 10)) return
              if (value === null && dateText?.trim()) return
              setDraft(row => row ? { ...row, TRACK_INSPECT_DT: value } : row); setDateText(null)
            }}
            textField={{ onChange: (_, value) => setDateText(value ?? ''), 'aria-required': inspectionMandatory, invalid: draftDateError, errorMessage: '' }} />
        </TSBField>
        {busy && <Spinner label={translate('track_saving')} />}
      </div>}
    </TSBDrawer>
    <Dialog open={pendingDelete !== null} onOpenChange={(_, data) => { if (!data.open && !busy) setPendingDelete(null) }}>
      <DialogSurface><DialogBody><DialogTitle>{translate('track_delete_inspection')}</DialogTitle>
        <DialogContent>{error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
          {translate('track_delete_confirm')}</DialogContent>
        <DialogActions><Button appearance="primary" disabled={busy || countInvalid} onClick={() => void confirmDelete()}>{translate('btn_yes')}</Button>
          <Button disabled={busy} onClick={() => setPendingDelete(null)}>{translate('btn_no')}</Button></DialogActions>
      </DialogBody></DialogSurface>
    </Dialog>
    <UnsavedChangesDialog open={pendingAction !== null} busy={busy}
      onCancel={() => setPendingAction(null)}
      onYes={() => { void (async () => { const action = pendingAction; if (await save()) {
        setPendingAction(null); if (action === 'refresh') void refresh()
      } })() }}
      onNo={() => { const action = pendingAction; setPendingAction(null); if (action !== 'close') discard(); if (action) performAction(action) }} />
  </section>
}
