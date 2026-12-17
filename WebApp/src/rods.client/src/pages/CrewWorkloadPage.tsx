import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle, Input,
  MessageBar, MessageBarBody, Spinner, Tooltip, createTableColumn } from '@fluentui/react-components'
import { TimePicker, registerIcons } from '@fluentui/react'
import { ChevronDownRegular, DeleteRegular, EditRegular } from '@fluentui/react-icons'
import { TSBDataGrid, TSBDropdown, TSBField, TSBSegmentedControl } from '@tsb/common-components'
import { useOutletContext, useParams, useSearchParams } from 'react-router-dom'
import { blankCrew, deleteCrew, getCrewLookups, getCrewMembers, saveCrew, type Crew, type CrewNumberField } from '../api/crewWorkload'
import { getTrainScreen, type TrainScreen } from '../api/train'
import type { TrackLookup } from '../api/track'
import { TrainSelector } from '../components/TrainSelector'
import { TSBIntegerInput } from '../components/TSB/TSBIntegerInput'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useTrainSelection } from '../contexts/TrainSelectionContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { formatTime, parseTime } from '../utils/dateTime'
import '../components/TSB/Section.css'
import './TrainPage.css'

registerIcons({ icons: { RodsTimePickerChevron: <ChevronDownRegular /> } })

type Action = { kind: 'train'; sequence: number } | { kind: 'edit'; crew: Crew } | { kind: 'new' | 'cancel' | 'refresh' }
type TimeField = 'TIME_OF_SLEEP_FROM' | 'TIME_OF_SLEEP_TO'
type NumericField = { field: CrewNumberField | 'SLEEP_IN_LAST_72HRS'; label: MessageKey; max: number }
const numbers: NumericField[] = [
  { field: 'SERVICE_YRS', label: 'crew_service_years', max: 99 },
  { field: 'IN_POSITION_YRS', label: 'crew_position_years', max: 99 },
  { field: 'ON_DUTY_HRS', label: 'crew_duty_hours', max: 99 },
  { field: 'WORK_LAST_24HRS', label: 'crew_work_24', max: 24 },
  { field: 'WORK_LAST_3DAYS', label: 'crew_work_72', max: 72 },
  { field: 'TIME_SINCE_LAST_SLEEP_HRS', label: 'crew_since_sleep', max: 99 },
  { field: 'SLEEP_IN_LAST_72HRS', label: 'crew_sleep_72', max: 72 },
]
const indicators: { field: CrewNumberField; label: MessageKey }[] = [
  { field: 'HRS_AWAKE_IND', label: 'crew_awake' },
  { field: 'CIRCADIAN_DISRUPTION_IND', label: 'crew_circadian' },
  { field: 'TIME_OF_DAY_IND', label: 'crew_time_of_day' },
  { field: 'QUALITY_OF_SLEEP_IND', label: 'crew_sleep_quality' },
  { field: 'SLEEP_DEBT_IND', label: 'crew_sleep_debt' },
]
const errorKey = (reason: unknown, fallback: MessageKey): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const dateOnly = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
const timeAnchor = new Date(2000, 0, 1)
const timeDate = (value: number | null) => value === null ? new Date(NaN) :
  new Date(2000, 0, 1, Math.floor(value / 100), value % 100)
const formatPickerTime = (date: Date) => formatTime(date.getHours() * 100 + date.getMinutes())

const CrewTimePicker = ({ id, label, value, disabled, invalid, invalidMessage, onChange, onTouched }: {
  id: string; label: string; value: number | null; disabled: boolean; invalid: boolean
  invalidMessage: string; onChange: (text: string) => void; onTouched: () => void
}) => {
  const [selected, setSelected] = useState(() => timeDate(value))
  const input = useRef(formatTime(value))
  return <TimePicker id={id} ariaLabel={label} placeholder="HH:mm" disabled={disabled}
    value={selected} dateAnchor={timeAnchor} useHour12={false} allowFreeform autoComplete="off"
    buttonIconProps={{ iconName: 'RodsTimePickerChevron' }} calloutProps={{ calloutMaxHeight: 288 }}
    onFormatDate={formatPickerTime} onValidateUserInput={text => parseTime(text) === null ? invalidMessage : ''}
    onInputValueChange={text => { input.current = text; onChange(text) }}
    onChange={(_, date) => {
      onTouched()
      const time = Number.isNaN(date.getTime()) ? parseTime(input.current) : date.getHours() * 100 + date.getMinutes()
      if (time === null && input.current.trim()) return
      const text = formatTime(time)
      input.current = text; onChange(text); setSelected(timeDate(time))
    }}
    autofill={{ 'aria-invalid': invalid }}
    styles={{ root: { width: '100%', minWidth: 0 }, errorMessage: { display: 'none' } }} />
}

export const CrewWorkloadPage = () => {
  const { occNo = '' } = useParams(), [query] = useSearchParams()
  const { user, isLoading, error } = useCurrentUser(), { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  const sequence = Number(query.get('train')) || 0, crew = Number(query.get('crew')) || 0
  return <CrewWorkloadForm key={`${user.userId}:${occNo}:${sequence}:${crew}`} userId={user.userId} occNo={occNo} initialSequence={sequence} initialCrew={crew} />
}

const CrewWorkloadForm = ({ userId, occNo, initialSequence, initialCrew }: { userId: string; occNo: string; initialSequence: number; initialCrew: number }) => {
  const { translate, formatMessage, language } = useLanguage()
  const selection = useTrainSelection(), rememberTrain = selection?.selectTrain
  const mandatory = useOccurrenceMandatory(), refreshMandatory = mandatory?.refresh
  const outlet = useOutletContext<{ refreshLastUpdate?: () => void } | undefined>()
  const [model, setModel] = useState<TrainScreen | null>(null)
  const [lookups, setLookups] = useState<Record<'crewType' | 'dutyCall', TrackLookup[]>>({ crewType: [], dutyCall: [] })
  const [sequence, setSequence] = useState<number | null>(initialSequence || (selection?.sequence ?? null))
  const [rows, setRows] = useState<Crew[]>([])
  const [draft, setDraft] = useState<Crew | null>(null), [original, setOriginal] = useState<Crew | null>(null)
  const [loading, setLoading] = useState(true), [rowsLoading, setRowsLoading] = useState(false), [busy, setBusy] = useState(false)
  const [rowsError, setRowsError] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null), [notice, setNotice] = useState<MessageKey | null>(null)
  const [pending, setPending] = useState<Action | null>(null), [deleting, setDeleting] = useState<Crew | null>(null)
  const [showErrors, setShowErrors] = useState(false), [revision, setRevision] = useState(0)
  const [touched, setTouched] = useState<Partial<Record<NumericField['field'] | TimeField | 'date', boolean>>>({})
  const [editorVersion, setEditorVersion] = useState(0)
  const [timeText, setTimeText] = useState<Partial<Record<TimeField, string>>>({})
  const [badDateInput, setBadDateInput] = useState(false)
  const mounted = useRef(true), inFlight = useRef(false), preferred = useRef(sequence), requestedCrew = useRef(initialCrew)

  const load = useCallback(async (signal: AbortSignal) => {
    const [screen, lists] = await Promise.all([getTrainScreen(userId, occNo, signal), getCrewLookups(signal)])
    if (signal.aborted || !mounted.current) return
    const wanted = preferred.current
    const first = [...screen.trains].sort((a, b) => String(a.train.TRAIN_NO_NAME).localeCompare(
      String(b.train.TRAIN_NO_NAME), undefined, { numeric: true, sensitivity: 'base' }))[0]?.train.TRAIN_SEQ
    const next = wanted === 0 ? 0 : screen.trains.find(item => item.train.TRAIN_SEQ === wanted)?.train.TRAIN_SEQ
      ?? first ?? 0
    preferred.current = next; rememberTrain?.(next)
    setModel(screen); setLookups(lists); setSequence(next)
    void refreshMandatory?.(screen.occId)
  }, [occNo, userId, rememberTrain, refreshMandatory])
  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => { if (!controller.signal.aborted) setError(errorKey(reason, 'crew_load_failed')) })
      .finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => {
    if (!model || !sequence) return
    const controller = new AbortController()
    void Promise.resolve().then(() => { if (!controller.signal.aborted) { setRowsLoading(true); setRowsError(false); setRows([]) } })
    void getCrewMembers(model.occId, sequence, controller.signal).then(result => {
      if (!controller.signal.aborted) {
        setRows(result)
        if (requestedCrew.current) {
          const item = result.find(row => row.CREW_SEQ === requestedCrew.current)
          requestedCrew.current = 0
          if (item) { setDraft(structuredClone(item)); setOriginal(structuredClone(item)); setEditorVersion(value => value + 1) }
        }
      }
    }).catch(reason => { if (!controller.signal.aborted) { setRowsError(true); setError(errorKey(reason, 'crew_load_failed')) } })
      .finally(() => { if (!controller.signal.aborted) setRowsLoading(false) })
    return () => controller.abort()
  }, [model, sequence, revision])
  useEffect(() => {
    if (!notice) return
    const timer = window.setTimeout(() => setNotice(null), 5000)
    return () => window.clearTimeout(timer)
  }, [notice])

  const disabled = loading || rowsLoading || rowsError || busy || !model?.canWrite
  const dirty = Boolean(draft && original && (badDateInput || JSON.stringify(draft) !== JSON.stringify(original) ||
    (['TIME_OF_SLEEP_FROM', 'TIME_OF_SLEEP_TO'] as const).some(field =>
      timeText[field] !== undefined && timeText[field] !== formatTime(original[field]))))
  const invalidNumbers = numbers.filter(({ field, max }) => {
    const value = draft?.[field]
    return value != null && (!/^\d+$/.test(String(value)) || Number(value) > max)
  })
  const lastTrip = draft?.LAST_TRIP_OVER_TERRITORY_DT?.slice(0, 10) ?? ''
  const invalidDate = badDateInput || Boolean(lastTrip && (lastTrip < '1983-01-01' || lastTrip > dateOnly(new Date())))
  const invalidTime = (field: TimeField) => timeText[field] !== undefined &&
    Boolean(timeText[field]?.trim()) && parseTime(timeText[field] ?? '') === null
  const hasErrors = invalidNumbers.length > 0 || invalidDate || invalidTime('TIME_OF_SLEEP_FROM') || invalidTime('TIME_OF_SLEEP_TO')
  const open = (crew: Crew) => {
    setDraft(structuredClone(crew)); setOriginal(structuredClone(crew)); setTimeText({}); setBadDateInput(false)
    setShowErrors(false); setTouched({}); setError(null); setNotice(null); setEditorVersion(value => value + 1)
  }
  const discard = () => { setDraft(null); setOriginal(null); setTimeText({}); setBadDateInput(false); setShowErrors(false); setTouched({}); setError(null) }
  const touch = (field: NumericField['field'] | TimeField | 'date') => setTouched(current => ({ ...current, [field]: true }))
  const save = async (): Promise<boolean> => {
    if (!draft || !model?.canWrite || loading || rowsLoading || inFlight.current) return false
    if (hasErrors) { setShowErrors(true); return false }
    if (!dirty && draft.CREW_SEQ !== 0) { discard(); return true }
    inFlight.current = true; setBusy(true); setError(null); setNotice(null)
    try {
      await saveCrew(draft, userId)
      if (mounted.current) {
        discard(); setRevision(value => value + 1); setNotice('crew_saved')
        void refreshMandatory?.(model.occId); outlet?.refreshLastUpdate?.()
      }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'crew_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setError(null); setNotice(null)
    try { await load(new AbortController().signal); setRevision(value => value + 1) }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'crew_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const runAction = (action: Action) => {
    if (action.kind === 'train') {
      discard(); preferred.current = action.sequence; rememberTrain?.(action.sequence); setSequence(action.sequence); setRows([])
    } else if (action.kind === 'edit') open(action.crew)
    else if (action.kind === 'new' && model && sequence) {
      open(blankCrew(model.occId, model.occNo, sequence))
      window.setTimeout(() => document.getElementById('crew-CREW_TYPE_ID')?.focus(), 0)
    } else if (action.kind === 'refresh') { discard(); void refresh() }
    else discard()
  }
  const requestAction = (action: Action) => {
    if (loading || rowsLoading || busy) return
    if (dirty) setPending(action); else runAction(action)
  }
  const remove = async () => {
    if (!deleting || !model?.canWrite || inFlight.current) return
    inFlight.current = true; setBusy(true); setError(null)
    try {
      await deleteCrew(deleting)
      if (mounted.current) {
        if (draft?.CREW_SEQ === deleting.CREW_SEQ) discard()
        setDeleting(null); setRevision(value => value + 1); setNotice('crew_deleted')
        void refreshMandatory?.(model.occId); outlet?.refreshLastUpdate?.()
      }
    } catch (reason) { if (mounted.current) { setDeleting(null); setError(errorKey(reason, 'crew_save_failed')) } }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard, saveDisabled: disabled || !draft })
  useRegisterOccurrenceSave(draft ? () => { void save() } : null, !disabled && Boolean(draft))
  useRegisterOccurrenceCancel(draft ? () => requestAction({ kind: 'cancel' }) : null, !loading && !busy && Boolean(draft))
  useRegisterOccurrenceRefresh(() => requestAction({ kind: 'refresh' }), !loading && !busy && !rowsLoading)
  useRegisterOccurrenceMandatory(model ? () => {
    void (async () => { if (dirty && !await save()) return; await refreshMandatory?.(model.occId) })()
  } : null, !loading && !busy && !rowsLoading)

  const localized = (item: TrackLookup) => language === 'fr' ? item.descFre || item.descEng : item.descEng
  const options = (kind: 'crewType' | 'dutyCall', current: number | null) => lookups[kind]
    .filter(item => item.status === 0 || item.id === current)
    .map(item => ({ ID: item.id, Display: `${item.status === 0 ? '' : `${translate('notification_inactive')} `}${localized(item)}` }))
    .sort((a, b) => a.Display.localeCompare(b.Display, language))
  const updateNumber = (field: CrewNumberField, value: number | null) =>
    setDraft(current => current ? { ...current, [field]: value } : current)
  const dropdown = (field: CrewNumberField, label: MessageKey, kind: 'crewType' | 'dutyCall') => {
    const value = draft?.[field] ?? null
    return <TSBField label={translate(label)} fieldId={`crew-${field}-field`}>
      <TSBDropdown id={`crew-${field}`} value={value} options={options(kind, original?.[field] ?? null)} clearable searchable
        disabled={disabled} placeholder={translate('search_select')} onChange={next => updateNumber(field, next === null ? null : Number(next))} />
    </TSBField>
  }
  const indicatorField = (field: CrewNumberField, label: MessageKey) => {
    const value = draft?.[field] ?? null
    return <TSBField label={translate(label)} fieldId={`crew-${field}-field`}>
      <TSBSegmentedControl id={`crew-${field}`} ariaLabel={translate(label)}
        options={[
          { ID: 1, Display: translate('btn_yes') },
          { ID: 0, Display: translate('btn_no') },
        ]}
        value={value} disabled={disabled}
        invalid={value !== null && value !== 0 && value !== 1} allowDeselect
        onChange={selected => {
          if (selected === null || selected === 0 || selected === 1) updateNumber(field, selected)
          else throw new Error('Invalid crew indicator selection.')
        }} />
    </TSBField>
  }
  const numberField = ({ field, label, max }: NumericField) => {
    const invalid = (showErrors || touched[field]) && invalidNumbers.some(item => item.field === field)
    return <TSBField key={field} label={translate(label)} fieldId={`crew-${field}-field`}
      validationState={invalid ? 'error' : 'none'} validationMessage={invalid ? formatMessage('crew_number_invalid', max) : undefined}>
      <TSBIntegerInput id={`crew-${field}`} value={draft?.[field] ?? null} maxLength={2} disabled={disabled} aria-invalid={invalid}
        onBlur={() => touch(field)}
        onChange={value => {
          if (field === 'SLEEP_IN_LAST_72HRS') setDraft(current => current ? { ...current, [field]: value || null } : current)
          else updateNumber(field, value ? Number(value) : null)
        }} />
    </TSBField>
  }
  const changeTime = (field: TimeField, text: string) => {
    setTimeText(current => ({ ...current, [field]: text }))
    const value = text.trim() ? parseTime(text) : null
    if (text.trim() && value === null) return
    setDraft(current => {
      if (!current) return current
      const next = { ...current, [field]: value }
      if (next.TIME_OF_SLEEP_FROM === null || next.TIME_OF_SLEEP_TO === null) next.DURATION_OF_SLEEP = null
      else {
        const minutes = (time: number) => Math.floor(time / 100) * 60 + time % 100
        const duration = (minutes(next.TIME_OF_SLEEP_TO) - minutes(next.TIME_OF_SLEEP_FROM) + 1440) % 1440
        next.DURATION_OF_SLEEP = Math.round(duration / 6) / 10
      }
      return next
    })
  }
  const timeField = (field: TimeField, label: MessageKey) =>
    <TSBField label={translate(label)} fieldId={`crew-${field}-field`}
      validationState={(showErrors || touched[field]) && invalidTime(field) ? 'error' : 'none'}
      validationMessage={(showErrors || touched[field]) && invalidTime(field) ? translate('crew_time_invalid') : undefined}>
      <CrewTimePicker key={`${editorVersion}:${field}`} id={`crew-${field}`} label={translate(label)}
        value={draft?.[field] ?? null} disabled={disabled} invalid={Boolean((showErrors || touched[field]) && invalidTime(field))}
        invalidMessage={translate('crew_time_invalid')} onChange={text => changeTime(field, text)} onTouched={() => touch(field)} />
    </TSBField>
  const displayedRows = [...rows].sort((a, b) => {
    const type = (row: Crew) => {
      const item = lookups.crewType.find(option => option.id === row.CREW_TYPE_ID)
      return item ? localized(item) : ''
    }
    return type(a).localeCompare(type(b), language) || (a.CREW_NAME ?? '').localeCompare(b.CREW_NAME ?? '', language)
  })
  const mandatoryFields: Record<number, { field: keyof Crew; label: MessageKey }> = {
    204: { field: 'CREW_TYPE_ID', label: 'crew_type' }, 205: { field: 'ON_DUTY_HRS', label: 'crew_duty_hours' },
    206: { field: 'WORK_LAST_24HRS', label: 'crew_work_24' }, 207: { field: 'WORK_LAST_3DAYS', label: 'crew_work_72' },
    208: { field: 'TIME_OF_DAY_IND', label: 'crew_time_of_day' }, 209: { field: 'CIRCADIAN_DISRUPTION_IND', label: 'crew_circadian' },
    210: { field: 'HRS_AWAKE_IND', label: 'crew_awake' }, 211: { field: 'QUALITY_OF_SLEEP_IND', label: 'crew_sleep_quality' },
    212: { field: 'SLEEP_DEBT_IND', label: 'crew_sleep_debt' }, 213: { field: 'TIME_SINCE_LAST_SLEEP_HRS', label: 'crew_since_sleep' },
    214: { field: 'TIME_OF_SLEEP_FROM', label: 'crew_sleep_from' }, 215: { field: 'TIME_OF_SLEEP_TO', label: 'crew_sleep_to' },
    216: { field: 'SLEEP_IN_LAST_72HRS', label: 'crew_sleep_72' },
  }
  const mandatoryItems = draft && draft.CREW_SEQ > 0 ? (model?.crewMandatoryRules ?? []).filter(item => {
    const rule = mandatoryFields[item.conditionId]
    return rule && draft[rule.field] == null
  }) : []
  const summary = mandatoryItems.map(item => {
    const { field, label } = mandatoryFields[item.conditionId]
    return { key: `mandatory-${item.conditionId}-${draft?.CREW_SEQ}`, label: translate(label),
      message: (language === 'fr' ? item.messageFre : item.messageEng) || translate('notification_required'), href: `#crew-${field}`,
      onSelect: () => {
        const target = field ? document.getElementById(`crew-${field}`) : null
        const control = target?.matches('input,button,[tabindex]') ? target : target?.querySelector<HTMLElement>('input,button,[tabindex]')
        control?.focus()
      } }
  })
  const columns = [
    createTableColumn<Crew>({ columnId: 'edit', renderHeaderCell: () => '', renderCell: row =>
      <Tooltip content={translate('crew_edit')} relationship="label"><Button appearance="subtle" icon={<EditRegular />}
        aria-label={`${translate('crew_edit')}: ${row.CREW_NAME ?? row.CREW_SEQ}`} disabled={loading || rowsLoading || busy}
        onClick={event => { event.stopPropagation(); requestAction({ kind: 'edit', crew: row }) }} /></Tooltip> }),
    createTableColumn<Crew>({ columnId: 'type', renderHeaderCell: () => translate('crew_type'), renderCell: row => {
      const item = lookups.crewType.find(option => option.id === row.CREW_TYPE_ID)
      return item ? localized(item) : ''
    }, compare: (a, b) => {
      const description = (row: Crew) => {
        const item = lookups.crewType.find(option => option.id === row.CREW_TYPE_ID)
        return item ? localized(item) : ''
      }
      return description(a).localeCompare(description(b), language) || (a.CREW_NAME ?? '').localeCompare(b.CREW_NAME ?? '', language)
    } }),
    createTableColumn<Crew>({ columnId: 'name', renderHeaderCell: () => translate('crew_name'), renderCell: row => row.CREW_NAME ?? '',
      compare: (a, b) => (a.CREW_NAME ?? '').localeCompare(b.CREW_NAME ?? '', language) }),
    createTableColumn<Crew>({ columnId: 'delete', renderHeaderCell: () => '', renderCell: row =>
      <Tooltip content={translate('crew_delete')} relationship="label"><Button appearance="subtle" icon={<DeleteRegular />}
        aria-label={`${translate('crew_delete')}: ${row.CREW_NAME ?? row.CREW_SEQ}`} disabled={disabled || dirty}
        onClick={event => { event.stopPropagation(); setDeleting(row) }} /></Tooltip> }),
  ]
  return <section className="train-page crew-workload" aria-label={translate('crew_title')} aria-busy={loading || rowsLoading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
    {notice && <MessageBar intent="success"><MessageBarBody role="status">{translate(notice)}</MessageBarBody></MessageBar>}
    {(loading || rowsLoading || busy) && <Spinner label={translate(busy ? 'train_saving' : 'train_loading')} />}
    {model && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('train_read_only')}</MessageBarBody></MessageBar>}
      {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}
        <Button onClick={() => { void refreshMandatory?.(model.occId) }}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <TrainSelector trains={model.trains} sequence={sequence || null} disabled={loading || rowsLoading || busy}
        onSelect={next => requestAction({ kind: 'train', sequence: next })}
        actions={<span className="train-record-count">{formatMessage('train_operation_train_count', model.trains.length)}</span>} />
      {!sequence && <MessageBar intent="info"><MessageBarBody>{translate('crew_select_train')}</MessageBarBody></MessageBar>}
      <div className="occurrence-section-actions"><Button appearance="primary" disabled={disabled || !sequence}
        onClick={() => requestAction({ kind: 'new' })}>{translate('crew_add')}</Button>
        {!rowsError && <span>{formatMessage('crew_record_count', displayedRows.length)}</span>}</div>
      {sequence && !rowsLoading && !rowsError && (displayedRows.length ?
        <TSBDataGrid<Crew> columns={columns} items={displayedRows} rowId="CREW_SEQ"
          onRowClicked={row => requestAction({ kind: 'edit', crew: row })}
          onRefresh={() => requestAction({ kind: 'refresh' })} refreshLabel={translate('btn_refresh')} /> :
        <MessageBar intent="info"><MessageBarBody>{translate('crew_no_records')}</MessageBarBody></MessageBar>)}
      {draft && <>
        <section className="occurrence-form-section"><h2 className="section-head">{translate('crew_details')}</h2>
          <div className="train-grid occurrence-form-section-body">
            <div className="train-fields">
              {dropdown('CREW_TYPE_ID', 'crew_type', 'crewType')}
              <TSBField label={translate('crew_name')} fieldId="crew-name-field"><Input id="crew-name" value={draft.CREW_NAME ?? ''}
                maxLength={40} disabled={disabled} onChange={(_, data) => setDraft(current => current ? { ...current, CREW_NAME: data.value || null } : current)} /></TSBField>
              {dropdown('DUTY_CALL_ID', 'crew_duty_location', 'dutyCall')}
              <TSBField label={translate('crew_last_trip')} fieldId="crew-date-field" validationState={(showErrors || touched.date) && invalidDate ? 'error' : 'none'}
                validationMessage={(showErrors || touched.date) && invalidDate ? translate('crew_date_invalid') : undefined}>
                <Input id="crew-date" type="date" min="1983-01-01" max={dateOnly(new Date())} value={lastTrip} disabled={disabled}
                  aria-invalid={Boolean((showErrors || touched.date) && invalidDate)} onBlur={() => touch('date')}
                  onChange={(event, data) => {
                    setBadDateInput(event.currentTarget.validity.badInput)
                    if (!event.currentTarget.validity.badInput)
                      setDraft(current => current ? { ...current, LAST_TRIP_OVER_TERRITORY_DT: data.value || null } : current)
                  }} />
              </TSBField>
            </div>
            <div className="train-fields">
              {indicatorField('CREW_QUALIFIED_IND', 'crew_qualified')}
              {numbers.slice(0, 2).map(numberField)}
            </div>
          </div>
        </section>
        <section className="occurrence-form-section"><h2 className="section-head">{translate('crew_issues')}</h2>
          <div className="train-grid occurrence-form-section-body">
            <div className="train-fields">{numbers.slice(2, 6).map(numberField)}{timeField('TIME_OF_SLEEP_FROM', 'crew_sleep_from')}
              {timeField('TIME_OF_SLEEP_TO', 'crew_sleep_to')}
              <TSBField label={translate('crew_sleep_duration')} fieldId="crew-duration-field"><Input id="crew-duration" disabled
                appearance="filled-darker" value={draft.DURATION_OF_SLEEP === null || invalidTime('TIME_OF_SLEEP_FROM') ||
                  invalidTime('TIME_OF_SLEEP_TO') ? '' : draft.DURATION_OF_SLEEP.toFixed(1)} /></TSBField>
              {numberField(numbers[6])}
            </div>
            <div className="train-fields">{indicators.map(({ field, label }) => <div key={field}>{indicatorField(field, label)}</div>)}</div>
          </div>
        </section>
        <div className="occurrence-section-actions">
          {model.canWrite && <Button appearance="primary" disabled={disabled} onClick={() => { void save() }}>
            {translate(draft.CREW_SEQ === 0 ? 'crew_insert' : 'crew_update')}</Button>}
          <Button disabled={busy} onClick={() => requestAction({ kind: 'cancel' })}>{translate('lbl_cancel')}</Button>
        </div>
      </>}
    </>}
    <UnsavedChangesDialog open={pending !== null} busy={busy} saveDisabled={disabled || !draft} onCancel={() => setPending(null)}
      onYes={() => { void (async () => { const action = pending; setPending(null); if (await save() && action) runAction(action) })() }}
      onNo={() => { const action = pending; setPending(null); discard(); if (action) runAction(action) }} />
    <Dialog open={deleting !== null} onOpenChange={(_, data) => { if (!data.open && !busy) setDeleting(null) }}>
      <DialogSurface><DialogBody><DialogTitle>{translate('crew_delete')}</DialogTitle><DialogContent>{translate('crew_delete_confirm')}</DialogContent>
        <DialogActions><Button appearance="primary" disabled={busy} onClick={() => { void remove() }}>{translate('btn_yes')}</Button>
          <Button disabled={busy} onClick={() => setDeleting(null)}>{translate('btn_no')}</Button></DialogActions></DialogBody></DialogSurface>
    </Dialog>
  </section>
}
