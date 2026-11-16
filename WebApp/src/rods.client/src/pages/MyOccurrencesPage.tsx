import { useEffect, useMemo, useState } from 'react'
import {
  Button,
  MessageBar,
  MessageBarBody,
  Spinner,
  createTableColumn,
  type TableColumnDefinition,
  type TableColumnSizingOptions,
} from '@fluentui/react-components'
import { TSBPagedDataGrid } from '@tsb/common-components'
import { Link, useNavigate } from 'react-router-dom'
import {
  getMyOccurrencesPage,
  type MyOccurrence,
  type MyOccurrencesPageResult,
  type OccurrenceSortColumn,
} from '../api/myOccurrences'
import { useAuthentication } from '../contexts/AuthenticationContext'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { useLanguage } from '../contexts/LanguageContext'
import './MyOccurrencesPage.css'

const columnSizingOptions: TableColumnSizingOptions = {
  occNo: { minWidth: 130, defaultWidth: 160, idealWidth: 170 },
  type: { minWidth: 240, defaultWidth: 310, idealWidth: 340 },
  occDate: { minWidth: 125, defaultWidth: 150, idealWidth: 160 },
  releasedDate: { minWidth: 180, defaultWidth: 205, idealWidth: 220 },
}

const formatDate = (value: string | null) => value ? value.slice(0, 10).replaceAll('-', '/') : ''
const formatDateTime = (value: string | null) => {
  if (!value) return ''
  const match = /^(\d{4}-\d{2}-\d{2})[T ](\d{2}:\d{2}:\d{2})/.exec(value)
  return match ? `${formatDate(match[1])} @ ${match[2].replace(/^0/, '')}` : formatDate(value)
}

// Fluent requires a comparator with an argument to enable sorting; the server orders the rows.
// eslint-disable-next-line @typescript-eslint/no-unused-vars
const preserveServerOrder = (_item: MyOccurrence) => 0

export const MyOccurrencesPage = () => {
  const { user, isLoading: isUserLoading, error: userError } = useCurrentUser()
  const { isLoading: isAuthLoading, isConfigured, error: authError } = useAuthentication()
  const { language, translate } = useLanguage()
  const navigate = useNavigate()
  const [result, setResult] = useState<{
    key: string
    profileKey: string
    page: MyOccurrencesPageResult | null
    error: boolean
  } | null>(null)
  const [requestVersion, setRequestVersion] = useState(0)
  const [page, setPage] = useState(1)
  const [startPage, setStartPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [sort, setSort] = useState<{
    sortColumn: OccurrenceSortColumn
    sortDirection: 'ascending' | 'descending'
  }>({
    sortColumn: 'occDate',
    sortDirection: 'descending',
  })
  const cassId = user?.cassIndividualId
  const userClass = user?.rodsUserClassString
  const profileKey = JSON.stringify([user?.userId, cassId, userClass])
  const requestKey = JSON.stringify([profileKey, page, pageSize, sort, language, requestVersion])
  const currentResult = result?.key === requestKey ? result : null
  const displayedPage = currentResult
    ? currentResult.page
    : result?.profileKey === profileKey ? result.page : null

  useEffect(() => {
    if (isUserLoading || userError || cassId == null || !userClass || userClass === 'NO_ACCESS') return
    const controller = new AbortController()
    getMyOccurrencesPage(
      cassId, userClass === 'RODS_ADMIN', page, pageSize,
      sort.sortColumn, sort.sortDirection, language, controller.signal,
    )
      .then((response) => {
        if (controller.signal.aborted) return
        const lastPage = Math.max(1, Math.ceil(response.totalItems / pageSize))
        if (page > lastPage) {
          setPage(lastPage)
          setStartPage(Math.floor((lastPage - 1) / 10) * 10 + 1)
          return
        }
        setResult({ key: requestKey, profileKey, page: response, error: false })
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        console.error('Unable to load occurrences:', reason)
        setResult({ key: requestKey, profileKey, page: null, error: true })
      })
    return () => controller.abort()
  }, [cassId, userClass, isUserLoading, userError, page, pageSize, sort, language, profileKey, requestKey])

  const columns = useMemo<TableColumnDefinition<MyOccurrence>[]>(() => [
    createTableColumn({
      columnId: 'occNo',
      compare: preserveServerOrder,
      renderHeaderCell: () => translate('reports_occ_no'),
      renderCell: (item) => (
        <Link to={`/occurrence/${encodeURIComponent(item.occNo)}`} onClick={(event) => event.stopPropagation()}>
          {item.occNo}
        </Link>
      ),
    }),
    createTableColumn({
      columnId: 'type',
      compare: preserveServerOrder,
      renderHeaderCell: () => translate('reports_accident_type'),
      renderCell: (item) => language === 'fr' ? item.accIncTypeFre : item.accIncTypeEng,
    }),
    createTableColumn({
      columnId: 'occDate',
      compare: preserveServerOrder,
      renderHeaderCell: () => translate('reports_occ_date'),
      renderCell: (item) => formatDate(item.occDate),
    }),
    createTableColumn({
      columnId: 'releasedDate',
      compare: preserveServerOrder,
      renderHeaderCell: () => translate('my_occurrences_released'),
      renderCell: (item) => formatDateTime(item.releasedDate),
    }),
  ], [language, translate])

  const unavailable = !isUserLoading && !isAuthLoading && (
    !isConfigured || !!authError || !!userError || !user || cassId == null || !userClass
  )
  const denied = userClass === 'NO_ACCESS'
  const isUpdating = !currentResult && !!displayedPage &&
    !isUserLoading && !isAuthLoading && !unavailable && !denied
  return (
    <section className="my-occurrences-page" aria-label={translate('nav_view_my_occurrences')}>
      <h1>{translate('nav_view_my_occurrences')}</h1>
      {unavailable || denied ? (
        <MessageBar intent="error"><MessageBarBody>
          {translate(denied ? 'my_occurrences_no_access' : 'my_occurrences_profile_error')}
        </MessageBarBody></MessageBar>
      ) : isUserLoading || isAuthLoading || (!currentResult && !displayedPage) ? (
        <Spinner label={translate('my_occurrences_loading')} />
      ) : currentResult?.error || !displayedPage ? (
        <MessageBar intent="error"><MessageBarBody>
          {translate('reports_load_failed')}{' '}
          <Button size="small" onClick={() => setRequestVersion((value) => value + 1)}>
            {translate('my_occurrences_retry')}
          </Button>
        </MessageBarBody></MessageBar>
      ) : (
        <>
          {displayedPage.totalItems === 0 ? (
            <div aria-busy={isUpdating}>
              <p>{translate('reports_none_found')}</p>
              <Button size="small" onClick={() => setRequestVersion((value) => value + 1)}>
                {translate('my_occurrences_refresh')}
              </Button>
            </div>
          ) : (
            <div className={`my-occurrences-grid${isUpdating ? ' is-loading' : ''}`} aria-busy={isUpdating}>
              <div className="my-occurrences-scroll">
                <TSBPagedDataGrid<MyOccurrence>
                  items={displayedPage.items}
                  columns={columns}
                  columnSizingOptions={columnSizingOptions}
                  autoFitColumns
                  sortState={sort}
                  sortAndOrderBy={(nextSort) => {
                    const sortColumn = nextSort.sortColumn
                    if (sortColumn !== 'occNo' && sortColumn !== 'type' &&
                        sortColumn !== 'occDate' && sortColumn !== 'releasedDate') {
                      throw new Error('Invalid occurrence sort column.')
                    }
                    setSort({ sortColumn, sortDirection: nextSort.sortDirection })
                    setPage(1)
                    setStartPage(1)
                    setRequestVersion((value) => value + 1)
                  }}
                  getRowId={(item) => item.occNo}
                  onRowClicked={(_event, item) => navigate(`/occurrence/${encodeURIComponent(item.occNo)}`)}
                  totalItems={displayedPage.totalItems}
                  recordsPerPage={pageSize}
                  currentPage={page}
                  startPage={startPage}
                  setStartPage={setStartPage}
                  setCurrentPage={(nextPage) => {
                    if (nextPage !== page) {
                      setPage(nextPage)
                      setRequestVersion((value) => value + 1)
                    }
                  }}
                  setRecordsPerPage={(size) => {
                    setPageSize(size)
                    setPage(1)
                    setStartPage(1)
                    setRequestVersion((value) => value + 1)
                  }}
                  onRefresh={() => {
                    setStartPage(1)
                    setRequestVersion((value) => value + 1)
                  }}
                  perPageLabel={translate('my_occurrences_per_page')}
                  itemLabel={translate('my_occurrences_items')}
                  refreshLabel={translate('my_occurrences_refresh')}
                />
              </div>
              {isUpdating && (
                <div className="my-occurrences-loading-spinner">
                  <Spinner label={translate('my_occurrences_loading')} />
                </div>
              )}
            </div>
          )}
        </>
      )}
    </section>
  )
}
