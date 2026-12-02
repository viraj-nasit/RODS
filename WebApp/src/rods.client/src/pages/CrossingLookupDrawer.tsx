import { useEffect, useMemo, useState } from 'react'
import { Button, Input, MessageBar, MessageBarBody,
  Radio, RadioGroup, Spinner, createTableColumn } from '@fluentui/react-components'
import { TSBDrawer, TSBField, TSBPagedDataGrid } from '@tsb/common-components'
import { findCrossings, getCrossingSubdivisions, type CrossingLocation, type CrossingLookupPage, type CrossingScreen, type CrossingSearch } from '../api/crossing'
import type { TrackLookup } from '../api/track'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { TSBVirtualizedDropdown } from '../components/TSB/TSBVirtualizedDropdown'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'
import '../components/TSB/DrawerForm.css'

export const CrossingLookupDrawer = ({ userId, occNo, screen, onSelect, onClose }: {
  userId: string; occNo: string; screen: CrossingScreen; onSelect: (row: CrossingLocation) => void; onClose: () => void
}) => {
  const { translate, language } = useLanguage()
  const [query, setQuery] = useState<CrossingSearch>({ mode: 'occurrence', subdivisionId: null, allMileage: false, page: 1, pageSize: 10 })
  const [retry, setRetry] = useState(0)
  const [startPage, setStartPage] = useState(1)
  const [subdivisions, setSubdivisions] = useState<TrackLookup[] | null>(null)
  const [subdivisionError, setSubdivisionError] = useState(false)
  const [selection, setSelection] = useState<{ key: string; tcNo: string } | null>(null)
  const key = JSON.stringify([userId, occNo, query, retry])
  const [state, setState] = useState<{ key: string; data: CrossingLookupPage | null; error: MessageKey | null }>({ key: '', data: null, error: null })
  const errors: MessageKey[] = []
  if (!query.allMileage && screen.occurrenceMileage === null) errors.push('crossing_mileage_required')
  if (query.mode === 'occurrence' ? !screen.occurrenceSubdivisionName : query.subdivisionId === null) errors.push('crossing_subdivision_required')
  const valid = errors.length === 0
  const loading = valid && state.key !== key
  const result = valid && state.key === key ? state : null
  const selected = selection?.key === key ? result?.data?.items.find(row => row.tcXingNo === selection.tcNo) : undefined
  useEffect(() => {
    let cancelled = false
    void getCrossingSubdivisions().then(rows => { if (!cancelled) { setSubdivisions(rows); setSubdivisionError(false) } })
      .catch(() => { if (!cancelled) setSubdivisionError(true) })
    return () => { cancelled = true }
  }, [retry])
  useEffect(() => {
    if (!valid) return
    const controller = new AbortController()
    void findCrossings(userId, occNo, query, controller.signal).then(data => {
      if (controller.signal.aborted) return
      const last = Math.max(1, Math.ceil(data.totalCount / query.pageSize))
      if (query.page > last) { setQuery(previous => ({ ...previous, page: last })); setStartPage(Math.floor((last - 1) / 10) * 10 + 1); return }
      setState({ key, data, error: null })
    }).catch(reason => { if (!controller.signal.aborted) setState({ key, data: null,
      error: reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'crossing_load_failed' }) })
    return () => controller.abort()
  }, [key, occNo, query, userId, valid])
  const change = (changes: Partial<CrossingSearch>) => { setStartPage(1); setQuery(previous => ({ ...previous, ...changes, page: 1 })) }
  const options = useMemo(() => (subdivisions ?? []).map(row => ({ ID: row.id, Display: language === 'fr' ? row.descFre || row.descEng : row.descEng }))
    .sort((a, b) => a.Display.localeCompare(b.Display, language)), [subdivisions, language])
  const columns = useMemo(() => {
    const text = (field: keyof CrossingLocation, label: MessageKey) => createTableColumn<CrossingLocation>({ columnId: field,
      renderHeaderCell: () => translate(label), renderCell: row => <span>{typeof row[field] === 'number' && (field === 'subdMileage' || field === 'spurMileage')
        ? (row[field] as number).toFixed(2) : String(row[field] ?? '')}</span> })
    return [createTableColumn<CrossingLocation>({ columnId: 'tcXingNo', renderHeaderCell: () => translate('crossing_tc_number'),
      renderCell: row => <span data-crossing-tc={row.tcXingNo}>{row.tcXingNo}</span> }),
      text('streetName', 'crossing_street'), text('tcSubdName', 'crossing_subdivision'), text('subdMileage', 'crossing_subdivision_mileage'),
      text('spurName', 'crossing_spur'), text('spurMileage', 'crossing_spur_mileage')]
  }, [translate])
  // The shared grid exposes row clicks; match MARSIS Find Vessel's wrapper for activation.
  const activateRow = (target: EventTarget | null) => {
    if (!(target instanceof Element)) return
    const tcNo = target.closest('.tsb-grid-row')?.querySelector('[data-crossing-tc]')?.getAttribute('data-crossing-tc')
    const row = result?.data?.items.find(item => item.tcXingNo === tcNo)
    if (row) onSelect(row)
  }
  return <TSBDrawer title={translate('crossing_lookup_title')} isOpen onClose={onClose} onSave={() => undefined} saveDisabled>
      <div className="crossing-lookup occurrence-drawer-form" onKeyDown={event => {
        if (event.key === 'Escape' && !event.defaultPrevented) { event.stopPropagation(); onClose() }
      }}>
        <ValidationSummaryBanner items={errors.map(message => ({ key: message, message: translate(message) }))} />
        <section className="occurrence-form-section" aria-labelledby="crossing-search-title">
        <h2 className="section-head" id="crossing-search-title">{translate('crossing_search_criteria')}</h2>
        <div className="crossing-lookup-criteria occurrence-form-section-body">
          <RadioGroup aria-label={translate('crossing_subdivision_source')} value={query.mode} onChange={(_, data) => change({ mode: data.value as CrossingSearch['mode'], subdivisionId: null })}>
            <Radio value="occurrence" label={translate('crossing_occurrence_subdivision')} />
            <Radio value="tc" label={translate('crossing_tc_subdivision')} />
          </RadioGroup>
          <TSBField label={translate('crossing_occurrence_subdivision')} fieldId="crossing-occurrence-subdivision">
            <Input disabled appearance="filled-darker" value={(language === 'fr' ? screen.occurrenceSubdivisionNameFre || screen.occurrenceSubdivisionName : screen.occurrenceSubdivisionName) ?? ''} />
          </TSBField>
          <TSBField label={translate('crossing_tc_subdivision')} fieldId="crossing-tc-subdivision-field">
            <TSBVirtualizedDropdown id="crossing-tc-subdivision" value={query.subdivisionId} options={options}
              disabled={query.mode !== 'tc' || !subdivisions} onChange={value => change({ subdivisionId: value === null ? null : Number(value) })} />
          </TSBField>
          <TSBField label={translate('crossing_occurrence_mileage')} fieldId="crossing-occurrence-mileage">
            <Input disabled appearance="filled-darker" value={screen.occurrenceMileage?.toFixed(2) ?? ''} />
          </TSBField>
          <RadioGroup aria-label={translate('crossing_range')} value={query.allMileage ? 'all' : 'five'}
            onChange={(_, data) => change({ allMileage: data.value === 'all' })}>
            <Radio value="five" label={translate('crossing_use_five')} /><Radio value="all" label={translate('crossing_use_all')} />
          </RadioGroup>
        </div>
        </section>
        {subdivisionError && <MessageBar intent="warning"><MessageBarBody>{translate('crossing_subdivisions_failed')}{' '}
          <Button onClick={() => setRetry(value => value + 1)}>{translate('search_retry')}</Button>
        </MessageBarBody></MessageBar>}
        {loading && <Spinner label={translate('crossing_searching')} />}
        {result?.error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(result.error)}{' '}
          <Button onClick={() => setRetry(value => value + 1)}>{translate('search_retry')}</Button>
        </MessageBarBody></MessageBar>}
        <section className="occurrence-form-section" aria-labelledby="crossing-results-title">
        <h2 className="section-head crossing-results-heading" id="crossing-results-title">
          <span>{translate('lbl_search_results')}</span>
          {Boolean(result?.data?.items.length) && <span className="crossing-lookup-hint">{translate('crossing_double_click_select')}</span>}
        </h2>
        {result?.data && (result.data.items.length ? <div className="crossing-lookup-results"
          onDoubleClick={event => activateRow(event.target)} onKeyDown={event => {
            if (!event.repeat && (event.key === 'Enter' || event.key === ' ') && event.target instanceof Element &&
              event.target.closest('.tsb-grid-row') && !event.target.closest('button, a, input, select')) {
              event.preventDefault(); activateRow(event.target)
            }
          }}>
          <TSBPagedDataGrid<CrossingLocation> columns={columns} items={result.data.items} getRowId={row => row.tcXingNo} autoFitColumns
            selectedKeys={selected ? [selected.tcXingNo] : []} selectedKeySelector={row => row.tcXingNo}
            onRowClicked={(_, row) => setSelection({ key, tcNo: row.tcXingNo })}
            totalItems={result.data.totalCount} recordsPerPage={query.pageSize} currentPage={query.page}
            startPage={startPage} setStartPage={setStartPage} setCurrentPage={page => setQuery(previous => ({ ...previous, page }))}
            setRecordsPerPage={pageSize => change({ pageSize })} onRefresh={() => setRetry(value => value + 1)}
            sortAndOrderBy={() => undefined} perPageLabel={translate('search_results_per_page')}
            itemLabel={translate('crossing_results_items')} refreshLabel={translate('btn_refresh')} />
        </div> : <p role="status">{translate('reports_none_found')}</p>)}
        </section>
      </div>
  </TSBDrawer>
}
