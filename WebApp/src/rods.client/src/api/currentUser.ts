export interface CurrentUserResponse {
  UserID: string
  UserFullName: string
  UserWindowsID?: string | null
  CASSIndividualID?: number | null
  RODSUserClass?: number | null
  RODSUserClassString?: string | null
}

const configuredApiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()
const apiBaseUrl = (configuredApiBaseUrl || '/api').replace(/\/$/, '')

const userClassNames = ['RODS_ADMIN', 'RODS_USERS', 'NO_ACCESS'] as const

const asRecord = (value: unknown) =>
  value && typeof value === 'object' ? (value as Record<string, unknown>) : {}

const readString = (record: Record<string, unknown>, keys: string[]) => {
  for (const key of keys) {
    const value = record[key]
    if (typeof value === 'string' && value.trim()) return value.trim()
  }
  return ''
}

const readNumber = (record: Record<string, unknown>, keys: string[]) => {
  for (const key of keys) {
    const value = record[key]
    if (typeof value === 'number' && Number.isFinite(value)) return value
  }
  return null
}

export const getCurrentUser = async (
  userId: string,
  signal?: AbortSignal,
): Promise<CurrentUserResponse> => {
  const response = await fetch(
    `${apiBaseUrl}/Security/GetCurrentUser/${encodeURIComponent(userId)}`,
    {
      headers: { Accept: 'application/json' },
      signal,
    },
  )

  if (!response.ok) {
    throw new Error(`Unable to load the RODS user profile (${response.status}).`)
  }

  const record = asRecord(await response.json())
  const rodsUserClass = readNumber(record, ['RODSUserClass', 'rodsUserClass'])
  const rodsUserClassString =
    readString(record, ['RODSUserClassString', 'rodsUserClassString']) ||
    (rodsUserClass != null ? userClassNames[rodsUserClass] : '') ||
    null

  return {
    UserID: readString(record, ['UserID', 'userID', 'userId']),
    UserFullName: readString(record, ['UserFullName', 'userFullName']),
    UserWindowsID: readString(record, ['UserWindowsID', 'userWindowsID']) || null,
    CASSIndividualID: readNumber(record, ['CASSIndividualID', 'cassIndividualID']),
    RODSUserClass: rodsUserClass,
    RODSUserClassString: rodsUserClassString,
  }
}

