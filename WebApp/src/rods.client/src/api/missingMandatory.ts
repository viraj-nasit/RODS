import type { Language } from '../contexts/LanguageContext'

export interface MissingMandatory {
  conditionId: number
  screenId: string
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
    return { conditionId, screenId }
  })
}
