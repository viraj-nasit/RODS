import type { TrackLookup } from './track'

export interface DgLookup extends TrackLookup {
  unnaNo: string
}

export interface RollingStockCar {
  occId: number
  trainSeq: number
  rsInitialSeq: number
  occNo: string
  rsInitialNo: string
  label: string
}

export interface DgCargoRecord {
  OCC_ID: number
  TRAIN_SEQ: number
  RS_INITIAL_SEQ: number
  OCC_NO: string
  RS_INITIAL_NO: string
  NO_DG_PRODUCTS_INVOLVED: string
  NO_DG_PRODUCTS_RELEASED: string
  PRODUCT_TYPE_ID: number | null
  QTY_CARRIED: string
  SHIPPING_TYPE_ID: number | null
  SHIPPER_NAME: string
  CONSIGNEE_NAME: string
  OFFLOAD_IND: number | null
  DG_MOVEMENT_AUTHORITY_ID: number | null
  SAFETY_MARKINGS_CORRECT_IND: number | null
  TANK_SPEC_INIT_ID: number | null
  TANK_SPEC_ID: number | null
  TANK_SPECIFICATION: string
  SILL_TYPE_ID: number | null
  INSULATED_IND: number | null
  DOC_COMPLETE_IND: number | null
  NON_DG_CARGO_ID: number | null
  RELEASE_LOCATION_ID: number | null
  RATE_OF_RELEASE: string
  POSITION_CLOSEST_OCCUPIED: string
  RELEASE_TYPE_ID: number | null
  TANK_DAMAGE_IND: number | null
  TANK_LAST_TEST_YR: string
  TANK_TEST_DUE_YR: string
  VALVE_LAST_TEST_YR: string
  VALVE_TEST_DUE_YR: string
  LEAK_TYPE_ID: number | null
  DISCOVERED_BY_ID: number | null
  RATE_OF_LEAKAGE: string
}

export const dgLookupNames = [
  'productType',
  'shippingType',
  'dgMovementAuthority',
  'tankSpecInit',
  'tankSpec',
  'sillType',
  'nonDgCargo',
  'dgReleaseLocation',
  'releaseType',
  'discoveredBy',
] as const
export type DgLookupName = typeof dgLookupNames[number]

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')

const read = (row: Record<string, unknown>, name: string) => {
  const key = Object.keys(row).find(item => item.toLowerCase() === name.toLowerCase())
  return row[key ?? name]
}

const text = (value: unknown) => {
  if (value === null || value === undefined || value === '') return ''
  return String(value)
}

const numberOrNull = (value: unknown) => typeof value === 'number' ? value : null

const storedNumber = (value: string) => {
  const trimmed = value.trim()
  if (!/^\d+$/.test(trimmed)) return null
  return Number(trimmed)
}

const storedText = (value: string) => {
  const trimmed = value.trim()
  return trimmed === '' ? null : trimmed
}

const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, {
    method,
    signal,
    headers: {
      Accept: 'application/json',
      ...(body === undefined ? {} : { 'Content-Type': 'application/json' }),
    },
    body: body === undefined ? undefined : JSON.stringify(body),
  })
  if (!response.ok) throw new Error(method === 'GET' ? 'dg_load_failed' : 'dg_save_failed')
  const payload = await response.text()
  if (!payload) return null
  try {
    return JSON.parse(payload)
  } catch {
    return payload
  }
}

export const emptyDgCargo = (car: RollingStockCar): DgCargoRecord => ({
  OCC_ID: car.occId,
  TRAIN_SEQ: car.trainSeq,
  RS_INITIAL_SEQ: car.rsInitialSeq,
  OCC_NO: car.occNo,
  RS_INITIAL_NO: car.rsInitialNo,
  NO_DG_PRODUCTS_INVOLVED: '',
  NO_DG_PRODUCTS_RELEASED: '',
  PRODUCT_TYPE_ID: null,
  QTY_CARRIED: '',
  SHIPPING_TYPE_ID: null,
  SHIPPER_NAME: '',
  CONSIGNEE_NAME: '',
  OFFLOAD_IND: null,
  DG_MOVEMENT_AUTHORITY_ID: null,
  SAFETY_MARKINGS_CORRECT_IND: null,
  TANK_SPEC_INIT_ID: null,
  TANK_SPEC_ID: null,
  TANK_SPECIFICATION: '',
  SILL_TYPE_ID: null,
  INSULATED_IND: null,
  DOC_COMPLETE_IND: null,
  NON_DG_CARGO_ID: null,
  RELEASE_LOCATION_ID: null,
  RATE_OF_RELEASE: '',
  POSITION_CLOSEST_OCCUPIED: '',
  RELEASE_TYPE_ID: null,
  TANK_DAMAGE_IND: null,
  TANK_LAST_TEST_YR: '',
  TANK_TEST_DUE_YR: '',
  VALVE_LAST_TEST_YR: '',
  VALVE_TEST_DUE_YR: '',
  LEAK_TYPE_ID: null,
  DISCOVERED_BY_ID: null,
  RATE_OF_LEAKAGE: '',
})

const carLabel = (row: Record<string, unknown>) => {
  const reportingMark = text(read(row, 'RS_INITIAL_NO'))
  if (reportingMark) return reportingMark
  const initial = text(read(row, 'RS_INITIAL'))
  const number = text(read(row, 'RS_NO'))
  const qualifier = text(read(row, 'RS_QUAL'))
  return `${initial} ${number}${qualifier}`.trim()
}

export const getRollingStock = async (occId: number, trainSeq: number, signal?: AbortSignal): Promise<RollingStockCar[]> => {
  const value = await request(`/rolling-stock/${occId}/${trainSeq}`, 'GET', undefined, signal)
  if (!Array.isArray(value)) return []
  return value.map(item => {
    const row = item as Record<string, unknown>
    return {
      occId: numberOrNull(read(row, 'OCC_ID')) ?? occId,
      trainSeq: numberOrNull(read(row, 'TRAIN_SEQ')) ?? trainSeq,
      rsInitialSeq: numberOrNull(read(row, 'RS_INITIAL_SEQ')) ?? 0,
      occNo: text(read(row, 'OCC_NO')),
      rsInitialNo: text(read(row, 'RS_INITIAL_NO')),
      label: carLabel(row),
    }
  }).filter(car => car.rsInitialSeq > 0)
}

export const getDgCargo = async (car: RollingStockCar, signal?: AbortSignal): Promise<DgCargoRecord> => {
  const value = await request(
    `/rolling-stock/dg-cargo/${car.occId}/${car.trainSeq}/${car.rsInitialSeq}`,
    'GET',
    undefined,
    signal,
  )
  if (!value || typeof value !== 'object') return emptyDgCargo(car)
  const row = value as Record<string, unknown>
  if (numberOrNull(read(row, 'OCC_ID')) == null || numberOrNull(read(row, 'OCC_ID')) === 0) return emptyDgCargo(car)
  const blank = emptyDgCargo(car)
  return {
    ...blank,
    NO_DG_PRODUCTS_INVOLVED: text(read(row, 'NO_DG_PRODUCTS_INVOLVED')),
    NO_DG_PRODUCTS_RELEASED: text(read(row, 'NO_DG_PRODUCTS_RELEASED')),
    PRODUCT_TYPE_ID: numberOrNull(read(row, 'PRODUCT_TYPE_ID')),
    QTY_CARRIED: text(read(row, 'QTY_CARRIED')),
    SHIPPING_TYPE_ID: numberOrNull(read(row, 'SHIPPING_TYPE_ID')),
    SHIPPER_NAME: text(read(row, 'SHIPPER_NAME')),
    CONSIGNEE_NAME: text(read(row, 'CONSIGNEE_NAME')),
    OFFLOAD_IND: numberOrNull(read(row, 'OFFLOAD_IND')),
    DG_MOVEMENT_AUTHORITY_ID: numberOrNull(read(row, 'DG_MOVEMENT_AUTHORITY_ID')),
    SAFETY_MARKINGS_CORRECT_IND: numberOrNull(read(row, 'SAFETY_MARKINGS_CORRECT_IND')),
    TANK_SPEC_INIT_ID: numberOrNull(read(row, 'TANK_SPEC_INIT_ID')),
    TANK_SPEC_ID: numberOrNull(read(row, 'TANK_SPEC_ID')),
    TANK_SPECIFICATION: text(read(row, 'TANK_SPECIFICATION')),
    SILL_TYPE_ID: numberOrNull(read(row, 'SILL_TYPE_ID')),
    INSULATED_IND: numberOrNull(read(row, 'INSULATED_IND')),
    DOC_COMPLETE_IND: numberOrNull(read(row, 'DOC_COMPLETE_IND')),
    NON_DG_CARGO_ID: numberOrNull(read(row, 'NON_DG_CARGO_ID')),
    RELEASE_LOCATION_ID: numberOrNull(read(row, 'RELEASE_LOCATION_ID')),
    RATE_OF_RELEASE: text(read(row, 'RATE_OF_RELEASE')),
    POSITION_CLOSEST_OCCUPIED: text(read(row, 'POSITION_CLOSEST_OCCUPIED')),
    RELEASE_TYPE_ID: numberOrNull(read(row, 'RELEASE_TYPE_ID')),
    TANK_DAMAGE_IND: numberOrNull(read(row, 'TANK_DAMAGE_IND')),
    TANK_LAST_TEST_YR: text(read(row, 'TANK_LAST_TEST_YR')),
    TANK_TEST_DUE_YR: text(read(row, 'TANK_TEST_DUE_YR')),
    VALVE_LAST_TEST_YR: text(read(row, 'VALVE_LAST_TEST_YR')),
    VALVE_TEST_DUE_YR: text(read(row, 'VALVE_TEST_DUE_YR')),
    LEAK_TYPE_ID: numberOrNull(read(row, 'LEAK_TYPE_ID')),
    DISCOVERED_BY_ID: numberOrNull(read(row, 'DISCOVERED_BY_ID')),
    RATE_OF_LEAKAGE: text(read(row, 'RATE_OF_LEAKAGE')),
  }
}

export const saveDgCargo = async (cargo: DgCargoRecord, lastUpdateUser: string, signal?: AbortSignal) => {
  const saved = await request('/rolling-stock/dg-cargo', 'PATCH', {
    OCC_ID: cargo.OCC_ID,
    TRAIN_SEQ: cargo.TRAIN_SEQ,
    RS_INITIAL_SEQ: cargo.RS_INITIAL_SEQ,
    OCC_NO: cargo.OCC_NO,
    RS_INITIAL_NO: cargo.RS_INITIAL_NO,
    NO_DG_PRODUCTS_INVOLVED: storedNumber(cargo.NO_DG_PRODUCTS_INVOLVED),
    NO_DG_PRODUCTS_RELEASED: storedNumber(cargo.NO_DG_PRODUCTS_RELEASED),
    PRODUCT_TYPE_ID: cargo.PRODUCT_TYPE_ID,
    QTY_CARRIED: storedText(cargo.QTY_CARRIED),
    SHIPPING_TYPE_ID: cargo.SHIPPING_TYPE_ID,
    SHIPPER_NAME: storedText(cargo.SHIPPER_NAME),
    CONSIGNEE_NAME: storedText(cargo.CONSIGNEE_NAME),
    OFFLOAD_IND: cargo.OFFLOAD_IND,
    DG_MOVEMENT_AUTHORITY_ID: cargo.DG_MOVEMENT_AUTHORITY_ID,
    SAFETY_MARKINGS_CORRECT_IND: cargo.SAFETY_MARKINGS_CORRECT_IND,
    TANK_SPEC_INIT_ID: cargo.TANK_SPEC_INIT_ID,
    TANK_SPEC_ID: cargo.TANK_SPEC_ID,
    TANK_SPECIFICATION: storedText(cargo.TANK_SPECIFICATION),
    SILL_TYPE_ID: cargo.SILL_TYPE_ID,
    INSULATED_IND: cargo.INSULATED_IND,
    DOC_COMPLETE_IND: cargo.DOC_COMPLETE_IND,
    NON_DG_CARGO_ID: cargo.NON_DG_CARGO_ID,
    RELEASE_LOCATION_ID: cargo.RELEASE_LOCATION_ID,
    RATE_OF_RELEASE: storedText(cargo.RATE_OF_RELEASE),
    POSITION_CLOSEST_OCCUPIED: storedNumber(cargo.POSITION_CLOSEST_OCCUPIED),
    RELEASE_TYPE_ID: cargo.RELEASE_TYPE_ID,
    TANK_DAMAGE_IND: cargo.TANK_DAMAGE_IND,
    TANK_LAST_TEST_YR: storedNumber(cargo.TANK_LAST_TEST_YR),
    TANK_TEST_DUE_YR: storedNumber(cargo.TANK_TEST_DUE_YR),
    VALVE_LAST_TEST_YR: storedNumber(cargo.VALVE_LAST_TEST_YR),
    VALVE_TEST_DUE_YR: storedNumber(cargo.VALVE_TEST_DUE_YR),
    LEAK_TYPE_ID: cargo.LEAK_TYPE_ID,
    DISCOVERED_BY_ID: cargo.DISCOVERED_BY_ID,
    RATE_OF_LEAKAGE: storedText(cargo.RATE_OF_LEAKAGE),
    LAST_UPDATE_USER: lastUpdateUser,
    LAST_UPDATE_DT: new Date().toISOString(),
  }, signal)
  if (saved !== true && String(saved).trim().toLowerCase() !== 'true') throw new Error('dg_save_failed')
}

export const getDgLookups = async (signal: AbortSignal): Promise<Record<DgLookupName, DgLookup[]>> => {
  const lists = await Promise.all(dgLookupNames.map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal)
    if (!Array.isArray(rows)) throw new Error('dg_load_failed')
    const items = rows.map(item => {
      const row = item as Record<string, unknown>
      return {
        id: read(row, `${name}Id`) as number,
        descEng: text(read(row, 'descEng')),
        descFre: text(read(row, 'descFre')),
        status: read(row, 'status') as number,
        unnaNo: text(read(row, 'unnaNo')),
      }
    })
    return [name, items] as const
  }))
  return Object.fromEntries(lists) as Record<DgLookupName, DgLookup[]>
}
