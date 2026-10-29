import { useState } from 'react'
import {
  Button,
  Checkbox,
  Dialog,
  DialogActions,
  DialogBody,
  DialogContent,
  DialogSurface,
  DialogTitle,
  Input,
  MessageBar,
  MessageBarBody,
  Radio,
  RadioGroup,
} from '@fluentui/react-components'
import {
  getDailyNotificationOccurrences,
  getOccurrenceForReport,
  openPowerBiReport,
  type DailyNotificationOccurrence,
  type PowerBiReportLink,
} from '../api/reports'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { useLanguage, type MessageKey } from '../contexts/LanguageContext'
import './ReportsPage.css'

type ReportType = 'PPR' | 'DNR' | 'IOR'

const reportLink: Record<Exclude<ReportType, 'DNR'>, PowerBiReportLink> = {
  PPR: 'publicPreliminary',
  IOR: 'internalOccurrence',
}

const occurrencePattern = /^[A-Za-z0-9]{1,20}$/
const maximumOccurrences = 100

const inputDateValue = (monthsBack = 0) => {
  const date = new Date()
  date.setMonth(date.getMonth() - monthsBack)
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}`
}

const formatDate = (value: string | null) => (value ? value.slice(0, 10) : '')

const formatDateTime = (value: string | null) => {
  if (!value) return ''
  const match = /^(\d{4}-\d{2}-\d{2})[T ](\d{2}:\d{2}:\d{2})/.exec(value)
  if (!match) return formatDate(value)
  return `${match[1]} @ ${match[2]}`
}

export const ReportsPage = () => {
  const { user } = useCurrentUser()
  const { formatMessage, language, translate } = useLanguage()
  const [reportType, setReportType] = useState<ReportType>('PPR')
  const [occurrenceNumber, setOccurrenceNumber] = useState('')
  const [selectedOccurrences, setSelectedOccurrences] = useState<string[]>([])
  const [messageKey, setMessageKey] = useState<MessageKey | null>(null)
  const [isAdding, setIsAdding] = useState(false)
  const [isClearConfirmOpen, setIsClearConfirmOpen] = useState(false)
  const [dateFrom, setDateFrom] = useState(() => inputDateValue(1))
  const [dateTo, setDateTo] = useState('')
  const [includePreviouslyReported, setIncludePreviouslyReported] = useState(false)
  const [isDateMessageOpen, setIsDateMessageOpen] = useState(false)
  const [dailyOccurrences, setDailyOccurrences] = useState<DailyNotificationOccurrence[]>([])
  const [dailySelection, setDailySelection] = useState<string[]>([])
  const [isFiltering, setIsFiltering] = useState(false)
  const [isGenerating, setIsGenerating] = useState(false)

  const hasReportPermission =
    user == null ||
    user.rodsUserClassString === 'RODS_USERS' ||
    user.rodsUserClassString === 'RODS_ADMIN'
  const occurrencesForReport = reportType === 'DNR' ? dailySelection : selectedOccurrences
  const canGenerate =
    hasReportPermission && occurrencesForReport.length > 0 && !isGenerating

  const addOccurrence = async () => {
    const occNo = occurrenceNumber.trim().toUpperCase()
    setMessageKey(null)

    if (!occNo) {
      setMessageKey('reports_enter_number')
      return
    }

    if (!occurrencePattern.test(occNo)) {
      setMessageKey('reports_invalid_number')
      return
    }

    if (selectedOccurrences.some((item) => item.toUpperCase() === occNo)) {
      setMessageKey('reports_already_selected')
      return
    }

    if (selectedOccurrences.length >= maximumOccurrences) {
      setMessageKey('reports_max')
      return
    }

    setIsAdding(true)
    try {
      const occurrence = await getOccurrenceForReport(occNo)
      if (!occurrence) {
        setMessageKey('reports_not_found')
        return
      }

      if (occurrence.closeoutReportDate) {
        setMessageKey('reports_status')
        return
      }

      setSelectedOccurrences((current) => [...current, occurrence.occNo])
      setOccurrenceNumber('')
    } catch {
      setMessageKey('reports_verify_failed')
    } finally {
      setIsAdding(false)
    }
  }

  const loadDailyOccurrences = async (
    from = dateFrom,
    to = dateTo,
    includePrevious = includePreviouslyReported,
  ) => {
    setMessageKey(null)
    if (from && to && from > to) {
      setIsDateMessageOpen(true)
      return
    }

    setIsFiltering(true)
    try {
      const results = await getDailyNotificationOccurrences(from, to, includePrevious)
      setDailyOccurrences(results)
      setDailySelection([])
      if (results.length === 0) setMessageKey('reports_none_found')
    } catch {
      setDailyOccurrences([])
      setMessageKey('reports_load_failed')
    } finally {
      setIsFiltering(false)
    }
  }

  const toggleDailyOccurrence = (occNo: string) => {
    setDailySelection((current) => {
      if (current.some((item) => item.toUpperCase() === occNo.toUpperCase())) {
        return current.filter((item) => item.toUpperCase() !== occNo.toUpperCase())
      }
      if (current.length >= maximumOccurrences) {
        setMessageKey('reports_max')
        return current
      }
      setMessageKey(null)
      return [...current, occNo]
    })
  }

  const generateReport = async (
    report: PowerBiReportLink,
    occurrenceNumbers = occurrencesForReport,
  ) => {
    if (isGenerating) return
    if (report !== 'dailyPreview' && report !== 'dailyGenerate' && !hasReportPermission) return
    if (occurrenceNumbers.length === 0) {
      setMessageKey(reportType === 'DNR' ? 'reports_select_one' : null)
      return
    }
    setMessageKey(null)
    setIsGenerating(true)
    try {
      openPowerBiReport(report, occurrenceNumbers)
    } catch {
      setMessageKey('reports_generation_failed')
    } finally {
      setIsGenerating(false)
    }
  }

  const allDailySelected =
    dailyOccurrences.length > 0 &&
    dailyOccurrences.every((item) =>
      dailySelection.some((occNo) => occNo.toUpperCase() === item.occNo.toUpperCase()),
    )
  const someDailySelected = dailySelection.length > 0 && !allDailySelected
  const dailyTooltip =
    dailySelection.length === 0 ? translate('reports_daily_select_tooltip') : undefined

  return (
    <section
      className={`reports-page${reportType === 'DNR' ? ' reports-page--daily' : ''}`}
      aria-label={translate('reports_title')}
    >
      <h1>{translate('reports_title')}</h1>
      {messageKey ? (
        <MessageBar className="reports-message" intent="warning">
          <MessageBarBody>{translate(messageKey)}</MessageBarBody>
        </MessageBar>
      ) : null}

      <div className="reports-row">
        <span className="reports-label" id="report-type-label">
          {translate('reports_label')}
        </span>
        <RadioGroup
          className="reports-radios"
          aria-labelledby="report-type-label"
          value={reportType}
          onChange={(_event, data) => {
            const nextType = data.value as ReportType
            setReportType(nextType)
            if (nextType !== 'DNR') return
            const from = inputDateValue(1)
            setDateFrom(from)
            void loadDailyOccurrences(from, dateTo, includePreviouslyReported)
          }}
        >
          <Radio value="PPR" label={translate('reports_ppr')} />
          <Radio value="DNR" label={translate('reports_dnr')} />
          <Radio value="IOR" label={translate('reports_ior')} />
        </RadioGroup>
      </div>

      {reportType === 'DNR' ? (
        <>
          <div className="reports-row">
            <label className="reports-label" htmlFor="iic-released-from">
              {translate('reports_iic_from')}
            </label>
            <Input
              id="iic-released-from"
              className="reports-date"
              type="date"
              value={dateFrom}
              onChange={(_event, data) => setDateFrom(data.value)}
            />
          </div>
          <div className="reports-row">
            <label className="reports-label" htmlFor="iic-released-to">
              {translate('reports_iic_to')}
            </label>
            <Input
              id="iic-released-to"
              className="reports-date"
              type="date"
              value={dateTo}
              onChange={(_event, data) => setDateTo(data.value)}
            />
          </div>
          <div className="reports-row">
            <span className="reports-label" id="include-previous-label">
              {translate('reports_include_previous')}
            </span>
            <Checkbox
              aria-labelledby="include-previous-label"
              checked={includePreviouslyReported}
              onChange={(_event, data) => setIncludePreviouslyReported(data.checked === true)}
            />
          </div>
          <div className="reports-row reports-daily-actions">
            <span />
            <div>
              <Button
                className="reports-primary"
                appearance="primary"
                disabled={isFiltering}
                onClick={() => void loadDailyOccurrences()}
              >
                {translate('reports_filter')}
              </Button>
            </div>
          </div>
          <div className="reports-daily-board">
              <div className="reports-daily-toolbar">
                <span className="reports-tip" title={dailyTooltip}>
                  <Button
                    appearance="secondary"
                    disabled={dailySelection.length === 0 || isGenerating}
                    onClick={() => void generateReport('dailyPreview', dailySelection)}
                  >
                    {translate('reports_preview_daily')}
                  </Button>
                </span>
                <span className="reports-tip" title={dailyTooltip}>
                  <Button
                    className="reports-primary"
                    appearance="primary"
                    disabled={dailySelection.length === 0 || isGenerating}
                    onClick={() => void generateReport('dailyGenerate', dailySelection)}
                  >
                    {translate('reports_generate_daily')}
                  </Button>
                </span>
                <span className="reports-daily-count">
                  {formatMessage(
                    dailyOccurrences.length === 1
                      ? 'reports_occurrence_count_one'
                      : 'reports_occurrence_count',
                    dailyOccurrences.length,
                  )}
                </span>
              </div>
              <div className="reports-results-wrap">
                <table className="reports-results">
                  <thead>
                    <tr>
                      <th scope="col">
                        <input
                          ref={(element) => {
                            if (element) element.indeterminate = someDailySelected
                          }}
                          type="checkbox"
                          aria-label={translate('reports_select_all')}
                          checked={allDailySelected}
                          disabled={dailyOccurrences.length === 0}
                          onChange={() => {
                            setMessageKey(null)
                            setDailySelection(
                              allDailySelected
                                ? []
                                : dailyOccurrences.map((item) => item.occNo),
                            )
                          }}
                        />
                      </th>
                      <th scope="col">{translate('reports_occ_no')}</th>
                      <th scope="col">{translate('reports_classification')}</th>
                      <th scope="col">{translate('reports_occ_date')}</th>
                      <th scope="col">{translate('reports_accident_type')}</th>
                      <th scope="col">{translate('reports_iic_released_date')}</th>
                      <th scope="col">{translate('reports_report_gen_date')}</th>
                      <th scope="col">{translate('reports_report_gen_by')}</th>
                    </tr>
                  </thead>
                  <tbody>
                    {dailyOccurrences.map((item) => {
                      const checked = dailySelection.some(
                        (occNo) => occNo.toUpperCase() === item.occNo.toUpperCase(),
                      )
                      const accidentType =
                        language === 'fr'
                          ? item.accidentTypeFre || item.accidentTypeEng
                          : item.accidentTypeEng
                      return (
                        <tr key={item.occNo} className={checked ? 'is-selected' : undefined}>
                          <td>
                            <input
                              type="checkbox"
                              aria-label={formatMessage('reports_aria_select', item.occNo)}
                              checked={checked}
                              onChange={() => toggleDailyOccurrence(item.occNo)}
                            />
                          </td>
                          <td>{item.occNo}</td>
                          <td>{item.classDisplay}</td>
                          <td>{formatDate(item.occDate)}</td>
                          <td>{accidentType}</td>
                          <td>{formatDateTime(item.releasedDate)}</td>
                          <td>{formatDateTime(item.dailyReleasedDate)}</td>
                          <td>{item.dailyReleasedBy}</td>
                        </tr>
                      )
                    })}
                  </tbody>
                </table>
              </div>
          </div>
        </>
      ) : (
        <>
          <div className="reports-row">
            <label className="reports-label" htmlFor="occurrence-number">
              {translate('reports_occurrence_number')}
            </label>
            <div className="reports-entry">
              <Input
                id="occurrence-number"
                maxLength={20}
                placeholder={translate('reports_enter_occurrence')}
                value={occurrenceNumber}
                onChange={(_event, data) => setOccurrenceNumber(data.value)}
                onKeyDown={(event) => {
                  if (event.key !== 'Enter') return
                  event.preventDefault()
                  void addOccurrence()
                }}
              />
              <Button appearance="secondary" disabled={isAdding} onClick={() => void addOccurrence()}>
                {translate('reports_add')}
              </Button>
            </div>
          </div>
          <div className="reports-row">
            <span className="reports-label" id="selected-occurrences-label">
              {translate('reports_selected')}
            </span>
            <div className="reports-selected">
              <select
                className="reports-list"
                multiple
                size={8}
                aria-labelledby="selected-occurrences-label"
                value={selectedOccurrences}
                onChange={() => undefined}
              >
                {selectedOccurrences.map((occNo) => (
                  <option key={occNo} value={occNo}>
                    {occNo}
                  </option>
                ))}
              </select>
              <Button
                appearance="secondary"
                disabled={selectedOccurrences.length === 0}
                onClick={() => setIsClearConfirmOpen(true)}
              >
                {translate('reports_clear')}
              </Button>
            </div>
          </div>
          <div className="reports-actions">
            <Button
              className="reports-primary"
              appearance="primary"
              disabled={!canGenerate}
              title={
                hasReportPermission ? undefined : translate('reports_no_permission')
              }
              onClick={() => void generateReport(reportLink[reportType])}
            >
              {translate('reports_generate')}
            </Button>
          </div>
        </>
      )}

      <Dialog
        open={isClearConfirmOpen}
        onOpenChange={(_event, data) => setIsClearConfirmOpen(data.open)}
      >
        <DialogSurface>
          <DialogBody>
            <DialogTitle>{translate('reports_clear_title')}</DialogTitle>
            <DialogContent>{translate('reports_clear_confirm')}</DialogContent>
            <DialogActions>
              <Button
                appearance="primary"
                className="reports-primary"
                onClick={() => {
                  setSelectedOccurrences([])
                  setIsClearConfirmOpen(false)
                }}
              >
                {translate('btn_yes')}
              </Button>
              <Button appearance="secondary" onClick={() => setIsClearConfirmOpen(false)}>
                {translate('btn_no')}
              </Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>

      <Dialog open={isDateMessageOpen} onOpenChange={() => setIsDateMessageOpen(false)}>
        <DialogSurface>
          <DialogBody>
            <DialogTitle>{translate('reports_dates_title')}</DialogTitle>
            <DialogContent>{translate('reports_from_after_to')}</DialogContent>
            <DialogActions>
              <Button
                appearance="primary"
                className="reports-primary"
                onClick={() => setIsDateMessageOpen(false)}
              >
                {translate('btn_ok')}
              </Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </section>
  )
}
