import type { TrackLookup } from './track'
import type { MessageKey } from '../contexts/LanguageContext'

export const tieLookupNames = ['tiePlateType', 'trackFastenerType', 'tieMaterialType', 'turnoutSwitchType',
  'switchDir', 'frogType', 'turnoutDir', 'switchPosition'] as const
export type TieLookupName = typeof tieLookupNames[number]
export type TieField = 'TIE_PLATE_TYPE_ID' | 'TRACK_FASTENER_TYPE_ID' | 'TIE_MATERIAL_TYPE_ID' |
  'TIE_PLATE_SIZE' | 'NO_FASTENERS_PER_TIE' | 'TIE_SIZE_IN' | 'NO_TIES_PER_100FT' | 'TURNOUT_NO' |
  'RAIL_WT' | 'TURNOUT_SWITCH_TYPE_ID' | 'SWITCH_DIR_ID' | 'FROG_TYPE_ID' | 'GUARD_RAIL_GAUGE' |
  'TURNOUT_DIR_ID' | 'TURNOUT_INSTALL_DT' | 'SWITCH_POSITION_ID'
export type TiePlate = { OCC_ID: number; OCC_NO: string } & Record<TieField, number | string | null>
export interface TiePlateScreen { tiePlate: TiePlate; occDt: string; canWrite: boolean; requiresDatabaseUpdate: boolean }
export interface TieFieldDefinition {
  field: TieField; label: MessageKey; lookup?: TieLookupName; min?: number; max?: number;
  integer?: boolean; optional?: boolean; maxLength?: number
}
export const tieFields: TieFieldDefinition[] = [
  { field: 'TIE_PLATE_TYPE_ID', label: 'tie_plate_type', lookup: 'tiePlateType' },
  { field: 'TRACK_FASTENER_TYPE_ID', label: 'tie_fastener_type', lookup: 'trackFastenerType' },
  { field: 'TIE_MATERIAL_TYPE_ID', label: 'tie_material_type', lookup: 'tieMaterialType' },
  { field: 'TIE_PLATE_SIZE', label: 'tie_plate_size', min: 0, max: 24, optional: true },
  { field: 'NO_FASTENERS_PER_TIE', label: 'tie_fastener_count', min: 1, max: 12, integer: true },
  { field: 'TIE_SIZE_IN', label: 'tie_size', maxLength: 9 },
  { field: 'NO_TIES_PER_100FT', label: 'tie_count', min: 1, max: 100, integer: true },
  { field: 'TURNOUT_NO', label: 'tie_turnout_number', maxLength: 20 },
  { field: 'RAIL_WT', label: 'tie_rail_weight', min: 60, max: 160 },
  { field: 'TURNOUT_SWITCH_TYPE_ID', label: 'tie_switch_type', lookup: 'turnoutSwitchType' },
  { field: 'SWITCH_DIR_ID', label: 'tie_train_direction', lookup: 'switchDir' },
  { field: 'FROG_TYPE_ID', label: 'tie_frog_type', lookup: 'frogType' },
  { field: 'GUARD_RAIL_GAUGE', label: 'tie_guard_gauge', min: 40, max: 70, optional: true },
  { field: 'TURNOUT_DIR_ID', label: 'tie_turnout_direction', lookup: 'turnoutDir' },
  { field: 'TURNOUT_INSTALL_DT', label: 'tie_installation_date' },
  { field: 'SWITCH_POSITION_ID', label: 'tie_switch_position', lookup: 'switchPosition' },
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
    if (details?.error === 'tie_database_update_required' || details?.error === 'tie_date_after_occurrence') throw new Error(details.error)
  }
  if (!response.ok) throw new Error(method === 'GET' ? 'tie_load_failed' : 'tie_save_failed')
  return response.json()
}
const screen = (value: unknown): TiePlateScreen => {
  const row = value as Record<string, unknown>
  const data = read(row, 'tiePlate') as Record<string, unknown>
  const occDt = read(row, 'occDt')
  if (typeof occDt !== 'string' || !/^\d{4}-\d{2}-\d{2}/.test(occDt)) throw new Error('tie_load_failed')
  const tiePlate = Object.fromEntries(['OCC_ID', 'OCC_NO', ...tieFields.map(item => item.field)]
    .map(field => [field, read(data, field) ?? null])) as TiePlate
  // Keep the existing DTO's integer contract; nullable values carry the new formats.
  for (const field of ['TIE_PLATE_SIZE', 'GUARD_RAIL_GAUGE', 'RAIL_WT'] as const)
    tiePlate[field] = read(data, `${field}_VALUE`) as number | null ?? tiePlate[field]
  tiePlate.TURNOUT_NO = read(data, 'TURNOUT_NO_TEXT') as string | null ?? tiePlate.TURNOUT_NO?.toString() ?? null
  const size = String(tiePlate.TIE_SIZE_IN ?? '')
  if (/^\d{7}$/.test(size)) tiePlate.TIE_SIZE_IN = `${Number(size.slice(0, 2))}x${Number(size.slice(2, 4))}x${Number(size.slice(4))}`
  return { canWrite: read(row, 'canWrite') === true, requiresDatabaseUpdate: read(row, 'requiresDatabaseUpdate') === true, tiePlate, occDt }
}
const path = (userId: string, occNo: string) => `/tiePlateScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`
export const getTiePlateScreen = async (userId: string, occNo: string, signal?: AbortSignal) =>
  screen(await request(path(userId, occNo), 'GET', undefined, signal))
export const saveTiePlateScreen = async (userId: string, occNo: string, input: TiePlate) => {
  const legacyInteger = (value: number | string | null) => value !== null && Number.isInteger(Number(value)) &&
    Number(value) >= -2147483648 && Number(value) <= 2147483647 ? Number(value) : null
  const payload = { ...input, TIE_PLATE_SIZE: legacyInteger(input.TIE_PLATE_SIZE),
    GUARD_RAIL_GAUGE: legacyInteger(input.GUARD_RAIL_GAUGE), RAIL_WT: legacyInteger(input.RAIL_WT),
    TURNOUT_NO: /^\d+$/.test(String(input.TURNOUT_NO ?? '')) ? legacyInteger(input.TURNOUT_NO) : null,
    TIE_PLATE_SIZE_VALUE: input.TIE_PLATE_SIZE, GUARD_RAIL_GAUGE_VALUE: input.GUARD_RAIL_GAUGE,
    RAIL_WT_VALUE: input.RAIL_WT, TURNOUT_NO_TEXT: input.TURNOUT_NO }
  return screen(await request(path(userId, occNo), 'PUT', payload))
}
export const getTiePlateLookups = async (signal: AbortSignal): Promise<Record<TieLookupName, TrackLookup[]>> => {
  const entries = await Promise.all(tieLookupNames.map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal) as Record<string, unknown>[]
    return [name, rows.map(row => ({ id: read(row, `${name}Id`) as number, descEng: read(row, 'descEng') as string ?? '',
      descFre: read(row, 'descFre') as string ?? '', status: read(row, 'status') as number }))] as const
  }))
  return Object.fromEntries(entries) as Record<TieLookupName, TrackLookup[]>
}
