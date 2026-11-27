import type { TrackLookup } from './track'
import type { MessageKey } from '../contexts/LanguageContext'

export const geometryLookupNames = ['curvature', 'curvatureDir', 'trackGradient', 'ballastType', 'subgradeType', 'structureType'] as const
export type GeometryLookupName = typeof geometryLookupNames[number]
export type GeometryField = 'CURVATURE_ID' | 'CURVATURE_DIR_ID' | 'TRACK_GRADIENT_ID' | 'CURVATURE_DEGREE' |
  'TRACK_GRADE_PCT' | 'BALLAST_TYPE_ID' | 'SUBGRADE_TYPE_ID' | 'CRIB_DEPTH' | 'SHOULDER_WIDTH' | 'GRADATION_SIZE' | 'STRUCTURE_TYPE_ID'
export type Geometry = { OCC_ID: number; OCC_NO: string } & Record<GeometryField, number | string | null>
export interface GeometryScreen { geometry: Geometry; canWrite: boolean; requiresDatabaseUpdate: boolean }
export interface GeometryFieldDefinition { field: GeometryField; label: MessageKey; lookup?: GeometryLookupName }
export const geometryFields: GeometryFieldDefinition[] = [
  { field: 'CURVATURE_ID', label: 'geometry_alignment', lookup: 'curvature' },
  { field: 'CURVATURE_DIR_ID', label: 'geometry_direction', lookup: 'curvatureDir' },
  { field: 'TRACK_GRADIENT_ID', label: 'geometry_gradient', lookup: 'trackGradient' },
  { field: 'CURVATURE_DEGREE', label: 'geometry_degree' },
  { field: 'TRACK_GRADE_PCT', label: 'geometry_grade' },
  { field: 'BALLAST_TYPE_ID', label: 'geometry_ballast_type', lookup: 'ballastType' },
  { field: 'SUBGRADE_TYPE_ID', label: 'geometry_subgrade', lookup: 'subgradeType' },
  { field: 'CRIB_DEPTH', label: 'geometry_crib' },
  { field: 'SHOULDER_WIDTH', label: 'geometry_shoulder' },
  { field: 'GRADATION_SIZE', label: 'geometry_gradation' },
  { field: 'STRUCTURE_TYPE_ID', label: 'geometry_structure_type', lookup: 'structureType' },
]
const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, name: string) => row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]
const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal,
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body) })
  if (response.status === 403) throw new Error('track_no_access')
  if (response.status === 404) throw new Error('track_not_found')
  if (response.status === 400) {
    const details = await response.json().catch(() => null) as { error?: string } | null
    if (details?.error && ['geometry_database_update_required', 'geometry_invalid_number', 'geometry_out_of_range'].includes(details.error))
      throw new Error(details.error)
  }
  if (!response.ok) throw new Error(method === 'GET' ? 'geometry_load_failed' : 'geometry_save_failed')
  return response.json()
}
const screen = (value: unknown): GeometryScreen => {
  if (!value || typeof value !== 'object') throw new Error('geometry_load_failed')
  const row = value as Record<string, unknown>
  const data = read(row, 'geometry') as Record<string, unknown> | undefined
  if (!data || typeof read(data, 'OCC_ID') !== 'number' || typeof read(data, 'OCC_NO') !== 'string')
    throw new Error('geometry_load_failed')
  const geometry = Object.fromEntries(['OCC_ID', 'OCC_NO', ...geometryFields.map(item => item.field)]
    .map(field => [field, read(data, field) ?? null])) as Geometry
  for (const { field, lookup } of geometryFields) {
    if (!lookup) geometry[field] = read(data, `${field}_VALUE`) as number | null ?? geometry[field]
    if (geometry[field] !== null && typeof geometry[field] !== 'number') throw new Error('geometry_load_failed')
  }
  return { geometry, canWrite: read(row, 'canWrite') === true, requiresDatabaseUpdate: read(row, 'requiresDatabaseUpdate') === true }
}
const path = (userId: string, occNo: string) => `/geometryScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`
export const getGeometryScreen = async (userId: string, occNo: string, signal?: AbortSignal) =>
  screen(await request(path(userId, occNo), 'GET', undefined, signal))
export const saveGeometryScreen = async (userId: string, occNo: string, input: Geometry) => {
  const payload: Record<string, unknown> = { OCC_ID: input.OCC_ID, OCC_NO: input.OCC_NO }
  for (const { field, lookup } of geometryFields) {
    const value = String(input[field] ?? '').trim() === '' ? null : Number(input[field])
    if (lookup) payload[field] = value
    else {
      payload[`${field}_VALUE`] = value
      payload[field] = value === null ? null : field === 'TRACK_GRADE_PCT'
        ? Math.round(value * 10) === value * 10 ? value : null : Number.isInteger(value) ? value : null
    }
  }
  return screen(await request(path(userId, occNo), 'PUT', payload))
}
export const getGeometryLookups = async (signal: AbortSignal): Promise<Record<GeometryLookupName, TrackLookup[]>> => {
  const entries = await Promise.all(geometryLookupNames.map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal) as Record<string, unknown>[]
    return [name, rows.map(row => ({ id: read(row, `${name}Id`) as number, descEng: read(row, 'descEng') as string ?? '',
      descFre: read(row, 'descFre') as string ?? '', status: read(row, 'status') as number }))] as const
  }))
  return Object.fromEntries(entries) as Record<GeometryLookupName, TrackLookup[]>
}
