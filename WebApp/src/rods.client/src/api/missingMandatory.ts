import type { Language } from '../contexts/LanguageContext'

export interface MissingMandatory {
  conditionId: number
  screenId: string
  trainSeq?: number
  crewSeq?: number
  rsSeq?: number
  train?: string
  rs?: string
  webControlId?: string
  field?: string
  message?: string
}

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')

export const getMissingMandatories = async (occId: number, language: Language, signal?: AbortSignal): Promise<MissingMandatory[]> => {
  const response = await fetch(`${base}/missingmandatory/${occId}/${language}`, {
    headers: { Accept: 'application/json' }, signal,
  })
  if (!response.ok) throw new Error('track_mandatory_load_failed')
  const rows: unknown = await response.json()
  if (!Array.isArray(rows)) throw new Error('track_mandatory_load_failed')
  return rows.map((value: unknown) => {
    if (!value || typeof value !== 'object') throw new Error('track_mandatory_load_failed')
    const row = value as Record<string, unknown>
    const read = (name: string) => row[Object.keys(row).find(key => key.toLowerCase() === name.toLowerCase()) ?? name]
    const conditionId = read('conditionId')
    const screenId = read('screenId')
    if (typeof conditionId !== 'number' || typeof screenId !== 'string') throw new Error('track_mandatory_load_failed')
    const url = read('url')
    const train = typeof url === 'string' ? url.match(/[?&]train=(\d+)(?:&|$)/i) : null
    const crew = typeof url === 'string' ? url.match(/[?&]crew=(\d+)(?:&|$)/i) : null
    const stock = typeof url === 'string' ? url.match(/[?&]rs=(\d+)(?:&|$)/i) : null
    const trainName = read('train'), rollingStock = read('rs')
    const webControlId = read('webControlId'), field = read('field'), message = read('message')
    return { conditionId, screenId, trainSeq: train ? Number(train[1]) : undefined, crewSeq: crew ? Number(crew[1]) : undefined,
      rsSeq: stock ? Number(stock[1]) : undefined,
      train: typeof trainName === 'string' ? trainName : undefined,
      rs: typeof rollingStock === 'string' ? rollingStock : undefined,
      webControlId: typeof webControlId === 'string' ? webControlId : undefined,
      field: typeof field === 'string' ? field : undefined, message: typeof message === 'string' ? message : undefined }
  })
}
