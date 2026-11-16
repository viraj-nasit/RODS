const configuredApiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()
const apiBaseUrl = (configuredApiBaseUrl || '/api').replace(/\/$/, '')

export type PowerBiReportLink =
  | 'publicPreliminary'
  | 'internalOccurrence'
  | 'dailyPreview'
  | 'dailyGenerate'

const powerBiReportUrls: Record<PowerBiReportLink, string> = {
  publicPreliminary: import.meta.env.VITE_BI_PUBLIC_PRELIMINARY_URL ?? '',
  internalOccurrence: import.meta.env.VITE_BI_INTERNAL_OCCURRENCE_URL ?? '',
  dailyPreview: import.meta.env.VITE_BI_DAILY_PREVIEW_URL ?? '',
  dailyGenerate: import.meta.env.VITE_BI_DAILY_GENERATE_URL ?? '',
}

export interface OccurrenceReportRecord {
  occNo: string
  closeoutReportDate: string | null
}

export interface DailyNotificationOccurrence {
  occNo: string
  classDisplay: string
  accidentTypeEng: string
  accidentTypeFre: string
  occDate: string | null
  releasedDate: string | null
  dailyReleasedDate: string | null
  dailyReleasedBy: string
}

const text = (value: unknown) => {
  if (typeof value !== 'string') return null
  const trimmed = value.trim()
  return trimmed || null
}

const readJson = async <T>(path: string, signal?: AbortSignal): Promise<T | null> => {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    headers: { Accept: 'application/json' },
    signal,
  })

  if (response.status === 204 || response.status === 404) return null
  if (!response.ok) throw new Error(`Request failed (${response.status}).`)

  const body = await response.text()
  if (!body) return null
  return JSON.parse(body) as T
}

export const getOccurrenceForReport = async (
  occNo: string,
  signal?: AbortSignal,
): Promise<OccurrenceReportRecord | null> => {
  const occurrence = await readJson<Record<string, unknown>>(
    `/Occurrence/${encodeURIComponent(occNo)}`,
    signal,
  )
  if (!occurrence) return null

  const number = text(occurrence.OccNo ?? occurrence.occNo)
  if (!number) return null

  return {
    occNo: number,
    closeoutReportDate: text(occurrence.CloseoutReportDt ?? occurrence.closeoutReportDt),
  }
}

export const getDailyNotificationOccurrences = async (
  dateFrom: string,
  dateTo: string,
  includePreviouslyReported = false,
  signal?: AbortSignal,
): Promise<DailyNotificationOccurrence[]> => {
  const query = new URLSearchParams()
  if (dateFrom) query.set('dateFrom', dateFrom)
  if (dateTo) query.set('dateTo', dateTo)
  if (includePreviouslyReported) query.set('includePreviouslyReported', 'true')

  const results = await readJson<Record<string, unknown>[]>(
    `/reports/GetDailyNotifOccurrences?${query.toString()}`,
    signal,
  )

  return (results ?? [])
    .map((item) => {
      const occNo = text(item.OccNo ?? item.occNo)
      if (!occNo) return null
      return {
        occNo,
        classDisplay: text(item.ClassDisplay ?? item.classDisplay) ?? '',
        accidentTypeEng: text(item.AccIncTypeEng ?? item.accIncTypeEng) ?? '',
        accidentTypeFre: text(item.AccIncTypeFre ?? item.accIncTypeFre) ?? '',
        occDate: text(item.OccDate ?? item.occDate),
        releasedDate: text(item.ReleasedDate ?? item.releasedDate),
        dailyReleasedDate: text(item.DailyReleasedDate ?? item.dailyReleasedDate),
        dailyReleasedBy: text(item.DailyReleasedBy ?? item.dailyReleasedBy) ?? '',
      }
    })
    .filter((item): item is DailyNotificationOccurrence => item !== null)
}

export const openPowerBiReport = (
  report: PowerBiReportLink,
  occurrenceNumbers: string[],
) => {
  const reportPath = powerBiReportUrls[report]?.trim()
  if (!reportPath) throw new Error('reports_generation_failed')

  const language = document.documentElement.lang === 'fr' ? 'fr-CA' : 'en-CA'
  const separator = reportPath.includes('?') ? '&' : '?'
  const occurrenceQuery = occurrenceNumbers
    .map((occNo) => `rp:OCC_NO=${encodeURIComponent(occNo)}`)
    .join('&')
  const url =
    `${reportPath}${separator}${occurrenceQuery}` +
    `&rp:Language=${language}&rdl:parameterPanel=collapsed`
  window.open(url, '_blank', 'noopener,noreferrer')
}
