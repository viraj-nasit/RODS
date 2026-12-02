import { useState } from 'react'
import { Button, createTableColumn, type TableColumnDefinition, type TableColumnSizingOptions } from '@fluentui/react-components'
import { DeleteRegular, EditRegular } from '@fluentui/react-icons'
import { TSBPagedDataGrid } from '@tsb/common-components'
import type { CauseCode } from '../api/occurrenceOverview'
import { useLanguage } from '../contexts/LanguageContext'

interface CauseRow extends CauseCode, Record<string, unknown> {}

const columnSizing: TableColumnSizingOptions = {
  code: { minWidth: 90, defaultWidth: 110, idealWidth: 110 },
  english: { minWidth: 150, defaultWidth: 350, idealWidth: 500 },
  actions: { minWidth: 80, defaultWidth: 80, idealWidth: 80 },
}

export const OccurrenceContributingCauses = ({ causes, canWrite, disabled, onEdit, onRemove, onRefresh }: {
  causes: CauseCode[]
  canWrite: boolean
  disabled: boolean
  onEdit: (id: number) => void
  onRemove: (id: number) => void
  onRefresh: () => void
}) => {
  const { translate } = useLanguage()
  const [page, setPage] = useState(1)
  const [startPage, setStartPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [sort, setSort] = useState<{ sortColumn: 'code' | 'english'; sortDirection: 'ascending' | 'descending' }>({
    sortColumn: 'code', sortDirection: 'ascending',
  })
  const rows: CauseRow[] = causes.map(cause => ({ ...cause }))
  rows.sort((a, b) => (a[sort.sortColumn] ?? '').localeCompare(b[sort.sortColumn] ?? '', 'en') *
    (sort.sortDirection === 'ascending' ? 1 : -1))
  const currentPage = Math.min(page, Math.max(1, Math.ceil(rows.length / pageSize)))
  const columns: TableColumnDefinition<CauseRow>[] = [
    createTableColumn({
      columnId: 'code',
      compare: (a, b) => (a.code ?? '').localeCompare(b.code ?? '', 'en'),
      renderHeaderCell: () => translate('overview_cause_code'),
      renderCell: row => row.code ?? '',
    }),
    createTableColumn({
      columnId: 'english',
      compare: (a, b) => a.english.localeCompare(b.english, 'en'),
      renderHeaderCell: () => translate('overview_cause_description'),
      renderCell: row => row.english,
    }),
    ...(canWrite ? [createTableColumn<CauseRow>({
      columnId: 'actions',
      renderHeaderCell: () => translate('overview_cause_actions'),
      renderCell: row => <div className="overview-cause-row-actions">
        <Button appearance="subtle" size="small" icon={<EditRegular />} disabled={disabled}
          title={translate('overview_cause_edit')} aria-label={`${translate('overview_cause_edit')}: ${row.code ?? ''} ${row.english}`}
          onClick={() => onEdit(row.id)} />
        <Button appearance="subtle" size="small" icon={<DeleteRegular />} disabled={disabled}
          title={translate('overview_cause_remove')} aria-label={`${translate('overview_cause_remove')}: ${row.code ?? ''} ${row.english}`}
          onClick={() => onRemove(row.id)} />
      </div>,
    })] : []),
  ]

  if (rows.length === 0) return <p>{translate('overview_no_contributing_causes')}</p>
  return <div className={`overview-causes-grid${rows.length <= 10 ? ' overview-causes-grid-single-page' : ''}`}>
    <TSBPagedDataGrid<CauseRow> columns={columns} items={rows.slice((currentPage - 1) * pageSize, currentPage * pageSize)}
      columnSizingOptions={columnSizing} autoFitColumns
      getRowId={row => row.id} totalItems={rows.length} recordsPerPage={pageSize} currentPage={currentPage}
      startPage={Math.min(startPage, Math.floor((currentPage - 1) / 10) * 10 + 1)}
      setStartPage={setStartPage} setCurrentPage={setPage}
      setRecordsPerPage={size => { setPageSize(size); setPage(1); setStartPage(1) }}
      sortState={sort} sortAndOrderBy={next => {
        if (next.sortColumn !== 'code' && next.sortColumn !== 'english') return
        setSort({ sortColumn: next.sortColumn, sortDirection: next.sortDirection })
        setPage(1); setStartPage(1)
      }}
      onRefresh={() => { if (!disabled) onRefresh() }}
      perPageLabel={translate('my_occurrences_per_page')} itemLabel={translate('my_occurrences_items')}
      refreshLabel={translate('my_occurrences_refresh')} />
  </div>
}
