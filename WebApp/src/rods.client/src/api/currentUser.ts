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

  return response.json() as Promise<CurrentUserResponse>
}

