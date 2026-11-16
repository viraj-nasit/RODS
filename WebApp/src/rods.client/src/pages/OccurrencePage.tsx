import { useEffect, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { useParams } from 'react-router-dom'
import { openOccurrence, type OccurrenceRecord } from '../api/occurrenceSearch'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'

export const OccurrencePage = () => {
  const { occNo: occurrenceNumber = '' } = useParams()
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const { translate } = useLanguage()
  const [retry, setRetry] = useState(0)
  const userId = user?.userId ?? ''
  const key = JSON.stringify([userId, occurrenceNumber])
  const canView = !profileLoading && !profileError &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [state, setState] = useState<{
    key: string; occurrence: OccurrenceRecord | null; error: MessageKey | null
  }>({ key: '', occurrence: null, error: null })

  useEffect(() => {
    if (!canView) return
    const controller = new AbortController()
    queueMicrotask(() => {
      if (!controller.signal.aborted) setState({ key, occurrence: null, error: null })
    })
    openOccurrence(userId, occurrenceNumber, controller.signal)
      .then((occurrence) => {
        if (!controller.signal.aborted) setState({ key, occurrence, error: null })
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        const error = reason instanceof Error && isMessageKey(reason.message)
          ? reason.message : 'occurrences_load_failed'
        setState({ key, occurrence: null, error })
      })
    return () => controller.abort()
  }, [canView, key, occurrenceNumber, retry, userId])

  if (profileLoading) return <Spinner label={translate('user_loading_profile')} />
  if (!canView) return <MessageBar intent="warning"><MessageBarBody>
    {translate(profileError ? 'user_load_failed' : user ? 'occurrences_no_access' : 'occurrences_sign_in')}
  </MessageBarBody></MessageBar>
  if (state.key !== key || (!state.occurrence && !state.error)) {
    return <Spinner label={translate('occurrences_opening')} />
  }
  if (state.error) return <MessageBar intent="error"><MessageBarBody>
    {translate(state.error)}{' '}
    <Button onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
  </MessageBarBody></MessageBar>
  const occurrence = state.occurrence!
  return <section className="occurrence-page" aria-label={`${translate('nav_occurrence')} ${occurrence.occNo}`}>
    <h1>{translate('nav_occurrence')} {occurrence.occNo}</h1>
    <dl>
      <dt>{translate('reports_occ_date')}</dt><dd>{occurrence.occDt.slice(0, 10)}</dd>
      <dt>{translate('reports_iic_released_date')}</dt><dd>{occurrence.releaseDt?.slice(0, 10)}</dd>
    </dl>
    <h2>{translate('occurrences_initial_summary')}</h2>
    <p>{occurrence.initialSummary || translate('occurrences_no_summary')}</p>
    <h2>{translate('occurrences_current_summary')}</h2>
    <p>{occurrence.currentSummary || translate('occurrences_no_summary')}</p>
  </section>
}
