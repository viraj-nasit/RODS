import type { Train } from './train'
import type { TrackLookup } from './track'
import { isMessageKey, type MessageKey } from '../contexts/LanguageContext'

export const signalLookupNames = ['signalType', 'signalApplication', 'waysideInstallType'] as const
export type SignalLookupName = typeof signalLookupNames[number]
export type SignalField = 'SIGNAL_NO' | 'SIGNAL_TYPE_ID' | 'SIGNAL_APPLICATION_ID' | 'SIGNAL_WORK_IND' | 'SIGNAL_OBSTRUCT_IND'
export type WaysideField = 'WAYSIDE_INSTALL_TYPE_ID' | 'WAYSIDE_WORK_IND' | 'WAYSIDE_LINKED_IND' | 'WAYSIDE_SIGNAL_MILES' | 'WAYSIDE_READINGS'
export interface SignalIdentity { OCC_ID: number; OCC_NO: string; TRAIN_SEQ: number }
export type Signal = SignalIdentity & Record<SignalField, string | number | null>
export type Wayside = SignalIdentity & { WAYSIDE_EQUIPMENT_SEQ: number } & Record<WaysideField, string | number | null> & Record<string, unknown>
export interface SignalTrain { train: Pick<Train, 'TRAIN_SEQ' | 'TRAIN_NO_NAME'>; signal: Signal; waysides: Wayside[] }
export interface SignalsScreen { occId: number; occNo: string; canWrite: boolean; savedTrainSeq: number | null; requiresDatabaseUpdate: boolean; trains: SignalTrain[] }
export interface SignalDefinition { field: SignalField; label: MessageKey; lookup?: SignalLookupName }
export const signalFields: SignalDefinition[] = [
  { field: 'SIGNAL_NO', label: 'signals_number' },
  { field: 'SIGNAL_TYPE_ID', label: 'signals_type', lookup: 'signalType' },
  { field: 'SIGNAL_APPLICATION_ID', label: 'signals_application', lookup: 'signalApplication' },
  { field: 'SIGNAL_WORK_IND', label: 'signals_working' },
  { field: 'SIGNAL_OBSTRUCT_IND', label: 'signals_obstructed' },
]
export const waysideFields: { field: WaysideField; label: MessageKey }[] = [
  { field: 'WAYSIDE_INSTALL_TYPE_ID', label: 'signals_installation_type' },
  { field: 'WAYSIDE_WORK_IND', label: 'signals_wayside_working' },
  { field: 'WAYSIDE_LINKED_IND', label: 'signals_linked' },
  { field: 'WAYSIDE_SIGNAL_MILES', label: 'signals_mileage' },
  { field: 'WAYSIDE_READINGS', label: 'signals_readings' },
]
export const blankWayside = (signal: Signal): Wayside => ({ OCC_ID: signal.OCC_ID, OCC_NO: signal.OCC_NO, TRAIN_SEQ: signal.TRAIN_SEQ,
  WAYSIDE_EQUIPMENT_SEQ: 0, WAYSIDE_INSTALL_TYPE_ID: null, WAYSIDE_WORK_IND: null, WAYSIDE_LINKED_IND: null, WAYSIDE_SIGNAL_MILES: null, WAYSIDE_READINGS: null })
const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, key: string) => row[Object.keys(row).find(name => name.toLowerCase() === key.toLowerCase()) ?? key]
const object = (value: unknown): Record<string, unknown> => {
  if (!value || typeof value !== 'object' || Array.isArray(value)) throw new Error('signals_load_failed')
  return value as Record<string, unknown>
}
const scalar = (row: Record<string, unknown>, field: string) => {
  const value = read(row, field) ?? null
  if (value !== null && typeof value !== 'number' && typeof value !== 'string') throw new Error('signals_load_failed')
  return value as string | number | null
}
const screen = (value: unknown): SignalsScreen => {
  const row = object(value), occId = read(row, 'occId'), occNo = read(row, 'occNo'), items = read(row, 'trains')
  if (typeof occId !== 'number' || typeof occNo !== 'string' || !Array.isArray(items)) throw new Error('signals_load_failed')
  return { occId, occNo, canWrite: read(row, 'canWrite') === true, savedTrainSeq: read(row, 'savedTrainSeq') as number | null ?? null,
    requiresDatabaseUpdate: read(row, 'requiresDatabaseUpdate') === true, trains: items.map(value => {
      const item = object(value), train = object(read(item, 'train')), signalRow = object(read(item, 'signal')), rows = read(item, 'waysides')
      const sequence = read(train, 'TRAIN_SEQ'), name = read(train, 'TRAIN_NO_NAME')
      if (typeof sequence !== 'number' || typeof name !== 'string' || !Array.isArray(rows)) throw new Error('signals_load_failed')
      const identity = { OCC_ID: occId, OCC_NO: occNo, TRAIN_SEQ: sequence }
      const signal = { ...identity, ...Object.fromEntries(signalFields.map(({ field }) => [field, scalar(signalRow, field)])) } as Signal
      const waysides = rows.map(value => {
        const row = object(value), waysideSequence = read(row, 'WAYSIDE_EQUIPMENT_SEQ')
        if (typeof waysideSequence !== 'number') throw new Error('signals_load_failed')
        return { ...identity, WAYSIDE_EQUIPMENT_SEQ: waysideSequence, ...Object.fromEntries(waysideFields.map(({ field }) => [field, scalar(row, field)])) } as Wayside
      })
      return { train: { TRAIN_SEQ: sequence, TRAIN_NO_NAME: name }, signal, waysides }
    }) }
}
const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal, headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) }, body: body === undefined ? undefined : JSON.stringify(body) })
  if (response.status === 403) throw new Error('train_no_access')
  if (response.status === 404) throw new Error('train_not_found')
  if (response.status === 400) {
    const details = await response.json().catch(() => null) as { error?: string } | null
    if (details?.error && isMessageKey(details.error)) throw new Error(details.error)
  }
  if (!response.ok) throw new Error(method === 'GET' ? 'signals_load_failed' : 'signals_save_failed')
  return response.json()
}
const path = (user: string, occurrence: string) => `/trainSignalsScreen/${encodeURIComponent(user)}/${encodeURIComponent(occurrence)}`
export const getSignalsScreen = async (user: string, occurrence: string, signal?: AbortSignal) => screen(await request(path(user, occurrence), 'GET', undefined, signal))
export const saveSignalsScreen = async (user: string, occurrence: string, signal: Signal, wayside?: Wayside, waysideAction?: 'insert' | 'update' | 'delete') => {
  const signalPayload = { ...signal }
  for (const { field } of signalFields) signalPayload[field] = field === 'SIGNAL_NO' ? String(signal[field] ?? '').trim() ? String(signal[field]) : null
    : String(signal[field] ?? '').trim() === '' ? null : Number(signal[field])
  const waysidePayload = wayside ? { ...wayside } : null
  if (waysidePayload) for (const { field } of waysideFields) waysidePayload[field] = String(waysidePayload[field] ?? '').trim() === '' ? null : Number(waysidePayload[field])
  return screen(await request(path(user, occurrence), 'PUT', { signal: signalPayload, wayside: waysidePayload, waysideAction: waysideAction ?? null }))
}
export const getSignalLookups = async (signal: AbortSignal): Promise<Record<SignalLookupName, TrackLookup[]>> => {
  const entries = await Promise.all(signalLookupNames.map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal)
    if (!Array.isArray(rows)) throw new Error('signals_load_failed')
    return [name, rows.map(value => { const row = object(value); return { id: read(row, `${name}Id`) as number,
      descEng: String(read(row, 'descEng') ?? ''), descFre: String(read(row, 'descFre') ?? ''), status: read(row, 'status') as number } })] as const
  }))
  return Object.fromEntries(entries) as Record<SignalLookupName, TrackLookup[]>
}
