import { useEffect, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { Link } from 'react-router-dom'
import {
  defaultOccurrenceQuery, getOccurrencesPage,
  type OccurrencePage, type OccurrenceQuery, type OccurrenceSearchCriteria,
} from '../../api/occurrenceSearch'
import { useCurrentUser } from '../../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type Language, type MessageKey } from '../../contexts/LanguageContext'
import './OccurrencesGrid.css'

interface OccurrencesGridProps {
  criteria?: OccurrenceSearchCriteria
  initialResult?: { data: OccurrencePage; userId: string; language: Language }
  onOpen?: () => void
}

const columns = [
  ['occNo', 'reports_occ_no'],
  ['accIncType', 'reports_accident_type'],
  ['occDate', 'reports_occ_date'],
  ['releasedDate', 'reports_iic_released_date'],
] as const satisfies ReadonlyArray<readonly [OccurrenceQuery['sortBy'], MessageKey]>

export const OccurrencesGrid = ({ criteria, initialResult, onOpen }: OccurrencesGridProps) => {
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const { language, translate, formatMessage } = useLanguage()
  const [query, setQuery] = useState(defaultOccurrenceQuery)
  const userId = user?.userId ?? ''
  const key = JSON.stringify({ userId, language, query, criteria })
  const canView = !profileLoading && !profileError &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [state, setState] = useState<{
    key: string; data: OccurrencePage | null; loading: boolean; error: MessageKey | null
  }>(() => ({
    key: initialResult ? JSON.stringify({ userId: initialResult.userId, language: initialResult.language,
      query: defaultOccurrenceQuery, criteria }) : '',
    data: initialResult?.data ?? null, loading: !initialResult, error: null,
  }))

  useEffect(() => {
    if (!canView) return
    const controller = new AbortController()
    if (initialResult && query === defaultOccurrenceQuery &&
        initialResult.userId === userId && initialResult.language === language) {
      queueMicrotask(() => {
        if (!controller.signal.aborted) setState({ key, data: initialResult.data, loading: false, error: null })
      })
      return () => controller.abort()
    }
    queueMicrotask(() => {
      if (!controller.signal.aborted) setState({ key, data: null, loading: true, error: null })
    })
    getOccurrencesPage(userId, query, language, controller.signal, criteria)
      .then((data) => {
        if (!controller.signal.aborted) setState({ key, data, loading: false, error: null })
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        const error = reason instanceof Error && isMessageKey(reason.message)
          ? reason.message : 'occurrences_load_failed'
        setState({ key, data: null, loading: false, error })
      })
    return () => controller.abort()
  }, [canView, criteria, initialResult, key, language, query, userId])

  if (profileLoading) return <Spinner label={translate('user_loading_profile')} />
  if (!canView) return <MessageBar intent="warning"><MessageBarBody>
    {translate(profileError ? 'user_load_failed' : user ? 'occurrences_no_access' : 'occurrences_sign_in')}
  </MessageBarBody></MessageBar>

  const loading = state.key !== key || state.loading
  const data = state.key === key ? state.data : null
  const error = state.key === key ? state.error : null
  const pages = Math.max(1, Math.ceil((data?.totalCount ?? 0) / query.pageSize))

  return <div className="occurrences-grid" aria-busy={loading}>
    {loading && <Spinner size="tiny" label={translate('search_searching')} />}
    {error && <MessageBar intent="error"><MessageBarBody>
      {translate(error)}{' '}
      <Button onClick={() => setQuery((current) => ({ ...current }))}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {data?.isLimited && <MessageBar intent="info"><MessageBarBody>{translate('occurrences_limited')}</MessageBarBody></MessageBar>}
    <div className="occurrences-grid-scroll">
      <table>
        <thead><tr>{columns.map(([field, label]) => <th key={field} scope="col"
          aria-sort={query.sortBy === field ? query.descending ? 'descending' : 'ascending' : 'none'}>
          <Button appearance="transparent" disabled={loading} onClick={() => setQuery((current) => ({
            ...current, page: 1, sortBy: field,
            descending: current.sortBy === field ? !current.descending : false,
          }))}>{translate(label)}{query.sortBy === field ? query.descending ? ' ↓' : ' ↑' : ''}</Button>
        </th>)}</tr></thead>
        <tbody>{data?.items.map((row) => <tr key={row.occNo}>
          <td><Link to={`/occurrence/${encodeURIComponent(row.occNo)}`} onClick={(event) => {
            if (!event.ctrlKey && !event.metaKey && !event.shiftKey && !event.altKey) onOpen?.()
          }}>{row.occNo}</Link></td>
          <td>{language === 'fr' ? row.accIncTypeFre || row.accIncTypeEng : row.accIncTypeEng}</td>
          <td>{row.occDate?.slice(0, 10)}</td>
          <td>{row.releasedDate?.slice(0, 10)}</td>
        </tr>)}</tbody>
      </table>
    </div>
    {!loading && !error && data?.items.length === 0 && <p role="status">{translate('reports_none_found')}</p>}
    <div className="occurrences-grid-pagination">
      <Button disabled={loading || error !== null || query.page <= 1}
        onClick={() => setQuery((current) => ({ ...current, page: current.page - 1 }))}>
        {translate('occurrences_previous')}
      </Button>
      <span role="status">{data ? formatMessage('occurrences_page', query.page, pages, data.totalCount) : ''}</span>
      <Button disabled={loading || error !== null || query.page >= pages}
        onClick={() => setQuery((current) => ({ ...current, page: current.page + 1 }))}>
        {translate('occurrences_next')}
      </Button>
    </div>
  </div>
}
