import type { Language } from '../contexts/LanguageContext'
import {
  getOccurrenceSearchLookup,
  type OccurrenceOverviewRecord,
  type OccurrenceOverviewLookup,
} from './occurrenceSearch'

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')

export interface OccurrenceOverviewLookups {
  className: string
  timezone: string
  occurrenceType: string
  accidentType: string
  activityType: string
  collisionType: string
  subdivisionOwner: string
  subdivisionName: string
  province: string
  station: string
  city: string
  latitude: number | null
  longitude: number | null
  primaryCause: string
}

export interface CauseCode {
  id: number
  parentId: number | null
  english: string
  french: string | null
  code: string | null
}

export interface ContributingCauseChange {
  addCauseCodeId: number | null
  removeCauseCodeId: number | null
}

const overviewPath = (userId: string, occNo: string) =>
  `/Occurrence/Overview/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`

export const getOccurrenceOverviewAccess = async (userId: string, occNo: string, signal: AbortSignal) => {
  const record = await entity(`${overviewPath(userId, occNo)}/access`, signal)
  const canWrite = property(record, 'canWrite')
  const canEditTypes = property(record, 'canEditTypes')
  if (typeof canWrite !== 'boolean' || typeof canEditTypes !== 'boolean') throw new Error('occurrences_load_failed')
  return { canWrite, canEditTypes }
}

export const saveOccurrenceOverview = async (userId: string, occNo: string, input: object, typesOnly = false) => {
  const response = await fetch(`${apiBaseUrl}${overviewPath(userId, occNo)}${typesOnly ? '/types' : ''}`, {
    method: typesOnly ? 'PATCH' : 'PUT',
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  })
  if (response.status === 403) throw new Error('occurrences_no_access')
  if (!response.ok || await response.json() !== true) throw new Error('overview_save_failed')
}

const entity = async (path: string, signal: AbortSignal): Promise<Record<string, unknown>> => {
  const response = await fetch(`${apiBaseUrl}${path}`, { headers: { Accept: 'application/json' }, signal })
  if (!response.ok) throw new Error('occurrences_load_failed')
  const result: unknown = await response.json()
  if (!result || typeof result !== 'object' || Array.isArray(result)) throw new Error('occurrences_load_failed')
  return result as Record<string, unknown>
}

const property = (record: Record<string, unknown>, ...names: string[]) => {
  const normalize = (name: string) => name.replaceAll('_', '').toLowerCase()
  const accepted = names.map(normalize)
  const key = Object.keys(record).find((name) => accepted.includes(normalize(name)))
  if (key !== undefined) return record[key]
  return undefined
}

const optionalNumber = (value: unknown) => {
  if (value == null) return null
  if (typeof value !== 'number' || !Number.isFinite(value)) throw new Error('occurrences_load_failed')
  return value
}

export const getCauseCodes = async (signal: AbortSignal): Promise<CauseCode[]> => {
  const response = await fetch(`${apiBaseUrl}/lookups/causeCode`, { headers: { Accept: 'application/json' }, signal })
  if (!response.ok) throw new Error('occurrences_load_failed')
  const result: unknown = await response.json()
  if (!Array.isArray(result)) throw new Error('occurrences_load_failed')
  return result.map((item: unknown) => {
    if (!item || typeof item !== 'object' || Array.isArray(item)) throw new Error('occurrences_load_failed')
    const row = item as Record<string, unknown>
    const id = optionalNumber(property(row, 'causeCodeId'))
    const parentId = optionalNumber(property(row, 'causeCodeParentId'))
    const english = property(row, 'descEng')
    const french = property(row, 'descFre')
    const code = property(row, 'fraCode')
    if (id == null || typeof english !== 'string' ||
      (french != null && typeof french !== 'string') || (code != null && typeof code !== 'string')) {
      throw new Error('occurrences_load_failed')
    }
    return { id, parentId, english, french: french ?? null, code: code ?? null }
  })
}

export const getContributingCauseIds = async (userId: string, occNo: string, signal: AbortSignal): Promise<number[]> => {
  const response = await fetch(`${apiBaseUrl}${overviewPath(userId, occNo)}/contributing-causes`, {
    headers: { Accept: 'application/json' }, signal,
  })
  if (!response.ok) throw new Error('occurrences_load_failed')
  const result: unknown = await response.json()
  if (!Array.isArray(result) || !result.every(id => typeof id === 'number' && Number.isInteger(id))) {
    throw new Error('occurrences_load_failed')
  }
  return result
}

export const getOccurrenceCityCoordinates = async (id: number, signal: AbortSignal) => {
  const city = await entity(`/Occurrence/GetCityById/${id}`, signal)
  return {
    latitude: optionalNumber(property(city, 'LATITUDE')),
    longitude: optionalNumber(property(city, 'LONGITUDE')),
  }
}

export const getOccurrenceOverviewLookups = async (
  occurrence: OccurrenceOverviewRecord,
  language: Language,
  signal: AbortSignal,
): Promise<OccurrenceOverviewLookups> => {
  const fields = occurrence.fields
  const label = async (lookup: OccurrenceOverviewLookup, id: number | null) => {
    if (id == null) return ''
    const options = await getOccurrenceSearchLookup(lookup, language, signal)
    const selected = options.find((option) => option.id === id)
    if (!selected) throw new Error('occurrences_load_failed')
    return selected.label
  }
  const cityPromise = fields.cityTownId == null ? Promise.resolve(null) : entity(
    `/Occurrence/GetCityById/${fields.cityTownId}`, signal,
  )
  const causePromise = fields.primeRwyCauseCodeId == null ? Promise.resolve(null) : entity(
    `/Occurrence/GetCauseByCauseCode/${fields.primeRwyCauseCodeId}`, signal,
  )
  const [className, timezone, occurrenceType, accidentType, activityType, collisionType,
    subdivisionOwner, subdivisionName, province, station, cause, city] = await Promise.all([
    label('class', fields.classId), label('timezone', fields.timezoneId),
    label('occType', fields.occTypeId), label('accIncType', fields.accIncTypeId),
    label('activityType', fields.activityTypeId), label('collisionType', fields.collisionTypeId),
    label('subdOwner', fields.subdOwnerId), label('subdName', fields.subdNameId),
    label('province', fields.provinceId), label('station', fields.placeId), causePromise, cityPromise,
  ])
  const cityName = city && property(city, 'CITY_TOWN_NAME', 'cityTownName', 'CityTownName')
  if (cityName != null && typeof cityName !== 'string') throw new Error('occurrences_load_failed')
  const causeCode = cause && property(cause, 'FRA_CODE', 'fraCode', 'FraCode')
  const causeDescription = cause && (language === 'fr'
    ? property(cause, 'DESC_FRE', 'descFre', 'DescFre') || property(cause, 'DESC_ENG', 'descEng', 'DescEng')
    : property(cause, 'DESC_ENG', 'descEng', 'DescEng'))
  if (cause && ((causeCode != null && typeof causeCode !== 'string') || typeof causeDescription !== 'string')) {
    throw new Error('occurrences_load_failed')
  }
  return {
    className, timezone, occurrenceType, accidentType, activityType, collisionType,
    subdivisionOwner, subdivisionName, province, station,
    city: typeof cityName === 'string' ? cityName : '',
    latitude: city ? optionalNumber(property(city, 'LATITUDE', 'latitude', 'Latitude')) : 0,
    longitude: city ? optionalNumber(property(city, 'LONGITUDE', 'longitude', 'Longitude')) : 0,
    primaryCause: cause ? [causeCode, causeDescription].filter(Boolean).join(' - ') : '',
  }
}
