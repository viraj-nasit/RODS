import type { TrackLookup } from './track'

export const railLookupNames = ['railType', 'railInstalled', 'railManufacturer', 'metallurgy'] as const
export type RailLookupName = typeof railLookupNames[number]
export type RailNumberField = 'RAIL_WT' | 'RAIL_INSTALL_TEMP_C' | 'RAIL_THERM_TEMP' | 'FLANGE_WEAR_MM' | 'HEAD_WEAR_MM' | 'OLD_BREAK_PCT'
export type RailLookupField = 'RAIL_TYPE_ID' | 'RAIL_INSTALLED_ID' | 'RAIL_MANUFACTURER_ID' | 'METALLURGY_ID'
export type RailChoiceField = 'RAIL_DESTRESSED_IND' | 'RAIL_THERM_ADJ_IND' | 'INTERNAL_RAIL_DEFECTS_IND' | 'DEFECTS_KNOWN_IND'
export type RailDateField = 'RAIL_INSTALLED_DT' | 'RAIL_MANUFACTURED_DT' | 'DEFECTS_KNOWN_DT'
export type RailField = RailNumberField | RailLookupField | RailChoiceField | RailDateField
export interface RailRecord {
  OCC_ID: number
  OCC_NO: string
  RAIL_WT: string
  RAIL_TYPE_ID: number | null
  RAIL_INSTALLED_ID: number | null
  RAIL_INSTALLED_DT: string | null
  RAIL_MANUFACTURER_ID: number | null
  RAIL_MANUFACTURED_DT: string | null
  METALLURGY_ID: number | null
  RAIL_INSTALL_TEMP_C: string
  RAIL_DESTRESSED_IND: number | null
  RAIL_THERM_ADJ_IND: number | null
  RAIL_THERM_TEMP: string
  FLANGE_WEAR_MM: string
  HEAD_WEAR_MM: string
  OLD_BREAK_PCT: string
  INTERNAL_RAIL_DEFECTS_IND: number | null
  DEFECTS_KNOWN_IND: number | null
  DEFECTS_KNOWN_DT: string | null
}

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, name: string) =>
  row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]
const text = (value: unknown) => value === null || value === undefined || value === '' ? '' : String(value)
const numberOrNull = (value: unknown) => typeof value === 'number' ? value : null
const dateOrNull = (value: unknown) => typeof value === 'string' && value ? value.slice(0, 10) : null

const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal,
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body) })
  if (response.status === 404) throw new Error('rail_not_found')
  if (!response.ok) throw new Error(method === 'GET' ? 'rail_load_failed' : 'rail_save_failed')
  const payload = await response.text()
  if (!payload) return null
  try { return JSON.parse(payload) } catch { return payload }
}

export const getRail = async (occId: number, occNo: string, signal?: AbortSignal): Promise<RailRecord> => {
  const value = await request(`/tracks/rail/${occId}`, 'GET', undefined, signal)
  const row = value && typeof value === 'object' ? value as Record<string, unknown> : {}
  return {
    OCC_ID: occId,
    OCC_NO: occNo,
    RAIL_WT: text(read(row, 'RAIL_WT')),
    RAIL_TYPE_ID: numberOrNull(read(row, 'RAIL_TYPE_ID')),
    RAIL_INSTALLED_ID: numberOrNull(read(row, 'RAIL_INSTALLED_ID')),
    RAIL_INSTALLED_DT: dateOrNull(read(row, 'RAIL_INSTALLED_DT')),
    RAIL_MANUFACTURER_ID: numberOrNull(read(row, 'RAIL_MANUFACTURER_ID')),
    RAIL_MANUFACTURED_DT: dateOrNull(read(row, 'RAIL_MANUFACTURED_DT')),
    METALLURGY_ID: numberOrNull(read(row, 'METALLURGY_ID')),
    RAIL_INSTALL_TEMP_C: text(read(row, 'RAIL_INSTALL_TEMP_C')),
    RAIL_DESTRESSED_IND: numberOrNull(read(row, 'RAIL_DESTRESSED_IND')),
    RAIL_THERM_ADJ_IND: numberOrNull(read(row, 'RAIL_THERM_ADJ_IND')),
    RAIL_THERM_TEMP: text(read(row, 'RAIL_THERM_TEMP')),
    FLANGE_WEAR_MM: text(read(row, 'FLANGE_WEAR_MM')),
    HEAD_WEAR_MM: text(read(row, 'HEAD_WEAR_MM')),
    OLD_BREAK_PCT: text(read(row, 'OLD_BREAK_PCT')),
    INTERNAL_RAIL_DEFECTS_IND: numberOrNull(read(row, 'INTERNAL_RAIL_DEFECTS_IND')),
    DEFECTS_KNOWN_IND: numberOrNull(read(row, 'DEFECTS_KNOWN_IND')),
    DEFECTS_KNOWN_DT: dateOrNull(read(row, 'DEFECTS_KNOWN_DT')),
  }
}

const storedNumber = (value: string) => {
  const trimmed = value.trim()
  if (!/^-?\d+$/.test(trimmed)) return null
  return Number(trimmed)
}
export const saveRail = async (rail: RailRecord, lastUpdateUser: string, signal?: AbortSignal) => {
  const saved = await request('/tracks/rail', 'PATCH', {
    OCC_ID: rail.OCC_ID,
    OCC_NO: rail.OCC_NO,
    RAIL_WT: storedNumber(rail.RAIL_WT),
    RAIL_TYPE_ID: rail.RAIL_TYPE_ID,
    RAIL_INSTALLED_ID: rail.RAIL_INSTALLED_ID,
    RAIL_INSTALLED_DT: rail.RAIL_INSTALLED_DT,
    RAIL_MANUFACTURER_ID: rail.RAIL_MANUFACTURER_ID,
    RAIL_MANUFACTURED_DT: rail.RAIL_MANUFACTURED_DT,
    METALLURGY_ID: rail.METALLURGY_ID,
    RAIL_INSTALL_TEMP_C: storedNumber(rail.RAIL_INSTALL_TEMP_C),
    RAIL_DESTRESSED_IND: rail.RAIL_DESTRESSED_IND,
    RAIL_THERM_ADJ_IND: rail.RAIL_THERM_ADJ_IND,
    RAIL_THERM_TEMP: storedNumber(rail.RAIL_THERM_TEMP),
    FLANGE_WEAR_MM: storedNumber(rail.FLANGE_WEAR_MM),
    HEAD_WEAR_MM: storedNumber(rail.HEAD_WEAR_MM),
    OLD_BREAK_PCT: storedNumber(rail.OLD_BREAK_PCT),
    INTERNAL_RAIL_DEFECTS_IND: rail.INTERNAL_RAIL_DEFECTS_IND,
    DEFECTS_KNOWN_IND: rail.DEFECTS_KNOWN_IND,
    DEFECTS_KNOWN_DT: rail.DEFECTS_KNOWN_DT,
    LAST_UPDATE_USER: lastUpdateUser,
    LAST_UPDATE_DT: new Date().toISOString(),
  }, signal)
  if (saved !== true && String(saved).trim().toLowerCase() !== 'true') throw new Error('rail_save_failed')
}

export const getRailLookups = async (signal: AbortSignal): Promise<Record<RailLookupName, TrackLookup[]>> => {
  const entries = await Promise.all(railLookupNames.map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal) as Record<string, unknown>[]
    return [name, rows.map(row => ({ id: read(row, `${name}Id`) as number, descEng: read(row, 'descEng') as string ?? '',
      descFre: read(row, 'descFre') as string ?? '', status: read(row, 'status') as number }))] as const
  }))
  return Object.fromEntries(entries) as Record<RailLookupName, TrackLookup[]>
}
