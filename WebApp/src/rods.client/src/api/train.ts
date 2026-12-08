import type { TrackLookup } from './track'
import { isMessageKey, type MessageKey } from '../contexts/LanguageContext'

export const trainLookupNames = ['trainType', 'trainOperator', 'direction', 'motivePowerControl', 'trainControl',
  'ditchlight', 'headlight', 'tibs', 'sbuType'] as const
export type TrainLookupName = typeof trainLookupNames[number] | 'station'
export type TrainAttribute = 'TRAIN_NO_NAME' | 'TRAIN_TYPE_ID' | 'TRAIN_OPERATOR_ID' | 'TIMETABLE_DIR_ID' |
  'NO_CARS' | 'NO_LOCOMOTIVES' | 'LEAD_LOCOMOTIVE_NO' | 'NO_LOADED_CARS' | 'NO_EMPTY_CARS' | 'NO_DG_CARS' |
  'TRAIN_LENGTH_FT' | 'TRAIN_TONNAGE' | 'CABOOSE_PRESENT_IND' | 'DITCHLIGHT_ID' | 'HEADLIGHT_ID' |
  'TIBS_ID' | 'SBU_TYPE_ID' | 'DERAIL_1ST_POSITION' | 'TRAIN_ORIGIN_ID' | 'TRAIN_DESTINATION_ID'
export const operationAttributes = ['MaxSubdSpeed', 'ApproxTrainSpeed', 'MotivePowerControlId', 'TrainControlId',
  'Tso', 'EquipmentRestriction', 'Pso', 'Dgs', 'SignalInd', 'MiscInd', 'MainTrackAuthorizationId', 'MovementControlTypeId',
  'EventRecorderInd', 'RecorderWorkInd', 'RecorderDownloadedInd', 'CommunicationRecordedInd', 'WhistleSoundedInd', 'CrewOriginId', 'CrewDestinationId'] as const
export type OperationAttribute = typeof operationAttributes[number]
export type TrainField = TrainAttribute | OperationAttribute
export type Train = { OCC_ID: number; OCC_NO: string; TRAIN_SEQ: number } & Record<TrainAttribute, string | number | null>
export type TrainOperation = { occId: number; occNo: string; trainSeq: number } & Record<OperationAttribute, number | string | null>
export interface TrainMandatoryRule { conditionId: number; webControlId: string; messageEng: string; messageFre: string }
export interface TrainDetails { train: Train; operation: TrainOperation; hasRollingStock: boolean; mandatoryRules: TrainMandatoryRule[] }
export interface TrainScreen { occId: number; occNo: string; canWrite: boolean; savedTrainSeq: number | null; trains: TrainDetails[]; crewMandatoryRules: TrainMandatoryRule[] }
export interface TrainFieldDefinition {
  field: TrainField; label: MessageKey; operation?: boolean; lookup?: TrainLookupName; max?: number; maxLength?: number; groupThousands?: boolean
}
export const trainFields: TrainFieldDefinition[] = [
  { field: 'TRAIN_NO_NAME', label: 'train_name', maxLength: 30 },
  { field: 'TRAIN_TYPE_ID', label: 'train_type', lookup: 'trainType' },
  { field: 'TRAIN_OPERATOR_ID', label: 'train_operator', lookup: 'trainOperator' },
  { field: 'TIMETABLE_DIR_ID', label: 'train_timetable_direction', lookup: 'direction' },
  { field: 'MotivePowerControlId', label: 'train_motive_power', lookup: 'motivePowerControl', operation: true },
  { field: 'MaxSubdSpeed', label: 'train_max_speed', max: 999, maxLength: 3, operation: true },
  { field: 'ApproxTrainSpeed', label: 'train_approx_speed', max: 999, maxLength: 3, operation: true },
  { field: 'TrainControlId', label: 'train_control', lookup: 'trainControl', operation: true },
  { field: 'NO_CARS', label: 'train_cars', max: 999, maxLength: 3 },
  { field: 'NO_LOCOMOTIVES', label: 'train_locomotives', max: 99, maxLength: 2 },
  { field: 'LEAD_LOCOMOTIVE_NO', label: 'train_lead', maxLength: 11 },
  { field: 'NO_LOADED_CARS', label: 'train_loaded', max: 999, maxLength: 3 },
  { field: 'NO_EMPTY_CARS', label: 'train_empty', max: 999, maxLength: 3 },
  { field: 'NO_DG_CARS', label: 'train_dg', max: 999, maxLength: 3 },
  { field: 'TRAIN_TONNAGE', label: 'train_tonnage', max: 99999, maxLength: 6, groupThousands: true },
  { field: 'TRAIN_LENGTH_FT', label: 'train_length', max: 99999, maxLength: 6, groupThousands: true },
  { field: 'CABOOSE_PRESENT_IND', label: 'train_caboose_present' },
  { field: 'DITCHLIGHT_ID', label: 'train_ditch_lights', lookup: 'ditchlight' },
  { field: 'HEADLIGHT_ID', label: 'train_headlight', lookup: 'headlight' },
  { field: 'TIBS_ID', label: 'train_tibs', lookup: 'tibs' },
  { field: 'SBU_TYPE_ID', label: 'train_sbu', lookup: 'sbuType' },
  { field: 'DERAIL_1ST_POSITION', label: 'train_first_derailed', max: 999, maxLength: 3 },
  { field: 'TRAIN_ORIGIN_ID', label: 'train_origin', lookup: 'station' },
  { field: 'TRAIN_DESTINATION_ID', label: 'train_destination', lookup: 'station' },
]
export const trainFieldValue = (details: TrainDetails | null, definition: TrainFieldDefinition) =>
  (definition.operation ? details?.operation[definition.field as OperationAttribute] : details?.train[definition.field as TrainAttribute]) ?? null
export const blankTrain = (occId: number, occNo: string): TrainDetails => ({
  train: { ...Object.fromEntries(trainFields.filter(f => !f.operation).map(({ field }) => [field, null])),
    OCC_ID: occId, OCC_NO: occNo, TRAIN_SEQ: 0, TRAIN_NO_NAME: '' } as Train,
  operation: { ...Object.fromEntries(operationAttributes.map(field => [field, null])), occId, occNo, trainSeq: 0 } as TrainOperation,
  hasRollingStock: false,
  mandatoryRules: [],
})
const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, name: string) => row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]
const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal,
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body) })
  if (response.status === 403) throw new Error('train_no_access')
  if (response.status === 404) throw new Error('train_not_found')
  if (response.status === 400) {
    const details = await response.json().catch(() => null) as { error?: string } | null
    if (details?.error?.startsWith('train_') && isMessageKey(details.error)) throw new Error(details.error)
  }
  if (!response.ok) throw new Error(method === 'GET' ? 'train_load_failed' : 'train_save_failed')
  return response.json()
}
const screen = (value: unknown): TrainScreen => {
  if (!value || typeof value !== 'object') throw new Error('train_load_failed')
  const row = value as Record<string, unknown>
  const occId = read(row, 'occId'), occNo = read(row, 'occNo'), rows = read(row, 'trains')
  if (typeof occId !== 'number' || typeof occNo !== 'string' || !Array.isArray(rows)) throw new Error('train_load_failed')
  const trains: TrainDetails[] = rows.map((item: unknown) => {
    if (!item || typeof item !== 'object') throw new Error('train_load_failed')
    const details = item as Record<string, unknown>
    const train = read(details, 'train') as Record<string, unknown>
    const operation = read(details, 'operation') as Record<string, unknown>
    if (!train || !operation || typeof read(train, 'TRAIN_SEQ') !== 'number' || typeof read(train, 'TRAIN_NO_NAME') !== 'string')
      throw new Error('train_load_failed')
    const result = blankTrain(occId, occNo)
    result.train.TRAIN_SEQ = read(train, 'TRAIN_SEQ') as number
    result.operation.trainSeq = result.train.TRAIN_SEQ
    result.hasRollingStock = read(details, 'hasRollingStock') === true
    const mandatoryRules = read(details, 'mandatoryRules')
    if (Array.isArray(mandatoryRules)) result.mandatoryRules = mandatoryRules.map((item: unknown) => {
      if (!item || typeof item !== 'object') throw new Error('train_load_failed')
      const rule = item as Record<string, unknown>
      const conditionId = read(rule, 'conditionId'), webControlId = read(rule, 'webControlId')
      if (typeof conditionId !== 'number' || typeof webControlId !== 'string') throw new Error('train_load_failed')
      return { conditionId, webControlId, messageEng: String(read(rule, 'messageEng') ?? ''), messageFre: String(read(rule, 'messageFre') ?? '') }
    })
    for (const definition of trainFields) {
      const fieldValue = read(definition.operation ? operation : train, definition.field) ?? null
      if (fieldValue !== null && typeof fieldValue !== 'number' && typeof fieldValue !== 'string') throw new Error('train_load_failed')
      if (definition.operation) result.operation[definition.field as OperationAttribute] = fieldValue as number | string | null
      else result.train[definition.field as TrainAttribute] = fieldValue as number | string | null
    }
    for (const field of operationAttributes) {
      const value = read(operation, field) ?? null
      if (value !== null && typeof value !== 'number' && typeof value !== 'string') throw new Error('train_load_failed')
      result.operation[field] = value
    }
    return result
  })
  const crewRules = read(row, 'crewMandatoryRules')
  if (!Array.isArray(crewRules)) throw new Error('train_load_failed')
  const crewMandatoryRules: TrainMandatoryRule[] = crewRules.map((item: unknown) => {
    if (!item || typeof item !== 'object') throw new Error('train_load_failed')
    const rule = item as Record<string, unknown>
    const conditionId = read(rule, 'conditionId'), webControlId = read(rule, 'webControlId')
    const messageEng = read(rule, 'messageEng'), messageFre = read(rule, 'messageFre')
    if (typeof conditionId !== 'number' || typeof webControlId !== 'string' ||
        typeof messageEng !== 'string' || typeof messageFre !== 'string') throw new Error('train_load_failed')
    return { conditionId, webControlId, messageEng, messageFre }
  })
  return { occId, occNo, trains, crewMandatoryRules, canWrite: read(row, 'canWrite') === true, savedTrainSeq: read(row, 'savedTrainSeq') as number | null ?? null }
}
const path = (userId: string, occNo: string) => `/trainScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`
export const getTrainScreen = async (userId: string, occNo: string, signal?: AbortSignal) =>
  screen(await request(path(userId, occNo), 'GET', undefined, signal))
export const saveTrainScreen = async (userId: string, occNo: string, details: TrainDetails) => {
  const payload = structuredClone(details)
  for (const definition of trainFields) {
    const value = trainFieldValue(details, definition)
    const text = String(value ?? '').trim()
    const normalized = definition.lookup || definition.max !== undefined || definition.field === 'CABOOSE_PRESENT_IND'
      ? text === '' ? null : Number(text) : text || null
    if (definition.operation) payload.operation[definition.field as OperationAttribute] = normalized
    else payload.train[definition.field as TrainAttribute] = normalized
  }
  return screen(await request(path(userId, occNo), 'PUT', payload))
}
export const removeTrain = async (userId: string, occNo: string, sequence: number) =>
  screen(await request(`${path(userId, occNo)}/${sequence}`, 'DELETE'))
export const saveTrainOperationScreen = async (userId: string, occNo: string, operation: TrainOperation) => {
  const payload = { ...operation }
  for (const field of operationAttributes) payload[field] = String(operation[field] ?? '').trim() === '' ? null : Number(operation[field])
  return screen(await request(`/trainOperationScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`, 'PUT', payload))
}
const loadTrainLookups = async <T extends string>(names: readonly T[], signal: AbortSignal): Promise<Record<T, TrackLookup[]>> => {
  const entries = await Promise.all(names.map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal) as Record<string, unknown>[]
    return [name, rows.map(row => ({ id: read(row, `${name}Id`) as number, descEng: read(row, 'descEng') as string ?? '',
      descFre: read(row, 'descFre') as string ?? '', status: read(row, 'status') as number }))] as const
  }))
  return Object.fromEntries(entries) as Record<T, TrackLookup[]>
}
export const getTrainLookups = (signal: AbortSignal) => loadTrainLookups(trainLookupNames, signal)
export const trainOperationLookupNames = ['mainTrackAuthorization', 'movementControlType'] as const
export const getTrainOperationLookups = (signal: AbortSignal) => loadTrainLookups(trainOperationLookupNames, signal)
