import { useEffect, useId, useRef, useState, type ReactNode } from 'react'
import { TSBDrawer, TSBDropdown, TSBField } from '@tsb/common-components'
import { Button, Input, MessageBar, MessageBarBody, Radio, RadioGroup, Spinner } from '@fluentui/react-components'
import { SearchRegular } from '@fluentui/react-icons'
import {
  getOccurrenceSearchLookup, type OccurrenceSearchCriteria, type SearchLookup,
  type SearchLookupOption, type SearchOccurrencesHandler,
} from '../../api/occurrenceSearch'
import { isMessageKey, useLanguage, type MessageKey } from '../../contexts/LanguageContext'
import { TSBDatePickerV9 } from '../TSB/TSBDatePickerV9'
import ValidationSummaryBanner from '../ValidationSummaryBanner'
import './SearchOccurrences.css'

interface SearchOccurrencesPanelProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  occurrenceNumber: string
  onOccurrenceNumberChange: (value: string) => void
  onClear: () => void
  children?: ReactNode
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

export const SearchOccurrencesPanel = ({
  open, onOpenChange, occurrenceNumber, onOccurrenceNumberChange, onClear, children, onSearch,
}: SearchOccurrencesPanelProps) => {
  const { language, translate, translateMessage } = useLanguage()
  const id = useId()
  const [criteria, setCriteria] = useState<OccurrenceSearchCriteria>({})
  const [dateMode, setDateMode] = useState('date')
  const [mileage, setMileage] = useState('')
  const [validationErrors, setValidationErrors] = useState<MessageKey[]>([])
  const [error, setError] = useState<MessageKey | null>(null)
  const [isSearching, setIsSearching] = useState(false)
  const [retry, setRetry] = useState(0)
  const [resetKey, setResetKey] = useState(0)
  const [lookups, setLookups] = useState<{
    language: string; loading: boolean; failed: boolean
    options: Partial<Record<SearchLookup, SearchLookupOption[]>>
  }>({ language, loading: true, failed: false, options: {} })
  const searchController = useRef<AbortController | null>(null)

  useEffect(() => {
    const controller = new AbortController()
    queueMicrotask(() => {
      if (!controller.signal.aborted) setLookups({ language, loading: true, failed: false, options: {} })
    })
    Promise.all(lookupFields.map(async ([lookup]) => [
      lookup, await getOccurrenceSearchLookup(lookup, language, controller.signal),
    ] as const)).then((entries) => {
      if (!controller.signal.aborted) {
        setLookups({ language, loading: false, failed: false, options: Object.fromEntries(entries) })
      }
    }).catch(() => {
      if (!controller.signal.aborted) setLookups({ language, loading: false, failed: true, options: {} })
    })
    return () => controller.abort()
  }, [language, retry])

  useEffect(() => () => searchController.current?.abort(), [open])

  useEffect(() => {
    if (open) return
    searchController.current?.abort()
    searchController.current = null
    let active = true
    queueMicrotask(() => {
      if (!active) return
      setCriteria({})
      setDateMode('date')
      setMileage('')
      setValidationErrors([])
      setError(null)
      setIsSearching(false)
      setResetKey((value) => value + 1)
    })
    return () => { active = false }
  }, [open])

  const changeOpen = (nextOpen: boolean) => {
    if (!nextOpen) {
      searchController.current?.abort()
      searchController.current = null
      setIsSearching(false)
    }
    onOpenChange(nextOpen)
  }

  const busyLookups = lookups.loading || lookups.language !== language
  const submit = async () => {
    if (!onSearch || searchController.current) return
    setError(null)
    const { OCC_DT, DT_FROM, DT_TO, ...selected } = criteria
    const active: OccurrenceSearchCriteria = { ...selected }
    if (occurrenceNumber.trim()) active.OCC_NO = occurrenceNumber.trim()
    if (dateMode === 'date') {
      if (OCC_DT) active.OCC_DT = OCC_DT
    } else {
      if (DT_FROM) active.DT_FROM = DT_FROM
      if (DT_TO) active.DT_TO = DT_TO
    }
    const mileageValue = mileage.trim()
    const errors: MessageKey[] = []
    if (mileageValue) {
      if (!/^-?\d+(\.\d{1,2})?$/.test(mileageValue) || !Number.isFinite(Number(mileageValue)) || Math.abs(Number(mileageValue)) > 999.99) {
        errors.push('search_invalid_mileage')
      } else active.SUBD_MILEAGE = Number(mileageValue)
    }
    if (active.DT_FROM && active.DT_TO && active.DT_FROM > active.DT_TO) errors.push('reports_from_after_to')
    const request = Object.fromEntries(Object.entries(active).filter(([, value]) => value !== undefined))
    if (Object.keys(request).length === 0 && !errors.length) errors.push('search_criteria_required')
    setValidationErrors(errors)
    if (errors.length || busyLookups || lookups.failed) return

    const controller = new AbortController()
    searchController.current = controller
    setIsSearching(true)
    try {
      await onSearch(request, controller.signal)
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

  const renderLookup = (lookup: SearchLookup, topRow = false) => {
    const [, field, label] = lookupFields.find(([name]) => name === lookup)!
    const parentId = lookup === 'subdName' ? criteria.SUBD_OWNER_ID
      : lookup === 'cityTown' ? criteria.PROVINCE_ID : undefined
    const options = (lookups.options[lookup] ?? []).filter((option) =>
      parentId === undefined || option.parentId === parentId)
    return <TSBField label={translate(label)} translator={translateMessage} orientation={topRow ? 'horizontal' : 'vertical'}
      className={topRow ? 'find-occurrence-inline-field' : 'occurrence-search-field'}>
      <TSBDropdown id={`${id}-${field}`} options={options.map((option) => ({ ID: option.id, Display: option.label }))}
        value={criteria[field]} placeholder={translate('search_select')} translator={translateMessage}
        valueType="number" clearable style={{ width: '100%' }}
        disabled={isSearching || busyLookups || lookups.failed}
        onChange={(value) => setCriteria((current) => ({
          ...current, [field]: value == null ? undefined : Number(value),
          ...(lookup === 'subdOwner' ? { SUBD_NAME_ID: undefined } : {}),
          ...(lookup === 'province' ? { CITY_TOWN_ID: undefined } : {}),
        }))} />
    </TSBField>
  }

  return <TSBDrawer title={translate('search_title')} isOpen={open}
    onSave={() => undefined} onClose={() => changeOpen(false)}>
    <form className="occurrence-search-panel" onSubmit={(event) => { event.preventDefault(); void submit() }}
      onKeyDown={(event) => {
        if (event.key === 'Escape' && !event.defaultPrevented) {
          event.stopPropagation()
          changeOpen(false)
        }
      }}>
      <div className="occurrence-search-content">
        <ValidationSummaryBanner items={validationErrors.map((key) => ({ key, message: translate(key) }))} />
        {error && <MessageBar intent="error"><MessageBarBody>{translate(error)}</MessageBarBody></MessageBar>}
        {!onSearch && <MessageBar intent="info"><MessageBarBody>{translate('search_not_connected')}</MessageBarBody></MessageBar>}
        {busyLookups && <Spinner size="tiny" label={translate('search_loading_lookups')} />}
        {lookups.failed && <MessageBar intent="error"><MessageBarBody>
          {translate('search_lookups_failed')}{' '}
          <Button type="button" onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
        </MessageBarBody></MessageBar>}
        <fieldset key={resetKey} className="occurrence-search-fields" disabled={isSearching} aria-busy={isSearching}>
          <div className="find-occurrence-search-fields">
            <TSBField label={translate('search_occurrence_number')} translator={translateMessage}
              orientation="horizontal" className="find-occurrence-inline-field">
              <Input maxLength={20} value={occurrenceNumber} aria-label={translate('search_occurrence_number')}
                onChange={(_event, data) => onOccurrenceNumberChange(data.value)} />
            </TSBField>
            {renderLookup('class', true)}
          </div>
          <div className="occurrence-search-columns">
            <div className="occurrence-search-column">
              <TSBField label={translate('search_date_type')} translator={translateMessage} orientation="horizontal"
                className="occurrence-search-field occurrence-search-date-type">
                <RadioGroup className="occurrence-search-date-mode" layout="horizontal" aria-label={translate('search_date_type')} value={dateMode}
                  onChange={(_event, data) => setDateMode(data.value)}>
                  <Radio value="date" label={translate('search_date')} />
                  <Radio value="range" label={translate('search_date_range')} />
                </RadioGroup>
              </TSBField>
              {([
                ['OCC_DT', 'search_date', dateMode !== 'date'],
                ['DT_FROM', 'search_date_from', dateMode !== 'range'],
                ['DT_TO', 'search_date_to', dateMode !== 'range'],
              ] as const).map(([field, label, disabled]) => <TSBField key={field} label={translate(label)}
                translator={translateMessage} orientation="vertical" className="occurrence-search-field"
                validationState={field !== 'OCC_DT' && validationErrors.includes('reports_from_after_to') ? 'error' : 'none'}>
                <TSBDatePickerV9 value={criteria[field]} disabled={disabled || isSearching}
                  ariaLabel={translate(label)}
                  onChange={(value) => setCriteria((current) => ({ ...current, [field]: value ?? undefined }))} />
              </TSBField>)}
              {renderLookup('subdOwner')}
              {renderLookup('subdName')}
              <TSBField label={translate('search_subdivision_mileage')} translator={translateMessage}
                orientation="vertical" className="occurrence-search-field"
                validationState={validationErrors.includes('search_invalid_mileage') ? 'error' : 'none'}>
                <Input inputMode="decimal" placeholder="000.00" value={mileage}
                  onChange={(_event, data) => setMileage(data.value)} />
              </TSBField>
            </div>
            <div className="occurrence-search-column">
              {renderLookup('occType')}
              {renderLookup('accIncType')}
              {renderLookup('province')}
              {renderLookup('cityTown')}
            </div>
          </div>
        </fieldset>
      </div>
      <div className="find-occurrence-actions">
        <Button type="submit" className="find-occurrence-find-btn" appearance="primary"
          icon={isSearching ? <Spinner size="tiny" /> : <SearchRegular />}
          disabled={!onSearch || isSearching || busyLookups || lookups.failed}>
          {translate('btn_find')}
        </Button>
        <Button type="button" appearance="secondary" disabled={isSearching} onClick={() => {
          setCriteria({}); setDateMode('date'); setMileage(''); setError(null)
          setValidationErrors([]); setResetKey((value) => value + 1); onClear()
        }}>{translate('btn_clear')}</Button>
      </div>
      {children}
    </form>
  </TSBDrawer>
}
