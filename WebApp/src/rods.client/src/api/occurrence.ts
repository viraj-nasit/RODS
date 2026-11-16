import type { CurrentUser } from '../contexts/CurrentUserContext'

const configuredApiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()
const apiBaseUrl = (configuredApiBaseUrl || '/api').replace(/\/$/, '')

export interface OccurrenceSearchResult {
  occNo: string
  occDate: string | null
  accidentType: string | null
  summary: string | null
}

interface OccurrenceResponse {
  OccNo?: string
  occNo?: string
  OccDt?: string | null
  occDt?: string | null
  InitialSummary?: string | null
  initialSummary?: string | null
  CurrentSummary?: string | null
  currentSummary?: string | null
  DailyReleasedDt?: string | null
  dailyReleasedDt?: string | null
}

interface MyOccurrenceResponse {
  OccNo?: string
  occNo?: string
  AccIncTypeEng?: string | null
  accIncTypeEng?: string | null
  AccIncTypeFre?: string | null
  accIncTypeFre?: string | null
  OccDate?: string | null
  occDate?: string | null
}

const requestJson = async <T>(path: string, signal?: AbortSignal): Promise<T | null> => {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    headers: { Accept: 'application/json' },
    signal,
  })

  if (response.status === 204 || response.status === 404) return null
  if (!response.ok) {
    throw new Error(`msg_request_failed|${response.status}`)
  }

  const body = await response.text()
  if (!body) return null
  return JSON.parse(body) as T
}

const text = (value: string | null | undefined) => value?.trim() || null

const toPattern = (criteria: string) => {
  const wildcard =
    criteria.includes('*') || criteria.includes('%') ? criteria : `${criteria}%`
  const expression = wildcard
    .replaceAll('*', '%')
    .split('%')
    .map((part) => part.replace(/[.*+?^${}()|[\]\\]/g, '\\$&'))
    .join('.*')
  return new RegExp(`^${expression}$`, 'i')
}

const toSearchResult = (
  occurrence: OccurrenceResponse,
  language: 'en' | 'fr',
): OccurrenceSearchResult | null => {
  const occNo = text(occurrence.OccNo ?? occurrence.occNo)
  if (!occNo) return null
  return {
    occNo,
    occDate: text(occurrence.OccDt ?? occurrence.occDt),
    accidentType: null,
    summary:
      language === 'fr'
        ? text(occurrence.CurrentSummary ?? occurrence.currentSummary) ??
          text(occurrence.InitialSummary ?? occurrence.initialSummary)
        : text(occurrence.InitialSummary ?? occurrence.initialSummary) ??
          text(occurrence.CurrentSummary ?? occurrence.currentSummary),
  }
}

const toListResult = (
  occurrence: MyOccurrenceResponse,
  language: 'en' | 'fr',
): OccurrenceSearchResult | null => {
  const occNo = text(occurrence.OccNo ?? occurrence.occNo)
  if (!occNo) return null
  const english = text(occurrence.AccIncTypeEng ?? occurrence.accIncTypeEng)
  const french = text(occurrence.AccIncTypeFre ?? occurrence.accIncTypeFre)
  return {
    occNo,
    occDate: text(occurrence.OccDate ?? occurrence.occDate),
    accidentType: language === 'fr' ? french ?? english : english ?? french,
    summary: null,
  }
}

export const getOccurrence = (occNo: string, signal?: AbortSignal) =>
  requestJson<OccurrenceResponse>(
    `/Occurrence/${encodeURIComponent(occNo)}`,
    signal,
  )

export const getMyOccurrences = (
  userId: string,
  isAdmin: boolean,
  signal?: AbortSignal,
) =>
  requestJson<MyOccurrenceResponse[]>(
    `/Occurrence/GetMyOccurrences/${encodeURIComponent(userId)}/${isAdmin}`,
    signal,
  )

export const searchOccurrences = async (
  criteria: string,
  user: CurrentUser | null,
  language: 'en' | 'fr',
  signal?: AbortSignal,
): Promise<OccurrenceSearchResult[]> => {
  const pattern = toPattern(criteria)
  const hasWildcard = criteria.includes('*') || criteria.includes('%')
  const isAdmin = Boolean(user?.rodsUserClassString?.toUpperCase().includes('ADMIN'))

  const [exactResult, listResult] = await Promise.allSettled([
    hasWildcard ? Promise.resolve(null) : getOccurrence(criteria, signal),
    user ? getMyOccurrences(user.userId, isAdmin, signal) : Promise.resolve([]),
  ])

  if (exactResult.status === 'rejected' && listResult.status === 'rejected') {
    throw exactResult.reason instanceof Error
      ? exactResult.reason
      : new Error('msg_quick_search_failed')
  }

  const matches = new Map<string, OccurrenceSearchResult>()
  const listed = listResult.status === 'fulfilled' ? listResult.value ?? [] : []
  for (const item of listed) {
    const result = toListResult(item, language)
    if (result && pattern.test(result.occNo)) matches.set(result.occNo, result)
  }

  const exact = exactResult.status === 'fulfilled' ? exactResult.value : null
  if (exact) {
    const result = toSearchResult(exact, language)
    const existing = result ? matches.get(result.occNo) : undefined
    if (result && pattern.test(result.occNo)) {
      matches.set(result.occNo, {
        occNo: result.occNo,
        occDate: result.occDate ?? existing?.occDate ?? null,
        accidentType: existing?.accidentType ?? result.accidentType,
        summary: result.summary ?? existing?.summary ?? null,
      })
    }
  }

  return [...matches.values()]
}
