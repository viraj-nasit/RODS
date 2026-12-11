import { isMessageKey, type MessageKey } from '../contexts/LanguageContext'

export interface Equipment {
  OCC_ID: number
  TRAIN_SEQ: number
  RS_INITIAL_SEQ: number
  OCC_NO: string
  RS_INITIAL_NO: string
  CAR_ORIGIN_ID: number | null
  STATION_LAST_CERT_CAR_ID: number | null
  SILL_TYPE_ID: number | null
  BRAKE_STATION_LAST_TEST_ID: number | null
  BRAKE_TEST_TYPE_ID: number | null
  BRAKE_BEAM_TYPE_ID: number | null
  HANDBRAKE_TYPE_ID: number | null
  BRAKE_LOCATION_ID: number | null
  DRAFT_GEAR_TYPE_ID: number | null
  COUPLER_TYPE_ID: number | null
  DRAFT_LOCATION_ID: number | null
  TRUCK_HUNTING_IND: number | null
  TRUCK_LOCATION_ID: number | null
  AXLE_JOURNAL_SIZE_ID: number | null
  AXLE_LUBE_DT: string | null
  AXLE_LOCATION_ID: number | null
  WHEEL_TYPE_ID: number | null
  WHEEL_DIAMETER_ID: number | null
  WHEEL_CLASS_ID: number | null
  WHEEL_LOCATION_ID: number | null
  LAST_UPDATE_USER: string | null
  LAST_UPDATE_DT: string | null
}

export interface EquipmentScreen {
  occId: number
  occNo: string
  occurrenceDate: string
  canWrite: boolean
  selectedTrainSeq: number | null
  selectedRsInitialSeq: number | null
  trains: Array<{ trainSeq: number; trainNoName: string }>
  rollingStocks: Array<{ rsInitialSeq: number; rsInitialNo: string }>
  equipment: Equipment | null
}

export interface EquipmentLookup {
  id: number
  descEng: string
  descFre: string
  status: number
}

export const equipmentLookupFields = [
  { field: 'CAR_ORIGIN_ID', lookup: 'station', idField: 'stationId' },
  { field: 'STATION_LAST_CERT_CAR_ID', lookup: 'stationLastCertCar', idField: 'stationLastCertCarId' },
  { field: 'SILL_TYPE_ID', lookup: 'sillType', idField: 'sillTypeId' },
  { field: 'BRAKE_STATION_LAST_TEST_ID', lookup: 'station', idField: 'stationId' },
  { field: 'BRAKE_TEST_TYPE_ID', lookup: 'brakeTestType', idField: 'brakeTestTypeId' },
  { field: 'BRAKE_BEAM_TYPE_ID', lookup: 'brakeBeamType', idField: 'brakeBeamTypeId' },
  { field: 'HANDBRAKE_TYPE_ID', lookup: 'handbraketype', idField: 'handbrakeTypeId' },
  { field: 'BRAKE_LOCATION_ID', lookup: 'Location', idField: 'locationId' },
  { field: 'DRAFT_GEAR_TYPE_ID', lookup: 'draftGearType', idField: 'draftGearTypeId' },
  { field: 'DRAFT_LOCATION_ID', lookup: 'draftLocation', idField: 'draftLocationId' },
  { field: 'COUPLER_TYPE_ID', lookup: 'couplerType', idField: 'couplerTypeId' },
  { field: 'TRUCK_LOCATION_ID', lookup: 'Location', idField: 'locationId' },
  { field: 'AXLE_JOURNAL_SIZE_ID', lookup: 'JournalSize', idField: 'journalSizeId' },
  { field: 'AXLE_LOCATION_ID', lookup: 'Location', idField: 'locationId' },
  { field: 'WHEEL_DIAMETER_ID', lookup: 'wheelDiameter', idField: 'wheelDiameterId' },
  { field: 'WHEEL_CLASS_ID', lookup: 'wheelClass', idField: 'wheelClassId' },
  { field: 'WHEEL_TYPE_ID', lookup: 'wheelType', idField: 'wheelTypeId' },
  { field: 'WHEEL_LOCATION_ID', lookup: 'Location', idField: 'locationId' },
] as const satisfies readonly { field: keyof Equipment; lookup: string; idField: string }[]

export type EquipmentLookupName = typeof equipmentLookupFields[number]['lookup']
export const equipmentLookupNames: EquipmentLookupName[] = [
  'station', 'stationLastCertCar', 'sillType', 'brakeTestType', 'brakeBeamType', 'handbraketype',
  'Location', 'draftGearType', 'draftLocation', 'couplerType', 'JournalSize', 'wheelDiameter', 'wheelClass', 'wheelType',
]
export type EquipmentLookups = Record<EquipmentLookupName, EquipmentLookup[]>
export type EquipmentLookupField = typeof equipmentLookupFields[number]['field']

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, name: string) =>
  row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]

const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, {
    method,
    signal,
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body),
  })
  if (!response.ok) {
    const details = await response.json().catch(() => null) as { error?: string } | null
    if (details?.error && isMessageKey(details.error)) throw new Error(details.error)
    if (response.status === 403) throw new Error('equipment_no_access')
    if (response.status === 404) throw new Error('equipment_not_found')
    throw new Error(method === 'GET' ? 'equipment_load_failed' : 'equipment_save_failed')
  }
  return response.json()
}

const readNumber = (row: Record<string, unknown>, field: string): number | null => {
  const value = read(row, field)
  return typeof value === 'number' && Number.isFinite(value) ? value : null
}

const normalizeEquipment = (value: unknown): Equipment | null => {
  if (value === null || value === undefined) return null
  if (typeof value !== 'object') throw new Error('equipment_load_failed')
  const row = value as Record<string, unknown>
  const nullableNumber = (field: keyof Equipment) => {
    const item = read(row, field)
    if (item === null || item === undefined) return null
    if (typeof item !== 'number' || !Number.isFinite(item)) throw new Error('equipment_load_failed')
    return item
  }
  const nullableString = (field: keyof Equipment) => {
    const item = read(row, field)
    if (item === null || item === undefined) return null
    if (typeof item !== 'string') throw new Error('equipment_load_failed')
    return item
  }
  const occId = nullableNumber('OCC_ID'), trainSeq = nullableNumber('TRAIN_SEQ'), rsInitialSeq = nullableNumber('RS_INITIAL_SEQ')
  const occNo = nullableString('OCC_NO'), rsInitialNo = nullableString('RS_INITIAL_NO')
  if (occId === null || trainSeq === null || rsInitialSeq === null || occNo === null || rsInitialNo === null)
    throw new Error('equipment_load_failed')
  return {
    OCC_ID: occId, TRAIN_SEQ: trainSeq, RS_INITIAL_SEQ: rsInitialSeq, OCC_NO: occNo, RS_INITIAL_NO: rsInitialNo,
    CAR_ORIGIN_ID: nullableNumber('CAR_ORIGIN_ID'),
    STATION_LAST_CERT_CAR_ID: nullableNumber('STATION_LAST_CERT_CAR_ID'),
    SILL_TYPE_ID: nullableNumber('SILL_TYPE_ID'),
    BRAKE_STATION_LAST_TEST_ID: nullableNumber('BRAKE_STATION_LAST_TEST_ID'),
    BRAKE_TEST_TYPE_ID: nullableNumber('BRAKE_TEST_TYPE_ID'),
    BRAKE_BEAM_TYPE_ID: nullableNumber('BRAKE_BEAM_TYPE_ID'),
    HANDBRAKE_TYPE_ID: nullableNumber('HANDBRAKE_TYPE_ID'),
    BRAKE_LOCATION_ID: nullableNumber('BRAKE_LOCATION_ID'),
    DRAFT_GEAR_TYPE_ID: nullableNumber('DRAFT_GEAR_TYPE_ID'),
    COUPLER_TYPE_ID: nullableNumber('COUPLER_TYPE_ID'),
    DRAFT_LOCATION_ID: nullableNumber('DRAFT_LOCATION_ID'),
    TRUCK_HUNTING_IND: nullableNumber('TRUCK_HUNTING_IND'),
    TRUCK_LOCATION_ID: nullableNumber('TRUCK_LOCATION_ID'),
    AXLE_JOURNAL_SIZE_ID: nullableNumber('AXLE_JOURNAL_SIZE_ID'),
    AXLE_LUBE_DT: nullableString('AXLE_LUBE_DT'),
    AXLE_LOCATION_ID: nullableNumber('AXLE_LOCATION_ID'),
    WHEEL_TYPE_ID: nullableNumber('WHEEL_TYPE_ID'),
    WHEEL_DIAMETER_ID: nullableNumber('WHEEL_DIAMETER_ID'),
    WHEEL_CLASS_ID: nullableNumber('WHEEL_CLASS_ID'),
    WHEEL_LOCATION_ID: nullableNumber('WHEEL_LOCATION_ID'),
    LAST_UPDATE_USER: nullableString('LAST_UPDATE_USER'),
    LAST_UPDATE_DT: nullableString('LAST_UPDATE_DT'),
  }
}

const screen = (value: unknown): EquipmentScreen => {
  if (!value || typeof value !== 'object') throw new Error('equipment_load_failed')
  const row = value as Record<string, unknown>
  const trains = read(row, 'trains'), stocks = read(row, 'rollingStocks')
  const occId = readNumber(row, 'occId'), occNo = read(row, 'occNo'), occurrenceDate = read(row, 'occurrenceDate')
  if (occId === null || typeof occNo !== 'string' || typeof occurrenceDate !== 'string' ||
    !Array.isArray(trains) || !Array.isArray(stocks)) throw new Error('equipment_load_failed')
  const parseOptions = (items: unknown[], idField: string, labelField: string) => items.map(item => {
    if (!item || typeof item !== 'object') throw new Error('equipment_load_failed')
    const option = item as Record<string, unknown>
    const id = readNumber(option, idField), label = read(option, labelField)
    if (id === null || typeof label !== 'string') throw new Error('equipment_load_failed')
    return { id, label }
  })
  return {
    occId, occNo, occurrenceDate, canWrite: read(row, 'canWrite') === true,
    selectedTrainSeq: readNumber(row, 'selectedTrainSeq'),
    selectedRsInitialSeq: readNumber(row, 'selectedRsInitialSeq'),
    trains: parseOptions(trains, 'trainSeq', 'trainNoName').map(({ id, label }) => ({ trainSeq: id, trainNoName: label })),
    rollingStocks: parseOptions(stocks, 'rsInitialSeq', 'rsInitialNo').map(({ id, label }) => ({ rsInitialSeq: id, rsInitialNo: label })),
    equipment: normalizeEquipment(read(row, 'equipment')),
  }
}

const path = (userId: string, occNo: string) =>
  `/equipmentScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`

export const getEquipmentScreen = async (
  userId: string, occNo: string, trainSeq?: number, rsInitialSeq?: number, signal?: AbortSignal,
) => {
  const query = new URLSearchParams()
  if (trainSeq !== undefined) query.set('trainSeq', String(trainSeq))
  if (rsInitialSeq !== undefined) query.set('rsInitialSeq', String(rsInitialSeq))
  const queryString = query.toString()
  const suffix = queryString ? `?${queryString}` : ''
  return screen(await request(`${path(userId, occNo)}${suffix}`, 'GET', undefined, signal))
}

export const saveEquipmentScreen = async (userId: string, occNo: string, equipment: Equipment) =>
  screen(await request(path(userId, occNo), 'PUT', equipment))

export const getEquipmentLookups = async (language: 'en' | 'fr', signal: AbortSignal): Promise<EquipmentLookups> => {
  const entries = await Promise.all(equipmentLookupNames.map(async name => {
    const rows = await request(`/lookups/${name}?lang=${language}&filter=All`, 'GET', undefined, signal) as Record<string, unknown>[]
    const field = equipmentLookupFields.find(item => item.lookup === name)
    if (!field) throw new Error('equipment_load_failed')
    return [name, rows.map(row => {
      const id = readNumber(row, field.idField), descEng = read(row, 'descEng'), descFre = read(row, 'descFre')
      const status = readNumber(row, 'status')
      if (id === null || status === null || typeof descEng !== 'string')
        throw new Error('equipment_load_failed')
      return { id, descEng, descFre: typeof descFre === 'string' ? descFre : '', status }
    })] as const
  }))
  return Object.fromEntries(entries) as EquipmentLookups
}

export const equipmentErrorKey = (reason: unknown, fallback: MessageKey): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
