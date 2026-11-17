import { useEffect, useId, useMemo, useRef, useState, type ReactNode } from 'react'
import { TSBDrawer, TSBDropdown, TSBField, type DropdownOption } from '@tsb/common-components'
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

const locationOptionLimit = 100

const isValidMileage = (value: string) => /^(?:\d{1,3}(?:\.\d{0,2})?|\.\d{1,2})$/.test(value.trim()) &&
  Number(value) >= 0 && Number(value) <= 999.99

export const SearchOccurrencesPanel = ({
  open, onOpenChange, occurrenceNumber, onOccurrenceNumberChange, onClear, children, onSearch,
}: SearchOccurrencesPanelProps) => {
  const { language, translate, translateMessage } = useLanguage()
  const id = useId()
  const [criteria, setCriteria] = useState<OccurrenceSearchCriteria>({})
  const [dateMode, setDateMode] = useState('date')
  const [mileage, setMileage] = useState('')
  const [locationQuery, setLocationQuery] = useState('')
  const [validationErrors, setValidationErrors] = useState<MessageKey[]>([])
  const [error, setError] = useState<MessageKey | null>(null)
  const [isSearching, setIsSearching] = useState(false)
  const [retry, setRetry] = useState(0)
  const [resetKey, setResetKey] = useState(0)
  const [accidentTypes, setAccidentTypes] = useState<{
    occurrenceTypeId?: number; loading: boolean; failed: boolean; options: SearchLookupOption[]
  }>({ loading: false, failed: false, options: [] })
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
    Promise.all(lookupFields.filter(([lookup]) => lookup !== 'accIncType').map(async ([lookup]) => [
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

  useEffect(() => {
    const occurrenceTypeId = criteria.OCC_TYPE_ID
    if (occurrenceTypeId === undefined) return
    const controller = new AbortController()
    queueMicrotask(() => {
      if (!controller.signal.aborted) setAccidentTypes({ occurrenceTypeId, loading: true, failed: false, options: [] })
    })
    getOccurrenceSearchLookup('accIncType', language, controller.signal, occurrenceTypeId)
      .then((options) => {
        if (!controller.signal.aborted) setAccidentTypes({ occurrenceTypeId, loading: false, failed: false, options })
      }).catch(() => {
        if (!controller.signal.aborted) setAccidentTypes({ occurrenceTypeId, loading: false, failed: true, options: [] })
      })
    return () => controller.abort()
  }, [criteria.OCC_TYPE_ID, language, retry])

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
      setLocationQuery('')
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
  const validMileage = criteria.SUBD_NAME_ID !== undefined && isValidMileage(mileage)
  const activeDate = dateMode === 'date' ? criteria.OCC_DT : criteria.DT_FROM || criteria.DT_TO
  const hasValidCriteria = Boolean(occurrenceNumber.trim() || activeDate || validMileage ||
    lookupFields.some(([, field]) => typeof criteria[field] === 'number' && Number(criteria[field]) > 0))
  const hasEmptyCriteriaError = validationErrors.includes('search_criteria_required')

  useEffect(() => {
    if (!hasValidCriteria || !hasEmptyCriteriaError) return
    let active = true
    queueMicrotask(() => {
      if (active) setValidationErrors((errors) => errors.filter((key) => key !== 'search_criteria_required'))
    })
    return () => { active = false }
  }, [hasEmptyCriteriaError, hasValidCriteria])

  const displayedValidationErrors = validationErrors.filter((key) =>
    key !== 'search_criteria_required' || !hasValidCriteria)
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
      if (!validMileage) {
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

  // Stable arrays keep unrelated field updates from re-sorting every lookup in TSBDropdown.
  const lookupOptions = useMemo(() => {
    const options: Record<SearchLookup, DropdownOption[]> = {
      class: [], occType: [], accIncType: [], subdOwner: [], subdName: [], province: [], cityTown: [],
    }
    for (const [lookup] of lookupFields) {
      options[lookup] = (lookups.options[lookup] ?? []).map((option) => ({
        ID: option.id, Display: option.label, parentId: option.parentId,
      }))
    }
    options.accIncType = accidentTypes.occurrenceTypeId === criteria.OCC_TYPE_ID
      ? accidentTypes.options.map((option) => ({ ID: option.id, Display: option.label })) : []
    return options
  }, [accidentTypes.occurrenceTypeId, accidentTypes.options, criteria.OCC_TYPE_ID, lookups.options])

  const subdivisionOptions = useMemo(() => criteria.SUBD_OWNER_ID === undefined
    ? []
    : lookupOptions.subdName.filter((option) => option.parentId === criteria.SUBD_OWNER_ID),
  [criteria.SUBD_OWNER_ID, lookupOptions.subdName])

  const locationMatches = useMemo(() => {
    const query = locationQuery.trim().toLocaleLowerCase(language)
    return lookupOptions.cityTown.filter((option) =>
      criteria.PROVINCE_ID !== undefined && option.parentId === criteria.PROVINCE_ID &&
      (!query || option.Display.toLocaleLowerCase(language).includes(query)))
  }, [criteria.PROVINCE_ID, language, locationQuery, lookupOptions.cityTown])

  const locationOptions = useMemo(() => {
    // The shared dropdown eagerly creates Option elements, including while closed.
    // Bound its rendered list; text filtering above still searches every matching town.
    const options = locationMatches.slice(0, locationOptionLimit)
    const selected = lookupOptions.cityTown.find((option) => option.ID === criteria.CITY_TOWN_ID)
    if (selected && !options.some((option) => option.ID === selected.ID)) return [selected, ...options]
    return options
  }, [criteria.CITY_TOWN_ID, locationMatches, lookupOptions.cityTown])

  const renderLookup = (lookup: SearchLookup, topRow = false) => {
    const [, field, label] = lookupFields.find(([name]) => name === lookup)!
    const options = lookup === 'cityTown' ? locationOptions
      : lookup === 'subdName' ? subdivisionOptions : lookupOptions[lookup]
    return <TSBField label={translate(label)} translator={translateMessage} orientation={topRow ? 'horizontal' : 'vertical'}
      className={topRow ? 'find-occurrence-inline-field' : 'occurrence-search-field'}>
      <div onInputCapture={lookup === 'cityTown' ? (event) => {
        if (event.target instanceof HTMLInputElement) setLocationQuery(event.target.value)
      } : undefined} onFocusCapture={lookup === 'cityTown' ? (event) => {
        if (event.target instanceof HTMLInputElement) setLocationQuery(event.target.value)
      } : undefined} onKeyDownCapture={lookup === 'cityTown' ? (event) => {
        if (event.key === 'Escape') setLocationQuery('')
      } : undefined}>
      <TSBDropdown id={`${id}-${field}`} options={options}
        value={criteria[field]} placeholder={translate('search_select')} translator={translateMessage}
        valueType="number" clearable style={{ width: '100%' }}
        disabled={isSearching || busyLookups || lookups.failed ||
          (lookup === 'cityTown' && criteria.PROVINCE_ID === undefined) ||
          (lookup === 'subdName' && criteria.SUBD_OWNER_ID === undefined) ||
          (lookup === 'accIncType' && (criteria.OCC_TYPE_ID === undefined || accidentTypes.loading ||
            accidentTypes.failed || accidentTypes.occurrenceTypeId !== criteria.OCC_TYPE_ID))}
        onChange={(value) => {
          if (lookup === 'province' || lookup === 'cityTown') setLocationQuery('')
          if (lookup === 'subdOwner' || lookup === 'subdName') setMileage('')
          setCriteria((current) => ({
            ...current, [field]: value == null ? undefined : Number(value),
            ...(lookup === 'subdOwner' ? { SUBD_NAME_ID: undefined } : {}),
            ...(lookup === 'province' ? { CITY_TOWN_ID: undefined } : {}),
            ...(lookup === 'occType' ? { ACC_INC_TYPE_ID: undefined } : {}),
          }))
        }} />
      </div>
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
        <ValidationSummaryBanner items={displayedValidationErrors.map((key) => ({ key, message: translate(key) }))} />
        {error && <MessageBar intent="error"><MessageBarBody>{translate(error)}</MessageBarBody></MessageBar>}
        {!onSearch && <MessageBar intent="info"><MessageBarBody>{translate('search_not_connected')}</MessageBarBody></MessageBar>}
        {busyLookups && <Spinner size="tiny" label={translate('search_loading_lookups')} />}
        {criteria.OCC_TYPE_ID !== undefined && accidentTypes.failed && <MessageBar intent="error"><MessageBarBody>
          {translate('search_lookups_failed')}{' '}
          <Button type="button" onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
        </MessageBarBody></MessageBar>}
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
                  onChange={(_event, data) => {
                    setDateMode(data.value)
                    setCriteria((current) => ({ ...current,
                      ...(data.value === 'date' ? { DT_FROM: undefined, DT_TO: undefined } : { OCC_DT: undefined }),
                    }))
                  }}>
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
                <Input inputMode="decimal" placeholder="000.00" value={mileage} maxLength={6}
                  disabled={isSearching || criteria.SUBD_NAME_ID === undefined}
                  onChange={(_event, data) => {
                    if (/^\d{0,3}(?:\.\d{0,2})?$/.test(data.value)) setMileage(data.value)
                  }} onBlur={() => {
                    if (isValidMileage(mileage)) setMileage(Number(mileage).toFixed(2).padStart(6, '0'))
                  }} />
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
          setCriteria({}); setDateMode('date'); setMileage(''); setLocationQuery(''); setError(null)
          setValidationErrors([]); setResetKey((value) => value + 1); onClear()
        }}>{translate('btn_clear')}</Button>
      </div>
      {children}
    </form>
  </TSBDrawer>
}
