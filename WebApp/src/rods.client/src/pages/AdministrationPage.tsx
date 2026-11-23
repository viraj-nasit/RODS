import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import {
  Button,
  Checkbox,
  Dropdown,
  Input,
  MessageBar,
  MessageBarBody,
  Option,
  SearchBox,
  Tooltip,
  createTableColumn,
  useRestoreFocusTarget,
  type TableColumnDefinition,
} from '@fluentui/react-components'
import { EditRegular } from '@fluentui/react-icons'
import { TSBDataGrid, TSBDrawer } from '@tsb/common-components'
import {
  adminTables,
  getAdminRecords,
  saveAdminRecord,
  type AdminRecord,
  type AdminTable,
} from '../api/administration'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { useLanguage } from '../contexts/LanguageContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import './AdministrationPage.css'

const emptyRecord = (table: AdminTable): AdminRecord => ({
  id: 0,
  descEng: '',
  descFre: '',
  status: 0,
  lastUpdateUser: '',
  lastUpdateDt: null,
  fields: Object.fromEntries(table.fields.map((field) => [field.name, ''])),
})

interface AdminGridRow extends AdminRecord {
  [key: string]: unknown
}

const compareText = (left: string, right: string) =>
  left.localeCompare(right, undefined, { sensitivity: 'base' })

// LAST_UPDATE_USER is 10 characters, same as the other rows (MCCORDI, RACINEJ).
const windowsUserId = (userId: string) =>
  userId.replace(/^TSB\\/i, '').slice(0, 10).toUpperCase()

const timestamp = () => {
  const date = new Date()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')
  const seconds = String(date.getSeconds()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}T${hours}:${minutes}:${seconds}`
}

const formatUpdated = (value: string | null) => {
  if (!value) return ''
  const match = /^(\d{4}-\d{2}-\d{2})[T ](\d{2}:\d{2})/.exec(value)
  if (match) return `${match[1]} ${match[2]}`
  return value
}

export const AdministrationPage = () => {
  const { translate, formatMessage } = useLanguage()
  const { user } = useCurrentUser()
  const restoreFocusTarget = useRestoreFocusTarget()
  const [tableKey, setTableKey] = useState('yardOwner')
  const [records, setRecords] = useState<AdminRecord[]>([])
  const [lookups, setLookups] = useState<Record<string, AdminRecord[]>>({})
  const [isLoading, setIsLoading] = useState(false)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [draft, setDraft] = useState<AdminRecord | null>(null)
  const [originalDraft, setOriginalDraft] = useState<AdminRecord | null>(null)
  const [pendingAction, setPendingAction] = useState<{ run: () => void } | null>(null)
  const savingRef = useRef(false)
  const translateRef = useRef(translate)
  const [refreshCount, setRefreshCount] = useState(0)
  const [filterText, setFilterText] = useState('')

  useEffect(() => { translateRef.current = translate }, [translate])

  const dirty = Boolean(draft && originalDraft && JSON.stringify(draft) !== JSON.stringify(originalDraft))
  const discard = useCallback(() => {
    setDraft(null)
    setOriginalDraft(null)
  }, [])
  const beginEdit = useCallback((record: AdminRecord) => {
    setDraft(structuredClone(record))
    setOriginalDraft(structuredClone(record))
  }, [])
  const requestAction = useCallback((run: () => void) => {
    if (savingRef.current) return
    if (dirty) setPendingAction({ run })
    else run()
  }, [dirty])

  useEffect(() => {
    if (!notice) return
    const timer = window.setTimeout(() => setNotice(''), 5000)
    return () => window.clearTimeout(timer)
  }, [notice])

  const table = adminTables.find((item) => item.key === tableKey) ?? null

  useEffect(() => {
    const controller = new AbortController()
    queueMicrotask(() => {
      if (controller.signal.aborted) return
      setIsLoading(Boolean(table))
      setError('')
      setNotice('')
      if (!table) setRecords([])
    })
    if (!table) return () => controller.abort()

    getAdminRecords(table, controller.signal)
      .then((rows) => {
        if (!controller.signal.aborted) setRecords(rows)
      })
      .catch(() => {
        if (!controller.signal.aborted) {
          setRecords([])
          setError(translateRef.current('admin_load_failed'))
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setIsLoading(false)
      })

    return () => controller.abort()
  }, [refreshCount, table])

  useEffect(() => {
    const needed = new Set(table?.fields.map((field) => field.kind) ?? [])
    const requests: Array<['province' | 'subdOwner', AdminTable]> = []
    if (needed.has('province') && !lookups.province) {
      const provinceTable = adminTables.find((item) => item.key === 'province')
      if (provinceTable) requests.push(['province', provinceTable])
    }
    if (needed.has('subdOwner') && !lookups.subdOwner) {
      const ownerTable = adminTables.find((item) => item.key === 'subdOwner')
      if (ownerTable) requests.push(['subdOwner', ownerTable])
    }
    if (requests.length === 0) return

    const controller = new AbortController()
    requests.forEach(([kind, source]) => {
      getAdminRecords(source, controller.signal)
        .then((rows) => {
          if (!controller.signal.aborted) {
            setLookups((current) => ({ ...current, [kind]: rows }))
          }
        })
        .catch(() => {
          if (!controller.signal.aborted) setLookups((current) => ({ ...current, [kind]: [] }))
        })
    })

    return () => controller.abort()
  }, [lookups.province, lookups.subdOwner, table])

  const lookupLabel = useCallback(
    (kind: 'province' | 'subdOwner', id: string) =>
      lookups[kind]?.find((item) => String(item.id) === id)?.descEng ?? id,
    [lookups],
  )

  const columns = useMemo(() => {
    if (!table) return []
    const fieldValue = (record: AdminGridRow, name: string) => record.fields[name] ?? ''
    const displayField = (record: AdminGridRow, name: string, kind: AdminTable['fields'][number]['kind']) =>
      kind === 'province' || kind === 'subdOwner'
        ? lookupLabel(kind, fieldValue(record, name))
        : fieldValue(record, name)

    const definitions: TableColumnDefinition<AdminGridRow>[] = [
      createTableColumn<AdminGridRow>({
        columnId: 'descEng',
        compare: (left, right) => compareText(left.descEng, right.descEng),
        renderHeaderCell: () =>
          translate(table.frenchName ? 'admin_desc_eng' : 'admin_table_city_town'),
        renderCell: (item) => item.descEng,
      }),
    ]

    if (table.frenchName) {
      definitions.push(
        createTableColumn<AdminGridRow>({
          columnId: 'descFre',
          compare: (left, right) => compareText(left.descFre, right.descFre),
          renderHeaderCell: () => translate('admin_desc_fre'),
          renderCell: (item) => item.descFre,
        }),
      )
    }

    table.fields.forEach((field) => {
      definitions.push(
        createTableColumn<AdminGridRow>({
          columnId: field.name,
          compare: (left, right) => {
            if (field.kind === 'number' || field.kind === 'decimal') {
              return Number(fieldValue(left, field.name) || 0) - Number(fieldValue(right, field.name) || 0)
            }
            return compareText(displayField(left, field.name, field.kind), displayField(right, field.name, field.kind))
          },
          renderHeaderCell: () => translate(field.labelKey),
          renderCell: (item) => displayField(item, field.name, field.kind),
        }),
      )
    })

    definitions.push(
      createTableColumn<AdminGridRow>({
        columnId: 'active',
        compare: (left, right) => left.status - right.status,
        renderHeaderCell: () => translate('admin_active'),
        renderCell: (item) => (item.status === 0 ? translate('btn_yes') : translate('btn_no')),
      }),
      createTableColumn<AdminGridRow>({
        columnId: 'updated',
        compare: (left, right) => compareText(left.lastUpdateDt ?? '', right.lastUpdateDt ?? ''),
        renderHeaderCell: () => translate('admin_updated'),
        renderCell: (item) => formatUpdated(item.lastUpdateDt),
      }),
      createTableColumn<AdminGridRow>({
        columnId: 'updatedBy',
        compare: (left, right) => compareText(left.lastUpdateUser, right.lastUpdateUser),
        renderHeaderCell: () => translate('admin_updated_by'),
        renderCell: (item) => item.lastUpdateUser,
      }),
      createTableColumn<AdminGridRow>({
        columnId: 'edit',
        renderHeaderCell: () => '',
        renderCell: (item) => (
          <Tooltip content={translate('admin_edit')} relationship="label">
            <Button
              appearance="subtle"
              aria-label={translate('admin_edit')}
              icon={<EditRegular />}
              onClick={(event) => {
                event.stopPropagation()
                requestAction(() => beginEdit(item))
              }}
            />
          </Tooltip>
        ),
      }),
    )

    return definitions
  }, [beginEdit, lookupLabel, requestAction, table, translate])

  const visibleRecords = useMemo(() => {
    const query = filterText.trim().toLocaleLowerCase()
    if (!query) return records
    return records.filter(
      (record) =>
        record.descEng.toLocaleLowerCase().includes(query) ||
        record.descFre.toLocaleLowerCase().includes(query),
    )
  }, [filterText, records])

  const updateDraft = (patch: Partial<AdminRecord>) => {
    setDraft((current) => (current ? { ...current, ...patch } : current))
  }

  const updateField = (name: string, value: string) => {
    setDraft((current) =>
      current ? { ...current, fields: { ...current.fields, [name]: value } } : current,
    )
  }

  const save = async (): Promise<boolean> => {
    if (!table || !draft || savingRef.current) return false
    if (!draft.descEng.trim()) {
      setError(translate('admin_required'))
      return false
    }

    savingRef.current = true
    setIsSaving(true)
    setError('')
    setNotice('')
    try {
      const saved = await saveAdminRecord(table, {
        ...draft,
        descEng: draft.descEng.trim(),
        descFre: draft.descFre.trim(),
        lastUpdateUser: windowsUserId(user?.username || user?.userId || ''),
        lastUpdateDt: timestamp(),
      })
      if (!saved) {
        setError(translate('admin_save_failed'))
        return false
      }
      setRecords(await getAdminRecords(table))
      discard()
      setNotice(translate('admin_saved'))
      return true
    } catch {
      setError(translate('admin_save_failed'))
      return false
    } finally {
      savingRef.current = false
      setIsSaving(false)
    }
  }

  const saveAndContinue = async () => {
    const action = pendingAction
    if (await save()) {
      setPendingAction(null)
      action?.run()
    }
  }
  const discardAndContinue = () => {
    const action = pendingAction
    setPendingAction(null)
    discard()
    action?.run()
  }
  useNavigationGuard({ dirty, save, discard })

  return (
    <section className="admin-page" aria-label={translate('admin_title')}>
      <h1>{translate('admin_title')}</h1>

      <div className="admin-toolbar">
        <label className="admin-label" htmlFor="admin-table">
          {translate('admin_table')}
        </label>
        <Dropdown
          id="admin-table"
          placeholder={translate('admin_select_table')}
          value={table ? translate(table.labelKey) : ''}
          selectedOptions={table ? [table.key] : []}
          onOptionSelect={(_event, data) => {
            const nextTableKey = data.optionValue ?? ''
            if (nextTableKey === tableKey) return
            requestAction(() => {
              discard()
              setTableKey(nextTableKey)
              setFilterText('')
            })
          }}
        >
          {adminTables.map((item) => (
            <Option key={item.key} value={item.key}>
              {translate(item.labelKey)}
            </Option>
          ))}
        </Dropdown>
        {table && (
          <SearchBox
            className="admin-filter"
            aria-label={translate('admin_filter_placeholder')}
            placeholder={translate('admin_filter_placeholder')}
            value={filterText}
            dismiss={filterText ? { 'aria-label': translate('admin_clear_filter') } : undefined}
            onChange={(_event, data) => setFilterText(data.value)}
          />
        )}
        {table && (
          <Button className="admin-primary" appearance="primary" onClick={() => requestAction(() => beginEdit(emptyRecord(table)))}>
            {formatMessage('admin_add', translate(table.labelKey))}
          </Button>
        )}
      </div>

      {error && (
        <MessageBar className="admin-message" intent="error">
          <MessageBarBody>{error}</MessageBarBody>
        </MessageBar>
      )}
      {notice && !error && (
        <MessageBar className="admin-message" intent="success">
          <MessageBarBody>{notice}</MessageBarBody>
        </MessageBar>
      )}

      {table && (
        <>
          {!isLoading && !error && records.length === 0 && (
            <p className="admin-empty">{translate('admin_empty')}</p>
          )}
          {!isLoading && !error && records.length > 0 && visibleRecords.length === 0 && (
            <p className="admin-empty">{translate('admin_filter_empty')}</p>
          )}

          {visibleRecords.length > 0 && (
            <div className="admin-grid">
              <TSBDataGrid<AdminGridRow>
                key={`${table.key}:${filterText}`}
                items={visibleRecords as AdminGridRow[]}
                columns={columns}
                getRowId={(item) => item.id}
                defaultSortColumn="descEng"
                defaultSortDirection="ascending"
                onRefresh={() => requestAction(() => { discard(); setRefreshCount((count) => count + 1) })}
                perPageLabel={translate('admin_per_page')}
                itemLabel={translate('admin_items')}
                refreshLabel={translate('admin_refresh')}
              />
            </div>
          )}
        </>
      )}

      <TSBDrawer
        title={
          table
            ? `${translate(table.labelKey)} — ${translate(draft && draft.id > 0 ? 'admin_edit_record' : 'admin_new')}`
            : translate('admin_title')
        }
        isOpen={draft !== null}
        onClose={() => requestAction(discard)}
        onSave={() => void save()}
        saveDisabled={isSaving}
      >
        {draft && table && (
          <div className="admin-drawer-form">
            <div className="admin-form-row">
              <span className="admin-label">{translate('admin_active')}</span>
              <Checkbox
                input={{ ...restoreFocusTarget, as: 'input' }}
                checked={draft.status === 0}
                label={translate('admin_active')}
                onChange={(_event, data) => updateDraft({ status: data.checked ? 0 : 1 })}
              />
            </div>
            <div className="admin-form-row">
              <label className="admin-label" htmlFor="admin-desc-eng">
                {translate(table.frenchName ? 'admin_desc_eng' : 'admin_table_city_town')}
              </label>
              <Input
                id="admin-desc-eng"
                input={{ ...restoreFocusTarget, as: 'input' }}
                value={draft.descEng}
                onChange={(_event, data) => updateDraft({ descEng: data.value })}
              />
            </div>
            {table.frenchName && (
              <div className="admin-form-row">
                <label className="admin-label" htmlFor="admin-desc-fre">
                  {translate('admin_desc_fre')}
                </label>
                <Input
                  id="admin-desc-fre"
                  input={{ ...restoreFocusTarget, as: 'input' }}
                  value={draft.descFre}
                  onChange={(_event, data) => updateDraft({ descFre: data.value })}
                />
              </div>
            )}
            {table.fields.map((field) => (
              <div className="admin-form-row" key={field.name}>
                <label className="admin-label" htmlFor={`admin-${field.name}`}>
                  {translate(field.labelKey)}
                </label>
                {field.kind === 'province' || field.kind === 'subdOwner' ? (
                  <Dropdown
                    id={`admin-${field.name}`}
                    button={{ ...restoreFocusTarget, as: 'button' }}
                    placeholder={translate('admin_select')}
                    value={lookupLabel(field.kind, draft.fields[field.name] ?? '')}
                    selectedOptions={draft.fields[field.name] ? [draft.fields[field.name]] : []}
                    onOptionSelect={(_event, data) => updateField(field.name, data.optionValue ?? '')}
                  >
                    {(lookups[field.kind] ?? []).map((option) => (
                      <Option key={option.id} value={String(option.id)}>
                        {option.descEng}
                      </Option>
                    ))}
                  </Dropdown>
                ) : (
                  <Input
                    id={`admin-${field.name}`}
                    input={{ ...restoreFocusTarget, as: 'input' }}
                    value={draft.fields[field.name] ?? ''}
                    onChange={(_event, data) => updateField(field.name, data.value)}
                  />
                )}
              </div>
            ))}
          </div>
        )}
      </TSBDrawer>
      <UnsavedChangesDialog open={pendingAction !== null} busy={isSaving}
        onYes={() => void saveAndContinue()} onNo={discardAndContinue} onCancel={() => setPendingAction(null)} />
    </section>
  )
}
