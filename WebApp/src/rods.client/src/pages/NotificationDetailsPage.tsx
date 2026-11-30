import { useCallback, useEffect, useRef, useState, type ReactNode } from 'react'
import { Button, Checkbox, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField, type DropdownOption } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import {
  getNotificationDetails, getNotificationLookup, getReportTakenByUsers, saveNotificationDetails,
  type InvestigationTeam, type NotificationDetails, type NotificationLookup, type ReportTakenByUser,
} from '../api/notificationDetails'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import { TSBDatePickerV9 } from '../components/TSB/TSBDatePickerV9'
import { TSBTimeInput } from '../components/TSB/TSBTimeInput'
import { formatTime, parseTime, parseTsbDate, toLocalDate } from '../utils/dateTime'
import '../components/TSB/Section.css'
import './NotificationDetailsPage.css'

type Field = 'reportedById' | 'reportingCoId' | 'reportedDt' | 'reportedTime' | 'reportTakenByCassIndId' | 'agencyNotifiedId'
const labels: Record<Field, MessageKey> = {
  reportedById: 'notification_reported_by', reportingCoId: 'notification_reporting_company',
  reportedDt: 'notification_date', reportedTime: 'notification_time',
  reportTakenByCassIndId: 'notification_report_taken_by', agencyNotifiedId: 'notification_agency_notified',
}
const required: Field[] = ['reportedById', 'reportingCoId', 'reportedDt', 'reportedTime', 'reportTakenByCassIndId']
const dateOnly = (date: Date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
const focusField = (field: Field) => {
  const target = document.getElementById(`notification-${field}`)
  const input = target?.matches('input,button') ? target : target?.querySelector<HTMLElement>('input,button')
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  ;(input as HTMLElement | null)?.focus({ preventScroll: true })
}
const signature = (team: InvestigationTeam, date: string | null, time: string) => JSON.stringify({
  ...team, reportedDt: date?.slice(0, 10) ?? null,
  reportedTime: parseTime(time) ?? time,
  investTeamOtherRpt: team.investTeamOtherRpt.map(r => r.otherReportsReceivedId).sort((a, b) => a - b),
})

export const NotificationDetailsPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? '')) {
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  }
  return <NotificationForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const NotificationForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { language, translate } = useLanguage()
  const [model, setModel] = useState<NotificationDetails | null>(null)
  const [original, setOriginal] = useState<NotificationDetails | null>(null)
  const [lookups, setLookups] = useState<Record<string, NotificationLookup[]>>({})
  const [users, setUsers] = useState<ReportTakenByUser[]>([])
  const [time, setTime] = useState('')
  const [dateDraft, setDateDraft] = useState<string | null>(null)
  const [dateKey, setDateKey] = useState(0)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showRequired, setShowRequired] = useState(false)
  const [timeTouched, setTimeTouched] = useState(false)
  const [dateTouched, setDateTouched] = useState(false)
  const [pending, setPending] = useState<'refresh' | 'cancel' | null>(null)
  const savingRef = useRef(false)
  const mounted = useRef(true)

  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  const reset = useCallback((details: NotificationDetails) => {
    setModel(structuredClone(details))
    setTime(formatTime(details.investigationTeam.reportedTime))
    setDateDraft(null)
    setDateKey(key => key + 1)
    setShowRequired(false)
    setTimeTouched(false)
    setDateTouched(false)
    setError(null)
    setSaved(false)
  }, [])

  const load = useCallback(async (signal?: AbortSignal) => {
    const controller = signal ?? new AbortController().signal
    const [details, reportedBy, reportingCo, agency, otherReports, reporters] = await Promise.all([
      getNotificationDetails(userId, occNo, controller),
      getNotificationLookup('reportedBy', 'en', controller), getNotificationLookup('reportingCo', 'en', controller),
      getNotificationLookup('agencyNotified', 'en', controller), getNotificationLookup('otherReportsReceived', 'en', controller),
      getReportTakenByUsers(controller),
    ])
    if (!mounted.current || controller.aborted) return
    setOriginal(structuredClone(details))
    reset(details)
    setLookups({ reportedBy, reportingCo, agency, otherReports })
    setUsers(reporters)
  }, [occNo, reset, userId])

  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'notification_load_failed')
    }).finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])

  const team = model?.investigationTeam
  const parsedDate = dateDraft === null ? null : parseTsbDate(dateDraft)
  const date = dateDraft === null ? team?.reportedDt?.slice(0, 10) ?? null : parsedDate ? dateOnly(parsedDate) : null
  const dateInvalid = dateDraft !== null && dateDraft.trim() !== '' && !parsedDate
  const dirty = Boolean(model?.canWrite && team && original &&
    (dateInvalid || signature(team, date, time) !== signature(original.investigationTeam,
      original.investigationTeam.reportedDt, formatTime(original.investigationTeam.reportedTime))))
  const disabled = loading || saving || !model?.canWrite
  const errors: Partial<Record<Field, string>> = {}
  if (team) {
    if (showRequired) {
      if (!team.reportedById) errors.reportedById = translate('notification_required')
      if (!team.reportingCoId) errors.reportingCoId = translate('notification_required')
      if (!team.reportTakenByCassIndId) errors.reportTakenByCassIndId = translate('notification_required')
    }
    if ((showRequired || dateTouched) && !date) errors.reportedDt = translate(dateInvalid ? 'notification_invalid_date' : 'notification_required')
    if ((showRequired || dateTouched) && date && (date < model!.occDt.slice(0, 10) || date > dateOnly(new Date()))) errors.reportedDt = translate('notification_date_range')
    if ((showRequired || timeTouched) && parseTime(time) === null) errors.reportedTime = translate(time.trim() ? 'notification_invalid_time' : 'notification_required')
  }

  const discard = () => { if (original) reset(original) }
  const validate = () => {
    setShowRequired(true)
    const invalid = required.filter(field => {
      if (field === 'reportedDt') return !date || dateInvalid || date < model!.occDt.slice(0, 10) || date > dateOnly(new Date())
      if (field === 'reportedTime') return parseTime(time) === null
      return !team?.[field]
    })
    if (invalid[0]) focusField(invalid[0])
    return invalid.length === 0
  }
  const save = async (): Promise<boolean> => {
    if (!model || !model.canWrite || loading || savingRef.current) return false
    if (!validate()) return false
    if (!dirty) return true
    savingRef.current = true
    setSaving(true)
    setError(null)
    setSaved(false)
    const payload: NotificationDetails = { ...model, investigationTeam: { ...model.investigationTeam,
      reportedDt: date, reportedTime: parseTime(time) } }
    try {
      await saveNotificationDetails(userId, payload)
      // Reload persisted values; keep the draft if saving or reloading fails.
      const reloaded = await getNotificationDetails(userId, occNo)
      if (mounted.current) {
        setOriginal(structuredClone(reloaded))
        reset(reloaded)
        setSaved(true)
      }
      return true
    } catch (reason) {
      if (mounted.current) setError(reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'notification_save_failed')
      return false
    } finally {
      savingRef.current = false
      if (mounted.current) setSaving(false)
    }
  }
  const refresh = async () => {
    setLoading(true)
    setError(null)
    try { await load() }
    catch { if (mounted.current) setError('notification_load_failed') }
    finally { if (mounted.current) setLoading(false) }
  }
  const requestAction = (action: 'refresh' | 'cancel') => {
    if (loading || savingRef.current) return
    if (dirty) setPending(action)
    else if (action === 'refresh') void refresh()
    else discard()
  }
  const saveAndContinue = async () => {
    const action = pending
    if (await save()) {
      setPending(null)
      if (action === 'refresh') void refresh()
    }
  }
  const discardAndContinue = () => {
    const action = pending
    setPending(null)
    discard()
    if (action === 'refresh') void refresh()
  }
  useNavigationGuard({ dirty: dirty || saving, save, discard })
  useRegisterOccurrenceSave(model ? () => { void save() } : null, Boolean(model?.canWrite && !loading && !saving))
  useRegisterOccurrenceMandatory(model ? () => { validate() } : null, !loading && !saving)
  useRegisterOccurrenceCancel(model ? () => requestAction('cancel') : null, dirty && !loading && !saving)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !loading && !saving)

  const update = <K extends keyof InvestigationTeam>(key: K, value: InvestigationTeam[K]) => {
    setSaved(false)
    setModel(previous => previous ? { ...previous, investigationTeam: { ...previous.investigationTeam, [key]: value } } : previous)
  }
  const localized = (row: NotificationLookup) => (language === 'fr' ? row.descFre || row.descEng : row.descEng)
  const options = (name: string, selected: number | null): DropdownOption[] =>
    (lookups[name] ?? []).filter(row => row.status === 0 || row.id === selected).map(row => ({
      ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${localized(row)}`,
    })).sort((a, b) => a.Display.localeCompare(b.Display, language))
  const field = (key: Field, child: ReactNode) => <TSBField key={key} label={translate(labels[key])}
    fieldId={`notification-${key}`} required={required.includes(key)}
    className={errors[key] ? 'tsb-field-invalid' : undefined}
    validationState={errors[key] ? 'error' : 'none'}>{child}</TSBField>
  const dropdown = (key: 'reportedById' | 'reportingCoId' | 'agencyNotifiedId', name: string) => field(key,
    <TSBDropdown value={team![key]} options={options(name, team![key])}
      onChange={value => update(key, value === null ? null : Number(value))} disabled={disabled}
      searchable={key !== 'agencyNotifiedId'} ariaRequired={required.includes(key)}
      placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')} />)
  const selectedReports = team?.investTeamOtherRpt.map(row => row.otherReportsReceivedId) ?? []
  const originalReports = original?.investigationTeam.investTeamOtherRpt.map(row => row.otherReportsReceivedId) ?? []
  const reportRows = (lookups.otherReports ?? []).filter(row => row.status === 0 || originalReports.includes(row.id))
    .sort((a, b) => localized(a).localeCompare(localized(b), language))
  const reporterOptions: DropdownOption[] = users.map(user => ({ ID: user.id, Display: user.fullName }))
  if (team?.reportTakenByCassIndId && !users.some(user => user.id === team.reportTakenByCassIndId)) {
    reporterOptions.push({ ID: team.reportTakenByCassIndId, Display:
      `${translate('notification_inactive')} ${team.reportTakenByCassWindowsId || team.reportTakenByCassIndId}` })
  }

  return <section className="notification-page" aria-label={translate('nav_notification_details')} aria-busy={loading || saving}>
    {error && <MessageBar intent="error"><MessageBarBody>{translate(error)}{' '}
      {!model && <Button onClick={() => void refresh()} disabled={loading}>{translate('search_retry')}</Button>}
    </MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody>{translate('notification_saved')}</MessageBarBody></MessageBar>}
    <ValidationSummaryBanner items={Object.entries(errors).map(([key, message]) => ({
      key, message: message!, label: translate(labels[key as Field]), href: `#notification-${key}`,
      onSelect: () => focusField(key as Field),
    }))} />
    {(loading || saving) && <Spinner label={translate(saving ? 'notification_saving' : 'notification_loading')} />}
    {model && team && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('notification_read_only')}</MessageBarBody></MessageBar>}
      <div className="notification-grid">
        <section className="occurrence-form-section" aria-labelledby="notification-details-heading">
          <h2 className="section-head" id="notification-details-heading">{translate('nav_notification_details')}</h2>
          <div className="notification-form occurrence-form-section-body">
            {dropdown('reportedById', 'reportedBy')}
            {dropdown('reportingCoId', 'reportingCo')}
            <div className="notification-date-time">
              {field('reportedDt', <div onBlur={() => setDateTouched(true)}>
                <TSBDatePickerV9 key={dateKey} value={team.reportedDt} disabled={disabled}
                  ariaLabel={translate('notification_date')} pickerAriaLabel={translate('notification_calendar')}
                  minDate={toLocalDate(model.occDt)} maxDate={new Date()}
                  onChange={value => {
                    // Fluent restores the previous selection after invalid typing. Keep that draft invalid until corrected.
                    if (dateInvalid && value?.slice(0, 10) === team.reportedDt?.slice(0, 10)) return
                    if (value === null && dateDraft?.trim()) return
                    update('reportedDt', value)
                    setDateDraft(null)
                  }}
                  textField={{ errorMessage: '', onChange: (_event, value) => {
                    const text = value ?? ''
                    setDateDraft(text)
                    const parsed = parseTsbDate(text)
                    if (parsed) update('reportedDt', dateOnly(parsed))
                    else if (!text.trim()) update('reportedDt', null)
                    setSaved(false)
                  },
                    'aria-required': true, 'aria-invalid': Boolean(errors.reportedDt) }} />
              </div>)}
              {field('reportedTime', <TSBTimeInput value={time} disabled={disabled}
                aria-required="true" aria-invalid={Boolean(errors.reportedTime)}
                onChange={value => { setTime(value); setSaved(false) }} onBlur={() => setTimeTouched(true)} />)}
            </div>
            {field('reportTakenByCassIndId', <TSBDropdown
              value={team.reportTakenByCassIndId} options={reporterOptions} disabled={disabled} ariaRequired searchable
              placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
              onChange={value => update('reportTakenByCassIndId', value === null ? null : Number(value))} />)}
            {dropdown('agencyNotifiedId', 'agency')}
          </div>
        </section>
        <section className="occurrence-form-section" aria-labelledby="notification-reports-heading">
          <h2 className="section-head" id="notification-reports-heading">{translate('notification_other_reports')}</h2>
          <div className="notification-reports occurrence-form-section-body" role="group" aria-labelledby="notification-reports-heading">
            {reportRows.map(row => <Checkbox key={row.id} disabled={disabled} checked={selectedReports.includes(row.id)}
              label={`${row.status === 0 ? '' : `${translate('notification_inactive')} `}${localized(row)}`}
              onChange={(_event, data) => update('investTeamOtherRpt',
                (data.checked ? [...selectedReports, row.id] : selectedReports.filter(id => id !== row.id))
                  .map(id => ({ otherReportsReceivedId: id })))} />)}
          </div>
        </section>
      </div>
    </>}
    <UnsavedChangesDialog open={pending !== null} busy={saving}
      onCancel={() => setPending(null)} onNo={discardAndContinue} onYes={() => void saveAndContinue()} />
  </section>
}
