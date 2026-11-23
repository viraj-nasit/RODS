import type { TeamRoleAssignment } from '../api/teamRoles'
import type { Language } from '../contexts/LanguageContext'

export type TeamRoleSortColumn = 'name' | 'role'
export type TeamRoleSortDirection = 'ascending' | 'descending'

// CASS EnumsTeamRole: IIC, REGIONAL_MANAGER, DOI. Use IDs across both languages.
const priority = (roleId: number) => {
  switch (roleId) {
    case 21: return 0
    case 37: return 1
    case 17: return 2
    default: return 3
  }
}

export const sortTeamRoleAssignments = <T extends TeamRoleAssignment>(
  rows: T[], column: TeamRoleSortColumn, direction: TeamRoleSortDirection, language: Language,
): T[] => {
  const collator = new Intl.Collator(language, { sensitivity: 'base' })
  const role = (row: T) => language === 'fr' ? row.roleFre : row.roleEng
  const multiplier = direction === 'ascending' ? 1 : -1
  return [...rows].sort((a, b) => {
    const aPriority = priority(a.roleId)
    const bPriority = priority(b.roleId)
    if (aPriority !== bPriority) return aPriority - bPriority
    // Header sorting only changes the remaining members; priority groups stay fixed.
    if (aPriority < 3) return collator.compare(a.name, b.name)
    return multiplier * (column === 'role'
      ? collator.compare(role(a), role(b)) || collator.compare(a.name, b.name)
      : collator.compare(a.name, b.name) || collator.compare(role(a), role(b)))
  })
}
