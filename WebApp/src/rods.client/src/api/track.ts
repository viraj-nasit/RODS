export interface Track {
  OCC_ID: number
  OCC_NO: string
  TRACK_NO_NAME: string | null
  NO_TRACKS_INVOLVED: number | null
  TRACK_TYPE_ID: number | null
  YARD_TYPE_ID: number | null
  YARD_OWNER_ID: number | null
  YARD_NAME_ID: number | null
  TRACK_OWNER_ID: number | null
  TRACK_INSPECT_IND: number | null
}

export interface TrackInspection {
  OCC_ID: number
  OCC_NO: string
  TRACK_INSPECT_SEQ: number
  TRACK_INSPECT_TYPE_ID: number | null
  TRACK_INSPECT_DT: string | null
}

export interface TrackScreen {
  track: Track
  inspections: TrackInspection[]
  canWrite: boolean
  inspectionRequired: boolean
  trackRequired: boolean
  requiredTrackTypes: number[]
}

export type TrackLookupName = 'trackType' | 'trackOwner' | 'yardType' | 'yardOwner' | 'yardName' | 'trackInspectType'
export interface TrackLookup { id: number; descEng: string; descFre: string; status: number }
export const trackLookupNames: TrackLookupName[] = ['trackType', 'trackOwner', 'yardType', 'yardOwner', 'yardName', 'trackInspectType']
const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (row: Record<string, unknown>, name: string) => row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]
const normalize = <T>(value: unknown, fields: string[]): T => {
  const row = value as Record<string, unknown>
  return Object.fromEntries(fields.map(field => [field, read(row, field) ?? null])) as T
}
const trackFields = ['OCC_ID', 'OCC_NO', 'TRACK_NO_NAME', 'NO_TRACKS_INVOLVED', 'TRACK_TYPE_ID', 'YARD_TYPE_ID',
  'YARD_OWNER_ID', 'YARD_NAME_ID', 'TRACK_OWNER_ID', 'TRACK_INSPECT_IND']
const inspectionFields = ['OCC_ID', 'OCC_NO', 'TRACK_INSPECT_SEQ', 'TRACK_INSPECT_TYPE_ID', 'TRACK_INSPECT_DT']

const request = async (path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<unknown> => {
  const response = await fetch(`${base}${path}`, { method, signal,
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body) })
  if (response.status === 403) throw new Error('track_no_access')
  if (response.status === 404) throw new Error('track_not_found')
  if (!response.ok) throw new Error(method === 'GET' ? 'track_load_failed' : 'track_save_failed')
  return response.json()
}

const screen = (value: unknown): TrackScreen => {
  const row = value as Record<string, unknown>
  return { track: normalize<Track>(read(row, 'track'), trackFields),
    inspections: ((read(row, 'inspections') ?? []) as unknown[]).map(item => normalize<TrackInspection>(item, inspectionFields)),
    canWrite: read(row, 'canWrite') === true, inspectionRequired: read(row, 'inspectionRequired') === true,
    trackRequired: read(row, 'trackRequired') === true, requiredTrackTypes: read(row, 'requiredTrackTypes') as number[] ?? [] }
}
const path = (userId: string, occNo: string) => `/trackScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`
export const getTrackScreen = async (userId: string, occNo: string, signal?: AbortSignal) =>
  screen(await request(path(userId, occNo), 'GET', undefined, signal))
export const saveTrackScreen = async (userId: string, occNo: string, track: Track) =>
  screen(await request(path(userId, occNo), 'PUT', track))
export const saveTrackInspection = async (userId: string, occNo: string, track: Track, inspection: TrackInspection) =>
  screen(await request(`${path(userId, occNo)}/inspections/${inspection.TRACK_INSPECT_SEQ}`, 'PUT', { track, inspection }))
export const deleteTrackInspection = async (userId: string, occNo: string, track: Track, sequence: number) =>
  screen(await request(`${path(userId, occNo)}/inspections/${sequence}`, 'DELETE', track))
export const getTrackLookups = async (signal: AbortSignal): Promise<Record<TrackLookupName, TrackLookup[]>> => {
  const entries = await Promise.all(trackLookupNames.map(async name => {
    const rows = await request(`/lookups/${name}?lang=en&filter=All`, 'GET', undefined, signal) as Record<string, unknown>[]
    return [name, rows.map(row => ({ id: read(row, `${name}Id`) as number, descEng: read(row, 'descEng') as string ?? '',
      descFre: read(row, 'descFre') as string ?? '', status: read(row, 'status') as number }))] as const
  }))
  return Object.fromEntries(entries) as Record<TrackLookupName, TrackLookup[]>
}
