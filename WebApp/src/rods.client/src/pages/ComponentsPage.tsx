import { useCallback, useEffect, useRef, useState, type CSSProperties, type ComponentProps } from 'react'
import { Button, Checkbox, DataGrid, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle, Input, MessageBar, MessageBarBody, Spinner, Tooltip, createTableColumn } from '@fluentui/react-components'
import { DeleteRegular, EditRegular } from '@fluentui/react-icons'
import { TSBPagedDataGrid, TSBDrawer, TSBDropdown, TSBField } from '@tsb/common-components'
import { useOutletContext, useParams } from 'react-router-dom'
import { blankComponent, deleteComponent, getComponentsScreen, saveComponent, type Component, type ComponentLookup, type ComponentsScreen } from '../api/components'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceRefresh, useRegisterOccurrenceSave, useRegisterOccurrenceCancel } from '../contexts/OccurrencePageActions'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'
import { TSBDatePickerV9 } from '../components/TSB/TSBDatePickerV9'
import { parseTsbDate, toLocalDate } from '../utils/dateTime'
import '../components/TSB/Section.css'
import '../components/TSB/DrawerForm.css'
import './TrainPage.css'

const errorKey = (reason: unknown, fallback: MessageKey): MessageKey => reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
type DateField = 'manufacturedDt' | 'lastOverhaulDt' | 'dateSent'
const labels: Partial<Record<keyof Component, MessageKey>> = {
  partNameId: 'components_part', manufacturer: 'components_manufacturer', partModel: 'components_model', trainSeq: 'components_train',
  rsInitialSeq: 'components_stock', manufacturedDt: 'components_manufactured', lastOverhaulDt: 'components_overhaul',
  labNameId: 'components_lab', projectNo: 'components_project', dateSent: 'components_sent',
}
const failureFields = ['partNameId', 'manufacturer', 'partModel', 'trainSeq', 'rsInitialSeq', 'manufacturedDt', 'lastOverhaulDt'] as const
const labFields = ['labNameId', 'projectNo', 'dateSent'] as const
const dateFields: DateField[] = ['manufacturedDt', 'lastOverhaulDt', 'dateSent']
const isoDate = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
const focus = (field: string) => {
  const element = document.getElementById(`component-${field}`)
  element?.scrollIntoView({ block: 'center' })
  ;(element?.matches('input,button') ? element : element?.querySelector<HTMLElement>('input,button'))?.focus()
}

export const ComponentsPage = () => {
  const { occNo = '' } = useParams(), { user, isLoading, error } = useCurrentUser(), { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <ComponentsForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const ComponentsForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, language } = useLanguage()
  const outlet = useOutletContext<{ refreshLastUpdate?: () => void } | undefined>()
  const [model, setModel] = useState<ComponentsScreen | null>(null), [initial, setInitial] = useState<Component | null>(null)
  const [loading, setLoading] = useState(true), [error, setError] = useState<MessageKey | null>(null), [saved, setSaved] = useState(false)
  const [reload, setReload] = useState(0)
  const [page, setPage] = useState(1), [pageSize, setPageSize] = useState(10)
  const [sort, setSort] = useState<NonNullable<ComponentProps<typeof DataGrid>['sortState']>>()
  const [selectedComponent, setSelectedComponent] = useState<number | null>(null)
  const [remove, setRemove] = useState<Component | null>(null), [busy, setBusy] = useState(false)
  const [deleted, setDeleted] = useState(false)
  const inFlight = useRef(false), mounted = useRef(true)
  const addButton = useRef<HTMLButtonElement>(null), restoreDeleteFocus = useRef(false)
  useEffect(() => { mounted.current = true; return () => { mounted.current = false } }, [])
  useEffect(() => {
    if (!restoreDeleteFocus.current || remove || loading || busy) return
    restoreDeleteFocus.current = false
    const frame = window.requestAnimationFrame(() => addButton.current?.focus())
    return () => window.cancelAnimationFrame(frame)
  }, [remove, loading, busy])
  useEffect(() => {
    const controller = new AbortController()
    void getComponentsScreen(userId, occNo, controller.signal).then(data => { if (!controller.signal.aborted) {
      setModel(data); setError(null); setPage(1)
      setSelectedComponent(current => data.components.some(row => row.componentSeq === current) ? current : null)
    } })
      .catch(reason => { if (!controller.signal.aborted) setError(errorKey(reason, 'components_load_failed')) })
      .finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => controller.abort()
  }, [userId, occNo, reload])
  useEffect(() => { if (saved) { const timer = window.setTimeout(() => setSaved(false), 5000); return () => window.clearTimeout(timer) } }, [saved])
  useEffect(() => { if (deleted) { const timer = window.setTimeout(() => setDeleted(false), 5000); return () => window.clearTimeout(timer) } }, [deleted])
  const refresh = useCallback(() => { setLoading(true); setReload(value => value + 1) }, [])
  useRegisterOccurrenceRefresh(initial ? null : refresh, !initial && !loading && !busy && !remove)
  const disabled = loading || busy || Boolean(initial) || Boolean(remove) || !model?.canWrite
  const edit = (row: Component) => {
    if (disabled) return
    setSelectedComponent(row.componentSeq); setSaved(false); setDeleted(false); setInitial(row)
  }
  // Match MARSIS's wrapper activation; identify the clicked record by its stable key.
  const activateRow = (target: EventTarget | null) => {
    if (!(target instanceof Element) || target.closest('button, input, a, [role="button"]')) return
    const key = target.closest('.tsb-grid-row')?.querySelector('[data-component-seq]')?.getAttribute('data-component-seq')
    const row = model?.components.find(item => String(item.componentSeq) === key)
    if (row) edit(row)
  }
  const confirmDelete = async () => {
    if (!remove || !model?.canWrite || loading || inFlight.current) return
    inFlight.current = true; setBusy(true); setError(null); setSaved(false); setDeleted(false)
    try {
      await deleteComponent(userId, occNo, remove.componentSeq)
      if (mounted.current) { setRemove(null); setDeleted(true); refresh(); outlet?.refreshLastUpdate?.() }
    } catch (reason) {
      if (mounted.current) { setRemove(null); setError(errorKey(reason, 'components_delete_failed')) }
    } finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const partName = (row: Component) => { const part = model?.parts.find(part => part.id === row.partNameId); return part ? language === 'fr' ? part.descFre || part.descEng : part.descEng : '' }
  const columns = [
    createTableColumn<Component>({ columnId: 'rsInitialNo', renderHeaderCell: () => translate('components_stock'), renderCell: row => <span data-component-seq={row.componentSeq}>{row.rsInitialNo ?? ''}</span>, compare: (a, b) => (a.rsInitialNo ?? '').localeCompare(b.rsInitialNo ?? '', language) }),
    createTableColumn<Component>({ columnId: 'partNameId', renderHeaderCell: () => translate('components_part'), renderCell: partName, compare: (a, b) => partName(a).localeCompare(partName(b), language) }),
    createTableColumn<Component>({ columnId: 'projectNo', renderHeaderCell: () => translate('components_project'), renderCell: row => row.projectNo ?? '', compare: (a, b) => (a.projectNo ?? '').localeCompare(b.projectNo ?? '', language) }),
    createTableColumn<Component>({ columnId: 'actions', renderHeaderCell: () => '', renderCell: row => <div className="occurrence-grid-actions" role="group" aria-label={translate('components_actions')}>
      <Tooltip content={translate('components_edit')} relationship="label"><Button appearance="subtle" icon={<EditRegular />} aria-label={translate('components_edit')}
        disabled={disabled} onClick={event => { event.stopPropagation(); edit(row) }} /></Tooltip>
      <Tooltip content={translate('components_delete')} relationship="label"><Button appearance="subtle" icon={<DeleteRegular />} aria-label={translate('components_delete')}
        disabled={disabled} onClick={event => { event.stopPropagation(); setSelectedComponent(row.componentSeq); restoreDeleteFocus.current = true; setRemove(row) }} /></Tooltip>
    </div> }),
  ]
  const records = model?.components ?? []
  const compare = columns.find(column => column.columnId === sort?.sortColumn)?.compare
  const sorted = sort && compare ? [...records].sort((a, b) => compare(a, b) * (sort.sortDirection === 'ascending' ? 1 : -1)) : records
  const currentPage = Math.max(1, Math.min(page, Math.ceil(records.length / pageSize)))
  const startPage = Math.floor((currentPage - 1) / 10) * 10 + 1
  return <section className="train-page" aria-label={translate('nav_components')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)} <Button disabled={loading || busy || Boolean(initial) || Boolean(remove)} onClick={refresh}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('components_saved')}</MessageBarBody></MessageBar>}
    {deleted && <MessageBar intent="success"><MessageBarBody role="status">{translate('components_deleted')}</MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'components_deleting' : 'track_loading')} />}
    {model && <>
      <section className="occurrence-form-section" aria-labelledby="components-title">
        <h2 className="section-head" id="components-title"><span>{translate('nav_components')}</span>
          <span className="occurrence-section-actions"><Button ref={addButton} appearance="primary" disabled={disabled} onClick={() => { setSaved(false); setDeleted(false); setInitial(blankComponent(model)) }}>{translate('components_add')}</Button></span></h2>
        <div className="occurrence-form-section-body occurrence-grid-body occurrence-grid-columns" style={{ '--occurrence-grid-min-width': '0', '--occurrence-grid-columns': 'minmax(0, 1fr) minmax(0, 2fr) minmax(0, 1fr) 5.5rem' } as CSSProperties}
          onDoubleClick={event => activateRow(event.target)}>
          <TSBPagedDataGrid<Component> columns={columns} items={sorted.slice((currentPage - 1) * pageSize, currentPage * pageSize)} rowId="componentSeq" selectedKeyField="componentSeq" selectedKeySelector={row => row.componentSeq}
            selectedKeys={selectedComponent === null ? [] : [selectedComponent]} onRowClicked={(_, row) => { if (!loading && !busy && !initial && !remove) setSelectedComponent(row.componentSeq) }}
            totalItems={records.length} recordsPerPage={pageSize} currentPage={currentPage} startPage={startPage}
            setCurrentPage={value => setPage(Math.max(1, value))} setRecordsPerPage={value => { setPageSize(value); setPage(1) }} setStartPage={() => undefined}
            sortState={sort} sortAndOrderBy={value => { setSort(value); setPage(1) }}
            perPageLabel={translate('search_results_per_page')} itemLabel={translate(records.length === 1 ? 'components_item' : 'nav_components')} refreshLabel={translate('btn_refresh')}
            onRefresh={() => { if (!initial && !loading && !busy && !remove) refresh() }} />
          {!records.length && <p role="status">{translate('components_no_records')}</p>}
        </div>
      </section>
      {initial && <ComponentEditor key={initial.componentSeq} initial={initial} screen={model} onClose={() => setInitial(null)}
        onSave={async input => {
          await saveComponent(userId, occNo, input)
          setInitial(null); setDeleted(false); setSaved(true); outlet?.refreshLastUpdate?.()
          // A successful write closes the editor even if refreshing the grid subsequently fails.
          refresh()
        }} />}
    </>}
    <Dialog open={remove !== null} onOpenChange={(_, data) => { if (!data.open && !busy) setRemove(null) }}>
      <DialogSurface><DialogBody><DialogTitle>{translate('components_delete')}</DialogTitle><DialogContent>{translate('components_delete_confirm')}</DialogContent><DialogActions>
        <Button disabled={busy} onClick={() => setRemove(null)}>{translate('lbl_cancel')}</Button>
        <Button appearance="primary" disabled={busy} onClick={() => { void confirmDelete() }}>{translate('btn_delete')}</Button>
      </DialogActions></DialogBody></DialogSurface>
    </Dialog>
  </section>
}

const ComponentEditor = ({ initial, screen, onSave, onClose }: {
  initial: Component; screen: ComponentsScreen; onSave: (input: Component) => Promise<void>; onClose: () => void
}) => {
  const { translate, language } = useLanguage()
  const [draft, setDraft] = useState(() => structuredClone(initial)), [dateText, setDateText] = useState<Partial<Record<DateField, string>>>({})
  const [busy, setBusy] = useState(false), [showAll, setShowAll] = useState(false), [pending, setPending] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const inFlight = useRef(false), mounted = useRef(true)
  useEffect(() => { mounted.current = true; return () => { mounted.current = false } }, [])
  const dirty = screen.canWrite && (JSON.stringify(draft) !== JSON.stringify(initial) || Object.keys(dateText).length > 0)
  const failure = draft.suspectedFailureInd === 1, testing = failure && draft.testedInd === 1
  const active = [...(failure ? failureFields : []), ...(testing ? labFields : [])]
  const validation: Partial<Record<keyof Component, MessageKey>> = {}
  const dates: Partial<Record<DateField, string | null>> = {}
  const occurrenceDate = screen.occDt.slice(0, 10), today = isoDate(new Date())
  for (const field of dateFields) {
    if (!active.includes(field)) continue
    const raw = dateText[field]
    const parsed = raw === undefined ? null : parseTsbDate(raw)
    const value = raw === undefined ? draft[field]?.slice(0, 10) ?? null : parsed ? isoDate(parsed) : null
    dates[field] = value
    if (raw?.trim() && !parsed) validation[field] = 'components_invalid_date'
    else if (value && (field === 'dateSent' ? value < occurrenceDate || value > today : value < '1800-01-01' || value > occurrenceDate))
      validation[field] = field === 'dateSent' ? 'components_sent_date_range' : 'components_failure_date_range'
  }
  const checkLookup = (field: 'partNameId' | 'labNameId', rows: ComponentLookup[]) => {
    const value = draft[field], found = rows.find(row => row.id === value)
    if (value !== null && (!found || found.status !== 0 && initial[field] !== value)) validation[field] = 'components_invalid_lookup'
  }
  if (failure) {
    checkLookup('partNameId', screen.parts)
    if (draft.manufacturer !== null && !screen.manufacturers.some(row => row.descEng === draft.manufacturer && (row.status === 0 || initial.manufacturer === row.descEng))) validation.manufacturer = 'components_invalid_lookup'
    if (draft.trainSeq !== null && !screen.trains.some(row => row.trainSeq === draft.trainSeq)) validation.trainSeq = 'components_invalid_relationship'
    if (draft.rsInitialSeq !== null && !screen.rollingStocks.some(row => row.trainSeq === draft.trainSeq && row.rsInitialSeq === draft.rsInitialSeq)) validation.rsInitialSeq = 'components_invalid_relationship'
    if ((draft.partModel?.length ?? 0) > 40) validation.partModel = 'components_invalid_value'
  }
  if (testing) { checkLookup('labNameId', screen.labs); if ((draft.projectNo?.trim().length ?? 0) > 10) validation.projectNo = 'components_project_length' }
  const update = (field: keyof Component, value: number | string | null) => setDraft(current => ({ ...current, [field]: value,
    ...(field === 'trainSeq' ? { rsInitialSeq: null, rsInitialNo: null } : {}) }))
  const close = () => { if (!inFlight.current) onClose() }
  const requestClose = () => { if (inFlight.current) return; if (dirty) setPending(true); else close() }
  const keepEditing = () => {
    setPending(false)
    // Restore the drawer's focus scope after the shared modal closes.
    window.requestAnimationFrame(() => focus('suspectedFailureInd'))
  }
  const save = async (): Promise<boolean> => {
    if (!screen.canWrite || inFlight.current) return false
    setShowAll(true)
    const first = active.find(field => validation[field])
    if (first) { focus(first); return false }
    // Omit pending inactive details and retain their original values. The server also enforces this.
    const input = { ...initial, suspectedFailureInd: draft.suspectedFailureInd }
    if (failure) {
      input.testedInd = draft.testedInd
      for (const field of failureFields) Object.assign(input, { [field]: draft[field] })
      input.partModel = draft.partModel?.trim() || null
      input.manufacturedDt = dates.manufacturedDt ?? null; input.lastOverhaulDt = dates.lastOverhaulDt ?? null
      if (testing) { input.labNameId = draft.labNameId; input.projectNo = draft.projectNo?.trim() || null; input.dateSent = dates.dateSent ?? null }
    }
    inFlight.current = true; setBusy(true); setError(null)
    try { await onSave(input); return true }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'components_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard: close, saveDisabled: !screen.canWrite })
  useRegisterOccurrenceSave(() => { void save() }, screen.canWrite && !busy)
  useRegisterOccurrenceCancel(requestClose, !busy)
  const options = (rows: ComponentLookup[], original: number | string | null, manufacturer = false) => rows
    .filter(row => row.status === 0 || (manufacturer ? row.descEng : row.id) === original)
    .map(row => ({ ID: manufacturer ? row.descEng : row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
    .sort((a, b) => a.Display.localeCompare(b.Display, language))
  const renderField = (field: typeof failureFields[number] | typeof labFields[number]) => {
    const invalid = showAll && Boolean(validation[field]), id = `component-${field}`
    const dateField = dateFields.includes(field as DateField) ? field as DateField : null
    const list = field === 'partNameId' ? options(screen.parts, initial.partNameId) : field === 'labNameId' ? options(screen.labs, initial.labNameId)
      : field === 'manufacturer' ? options(screen.manufacturers, initial.manufacturer, true)
      : field === 'trainSeq' ? screen.trains.map(row => ({ ID: row.trainSeq, Display: row.trainNoName }))
      : field === 'rsInitialSeq' ? screen.rollingStocks.filter(row => row.trainSeq === draft.trainSeq).map(row => ({ ID: row.rsInitialSeq, Display: row.rsInitialNo })) : null
    return <TSBField key={field} label={translate(labels[field]!)} fieldId={`${id}-field`} validationState={invalid ? 'error' : 'none'} className={invalid ? 'tsb-field-invalid' : undefined}>
      {list ? <TSBDropdown id={id} value={draft[field]} options={list} clearable searchable disabled={busy || !screen.canWrite}
        placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
        onChange={value => update(field, value === null ? null : field === 'manufacturer' ? String(value) : Number(value))} />
        : dateField ? <TSBDatePickerV9 id={id} value={draft[dateField]} disabled={busy || !screen.canWrite} ariaLabel={translate(labels[field]!)} pickerAriaLabel={translate('track_calendar')}
          minDate={dateField === 'dateSent' ? toLocalDate(screen.occDt) : new Date(1800, 0, 1)} maxDate={dateField === 'dateSent' ? new Date() : toLocalDate(screen.occDt)}
          onChange={value => {
            if (dateText[dateField]?.trim() && value === null) return
            if (validation[dateField] && value?.slice(0, 10) === draft[dateField]?.slice(0, 10)) return
            update(dateField, value); setDateText(current => { const next = { ...current }; delete next[dateField]; return next })
          }} textField={{ ...(dateText[dateField] === undefined ? {} : { value: dateText[dateField] }),
            onChange: (_, value) => setDateText(current => ({ ...current, [dateField]: value ?? '' })), invalid, errorMessage: '' }} />
        : <Input id={id} value={String(draft[field] ?? '')} maxLength={field === 'projectNo' ? 10 : 40} disabled={busy || !screen.canWrite} aria-invalid={invalid} onChange={(_, data) => update(field, data.value)} />}
    </TSBField>
  }
  return <>
    <TSBDrawer isOpen title={translate(initial.componentSeq ? 'components_edit' : 'components_add')} onClose={requestClose} onSave={() => { void save() }} saveDisabled={busy || !screen.canWrite}>
      <form className="occurrence-drawer-form" onSubmit={event => { event.preventDefault(); void save() }}>
        {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
        <ValidationSummaryBanner items={showAll ? active.flatMap(field => validation[field] ? [{ key: field, label: translate(labels[field]!), message: translate(validation[field]!), href: `#component-${field}`, onSelect: () => focus(field) }] : []) : []} />
        <Checkbox id="component-suspectedFailureInd" label={translate('components_suspected')} checked={draft.suspectedFailureInd === 1} disabled={busy || !screen.canWrite} onChange={(_, data) => update('suspectedFailureInd', data.checked ? 1 : 0)} />
        {failure && <Checkbox label={translate('components_tested')} checked={draft.testedInd === 1} disabled={busy || !screen.canWrite} onChange={(_, data) => update('testedInd', data.checked ? 1 : 0)} />}
        {failure && <section className="occurrence-form-section"><h2 className="section-head">{translate('components_failure')}</h2><div className="occurrence-form-section-body">{failureFields.map(renderField)}</div></section>}
        {testing && <section className="occurrence-form-section"><h2 className="section-head">{translate('components_testing')}</h2><div className="occurrence-form-section-body">{labFields.map(renderField)}</div></section>}
        {busy && <Spinner label={translate('track_saving')} />}
      </form>
    </TSBDrawer>
    <UnsavedChangesDialog open={pending} busy={busy} saveDisabled={!screen.canWrite} onCancel={keepEditing}
      onYes={() => { void (async () => {
        setPending(false)
        if (!await save() && mounted.current) window.requestAnimationFrame(() => focus(active.find(field => validation[field]) ?? 'suspectedFailureInd'))
      })() }}
      onNo={close} />
  </>
}
