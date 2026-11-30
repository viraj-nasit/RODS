import type { TrackLookup } from './track'

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
let cached: { rows: TrackLookup[]; expires: number } | null = null
let pending: Promise<TrackLookup[]> | null = null
let generation = 0
const read = (row: Record<string, unknown>, name: string) => row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]

// Reference data is shared across both fields and page visits. A caller leaving
// the page cancels its subscription, without interrupting another caller's load.
export const getStations = (signal: AbortSignal): Promise<TrackLookup[]> => {
  if (signal.aborted) return Promise.reject(new DOMException('Aborted', 'AbortError'))
  if (cached && cached.expires > Date.now()) return Promise.resolve(cached.rows)
  if (!pending) {
    const currentGeneration = generation
    const request = (async () => {
      const response = await fetch(`${base}/lookups/station?lang=en&filter=All`, {
        signal: AbortSignal.timeout(15000), headers: { Accept: 'application/json' },
      })
      if (!response.ok) throw new Error('train_stations_load_failed')
      const data: unknown = await response.json()
      if (!Array.isArray(data)) throw new Error('train_stations_load_failed')
      const rows = data.map((item: unknown): TrackLookup => {
        if (!item || typeof item !== 'object') throw new Error('train_stations_load_failed')
        const row = item as Record<string, unknown>
        const id = read(row, 'stationId'), descEng = read(row, 'descEng'), descFre = read(row, 'descFre'), status = read(row, 'status')
        if (typeof id !== 'number' || !Number.isSafeInteger(id) || id <= 0 || typeof descEng !== 'string' ||
          (descFre != null && typeof descFre !== 'string') || typeof status !== 'number' || !Number.isInteger(status))
          throw new Error('train_stations_load_failed')
        return { id, descEng, descFre: typeof descFre === 'string' ? descFre : '', status }
      })
      if (generation === currentGeneration) cached = { rows, expires: Date.now() + 5 * 60 * 1000 }
      return rows
    })().finally(() => { if (pending === request) pending = null })
    pending = request
  }
  const request = pending
  return new Promise((resolve, reject) => {
    const abort = () => { signal.removeEventListener('abort', abort); reject(new DOMException('Aborted', 'AbortError')) }
    signal.addEventListener('abort', abort, { once: true })
    request.then(rows => { signal.removeEventListener('abort', abort); resolve(rows) }, error => {
      signal.removeEventListener('abort', abort); reject(error)
    })
    if (signal.aborted) abort()
  })
}

export const clearStationsCache = () => { generation++; cached = null; pending = null }
