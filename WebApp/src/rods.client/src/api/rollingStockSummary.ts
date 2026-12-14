import type { Train } from './train'
import { isMessageKey } from '../contexts/LanguageContext'

export interface RollingStockSummaryRow extends Record<string, unknown> {
  RS_INITIAL_SEQ: number
  RS_INITIAL_NO: string
  POSITION_IN_TRAIN: number | null
  DERAILED_RS_IND: number | null
  DG_CAR_IND: number | null
  DG_RELEASED_CAR_IND: number | null
  typeDescEng: string
  typeDescFre: string
}

export interface RollingStockSummary {
  occId: number
  occNo: string
  selectedTrainSeq: number | null
  trains: Pick<Train, 'TRAIN_SEQ' | 'TRAIN_NO_NAME'>[]
  rollingStocks: RollingStockSummaryRow[]
  totalInvolved: number
  totalDerailed: number
  totalDgInvolved: number
  totalDgReleased: number
  hasInconsistentDgRelease: boolean
}

const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const object = (value: unknown): Record<string, unknown> => {
  if (!value || typeof value !== 'object' || Array.isArray(value)) throw new Error('rs_summary_load_failed')
  return value as Record<string, unknown>
}
const read = (row: Record<string, unknown>, field: string) => row[Object.keys(row).find(key => key.toLowerCase() === field.toLowerCase()) ?? field]
const number = (row: Record<string, unknown>, field: string): number => {
  const value = read(row, field)
  if (typeof value !== 'number' || !Number.isFinite(value)) throw new Error('rs_summary_load_failed')
  return value
}
const nullableNumber = (row: Record<string, unknown>, field: string) => read(row, field) == null ? null : number(row, field)
const string = (row: Record<string, unknown>, field: string): string => {
  const value = read(row, field)
  if (typeof value !== 'string') throw new Error('rs_summary_load_failed')
  return value
}

export const getRollingStockSummary = async (userId: string, occNo: string, trainSeq: number | null, signal: AbortSignal): Promise<RollingStockSummary> => {
  const query = trainSeq === null ? '' : `?trainSeq=${trainSeq}`
  const response = await fetch(`${base}/rollingStockSummary/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}${query}`, { signal, headers: { Accept: 'application/json' } })
  if (!response.ok) {
    const details = await response.json().catch(() => null) as { error?: string } | null
    if (details?.error && isMessageKey(details.error)) throw new Error(details.error)
    if (response.status === 403) throw new Error('train_no_access')
    if (response.status === 404) throw new Error('train_not_found')
    throw new Error('rs_summary_load_failed')
  }
  const row = object(await response.json()), trains = read(row, 'trains'), stocks = read(row, 'rollingStocks')
  if (!Array.isArray(trains) || !Array.isArray(stocks)) throw new Error('rs_summary_load_failed')
  return {
    occId: number(row, 'occId'), occNo: string(row, 'occNo'), selectedTrainSeq: nullableNumber(row, 'selectedTrainSeq'),
    totalInvolved: number(row, 'totalInvolved'), totalDerailed: number(row, 'totalDerailed'),
    totalDgInvolved: number(row, 'totalDgInvolved'), totalDgReleased: number(row, 'totalDgReleased'),
    hasInconsistentDgRelease: read(row, 'hasInconsistentDgRelease') === true,
    trains: trains.map(value => { const train = object(value); return { TRAIN_SEQ: number(train, 'TRAIN_SEQ'), TRAIN_NO_NAME: string(train, 'TRAIN_NO_NAME') } }),
    rollingStocks: stocks.map(value => {
      const stock = object(value)
      return { RS_INITIAL_SEQ: number(stock, 'RS_INITIAL_SEQ'), RS_INITIAL_NO: string(stock, 'RS_INITIAL_NO'),
        POSITION_IN_TRAIN: nullableNumber(stock, 'POSITION_IN_TRAIN'), DERAILED_RS_IND: nullableNumber(stock, 'DERAILED_RS_IND'),
        DG_CAR_IND: nullableNumber(stock, 'DG_CAR_IND'), DG_RELEASED_CAR_IND: nullableNumber(stock, 'DG_RELEASED_CAR_IND'),
        typeDescEng: string(stock, 'typeDescEng'), typeDescFre: string(stock, 'typeDescFre') }
    }),
  }
}
