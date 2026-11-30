import { useCallback, useEffect, useMemo, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner, createTableColumn } from '@fluentui/react-components'
import { ArrowDownRegular, ArrowUpRegular } from '@fluentui/react-icons'
import { TSBDataGrid } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { getTeamRoles, type TeamRoleAssignment } from '../api/teamRoles'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceRefresh } from '../contexts/OccurrencePageActions'
import { sortTeamRoleAssignments, type TeamRoleSortColumn, type TeamRoleSortDirection } from '../utils/teamRoles'
import '../components/TSB/Section.css'
import './TeamRolesPage.css'

type RoleRow = TeamRoleAssignment & Record<string, unknown>

export const TeamRolesPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const { language, translate } = useLanguage()
  const [retry, setRetry] = useState(0)
  const [sort, setSort] = useState<{ column: TeamRoleSortColumn; direction: TeamRoleSortDirection }>({
    column: 'role', direction: 'ascending',
  })
  const userId = user?.userId ?? ''
  const key = JSON.stringify([userId, user?.rodsUserClassString, occNo, retry])
  const canView = !profileLoading && !profileError &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [state, setState] = useState<{
    key: string; rows: RoleRow[] | null; error: MessageKey | null
  }>({ key: '', rows: null, error: null })

  useEffect(() => {
    if (!canView) return
    const controller = new AbortController()
    getTeamRoles(userId, occNo, controller.signal)
      .then(rows => {
        if (!controller.signal.aborted) setState({ key, rows: rows.map(row => ({ ...row })), error: null })
      })
      .catch((reason: unknown) => {
        if (controller.signal.aborted) return
        const error = reason instanceof Error && isMessageKey(reason.message)
          ? reason.message : 'team_roles_load_failed'
        setState({ key, rows: null, error })
      })
    return () => controller.abort()
  }, [canView, key, occNo, userId])

  const loading = state.key !== key
  const refresh = useCallback(() => setRetry(value => value + 1), [])
  useRegisterOccurrenceRefresh(canView ? refresh : null, !loading)
  const sortedRows = useMemo(() => sortTeamRoleAssignments(
    state.rows ?? [], sort.column, sort.direction, language,
  ), [state.rows, sort, language])
  const sortHeader = useCallback((column: TeamRoleSortColumn, label: string) => {
    const selected = sort.column === column
    const order = selected
      ? translate(sort.direction === 'ascending' ? 'team_roles_sort_ascending' : 'team_roles_sort_descending')
      : translate('team_roles_sort_none')
    return <Button appearance="transparent" className="team-roles-sort-header"
      aria-label={`${label}, ${order}`} iconPosition="after"
      icon={selected ? sort.direction === 'ascending' ? <ArrowUpRegular fontSize={12} /> : <ArrowDownRegular fontSize={12} /> : undefined}
      onKeyDown={event => event.stopPropagation()}
      onClick={event => {
        event.stopPropagation()
        setSort(current => ({ column,
          direction: current.column === column && current.direction === 'ascending' ? 'descending' : 'ascending',
        }))
      }}>{label}</Button>
  }, [sort, translate])
  const columns = useMemo(() => [
    createTableColumn<RoleRow>({
      columnId: 'name', renderHeaderCell: () => sortHeader('name', translate('team_roles_name')),
      renderCell: row => row.name,
    }),
    createTableColumn<RoleRow>({
      columnId: 'role', renderHeaderCell: () => sortHeader('role', translate('team_roles_role')),
      renderCell: row => language === 'fr' ? row.roleFre : row.roleEng,
    }),
  ], [language, sortHeader, translate])

  if (profileLoading) return <Spinner label={translate('user_loading_profile')} />
  if (!canView) return <MessageBar intent="warning"><MessageBarBody>
    {translate(profileError ? 'user_load_failed' : user ? 'occurrences_no_access' : 'occurrences_sign_in')}
  </MessageBarBody></MessageBar>

  return <div className="team-roles-page">
    <section className="occurrence-form-section" aria-labelledby="team-roles-title" aria-busy={loading}>
      <h2 id="team-roles-title" className="section-head">{translate('team_roles_title')}</h2>
      <div className="team-roles-body occurrence-form-section-body">
        {loading ? <Spinner label={translate('team_roles_loading')} /> : state.error ?
          <MessageBar intent="error"><MessageBarBody role="alert">
            {translate(state.error)}{' '}<Button onClick={refresh}>{translate('search_retry')}</Button>
          </MessageBarBody></MessageBar> : state.rows?.length ?
            <TSBDataGrid<RoleRow> key={key} columns={columns} items={sortedRows} rowId="key"
              onRefresh={refresh} refreshLabel={translate('btn_refresh')}
              perPageLabel={translate('team_roles_per_page')} itemLabel={translate('team_roles_items')} /> :
            <p role="status">{translate('team_roles_empty')}</p>}
      </div>
    </section>
  </div>
}
