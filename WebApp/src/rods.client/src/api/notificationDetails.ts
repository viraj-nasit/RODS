import type { Language } from '../contexts/LanguageContext'

export interface OtherReport {
  otherReportsReceivedId: number
}

export interface InvestigationTeam {
  reportedById: number | null
  reportingCoId: number | null
  reportedDt: string | null
  reportedTime: number | null
  reportTakenByCassIndId: number | null
  reportTakenByCassWindowsId: string | null
  agencyNotifiedId: number | null
  investTeamOtherRpt: OtherReport[]
}

export interface NotificationDetails {
  occId: number
  occNo: string
  occDt: string
  canWrite: boolean
  investigationTeam: InvestigationTeam
}

export interface NotificationLookup {
  id: number
  descEng: string
  descFre: string
  status: number
}

export interface ReportTakenByUser {
  id: number
  fullName: string
  windowsId: string
}

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (record: Record<string, unknown>, name: string) =>
  record[name] ?? record[name[0].toUpperCase() + name.slice(1)]

const request = async (path: string, signal?: AbortSignal, body?: unknown): Promise<unknown> => {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    method: body === undefined ? 'GET' : 'PUT',
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: body === undefined ? undefined : JSON.stringify(body), signal,
  })
  if (response.status === 403) throw new Error('notification_no_access')
  if (!response.ok) throw new Error(body === undefined ? 'notification_load_failed' : 'notification_save_failed')
  return response.json()
}

export const getNotificationDetails = async (userId: string, occNo: string, signal?: AbortSignal): Promise<NotificationDetails> => {
  const record = await request(`/notificationdetails/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`, signal) as Record<string, unknown>
  const team = read(record, 'investigationTeam') as Record<string, unknown> | null
  if (!team) throw new Error('notification_load_failed')
  const number = (key: string) => read(team, key) as number | null ?? null
  return {
    occId: read(record, 'occId') as number,
    occNo: read(record, 'occNo') as string,
    occDt: read(record, 'occDt') as string,
    canWrite: read(record, 'canWrite') === true,
    investigationTeam: {
      reportedById: number('reportedById'), reportingCoId: number('reportingCoId'),
      reportedDt: read(team, 'reportedDt') as string | null ?? null,
      reportedTime: number('reportedTime'), reportTakenByCassIndId: number('reportTakenByCassIndId'),
      reportTakenByCassWindowsId: read(team, 'reportTakenByCassWindowsId') as string | null ?? null,
      agencyNotifiedId: number('agencyNotifiedId'),
      investTeamOtherRpt: ((read(team, 'investTeamOtherRpt') ?? []) as Record<string, unknown>[])
        .map(row => ({ otherReportsReceivedId: read(row, 'otherReportsReceivedId') as number })),
    },
  }
}

export const saveNotificationDetails = async (userId: string, details: NotificationDetails) => {
  const result = await request(`/notificationdetails?userId=${encodeURIComponent(userId)}`, undefined, details)
  if (result !== true) throw new Error('notification_save_failed')
}

export type NotificationLookupName = 'reportedBy' | 'reportingCo' | 'agencyNotified' | 'otherReportsReceived'

export const getNotificationLookup = async (name: NotificationLookupName, language: Language, signal: AbortSignal): Promise<NotificationLookup[]> => {
  const rows = await request(`/lookups/${name}?lang=${language}&filter=All`, signal) as Record<string, unknown>[]
  return rows.map(row => ({
    id: read(row, `${name}Id`) as number,
    descEng: read(row, 'descEng') as string ?? '',
    descFre: read(row, 'descFre') as string ?? '',
    status: read(row, 'status') as number,
  }))
}

export const getReportTakenByUsers = async (signal: AbortSignal): Promise<ReportTakenByUser[]> => {
  const rows = await request('/notificationdetails/GetReportTakenByUsers', signal) as Record<string, unknown>[]
  return rows.map(row => ({ id: read(row, 'individualID') as number,
    fullName: read(row, 'fullName') as string, windowsId: read(row, 'windowsID') as string }))
}
