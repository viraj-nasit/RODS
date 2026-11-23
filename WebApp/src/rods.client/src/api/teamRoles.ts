export interface TeamRoleAssignment {
  key: string
  name: string
  roleId: number
  roleEng: string
  roleFre: string
}

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const read = (record: Record<string, unknown>, name: string) =>
  record[name] ?? record[name[0].toUpperCase() + name.slice(1)]

export const getTeamRoles = async (userId: string, occNo: string, signal: AbortSignal): Promise<TeamRoleAssignment[]> => {
  const response = await fetch(`${apiBaseUrl}/teamRoles/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`, {
    headers: { Accept: 'application/json' }, signal,
  })
  if (response.status === 403) throw new Error('team_roles_no_access')
  if (response.status === 404) throw new Error('occurrences_not_found')
  if (!response.ok) throw new Error('team_roles_load_failed')
  const rows = await response.json() as Record<string, unknown>[]
  return rows.map(row => {
    const individual = (read(row, 'individual') ?? {}) as Record<string, unknown>
    const role = (read(row, 'teamRole') ?? {}) as Record<string, unknown>
    return {
      key: `${read(row, 'individualID')}-${read(row, 'teamRoleID')}`,
      name: read(individual, 'fullName') as string ?? '',
      roleId: read(row, 'teamRoleID') as number,
      roleEng: read(role, 'displayEng') as string ?? '',
      roleFre: read(role, 'displayFre') as string ?? '',
    }
  })
}
