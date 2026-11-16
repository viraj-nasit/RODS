import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { getOccurrence } from '../api/occurrence'
import { useLanguage } from '../contexts/LanguageContext'

const formatDate = (value: string | null | undefined) =>
  value ? value.slice(0, 10) : ''

export const OccurrencePage = () => {
  const { occNo = '' } = useParams()
  const occurrenceNumber = decodeURIComponent(occNo)
  const [summary, setSummary] = useState<string | null>(null)
  const [occDate, setOccDate] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)
  const { translate, translateMessage } = useLanguage()

  useEffect(() => {
    if (!occurrenceNumber) return

    const controller = new AbortController()
    setSummary(null)
    setOccDate(null)
    setError(null)

    getOccurrence(occurrenceNumber, controller.signal)
      .then((occurrence) => {
        if (!occurrence) {
          setError('msg_occurrence_not_found')
          return
        }
        setOccDate(occurrence.OccDt ?? occurrence.occDt ?? null)
        setSummary(
          occurrence.CurrentSummary ??
            occurrence.currentSummary ??
            occurrence.InitialSummary ??
            occurrence.initialSummary ??
            null,
        )
      })
      .catch((reason: unknown) => {
        if (reason instanceof DOMException && reason.name === 'AbortError') return
        setError(
          reason instanceof Error
            ? reason.message
            : 'msg_occurrence_load_failed',
        )
      })

    return () => controller.abort()
  }, [occurrenceNumber])

  return (
    <section className="occurrence-page" aria-label={translate('lbl_view_occurrence')}>
      <h1>{translate('lbl_view_occurrence')}</h1>
      <p>{occurrenceNumber}</p>
      {occDate ? <p>{formatDate(occDate)}</p> : null}
      {summary ? <p>{summary}</p> : null}
      {error ? <p role="status">{translateMessage(error)}</p> : null}
    </section>
  )
}
