import type { TrackLookup } from './track'
import { isMessageKey, type MessageKey } from '../contexts/LanguageContext'

export type AwdNumericField = 'awdTypeId' | 'awdWorkInd' | 'awdAlignmentInd' | 'awdTimeOkInd' | 'awdFeatureId' | 'awdDesignSpeed'
export type AwdField = AwdNumericField | 'awdTestDt'
export type Awd = { occId: number; occNo: string; awdTestDt: string | null } & Record<AwdNumericField, number | string | null>
export interface AwdScreen { awd: Awd; occDt: string; canWrite: boolean; awdTypeRequired: boolean }
export type AwdLookupName = 'awdType' | 'awdFeature'
export interface AwdFieldDefinition { field: AwdField; label: MessageKey; lookup?: AwdLookupName; indicator?: boolean }
export const awdFields: AwdFieldDefinition[] = [
  { field: 'awdTypeId', label: 'awd_type', lookup: 'awdType' },
  { field: 'awdWorkInd', label: 'awd_working', indicator: true },
  { field: 'awdAlignmentInd', label: 'awd_alignment', indicator: true },
  { field: 'awdTimeOkInd', label: 'awd_warning_time', indicator: true },
  { field: 'awdFeatureId', label: 'awd_features', lookup: 'awdFeature' },
  { field: 'awdDesignSpeed', label: 'awd_design_speed' },
  { field: 'awdTestDt', label: 'awd_test_date' },
]
const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, name: string) => row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]
const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal, headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) }, body: body === undefined ? undefined : JSON.stringify(body) })
  if (response.status === 403) throw new Error('track_no_access')
  if (response.status === 404) throw new Error('track_not_found')
  if (response.status === 400) {
    const details = await response.json().catch(() => null) as { error?: string } | null
    if (details?.error && isMessageKey(details.error)) throw new Error(details.error)
  }
  if (!response.ok) throw new Error(method === 'GET' ? 'awd_load_failed' : 'awd_save_failed')
  return response.json()
}
const screen = (value: unknown): AwdScreen => {
  if (!value || typeof value !== 'object') throw new Error('awd_load_failed')
  const row = value as Record<string, unknown>, data = read(row, 'awd') as Record<string, unknown> | null
  if (!data || typeof data !== 'object' || typeof read(data, 'occId') !== 'number' || typeof read(data, 'occNo') !== 'string' || typeof read(row, 'occDt') !== 'string') throw new Error('awd_load_failed')
  const awd = { occId: read(data, 'occId'), occNo: read(data, 'occNo') } as Awd
  for (const { field } of awdFields) {
    const next = read(data, field) ?? null
    if (next !== null && (field === 'awdTestDt' ? typeof next !== 'string' : typeof next !== 'number' && typeof next !== 'string')) throw new Error('awd_load_failed')
    if (field === 'awdTestDt') awd.awdTestDt = typeof next === 'string' ? next.slice(0, 10) : null
    else awd[field] = next as number | string | null
  }
  return { awd, occDt: read(row, 'occDt') as string, canWrite: read(row, 'canWrite') === true, awdTypeRequired: read(row, 'awdTypeRequired') === true }
}
const path = (userId: string, occNo: string) => `/awdScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`
export const getAwdScreen = async (userId: string, occNo: string, signal?: AbortSignal) => screen(await request(path(userId, occNo), 'GET', undefined, signal))
export const saveAwdScreen = async (userId: string, occNo: string, awd: Awd) => {
  const payload = { ...awd }
  for (const { field } of awdFields) if (field !== 'awdTestDt') payload[field] = String(awd[field] ?? '').trim() === '' ? null : Number(awd[field])
  return screen(await request(path(userId, occNo), 'PUT', payload))
}
export const getAwdLookups = async (signal: AbortSignal): Promise<Record<AwdLookupName, TrackLookup[]>> => {
  const entries = await Promise.all((['awdType', 'awdFeature'] as const).map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal)
    if (!Array.isArray(rows)) throw new Error('awd_load_failed')
    return [name, rows.map(row => ({ id: read(row, `${name}Id`) as number, descEng: read(row, 'descEng') as string ?? '', descFre: read(row, 'descFre') as string ?? '', status: read(row, 'status') as number }))] as const
  }))
  return Object.fromEntries(entries) as Record<AwdLookupName, TrackLookup[]>
}
