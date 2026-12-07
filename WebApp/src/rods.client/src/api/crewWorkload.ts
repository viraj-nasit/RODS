import type { TrackLookup } from './track'

export const crewNumberFields = ['CREW_TYPE_ID', 'CREW_QUALIFIED_IND', 'SERVICE_YRS', 'IN_POSITION_YRS',
  'DUTY_CALL_ID', 'ON_DUTY_HRS', 'IN_OPERATION_HRS', 'WORK_LAST_24HRS', 'WORK_LAST_3DAYS',
  'TIME_OF_DAY_IND', 'CIRCADIAN_DISRUPTION_IND', 'HRS_AWAKE_IND', 'QUALITY_OF_SLEEP_IND',
  'SLEEP_DEBT_IND', 'TIME_SINCE_LAST_SLEEP_HRS', 'TIME_OF_SLEEP_FROM', 'TIME_OF_SLEEP_TO', 'DURATION_OF_SLEEP'] as const
export const crewStringFields = ['CREW_NAME', 'LAST_TRIP_OVER_TERRITORY_DT', 'SLEEP_IN_LAST_72HRS',
  'LAST_UPDATE_USER', 'LAST_UPDATE_DT'] as const
export type CrewNumberField = typeof crewNumberFields[number]
export type CrewStringField = typeof crewStringFields[number]
export type Crew = { OCC_ID: number; OCC_NO: string; TRAIN_SEQ: number; CREW_SEQ: number }
  & Record<CrewNumberField, number | null> & Record<CrewStringField, string | null>

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, key: string) =>
  row[Object.keys(row).find(name => name.toLowerCase() === key.toLowerCase()) ?? key]

const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal,
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body) })
  if (!response.ok) throw new Error(method === 'GET' ? 'crew_load_failed' : 'crew_save_failed')
  return response.json()
}

export const blankCrew = (occId: number, occNo: string, trainSeq: number): Crew => ({
  ...Object.fromEntries(crewNumberFields.map(field => [field, null])),
  ...Object.fromEntries(crewStringFields.map(field => [field, null])),
  OCC_ID: occId, OCC_NO: occNo, TRAIN_SEQ: trainSeq, CREW_SEQ: 0,
} as Crew)

const parseCrew = (value: unknown, occId: number, trainSeq: number): Crew => {
  if (!value || typeof value !== 'object') throw new Error('crew_load_failed')
  const row = value as Record<string, unknown>
  const occurrence = read(row, 'OCC_NO'), sequence = read(row, 'CREW_SEQ')
  if (read(row, 'OCC_ID') !== occId || read(row, 'TRAIN_SEQ') !== trainSeq ||
      typeof occurrence !== 'string' || typeof sequence !== 'number' || sequence <= 0) throw new Error('crew_load_failed')
  const crew = blankCrew(occId, occurrence, trainSeq)
  crew.CREW_SEQ = sequence
  for (const field of crewNumberFields) {
    const item = read(row, field)
    if (item !== null && typeof item !== 'number') throw new Error('crew_load_failed')
    crew[field] = item
  }
  for (const field of crewStringFields) {
    const item = read(row, field)
    if (item !== null && typeof item !== 'string') throw new Error('crew_load_failed')
    crew[field] = item
  }
  return crew
}

export const getCrewMembers = async (occId: number, trainSeq: number, signal?: AbortSignal): Promise<Crew[]> => {
  const rows = await request(`/train/crew/${occId}/${trainSeq}`, 'GET', undefined, signal)
  if (!Array.isArray(rows)) throw new Error('crew_load_failed')
  return rows.map(row => parseCrew(row, occId, trainSeq))
}

export const getCrewLookups = async (signal?: AbortSignal): Promise<Record<'crewType' | 'dutyCall', TrackLookup[]>> => {
  const load = async (name: 'crewType' | 'dutyCall') => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal)
    if (!Array.isArray(rows)) throw new Error('crew_load_failed')
    return rows.map(value => {
      if (!value || typeof value !== 'object') throw new Error('crew_load_failed')
      const row = value as Record<string, unknown>
      const id = read(row, `${name}Id`), descEng = read(row, 'descEng'), descFre = read(row, 'descFre'), status = read(row, 'status')
      if (typeof id !== 'number' || typeof descEng !== 'string' || (descFre !== null && typeof descFre !== 'string') ||
          typeof status !== 'number') throw new Error('crew_load_failed')
      return { id, descEng, descFre: descFre ?? '', status }
    })
  }
  const [crewType, dutyCall] = await Promise.all([load('crewType'), load('dutyCall')])
  return { crewType, dutyCall }
}

export const saveCrew = async (crew: Crew, userId: string): Promise<void> => {
  const now = new Date()
  const localTime = new Date(now.getTime() - now.getTimezoneOffset() * 60000).toISOString().slice(0, -1)
  const body: Crew = { ...crew, LAST_UPDATE_USER: userId.replace(/^TSB\\/i, '').toUpperCase().slice(0, 10), LAST_UPDATE_DT: localTime }
  const saved = await request('/train/crew', crew.CREW_SEQ === 0 ? 'PUT' : 'PATCH', body)
  if (saved !== true) throw new Error('crew_save_failed')
}

export const deleteCrew = async (crew: Crew): Promise<void> => {
  const deleted = await request(`/train/crew/${crew.OCC_ID}/${crew.TRAIN_SEQ}/${crew.CREW_SEQ}`, 'DELETE')
  if (deleted !== true) throw new Error('crew_save_failed')
}
