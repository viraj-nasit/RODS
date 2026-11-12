import { useEffect, useId, useMemo, useRef, useState } from 'react'
import {
  Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface,
  DialogTitle, Input, MessageBar, MessageBarBody, Radio, RadioGroup, Select, Spinner,
} from '@fluentui/react-components'
import {
  getOccurrenceSearchLookup,
  type OccurrenceSearchCriteria,
  type SearchLookup,
  type SearchLookupOption,
  type SearchOccurrencesHandler,
} from '../../api/occurrenceSearch'
import { isMessageKey, useLanguage, type MessageKey } from '../../contexts/LanguageContext'
import './SearchOccurrences.css'

interface SearchOccurrencesDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  initialOccurrenceNumber?: string
  // The host executes the search, presents its existing grid, and opens selected records.
  onSearch?: SearchOccurrencesHandler
}

const lookupFields = [
  ['class', 'CLASS_ID', 'search_class'],
  ['occType', 'OCC_TYPE_ID', 'search_occurrence_type'],
  ['accIncType', 'ACC_INC_TYPE_ID', 'search_accident_type'],
  ['subdOwner', 'SUBD_OWNER_ID', 'search_subdivision_owner'],
  ['subdName', 'SUBD_NAME_ID', 'search_subdivision_name'],
  ['province', 'PROVINCE_ID', 'search_province'],
  ['cityTown', 'CITY_TOWN_ID', 'search_nearest_location'],
] as const satisfies ReadonlyArray<readonly [SearchLookup, keyof OccurrenceSearchCriteria, MessageKey]>

export const SearchOccurrencesDialog = ({
  open, onOpenChange, initialOccurrenceNumber = '', onSearch,
}: SearchOccurrencesDialogProps) => {
  const { language, translate } = useLanguage()
  const id = useId()
  const [criteria, setCriteria] = useState<OccurrenceSearchCriteria>({ OCC_NO: initialOccurrenceNumber })
  const [dateMode, setDateMode] = useState('date')
  const [mileage, setMileage] = useState('')
  const [error, setError] = useState<MessageKey | null>(null)
  const [isSearching, setIsSearching] = useState(false)
  const [retry, setRetry] = useState(0)
  const [lookups, setLookups] = useState<{
    language: string
    loading: boolean
    failed: boolean
    options: Partial<Record<SearchLookup, SearchLookupOption[]>>
  }>({ language, loading: true, failed: false, options: {} })
  const searchController = useRef<AbortController | null>(null)

  useEffect(() => {
    if (!open) return
    const controller = new AbortController()
    queueMicrotask(() => {
      if (controller.signal.aborted) return
      setLookups({ language, loading: true, failed: false, options: {} })
    })
    Promise.all(lookupFields.map(async ([lookup]) => [
      lookup, await getOccurrenceSearchLookup(lookup, language, controller.signal),
    ] as const))
      .then((entries) => {
        if (controller.signal.aborted) return
        setLookups({ language, loading: false, failed: false, options: Object.fromEntries(entries) })
      })
      .catch(() => {
        if (controller.signal.aborted) return
        setLookups({ language, loading: false, failed: true, options: {} })
      })
    return () => controller.abort()
  }, [open, language, retry])

  useEffect(() => () => searchController.current?.abort(), [open])

  const changeOpen = (nextOpen: boolean) => {
    if (!nextOpen) {
      searchController.current?.abort()
      searchController.current = null
      setIsSearching(false)
    }
    onOpenChange(nextOpen)
  }

  const submit = async () => {
    if (!onSearch || searchController.current || lookups.loading || lookups.failed || lookups.language !== language) return
    setError(null)
    if (dateMode === 'range' && criteria.DT_FROM && criteria.DT_TO && criteria.DT_FROM > criteria.DT_TO) {
      setError('reports_from_after_to')
      return
    }
    if (mileage && (!/^-?\d+(\.\d{1,2})?$/.test(mileage) || !Number.isFinite(Number(mileage)) || Math.abs(Number(mileage)) > 999.99)) {
      setError('search_invalid_mileage')
      return
    }
    const { OCC_DT, DT_FROM, DT_TO, OCC_NO, ...selected } = criteria
    const active: OccurrenceSearchCriteria = { ...selected }
    if (OCC_NO?.trim()) active.OCC_NO = OCC_NO.trim()
    if (dateMode === 'date') {
      if (OCC_DT) active.OCC_DT = OCC_DT
    } else {
      if (DT_FROM) active.DT_FROM = DT_FROM
      if (DT_TO) active.DT_TO = DT_TO
    }
    if (mileage) active.SUBD_MILEAGE = Number(mileage)
    const request = Object.fromEntries(Object.entries(active).filter(([, value]) => value !== undefined))
    const controller = new AbortController()
    searchController.current = controller
    setIsSearching(true)
    try {
      await onSearch(request, controller.signal)
      if (!controller.signal.aborted) changeOpen(false)
    } catch (reason: unknown) {
      if (!controller.signal.aborted) setError(reason instanceof Error && isMessageKey(reason.message)
        ? reason.message : 'search_failed')
    } finally {
      if (searchController.current === controller) {
        searchController.current = null
        setIsSearching(false)
      }
    }
  }

  const busyLookups = lookups.loading || lookups.language !== language
  const optionElements = useMemo(() => Object.fromEntries(lookupFields.map(([lookup]) => {
    const parentId = lookup === 'subdName' ? criteria.SUBD_OWNER_ID
      : lookup === 'cityTown' ? criteria.PROVINCE_ID : undefined
    const options = (lookups.options[lookup] ?? []).filter((option) =>
      parentId === undefined || option.parentId === parentId)
    return [lookup, options.map((option) => <option key={option.id} value={option.id}>{option.label}</option>)]
  })), [criteria.PROVINCE_ID, criteria.SUBD_OWNER_ID, lookups.options])
  const mileageInput = (
    <div className="occurrence-search-row" key="mileage">
      <label htmlFor={`${id}-mileage`}>{translate('search_subdivision_mileage')}</label>
      <Input id={`${id}-mileage`} inputMode="decimal" placeholder="000.00" value={mileage}
        onChange={(_event, data) => setMileage(data.value)}
        onBlur={() => {
          if (!/^-?\d+(\.\d{1,2})?$/.test(mileage) || !Number.isFinite(Number(mileage))) return
          const value = Number(mileage)
          const [whole, fraction] = Math.abs(value).toFixed(2).split('.')
          setMileage(`${value < 0 ? '-' : ''}${whole.padStart(3, '0')}.${fraction}`)
        }} />
    </div>
  )

  return (
    <Dialog open={open} onOpenChange={(_event, data) => changeOpen(data.open)}>
      <DialogSurface className="occurrence-search-dialog">
        <form onSubmit={(event) => { event.preventDefault(); void submit() }}>
          <DialogBody>
            <DialogTitle>{translate('search_title')}</DialogTitle>
            <DialogContent>
              {!onSearch && <MessageBar intent="info"><MessageBarBody>{translate('search_not_connected')}</MessageBarBody></MessageBar>}
              {error && <MessageBar intent="error"><MessageBarBody>{translate(error)}</MessageBarBody></MessageBar>}
              {busyLookups && <Spinner size="tiny" label={translate('search_loading_lookups')} />}
              {lookups.failed && <MessageBar intent="error"><MessageBarBody>
                {translate('search_lookups_failed')}{' '}
                <Button type="button" onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
              </MessageBarBody></MessageBar>}
              <fieldset className="occurrence-search-fields" disabled={isSearching} aria-busy={isSearching}>
                <div className="occurrence-search-row">
                  <label htmlFor={`${id}-number`}>{translate('search_occurrence_number')}</label>
                  <Input id={`${id}-number`} maxLength={20} value={criteria.OCC_NO ?? ''}
                    aria-describedby={`${id}-number-hint`}
                    onChange={(_event, data) => setCriteria((current) => ({ ...current, OCC_NO: data.value }))} />
                </div>
                <p id={`${id}-number-hint`} className="occurrence-search-hint">{translate('search_number_hint')}</p>
                <div className="occurrence-search-row">
                  <span id={`${id}-date-mode`}>{translate('search_date_type')}</span>
                  <RadioGroup layout="horizontal" aria-labelledby={`${id}-date-mode`} value={dateMode}
                    onChange={(_event, data) => { setDateMode(data.value); setError(null) }}>
                    <Radio value="date" label={translate('search_date')} />
                    <Radio value="range" label={translate('search_date_range')} />
                  </RadioGroup>
                </div>
                {([
                  ['OCC_DT', 'search_date', dateMode !== 'date'],
                  ['DT_FROM', 'search_date_from', dateMode !== 'range'],
                  ['DT_TO', 'search_date_to', dateMode !== 'range'],
                ] as const).map(([field, label, disabled]) => (
                  <div className="occurrence-search-row" key={field}>
                    <label htmlFor={`${id}-${field}`}>{translate(label)}</label>
                    <Input id={`${id}-${field}`} type="date" disabled={disabled} value={criteria[field] ?? ''}
                      onChange={(_event, data) => setCriteria((current) => ({ ...current, [field]: data.value }))} />
                  </div>
                ))}
                {lookupFields.map(([lookup, field, label]) => {
                  return <div key={field}>
                    {lookup === 'province' && mileageInput}
                    <div className="occurrence-search-row">
                      <label htmlFor={`${id}-${field}`}>{translate(label)}</label>
                      <Select id={`${id}-${field}`} disabled={busyLookups || lookups.failed}
                        value={criteria[field] ?? ''} onChange={(_event, data) => {
                          setCriteria((current) => ({
                            ...current, [field]: data.value ? Number(data.value) : undefined,
                            ...(lookup === 'subdOwner' ? { SUBD_NAME_ID: undefined } : {}),
                            ...(lookup === 'province' ? { CITY_TOWN_ID: undefined } : {}),
                          }))
                        }}>
                        <option value="">{translate('search_any')}</option>
                        {optionElements[lookup]}
                      </Select>
                    </div>
                  </div>
                })}
              </fieldset>
            </DialogContent>
            <DialogActions>
              {isSearching && <Spinner size="tiny" label={translate('search_searching')} />}
              <Button type="submit" appearance="primary" disabled={!onSearch || isSearching || busyLookups || lookups.failed}>
                {translate('search_submit')}
              </Button>
              <Button type="button" disabled={isSearching} onClick={() => {
                setCriteria({}); setDateMode('date'); setMileage(''); setError(null)
              }}>{translate('reports_clear')}</Button>
              <Button type="button" onClick={() => changeOpen(false)}>{translate('search_close')}</Button>
            </DialogActions>
          </DialogBody>
        </form>
      </DialogSurface>
    </Dialog>
  )
}
