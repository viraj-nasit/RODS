import type { TrackLookup } from './track'
import { isMessageKey, type MessageKey } from '../contexts/LanguageContext'

export const crossingLookupNames = ['xingType', 'xingImpactType', 'xingLocation', 'hwySignType', 'xingSightline', 'xingRoadApproach'] as const
export type CrossingLookupName = typeof crossingLookupNames[number]
export type CrossingField = 'noTracks' | 'xingTypeId' | 'xingImpactTypeId' | 'xingLocationId' | 'hwySignTypeId' |
  'noXingTrainsDaily' | 'noXingVehicleDaily' | 'noXingSwitchMovementsDaily' | 'xingAngle' | 'xingRoadSpeed' |
  'xingSightlineId' | 'xingGradientPct' | 'xingRoadApproachId' | 'antiWhistlingInd' | 'sidewalkCrossingInd' | 'flagmanInPositionInd'
export type CrossingLocationField = 'xingTcNo' | 'street' | 'xingSubdName' | 'xingSubdMileage' | 'xingSpurName' | 'xingSpurMileage'
export type Crossing = { occId: number; occNo: string } & Record<CrossingField | CrossingLocationField, number | string | null>
export interface CrossingScreen { crossing: Crossing; canWrite: boolean; requiredFields: string[]; occurrenceSubdivisionId: number | null;
  occurrenceSubdivisionName: string | null; occurrenceSubdivisionNameFre: string | null; occurrenceMileage: number | null }
export interface CrossingFieldDefinition { field: CrossingField; label: MessageKey; lookup?: CrossingLookupName; min?: number; max?: number; indicator?: boolean }
export const crossingFields: CrossingFieldDefinition[] = [
  { field: 'noTracks', label: 'crossing_tracks', min: 1, max: 10 },
  { field: 'xingTypeId', label: 'crossing_type', lookup: 'xingType' },
  { field: 'xingImpactTypeId', label: 'crossing_impact', lookup: 'xingImpactType' },
  { field: 'xingLocationId', label: 'crossing_location', lookup: 'xingLocation' },
  { field: 'hwySignTypeId', label: 'crossing_highway_sign', lookup: 'hwySignType' },
  { field: 'noXingTrainsDaily', label: 'crossing_trains_daily', min: 0, max: 999 },
  { field: 'noXingVehicleDaily', label: 'crossing_vehicles_daily', min: 0, max: 9999 },
  { field: 'noXingSwitchMovementsDaily', label: 'crossing_switch_daily', min: 0, max: 9999 },
  { field: 'xingAngle', label: 'crossing_angle', min: 0, max: 180 },
  { field: 'xingRoadSpeed', label: 'crossing_road_speed', min: 0, max: 999 },
  { field: 'xingSightlineId', label: 'crossing_sightlines', lookup: 'xingSightline' },
  { field: 'xingGradientPct', label: 'crossing_gradient', min: 0, max: 99 },
  { field: 'xingRoadApproachId', label: 'crossing_road_approach', lookup: 'xingRoadApproach' },
  { field: 'antiWhistlingInd', label: 'crossing_anti_whistling', indicator: true },
  { field: 'sidewalkCrossingInd', label: 'crossing_sidewalk', indicator: true },
  { field: 'flagmanInPositionInd', label: 'crossing_flagman', indicator: true },
]
export const crossingLocationFields: { field: CrossingLocationField; label: MessageKey }[] = [
  { field: 'street', label: 'crossing_street' }, { field: 'xingSubdName', label: 'crossing_subdivision' },
  { field: 'xingSpurName', label: 'crossing_spur' }, { field: 'xingTcNo', label: 'crossing_tc_number' },
  { field: 'xingSubdMileage', label: 'crossing_subdivision_mileage' }, { field: 'xingSpurMileage', label: 'crossing_spur_mileage' },
]
export interface CrossingLocation extends Record<string, unknown> {
  tcXingNo: string; streetName: string | null; tcSubdName: string; subdMileage: number; spurName: string | null;
  spurMileage: number | null; roadSpeed: number | null; noOfTrainsDaily: number | null;
  noOfVehiclesDaily: number | null; noOfSwitchMovementsDaily: number | null
}
export interface CrossingSearch { mode: 'occurrence' | 'tc'; subdivisionId: number | null; allMileage: boolean; page: number; pageSize: number }
export interface CrossingLookupPage { items: CrossingLocation[]; totalCount: number }
const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, name: string) => row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]
const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal, headers: { Accept: 'application/json',
    ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) }, body: body === undefined ? undefined : JSON.stringify(body) })
  if (response.status === 403) throw new Error('track_no_access')
  if (response.status === 404) throw new Error('track_not_found')
  if (response.status === 400) {
    const details = await response.json().catch(() => null) as { error?: string } | null
    if (details?.error?.startsWith('crossing_') && isMessageKey(details.error)) throw new Error(details.error)
  }
  if (!response.ok) throw new Error(method === 'GET' ? 'crossing_load_failed' : 'crossing_save_failed')
  return response.json()
}
const entity = (value: unknown): Record<string, unknown> => {
  if (!value || typeof value !== 'object' || Array.isArray(value)) throw new Error('crossing_load_failed')
  return value as Record<string, unknown>
}
const screen = (value: unknown): CrossingScreen => {
  const row = entity(value), data = entity(read(row, 'crossing'))
  const occId = read(data, 'occId'), occNo = read(data, 'occNo')
  if (typeof occId !== 'number' || typeof occNo !== 'string') throw new Error('crossing_load_failed')
  const crossing = { occId, occNo } as Crossing
  for (const { field } of [...crossingFields, ...crossingLocationFields]) {
    const next = read(data, field) ?? null
    if (next !== null && typeof next !== 'number' && typeof next !== 'string') throw new Error('crossing_load_failed')
    crossing[field] = next
  }
  const requiredFields = read(row, 'requiredFields')
  return { crossing, canWrite: read(row, 'canWrite') === true,
    requiredFields: Array.isArray(requiredFields) ? requiredFields.filter((field): field is string => typeof field === 'string') : [],
    occurrenceSubdivisionId: read(row, 'occurrenceSubdivisionId') as number | null ?? null,
    occurrenceSubdivisionName: read(row, 'occurrenceSubdivisionName') as string | null ?? null,
    occurrenceSubdivisionNameFre: read(row, 'occurrenceSubdivisionNameFre') as string | null ?? null,
    occurrenceMileage: read(row, 'occurrenceMileage') as number | null ?? null }
}
const path = (userId: string, occNo: string) => `/crossingScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`
export const getCrossingScreen = async (userId: string, occNo: string, signal?: AbortSignal) =>
  screen(await request(path(userId, occNo), 'GET', undefined, signal))
export const saveCrossingScreen = async (userId: string, occNo: string, input: Crossing) => {
  const payload = { ...input }
  for (const { field } of crossingFields) payload[field] = String(input[field] ?? '').trim() === '' ? null : Number(input[field])
  return screen(await request(path(userId, occNo), 'PUT', payload))
}
const lookupRows = (value: unknown, name: string): TrackLookup[] => {
  if (!Array.isArray(value)) throw new Error('crossing_load_failed')
  return value.map(item => { const row = entity(item); return { id: read(row, `${name}Id`) as number,
    descEng: read(row, 'descEng') as string ?? '', descFre: read(row, 'descFre') as string ?? '', status: read(row, 'status') as number } })
}
export const getCrossingLookups = async (signal: AbortSignal): Promise<Record<CrossingLookupName, TrackLookup[]>> => {
  const entries = await Promise.all(crossingLookupNames.map(async name =>
    [name, lookupRows(await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal), name)] as const))
  return Object.fromEntries(entries) as Record<CrossingLookupName, TrackLookup[]>
}
// Loaded only when opening the lookup; both language labels share one reference request.
let subdivisions: { expires: number; promise: Promise<TrackLookup[]> } | null = null
export const getCrossingSubdivisions = (): Promise<TrackLookup[]> => {
  if (!subdivisions || subdivisions.expires <= Date.now()) {
    const current = { expires: Date.now() + 5 * 60 * 1000, promise: Promise.resolve([] as TrackLookup[]) }
    current.promise = request('/lookups/subdName?lang=en&filter=ActiveOnly', 'GET', undefined, AbortSignal.timeout(15000))
      .then(rows => lookupRows(rows, 'subdName')).catch(error => { if (subdivisions === current) subdivisions = null; throw error })
    subdivisions = current
  }
  return subdivisions.promise
}
export const findCrossings = async (userId: string, occNo: string, query: CrossingSearch, signal: AbortSignal): Promise<CrossingLookupPage> => {
  const params = new URLSearchParams({ mode: query.mode, allMileage: String(query.allMileage), page: String(query.page), pageSize: String(query.pageSize) })
  if (query.subdivisionId !== null) params.set('subdivisionId', String(query.subdivisionId))
  const row = entity(await request(`${path(userId, occNo)}/locations?${params}`, 'GET', undefined, signal))
  const rows = read(row, 'items'), totalCount = read(row, 'totalCount')
  if (!Array.isArray(rows) || typeof totalCount !== 'number' || !Number.isSafeInteger(totalCount) || totalCount < 0 || rows.length > query.pageSize)
    throw new Error('crossing_load_failed')
  return { totalCount, items: rows.map(item => {
    const data = entity(item), result: Record<string, unknown> = {}
    for (const field of ['tcXingNo', 'streetName', 'tcSubdName', 'subdMileage', 'spurName', 'spurMileage',
      'roadSpeed', 'noOfTrainsDaily', 'noOfVehiclesDaily', 'noOfSwitchMovementsDaily']) result[field] = read(data, field) ?? null
    if (typeof result.tcXingNo !== 'string' || typeof result.tcSubdName !== 'string' || typeof result.subdMileage !== 'number')
      throw new Error('crossing_load_failed')
    return result as CrossingLocation
  }) }
}
