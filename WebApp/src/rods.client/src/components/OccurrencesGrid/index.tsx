import { useEffect, useMemo, useState } from 'react'
import {
  Button, MessageBar, MessageBarBody, Spinner, Tooltip, createTableColumn,
  type TableColumnDefinition, type TableColumnSizingOptions,
} from '@fluentui/react-components'
import { ArrowRightRegular } from '@fluentui/react-icons'
import { TSBPagedDataGrid } from '@tsb/common-components'
import { Link, useNavigate } from 'react-router-dom'
import {
  defaultOccurrenceQuery, getOccurrencesPage, type OccurrenceRow,
  type OccurrencePage, type OccurrenceQuery, type OccurrenceSearchCriteria,
} from '../../api/occurrenceSearch'
import { useCurrentUser } from '../../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type Language, type MessageKey } from '../../contexts/LanguageContext'
import './OccurrencesGrid.css'

interface OccurrencesGridProps {
  criteria: OccurrenceSearchCriteria
  initialResult?: { data: OccurrencePage; userId: string; language: Language }
  onOpen?: () => void
}
type SearchResultRow = OccurrenceRow & Record<string, unknown>
const columnSizing: TableColumnSizingOptions = {
  occNo: { defaultWidth: 120, minWidth: 100, idealWidth: 130 },
  occDate: { defaultWidth: 140, minWidth: 120, idealWidth: 150 },
  accIncType: { defaultWidth: 230, minWidth: 200, idealWidth: 260 },
  occClass: { defaultWidth: 150, minWidth: 130, idealWidth: 160 },
  province: { defaultWidth: 180, minWidth: 130, idealWidth: 2000 },
  actions: { defaultWidth: 48, minWidth: 48, idealWidth: 48, padding: 0 },
}
// Fluent enables sorting when a comparator accepts arguments; the API orders the rows.
// eslint-disable-next-line @typescript-eslint/no-unused-vars
const preserveServerOrder = (_item: SearchResultRow) => 0

export const OccurrencesGrid = ({ criteria, initialResult, onOpen }: OccurrencesGridProps) => {
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const { language, translate } = useLanguage()
  const navigate = useNavigate()
  const [query, setQuery] = useState(defaultOccurrenceQuery)
  const [startPage, setStartPage] = useState(1)
  const userId = user?.userId ?? ''
  const scope = JSON.stringify({ userId, userClass: user?.rodsUserClassString, language, criteria })
  const key = JSON.stringify({ scope, query })
  const canView = !profileLoading && !profileError &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [state, setState] = useState<{
    key: string; scope: string; data: OccurrencePage | null; loading: boolean; error: MessageKey | null
  }>(() => {
    const matches = initialResult?.userId === userId && initialResult?.language === language
    return { key: matches ? key : '', scope, data: matches ? initialResult.data : null,
      loading: !matches, error: null }
  })

  useEffect(() => {
    if (!canView) return
    const controller = new AbortController()
    if (initialResult && query === defaultOccurrenceQuery &&
        initialResult.userId === userId && initialResult.language === language) {
      queueMicrotask(() => {
        if (!controller.signal.aborted) setState({ key, scope, data: initialResult.data, loading: false, error: null })
      })
      return () => controller.abort()
    }
    queueMicrotask(() => {
      if (!controller.signal.aborted) setState((current) => ({ key, scope,
        data: current.scope === scope ? current.data : null, loading: true, error: null }))
    })
    getOccurrencesPage(userId, query, language, controller.signal, criteria)
      .then((data) => {
        if (controller.signal.aborted) return
        const lastPage = Math.max(1, Math.ceil(data.totalCount / query.pageSize))
        if (query.page > lastPage) {
          setQuery((current) => ({ ...current, page: lastPage }))
          setStartPage(Math.floor((lastPage - 1) / 10) * 10 + 1)
          return
        }
        setState({ key, scope, data, loading: false, error: null })
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        const error = reason instanceof Error && isMessageKey(reason.message)
          ? reason.message : 'occurrences_load_failed'
        setState({ key, scope, data: null, loading: false, error })
      })
    return () => controller.abort()
  }, [canView, criteria, initialResult, key, language, query, scope, userId])

  const loading = state.key !== key || state.loading
  const data = state.scope === scope ? state.data : null
  const error = state.key === key ? state.error : null
  const columns = useMemo<TableColumnDefinition<SearchResultRow>[]>(() => {
    const textColumn = (columnId: OccurrenceQuery['sortBy'], label: MessageKey,
      read: (row: SearchResultRow) => string) => createTableColumn<SearchResultRow>({
      columnId, compare: preserveServerOrder, renderHeaderCell: () => translate(label),
      renderCell: (row) => <span className="find-occurrence-results-cell">{read(row)}</span>,
    })
    const openOccurrence = (occNo: string) => {
      if (loading) return
      onOpen?.()
      navigate('/Occurrence/' + encodeURIComponent(occNo))
    }
    return [
      createTableColumn({ columnId: 'occNo', compare: preserveServerOrder,
        renderHeaderCell: () => translate('search_occurrence_number'),
        renderCell: (row) => <Link to={'/Occurrence/' + encodeURIComponent(row.occNo)}
          tabIndex={loading ? -1 : undefined} onClick={(event) => {
            event.stopPropagation()
            if (loading) event.preventDefault()
            else if (!event.ctrlKey && !event.metaKey && !event.shiftKey && !event.altKey) onOpen?.()
          }}>{row.occNo}</Link>,
      }),
      textColumn('occDate', 'search_result_date', (row) => row.occDate?.slice(0, 10) ?? ''),
      textColumn('accIncType', 'search_accident_type', (row) => language === 'fr'
        ? row.accIncTypeFre || row.accIncTypeEng : row.accIncTypeEng),
      textColumn('occClass', 'search_result_class', (row) => language === 'fr'
        ? row.occClassFre || row.occClassEng : row.occClassEng),
      textColumn('province', 'search_province', (row) => language === 'fr'
        ? row.provinceFre || row.provinceEng : row.provinceEng),
      createTableColumn({ columnId: 'actions',
        renderHeaderCell: () => <span className="occurrences-grid-sr-only">{translate('lbl_open')}</span>,
        renderCell: (row) => <div className="find-occurrence-results-actions">
          <Tooltip content={translate('btn_open_occurrence')} relationship="label">
            <Button type="button" appearance="subtle" size="small" icon={<ArrowRightRegular />}
              disabled={loading} aria-label={translate('btn_open_occurrence') + ' ' + row.occNo}
              onClick={(event) => { event.stopPropagation(); openOccurrence(row.occNo) }} />
          </Tooltip>
        </div>,
      }),
    ]
  }, [language, loading, navigate, onOpen, translate])

  if (profileLoading) return <Spinner label={translate('user_loading_profile')} />
  if (!canView) return <MessageBar intent="warning"><MessageBarBody>
    {translate(profileError ? 'user_load_failed' : user ? 'occurrences_no_access' : 'occurrences_sign_in')}
  </MessageBarBody></MessageBar>

  const refresh = () => {
    if (loading) return
    setStartPage(1)
    setQuery((current) => ({ ...current, page: 1 }))
  }
  return <div className="occurrences-grid" aria-busy={loading}>
    <h2>{translate('lbl_search_results')}{data ? ' (' + data.totalCount + ')' : ''}</h2>
    {loading && <Spinner size="tiny" label={translate('search_searching')} />}
    {error && <MessageBar intent="error"><MessageBarBody>
      {translate(error)}{' '}<Button type="button" onClick={refresh}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {data?.isLimited && <MessageBar intent="info"><MessageBarBody>{translate('occurrences_limited')}</MessageBarBody></MessageBar>}
    {data && data.items.length > 0 && <fieldset className="occurrences-grid-controls" disabled={loading}>
      <div className="occurrences-grid-scroll">
        <TSBPagedDataGrid<SearchResultRow> columns={columns} items={data.items.map((row) => ({ ...row }))}
          columnSizingOptions={columnSizing} autoFitColumns getRowId={(row) => row.occNo}
          onRowClicked={(_event, row) => {
            if (!loading) { onOpen?.(); navigate('/Occurrence/' + encodeURIComponent(row.occNo)) }
          }}
          totalItems={data.totalCount} recordsPerPage={query.pageSize} currentPage={query.page}
          startPage={startPage} setStartPage={(page) => { if (!loading) setStartPage(page) }}
          setCurrentPage={(page) => { if (!loading) setQuery((current) => ({ ...current, page })) }}
          setRecordsPerPage={(pageSize) => {
            if (loading) return
            setStartPage(1)
            setQuery((current) => ({ ...current, page: 1, pageSize }))
          }}
          onRefresh={refresh} perPageLabel={translate('search_results_per_page')}
          itemLabel={translate('search_results_items')} refreshLabel={translate('btn_refresh')}
          sortState={{ sortColumn: query.sortBy, sortDirection: query.descending ? 'descending' : 'ascending' }}
          sortAndOrderBy={({ sortColumn, sortDirection }) => {
            if (loading || (sortColumn !== 'occNo' && sortColumn !== 'occDate' &&
                sortColumn !== 'accIncType' && sortColumn !== 'occClass' && sortColumn !== 'province')) return
            setStartPage(1)
            setQuery((current) => ({ ...current, page: 1, sortBy: sortColumn, descending: sortDirection === 'descending' }))
          }} />
      </div>
    </fieldset>}
    {!loading && !error && data?.items.length === 0 && <>
      <p role="status">{translate('reports_none_found')}</p>
      <Button type="button" onClick={refresh}>{translate('btn_refresh')}</Button>
    </>}
  </div>
}
