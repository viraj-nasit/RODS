import type { TrackLookup } from './track'

export type CrossingLookupName =
  | 'driverAction'
  | 'gender'
  | 'vehicleType'
  | 'direction'
  | 'roadCondition'
  | 'productType'
  | 'driverVisibilityType'
export interface CrossingLookup extends TrackLookup {
  unnaNo: string
}

export interface CrossingVehicleRecord {
  OccId: number
  OccNo: string
  NoVehiclesInvolved: string
  DriverActionId: number | null
  NoOccupants: string
  DriverAge: string
  GenderId: number | null
  VehicleTypeId: number | null
  VehicleAbandonedInd: number | null
  VehicleDirectionId: number | null
  RoadConditionId: number | null
  VehicleCarryingDgInd: number | null
  ProductTypeId: number | null
  VehicleReleasedDgInd: number | null
  DriverVisibilityObstructInd: number | null
  DriverVisibilityTypeId: number | null
  SkidMarksInd: number | null
  SeatBeltsInd: number | null
  RadioTapeOnInd: number | null
  HeatAcOnInd: number | null
  WindowsClosedInd: number | null
}

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')

const read = (row: Record<string, unknown>, name: string) => {
  const key = Object.keys(row).find(item => item.toLowerCase() === name.toLowerCase())
  return row[key ?? name]
}

const text = (value: unknown) => {
  if (value === null || value === undefined || value === '') return ''
  return String(value)
}

const numberOrNull = (value: unknown) => {
  if (typeof value === 'number') return value
  return null
}

const storedNumber = (value: string) => {
  const trimmed = value.trim()
  if (!/^\d+$/.test(trimmed)) return null
  return Number(trimmed)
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
  if (!response.ok) throw new Error(method === 'GET' ? 'crossing_vehicle_load_failed' : 'crossing_vehicle_save_failed')
  const payload = await response.text()
  if (!payload) return null
  try {
    return JSON.parse(payload)
  } catch {
    return payload
  }
}

const emptyVehicle = (occId: number, occNo: string): CrossingVehicleRecord => ({
  OccId: occId,
  OccNo: occNo,
  NoVehiclesInvolved: '',
  DriverActionId: null,
  NoOccupants: '',
  DriverAge: '',
  GenderId: null,
  VehicleTypeId: null,
  VehicleAbandonedInd: null,
  VehicleDirectionId: null,
  RoadConditionId: null,
  VehicleCarryingDgInd: null,
  ProductTypeId: null,
  VehicleReleasedDgInd: null,
  DriverVisibilityObstructInd: null,
  DriverVisibilityTypeId: null,
  SkidMarksInd: null,
  SeatBeltsInd: null,
  RadioTapeOnInd: null,
  HeatAcOnInd: null,
  WindowsClosedInd: null,
})

export const getCrossingVehicle = async (occId: number, occNo: string, signal?: AbortSignal): Promise<CrossingVehicleRecord> => {
  const value = await request(`/crossings/vehicle/${occId}`, 'GET', undefined, signal)
  if (!value || typeof value !== 'object') return emptyVehicle(occId, occNo)
  const row = value as Record<string, unknown>
  return {
    ...emptyVehicle(occId, occNo),
    NoVehiclesInvolved: text(read(row, 'NoVehiclesInvolved')),
    DriverActionId: numberOrNull(read(row, 'DriverActionId')),
    NoOccupants: text(read(row, 'NoOccupants')),
    DriverAge: text(read(row, 'DriverAge')),
    GenderId: numberOrNull(read(row, 'GenderId')),
    VehicleTypeId: numberOrNull(read(row, 'VehicleTypeId')),
    VehicleAbandonedInd: numberOrNull(read(row, 'VehicleAbandonedInd')),
    VehicleDirectionId: numberOrNull(read(row, 'VehicleDirectionId')),
    RoadConditionId: numberOrNull(read(row, 'RoadConditionId')),
    VehicleCarryingDgInd: numberOrNull(read(row, 'VehicleCarryingDgInd')),
    ProductTypeId: numberOrNull(read(row, 'ProductTypeId')),
    VehicleReleasedDgInd: numberOrNull(read(row, 'VehicleReleasedDgInd')),
    DriverVisibilityObstructInd: numberOrNull(read(row, 'DriverVisibilityObstructInd')),
    DriverVisibilityTypeId: numberOrNull(read(row, 'DriverVisibilityTypeId')),
    SkidMarksInd: numberOrNull(read(row, 'SkidMarksInd')),
    SeatBeltsInd: numberOrNull(read(row, 'SeatBeltsInd')),
    RadioTapeOnInd: numberOrNull(read(row, 'RadioTapeOnInd')),
    HeatAcOnInd: numberOrNull(read(row, 'HeatAcOnInd')),
    WindowsClosedInd: numberOrNull(read(row, 'WindowsClosedInd')),
  }
}

export const saveCrossingVehicle = async (vehicle: CrossingVehicleRecord, lastUpdateUser: string, signal?: AbortSignal) => {
  const saved = await request('/crossings/vehicle', 'PUT', {
    OccId: vehicle.OccId,
    OccNo: vehicle.OccNo,
    NoVehiclesInvolved: storedNumber(vehicle.NoVehiclesInvolved),
    DriverActionId: vehicle.DriverActionId,
    NoOccupants: storedNumber(vehicle.NoOccupants),
    DriverAge: storedNumber(vehicle.DriverAge),
    GenderId: vehicle.GenderId,
    VehicleTypeId: vehicle.VehicleTypeId,
    VehicleAbandonedInd: vehicle.VehicleAbandonedInd,
    VehicleDirectionId: vehicle.VehicleDirectionId,
    RoadConditionId: vehicle.RoadConditionId,
    VehicleCarryingDgInd: vehicle.VehicleCarryingDgInd,
    ProductTypeId: vehicle.ProductTypeId,
    VehicleReleasedDgInd: vehicle.VehicleReleasedDgInd,
    DriverVisibilityObstructInd: vehicle.DriverVisibilityObstructInd,
    DriverVisibilityTypeId: vehicle.DriverVisibilityTypeId,
    SkidMarksInd: vehicle.SkidMarksInd,
    SeatBeltsInd: vehicle.SeatBeltsInd,
    RadioTapeOnInd: vehicle.RadioTapeOnInd,
    HeatAcOnInd: vehicle.HeatAcOnInd,
    WindowsClosedInd: vehicle.WindowsClosedInd,
    LastUpdateUser: lastUpdateUser,
    LastUpdateDt: new Date().toISOString(),
  }, signal)
  if (saved !== true && String(saved).trim().toLowerCase() !== 'true') throw new Error('crossing_vehicle_save_failed')
}

const asLookup = (row: Record<string, unknown>, idName: string): CrossingLookup => ({
  id: read(row, idName) as number,
  descEng: text(read(row, 'descEng')),
  descFre: text(read(row, 'descFre')),
  status: read(row, 'status') as number,
  unnaNo: text(read(row, 'unnaNo')),
})

const lookupList = async (path: string, idName: string, signal: AbortSignal) => {
  const rows = await request(path, 'GET', undefined, signal)
  if (!Array.isArray(rows)) throw new Error('crossing_vehicle_load_failed')
  return rows.map(row => asLookup(row as Record<string, unknown>, idName))
}

export const getCrossingLookups = async (signal: AbortSignal): Promise<Record<CrossingLookupName, CrossingLookup[]>> => {
  const [driverAction, gender, vehicleType, direction, roadCondition, productType, driverVisibilityType] = await Promise.all([
    lookupList('/lookups/driverAction?lang=en&filter=All', 'driverActionId', signal),
    lookupList('/lookups/gender?lang=en&filter=All', 'genderId', signal),
    lookupList('/lookups/vehicleType?lang=en&filter=All', 'vehicleTypeId', signal),
    lookupList('/lookups/direction?lang=en&filter=All', 'directionId', signal),
    lookupList('/lookups/roadCondition?lang=en&filter=All', 'roadConditionId', signal),
    lookupList('/lookups/productType?lang=en&filter=All', 'productTypeId', signal),
    lookupList('/lookups/driverVisibilityType?lang=en&filter=All', 'driverVisibilityTypeId', signal),
  ])
  return { driverAction, gender, vehicleType, direction, roadCondition, productType, driverVisibilityType }
}
