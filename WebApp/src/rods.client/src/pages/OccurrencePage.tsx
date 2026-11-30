import { useEffect, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { useOutletContext, useParams } from 'react-router-dom'
import { getOccurrenceOverviewLookups, type OccurrenceOverviewLookups } from '../api/occurrenceOverview'
import { openOccurrenceOverview, type OccurrenceOverviewRecord } from '../api/occurrenceSearch'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { OccurrenceEditor } from './OccurrenceEditor'
import './OccurrencePage.css'

export const OccurrencePage = () => {
  const { occNo: occurrenceNumber = '' } = useParams()
  const { refreshLastUpdate } = useOutletContext<{ refreshLastUpdate: () => void }>()
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const { language, translate } = useLanguage()
  const [retry, setRetry] = useState(0)
  const userId = user?.userId ?? ''
  const key = JSON.stringify([userId, occurrenceNumber, retry])
  const canView = !profileLoading && !profileError &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [state, setState] = useState<{
    key: string
    data: { occurrence: OccurrenceOverviewRecord; lookups: OccurrenceOverviewLookups | null } | null
    error: MessageKey | null
  }>({ key: '', data: null, error: null })

  useEffect(() => {
    if (!canView) return
    const controller = new AbortController()
    openOccurrenceOverview(userId, occurrenceNumber, controller.signal)
      .then((occurrence) => {
        getOccurrenceOverviewLookups(occurrence, language, controller.signal)
          .then((lookups) => {
            if (!controller.signal.aborted) setState({ key, data: { occurrence, lookups }, error: null })
          })
          .catch(() => {
            if (!controller.signal.aborted) {
              setState({ key, data: { occurrence, lookups: null }, error: 'occurrences_load_failed' })
            }
          })
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        const error = reason instanceof Error && isMessageKey(reason.message)
          ? reason.message : 'occurrences_load_failed'
        setState({ key, data: null, error })
      })
    return () => controller.abort()
  }, [canView, key, language, occurrenceNumber, userId])

  if (profileLoading) return <Spinner label={translate('user_loading_profile')} />
  if (!canView) return <MessageBar intent="warning"><MessageBarBody>
    {translate(profileError ? 'user_load_failed' : user ? 'occurrences_no_access' : 'occurrences_sign_in')}
  </MessageBarBody></MessageBar>
  if (state.key !== key || (!state.data && !state.error)) {
    return <Spinner label={translate('occurrences_opening')} />
  }
  if (state.error && !state.data) return <MessageBar intent="error"><MessageBarBody>
    {translate(state.error)}{' '}
    <Button onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
  </MessageBarBody></MessageBar>
  if (!state.data) return null

  const { occurrence, lookups } = state.data
  if (!lookups) return <section className="occurrence-page">
    <h1>{translate('nav_occurrence')} {occurrence.occNo}</h1>
    <MessageBar intent="error"><MessageBarBody>
      {translate('occurrences_load_failed')}{' '}
      <Button onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>
    <dl>
      <dt>{translate('reports_occ_date')}</dt><dd>{occurrence.occDt.slice(0, 10)}</dd>
    </dl>
  </section>
  return <OccurrenceEditor key={`${key}:${occurrence.occId}`} initial={occurrence} labels={lookups}
    userId={userId} onSaved={refreshLastUpdate} />
}
