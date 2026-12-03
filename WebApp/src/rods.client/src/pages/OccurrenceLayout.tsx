import { useEffect, useState } from 'react'
import {
  Button,
  Dialog,
  DialogActions,
  DialogBody,
  DialogContent,
  DialogSurface,
  DialogTitle,
  MessageBar,
  MessageBarBody,
  Spinner,
} from '@fluentui/react-components'
import { Outlet, useParams } from 'react-router-dom'
import { OccurrenceTools } from '../components/ToolBar/OccurrenceTools'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { OccurrencePageActionsProvider } from '../contexts/OccurrencePageActions'
import { TrainSelectionProvider } from '../contexts/TrainSelectionContext'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { getOccurrenceLastUpdates, type OccurrenceLastUpdate } from '../api/occurrenceSearch'
import '../components/ToolBar/ToolBar.css'

export const OccurrenceLayout = () => {
  const { occNo = '' } = useParams()
  const occurrenceNumber = decodeURIComponent(occNo)
  const { language, translate } = useLanguage()
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const userId = user?.userId ?? ''
  const canView = !profileLoading && !profileError &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [retry, setRetry] = useState(0)
  const key = JSON.stringify([userId, occurrenceNumber, language, retry])
  const [state, setState] = useState<{
    key: string; updates: OccurrenceLastUpdate[] | null; error: MessageKey | null
  }>({ key: '', updates: null, error: null })
  const [historyKey, setHistoryKey] = useState<string | null>(null)

  useEffect(() => {
    if (!occurrenceNumber || !userId || !canView) return
    const controller = new AbortController()
    getOccurrenceLastUpdates(userId, occurrenceNumber, language, controller.signal)
      .then((items) => {
        if (!controller.signal.aborted) setState({ key, updates: items, error: null })
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        const error = reason instanceof Error && isMessageKey(reason.message) &&
          (reason.message === 'occurrences_no_access' || reason.message === 'occurrences_not_found')
          ? reason.message : 'last_update_load_failed'
        setState({ key, updates: null, error })
      })
    return () => controller.abort()
  }, [canView, key, language, occurrenceNumber, userId])

  const formatUpdateDate = (value: string | null) => {
    if (!value) return ''
    const hour = String(Number(value.slice(11, 13)) % 12 || 12).padStart(2, '0')
    return `${value.slice(0, 10)} ${hour}${value.slice(13, 19)}`
  }
  const loading = state.key !== key
  const updates = loading ? [] : state.updates ?? []
  const error = loading ? null : state.error
  const latest = updates[0]

  return (
    <TrainSelectionProvider scope={JSON.stringify([userId, occurrenceNumber])}><OccurrencePageActionsProvider>
      <div className="occurrence-layout">
        <div className="occurrence-page-tools">
          <div className="occurrence-page-tools-heading">
            <div className="occurrence-page-title">
              {translate('lbl_view_occurrence')}
              {occurrenceNumber ? ` - ${occurrenceNumber}` : ''}
            </div>
          </div>
          <div className="occurrence-page-tools-actions">
            {occurrenceNumber && canView && !error && (
              <button type="button" className="occurrence-last-update" onClick={() => setHistoryKey(key)}
                disabled={loading || updates.length === 0}>
                <span>{translate('lbl_last_update')}:</span>{' '}
                {loading ? <Spinner size="tiny" /> : latest
                  ? `${latest.lastUpdateUser ?? ''} @ ${latest.lastUpdateDate
                    ? `${formatUpdateDate(latest.lastUpdateDate)} ${latest.timeZone}` : 'n/a'}`
                  : translate('lbl_last_update_unavailable')}
              </button>
            )}
            <OccurrenceTools />
          </div>
        </div>
        {occurrenceNumber && canView && error && <MessageBar intent="error"><MessageBarBody>
          {translate(error)}{' '}
          <Button type="button" onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
        </MessageBarBody></MessageBar>}
        <Outlet context={{ refreshLastUpdate: () => setRetry(value => value + 1) }} />
        <Dialog open={historyKey === key && !loading && !error}
          onOpenChange={(_, data) => { if (!data.open) setHistoryKey(null) }}>
          <DialogSurface className="occurrence-update-history">
            <DialogBody>
              <DialogTitle>{translate('lbl_last_updates_by_screen')}</DialogTitle>
              <DialogContent>
                <table className="occurrence-update-history-table">
                  <thead>
                    <tr>
                      <th scope="col">{translate('lbl_screen')}</th>
                      <th scope="col">{translate('lbl_last_update_user')}</th>
                      <th scope="col">{translate('lbl_last_update_date')}</th>
                      <th scope="col">{translate('lbl_timezone')}</th>
                    </tr>
                  </thead>
                  <tbody>
                    {updates.map((update, index) => (
                      <tr key={`${update.screenName}-${update.lastUpdateUser}-${update.lastUpdateDate}-${index}`}>
                        <td>{update.screenName}</td>
                        <td>{update.lastUpdateUser}</td>
                        <td>{formatUpdateDate(update.lastUpdateDate)}</td>
                        <td>{update.timeZone}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </DialogContent>
              <DialogActions>
                <Button appearance="primary" onClick={() => setHistoryKey(null)}>
                  {translate('btn_close')}
                </Button>
              </DialogActions>
            </DialogBody>
          </DialogSurface>
        </Dialog>
      </div>
    </OccurrencePageActionsProvider></TrainSelectionProvider>
  )
}
