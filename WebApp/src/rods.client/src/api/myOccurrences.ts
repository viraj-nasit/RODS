const configuredApiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()
const apiBaseUrl = (configuredApiBaseUrl || '/api').replace(/\/$/, '')

export type MyOccurrence = {
  occNo: string
  accIncTypeEng: string | null
  accIncTypeFre: string | null
  occDate: string
  releasedDate: string | null
}

export type OccurrenceSortColumn = 'occNo' | 'type' | 'occDate' | 'releasedDate'

export interface MyOccurrencesPageResult {
  items: MyOccurrence[]
  totalItems: number
}

export const getMyOccurrencesPage = async (
  cassIndividualId: number,
  isAdmin: boolean,
  page: number,
  pageSize: number,
  sortBy: OccurrenceSortColumn,
  sortDirection: 'ascending' | 'descending',
  language: 'en' | 'fr',
  signal: AbortSignal,
): Promise<MyOccurrencesPageResult> => {
  const query = new URLSearchParams({
    page: String(page),
    pageSize: String(pageSize),
    sortBy,
    sortDirection,
    language,
  })
  const response = await fetch(
    `${apiBaseUrl}/Occurrence/GetMyOccurrencesPaged/${cassIndividualId}/${isAdmin}?${query}`,
    { headers: { Accept: 'application/json' }, signal },
  )
  if (!response.ok) throw new Error(`Request failed (${response.status}).`)

  const data: unknown = await response.json()
  if (!data || typeof data !== 'object') throw new Error('Invalid occurrences response.')
  const result = data as Record<string, unknown>
  const items = result.items ?? result.Items
  const totalItems = result.totalItems ?? result.TotalItems
  if (!Array.isArray(items) || typeof totalItems !== 'number' ||
      !Number.isSafeInteger(totalItems) || totalItems < 0 ||
      items.length > pageSize || items.length > totalItems) {
    throw new Error('Invalid occurrences response.')
  }

  const occurrences = items.map((value: unknown) => {
    if (!value || typeof value !== 'object') throw new Error('Invalid occurrence.')
    const item = value as Record<string, unknown>
    const occNo = item.occNo ?? item.OccNo
    const accIncTypeEng = item.accIncTypeEng ?? item.AccIncTypeEng
    const accIncTypeFre = item.accIncTypeFre ?? item.AccIncTypeFre
    const occDate = item.occDate ?? item.OccDate
    const releasedDate = item.releasedDate ?? item.ReleasedDate
    if (
      typeof occNo !== 'string' || !occNo.trim() ||
      typeof occDate !== 'string' ||
      (accIncTypeEng != null && typeof accIncTypeEng !== 'string') ||
      (accIncTypeFre != null && typeof accIncTypeFre !== 'string') ||
      (releasedDate != null && typeof releasedDate !== 'string')
    ) throw new Error('Invalid occurrence.')

    return {
      occNo,
      accIncTypeEng: accIncTypeEng ?? null,
      accIncTypeFre: accIncTypeFre ?? null,
      occDate,
      releasedDate: releasedDate ?? null,
    }
  })
  return { items: occurrences, totalItems }
}
