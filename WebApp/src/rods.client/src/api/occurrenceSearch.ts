import type { Language } from '../contexts/LanguageContext'

// Matches the existing TSB.RODS.Data.OccurrenceSearch model. Dates remain date-only.
export interface OccurrenceSearchCriteria {
  OCC_NO?: string
  OCC_DT?: string
  DT_FROM?: string
  DT_TO?: string
  CLASS_ID?: number
  OCC_TYPE_ID?: number
  ACC_INC_TYPE_ID?: number
  SUBD_OWNER_ID?: number
  SUBD_NAME_ID?: number
  SUBD_MILEAGE?: number
  PROVINCE_ID?: number
  CITY_TOWN_ID?: number
}

export type SearchOccurrencesHandler = (
  criteria: OccurrenceSearchCriteria,
  signal: AbortSignal,
) => Promise<void>

export interface SearchLookupOption {
  id: number
  label: string
  parentId?: number
  status?: number
}

export type SearchLookup =
  | 'class'
  | 'occType'
  | 'accIncType'
  | 'subdOwner'
  | 'subdName'
  | 'province'
  | 'cityTown'

export type OccurrenceOverviewLookup = SearchLookup | 'activityType' | 'collisionType' | 'station' | 'timezone'

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')

export interface OccurrenceRow {
  occNo: string
  occDate: string | null
  releasedDate: string | null
  accIncTypeEng: string
  accIncTypeFre: string
  occClassEng: string
  occClassFre: string
  provinceEng: string
  provinceFre: string
}

export interface OccurrencePage {
  items: OccurrenceRow[]
  totalCount: number
}

export interface OccurrenceQuery {
  page: number
  pageSize: number
  sortBy: 'occNo' | 'occDate' | 'releasedDate' | 'accIncType' | 'occClass' | 'province'
  descending: boolean
}

export const defaultOccurrenceQuery: OccurrenceQuery = {
  page: 1, pageSize: 10, sortBy: 'occDate', descending: true,
}

const read = (record: Record<string, unknown>, name: string) =>
  record[name] ?? record[name[0].toUpperCase() + name.slice(1)]

const requestOccurrences = async (
  path: string, signal: AbortSignal, criteria?: OccurrenceSearchCriteria,
): Promise<Record<string, unknown>> => {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    method: criteria === undefined ? 'GET' : 'POST',
    headers: { Accept: 'application/json', ...(criteria === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: criteria === undefined ? undefined : JSON.stringify(criteria),
    signal,
  })
  if (response.status === 403) throw new Error('occurrences_no_access')
  if (response.status === 404) throw new Error('occurrences_not_found')
  if (!response.ok) throw new Error('occurrences_load_failed')
  return await response.json() as Record<string, unknown>
}

export const getOccurrencesPage = async (
  userId: string, query: OccurrenceQuery, language: Language, signal: AbortSignal,
  criteria: OccurrenceSearchCriteria,
): Promise<OccurrencePage> => {
  const parameters = new URLSearchParams({
    page: String(query.page), pageSize: String(query.pageSize), sortBy: query.sortBy,
    descending: String(query.descending), language,
  })
  const result = await requestOccurrences(
    `/Occurrence/Search/${encodeURIComponent(userId)}?${parameters}`,
    signal, criteria,
  )
  const rows = read(result, 'items') as Record<string, unknown>[]
  return {
    items: rows.map((row) => ({
      occNo: read(row, 'occNo') as string,
      occDate: read(row, 'occDate') as string | null,
      releasedDate: read(row, 'releasedDate') as string | null,
      accIncTypeEng: read(row, 'accIncTypeEng') as string ?? '',
      accIncTypeFre: read(row, 'accIncTypeFre') as string ?? '',
      occClassEng: read(row, 'occClassEng') as string ?? '',
      occClassFre: read(row, 'occClassFre') as string ?? '',
      provinceEng: read(row, 'provinceEng') as string ?? '',
      provinceFre: read(row, 'provinceFre') as string ?? '',
    })),
    totalCount: read(result, 'totalCount') as number,
  }
}

export interface OccurrenceRecord {
  occId: number
  occNo: string
  occDt: string
  releaseDt: string | null
  initialSummary: string | null
  currentSummary: string | null
}

export interface OccurrenceOverviewRecord extends OccurrenceRecord {
  fields: Record<OccurrenceOverviewNumberField, number | null>
  spurName: string | null
}

export const occurrenceOverviewNumberFields = [
  'classId', 'occTime', 'timezoneId', 'occTypeId', 'accIncTypeId', 'activityTypeId',
  'collisionTypeId', 'noTrainInvolved', 'subdOwnerId', 'subdNameId', 'subdMileage',
  'spurMileage', 'provinceId', 'placeId', 'cityTownId', 'primeRwyCauseCodeId',
  'fraReportableInd', 'collisionRiskInd', 'afterDerailInd', 'fireInd', 'explosionInd',
  'evacuationInd', 'fuelLostInd', 'injuriesInd', 'dgReleasedNotFromDgCarsInd',
  'runawayRollingStockInd', 'wlDerailInd', 'wlSecurementInd', 'wlSwitchingWithoutAirInd',
  'wlLossOfControlInd', 'totRsInvolved', 'dgCarsInvolvedInd', 'totDgCarsInvolved',
  'dgReleasedCarInd', 'totDgReleasedCar', 'derailedRsInd', 'totDerailedRs',
] as const
export type OccurrenceOverviewNumberField = typeof occurrenceOverviewNumberFields[number]

export interface OccurrenceStatusDates {
  releaseDt: string | null
  closeoutIicDt: string | null
}

export interface OccurrenceLastUpdate {
  screenName: string
  lastUpdateDate: string | null
  lastUpdateUser: string | null
  timeZone: string
}

const dateValue = (record: Record<string, unknown>, name: string) => {
  const value = read(record, name)
  return typeof value === 'string' && value ? value : null
}

// Closeout IIC is the date RODS treats as closed.
export const getOccurrenceStatusDates = async (
  occurrenceNumber: string,
  signal: AbortSignal,
): Promise<OccurrenceStatusDates | null> => {
  const response = await fetch(
    `${apiBaseUrl}/Occurrence/${encodeURIComponent(occurrenceNumber)}`,
    { headers: { Accept: 'application/json' }, signal },
  )
  if (!response.ok) return null
  const record = await response.json() as Record<string, unknown>
  return {
    releaseDt: dateValue(record, 'releaseDt'),
    closeoutIicDt: dateValue(record, 'closeoutIicDt'),
  }
}

export const openOccurrence = async (
  userId: string, occurrenceNumber: string, signal: AbortSignal,
): Promise<OccurrenceRecord> => {
  const result = await requestOccurrences(
    `/Occurrence/Open/${encodeURIComponent(userId)}/${encodeURIComponent(occurrenceNumber)}`, signal,
  )
  return {
    occId: read(result, 'occId') as number,
    occNo: read(result, 'occNo') as string,
    occDt: read(result, 'occDt') as string,
    releaseDt: read(result, 'releaseDt') as string | null,
    initialSummary: read(result, 'initialSummary') as string | null,
    currentSummary: read(result, 'currentSummary') as string | null,
  }
}

export const openOccurrenceOverview = async (
  userId: string, occurrenceNumber: string, signal: AbortSignal,
): Promise<OccurrenceOverviewRecord> => {
  const result = await requestOccurrences(
    `/Occurrence/Open/${encodeURIComponent(userId)}/${encodeURIComponent(occurrenceNumber)}`, signal,
  )
  const fields = {} as Record<OccurrenceOverviewNumberField, number | null>
  for (const name of occurrenceOverviewNumberFields) {
    const value = read(result, name)
    if (value != null && (typeof value !== 'number' || !Number.isFinite(value))) {
      throw new Error('occurrences_load_failed')
    }
    fields[name] = value ?? null
  }
  const occId = read(result, 'occId')
  const occNo = read(result, 'occNo')
  const occDt = read(result, 'occDt')
  const spurName = read(result, 'spurName')
  if (typeof occId !== 'number' || typeof occNo !== 'string' || typeof occDt !== 'string' ||
      (spurName != null && typeof spurName !== 'string')) throw new Error('occurrences_load_failed')
  return {
    occId,
    occNo,
    occDt,
    releaseDt: read(result, 'releaseDt') as string | null,
    initialSummary: read(result, 'initialSummary') as string | null,
    currentSummary: read(result, 'currentSummary') as string | null,
    fields,
    spurName: spurName ?? null,
  }
}

export const getOccurrenceLastUpdates = async (
  userId: string, occurrenceNumber: string, language: Language, signal: AbortSignal,
): Promise<OccurrenceLastUpdate[]> => {
  const response = await fetch(
    `${apiBaseUrl}/Occurrence/LastUpdate/${encodeURIComponent(userId)}/${encodeURIComponent(occurrenceNumber)}?language=${language}`,
    { headers: { Accept: 'application/json' }, signal },
  )
  if (response.status === 403) throw new Error('occurrences_no_access')
  if (response.status === 404) throw new Error('occurrences_not_found')
  if (!response.ok) throw new Error('occurrences_load_failed')
  const records: unknown = await response.json()
  if (!Array.isArray(records)) throw new Error('last_update_load_failed')
  return records.map((item: unknown) => {
    if (!item || typeof item !== 'object' || Array.isArray(item)) throw new Error('last_update_load_failed')
    const record = item as Record<string, unknown>
    const screenName = read(record, 'screenName')
    const lastUpdateDate = read(record, 'lastUpdateDate') ?? null
    const lastUpdateUser = read(record, 'lastUpdateUser') ?? null
    const timeZone = read(record, 'timeZone')
    if (typeof screenName !== 'string' || typeof timeZone !== 'string' ||
        (lastUpdateUser !== null && typeof lastUpdateUser !== 'string') ||
        (lastUpdateDate !== null && (typeof lastUpdateDate !== 'string' ||
          !/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}/.test(lastUpdateDate)))) {
      throw new Error('last_update_load_failed')
    }
    return { screenName, lastUpdateDate, lastUpdateUser, timeZone }
  })
}

export const getOccurrenceSearchLookup = async (
  lookup: OccurrenceOverviewLookup,
  language: Language,
  signal: AbortSignal,
  occurrenceTypeId?: number,
): Promise<SearchLookupOption[]> => {
  const query = new URLSearchParams({ lang: language, filter: 'All' })
  const path = lookup === 'accIncType' && occurrenceTypeId !== undefined
    ? `/Occurrence/GetAccIncByOccType/${occurrenceTypeId}` : `/lookups/${lookup}`
  const response = await fetch(`${apiBaseUrl}${path}?${query}`, {
    headers: { Accept: 'application/json' },
    signal,
  })
  if (!response.ok) throw new Error(`Unable to load ${lookup} (${response.status}).`)
  const records = await response.json() as Record<string, unknown>[]

  return records.map((record) => {
    const read = (name: string) => record[name] ?? record[name[0].toUpperCase() + name.slice(1)]
    const id = read(`${lookup}Id`)
    const label = lookup === 'cityTown'
      ? read('cityTownName')
      : (language === 'fr' ? read('descFre') || read('descEng') : read('descEng'))
    const parentId = lookup === 'subdName'
      ? read('subdOwnerId')
      : lookup === 'cityTown' || lookup === 'station' ? read('provinceId') : undefined
    const status = read('status')
    if (typeof id !== 'number' || typeof label !== 'string') {
      throw new Error(`Invalid ${lookup} lookup response.`)
    }
    return { id, label, parentId: typeof parentId === 'number' ? parentId : undefined,
      status: typeof status === 'number' ? status : undefined }
  })
}
