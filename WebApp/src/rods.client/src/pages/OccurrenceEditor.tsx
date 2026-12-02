import { useEffect, useMemo, useRef, useState } from 'react'
import { Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle, Input, MessageBar, MessageBarBody, Select, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField, TSBSegmentedControl } from '@tsb/common-components'
import { getCauseCodes, getContributingCauseIds, getOccurrenceCityCoordinates, getOccurrenceOverviewAccess, saveOccurrenceOverview,
  type CauseCode, type ContributingCauseChange, type OccurrenceOverviewLookups } from '../api/occurrenceOverview'
import { getOccurrenceSearchLookup, openOccurrenceOverview, type OccurrenceOverviewNumberField,
  type OccurrenceOverviewRecord, type OccurrenceOverviewLookup, type SearchLookupOption } from '../api/occurrenceSearch'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useOccurrenceNavigation } from '../contexts/OccurrenceNavigationContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { formatTime } from '../utils/dateTime'
import { OccurrenceCauseSelector } from './OccurrenceCauseSelector'
import { OccurrenceContributingCauses } from './OccurrenceContributingCauses'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'

const lookups = ['occType', 'subdOwner', 'subdName', 'activityType', 'collisionType', 'province', 'station', 'cityTown'] as const
type Lookup = typeof lookups[number]
type Numeric = 'noTrainInvolved' | 'subdMileage' | 'spurMileage' | 'totRsInvolved' | 'totDgCarsInvolved' | 'totDgReleasedCar' | 'totDerailedRs'
type RequiredField = 'occTypeId' | 'accIncTypeId' | 'activityTypeId' | 'collisionTypeId' | 'noTrainInvolved' |
  'subdOwnerId' | 'subdNameId' | 'subdMileage' | 'provinceId' | 'placeId' | 'cityTownId' | 'totRsInvolved'
const requiredLabels: Record<RequiredField, MessageKey> = {
  occTypeId: 'search_occurrence_type', accIncTypeId: 'search_accident_type', activityTypeId: 'overview_activity',
  collisionTypeId: 'overview_collision_type', noTrainInvolved: 'overview_train_count',
  subdOwnerId: 'search_subdivision_owner', subdNameId: 'search_subdivision_name',
  subdMileage: 'search_subdivision_mileage', provinceId: 'search_province',
  placeId: 'overview_station', cityTownId: 'search_nearest_location', totRsInvolved: 'overview_total_rs',
}
const numericFields: Numeric[] = ['noTrainInvolved', 'subdMileage', 'spurMileage', 'totRsInvolved',
  'totDgCarsInvolved', 'totDgReleasedCar', 'totDerailedRs']
const indicators: Array<[OccurrenceOverviewNumberField, MessageKey]> = [
  ['fraReportableInd', 'overview_fra'], ['collisionRiskInd', 'overview_risk_collision'],
  ['afterDerailInd', 'overview_after_derail'], ['fireInd', 'overview_fire'],
  ['explosionInd', 'overview_explosion'], ['evacuationInd', 'overview_evacuated'],
  ['fuelLostInd', 'overview_fuel'], ['injuriesInd', 'overview_injuries'],
  ['dgReleasedNotFromDgCarsInd', 'overview_dg_other'], ['runawayRollingStockInd', 'overview_uncontrolled'],
]
const watchlist: Array<[OccurrenceOverviewNumberField, MessageKey]> = [
  ['wlDerailInd', 'overview_derail'], ['wlSecurementInd', 'overview_securement'],
  ['wlSwitchingWithoutAirInd', 'overview_switching'], ['wlLossOfControlInd', 'overview_loss_control'],
]
const quantities: Array<[OccurrenceOverviewNumberField, Numeric, MessageKey]> = [
  ['dgCarsInvolvedInd', 'totDgCarsInvolved', 'overview_dg_cars'],
  ['dgReleasedCarInd', 'totDgReleasedCar', 'overview_dg_released'],
  ['derailedRsInd', 'totDerailedRs', 'overview_derailed'],
]
const numericFrom = (occurrence: OccurrenceOverviewRecord) =>
  Object.fromEntries(numericFields.map(name => [name, occurrence.fields[name]?.toString() ?? ''])) as Record<Numeric, string>
const numberValid = (name: Numeric, value: string) => {
  if (!value) return true
  if (name === 'spurMileage' || name === 'subdMileage') return /^\d{1,3}(\.\d{1,2})?$/.test(value) && Number(value) <= 999.99
  const max = name === 'noTrainInvolved' ? 9 : name === 'totDgCarsInvolved' || name === 'totDgReleasedCar' ? 99 : 999
  return /^\d+$/.test(value) && Number(value) <= max
}
const causeLabel = (cause: CauseCode, language: string) =>
  [cause.code, language === 'fr' ? cause.french || cause.english : cause.english].filter(Boolean).join(' - ')

export const OccurrenceEditor = ({ initial, labels, userId, onSaved }: {
  initial: OccurrenceOverviewRecord; labels: OccurrenceOverviewLookups; userId: string; onSaved: () => void
}) => {
  const { language, translate, translateMessage } = useLanguage()
  const { updateSavedType, previewType, clearPreview } = useOccurrenceNavigation()
  const [original, setOriginal] = useState(initial)
  const [draft, setDraft] = useState(initial)
  const [numeric, setNumeric] = useState(() => numericFrom(initial))
  const [lists, setLists] = useState<Partial<Record<Lookup, SearchLookupOption[]>>>({})
  const [causes, setCauses] = useState<CauseCode[]>([])
  const [contributing, setContributing] = useState<number[]>([])
  const [causesLoaded, setCausesLoaded] = useState(false)
  const [causeSelection, setCauseSelection] = useState<{ kind: 'primary' | 'contributing'; id: number | null } | null>(null)
  const [removeCause, setRemoveCause] = useState<number | null>(null)
  const [accidentLookup, setAccidentLookup] = useState<{
    typeId: number; language: string; retry: number; options: SearchLookupOption[]
  } | null>(null)
  const [canWrite, setCanWrite] = useState(false)
  const [canEditTypes, setCanEditTypes] = useState(false)
  const [loading, setLoading] = useState(true)
  const [loadFailed, setLoadFailed] = useState(false)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showRequired, setShowRequired] = useState(false)
  const [cityCoordinates, setCityCoordinates] = useState<{
    cityId: number; latitude: number | null; longitude: number | null
  } | null>(null)
  const [cityError, setCityError] = useState<number | null>(null)
  const [cityQuery, setCityQuery] = useState('')
  const inFlight = useRef(false)
  const mounted = useRef(true)
  const [retry, setRetry] = useState(0)

  useEffect(() => () => clearPreview(), [clearPreview])

  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    Promise.all([
      getOccurrenceOverviewAccess(userId, initial.occNo, controller.signal),
      Promise.all(lookups.map(async name => [name,
        await getOccurrenceSearchLookup(name as OccurrenceOverviewLookup, language, controller.signal)] as const)),
      getCauseCodes(controller.signal),
      getContributingCauseIds(userId, initial.occNo, controller.signal),
    ]).then(([access, entries, causeCodes, contributingIds]) => {
      if (controller.signal.aborted) return
      if (contributingIds.some(id => !causeCodes.some(cause => cause.id === id)) ||
        (initial.fields.primeRwyCauseCodeId != null && !causeCodes.some(cause => cause.id === initial.fields.primeRwyCauseCodeId))) {
        throw new Error('occurrences_load_failed')
      }
      setCanWrite(access.canWrite)
      setCanEditTypes(access.canEditTypes)
      setLists(Object.fromEntries(entries))
      setCauses(causeCodes)
      setContributing(contributingIds)
      setCausesLoaded(true)
      setLoading(false)
      setLoadFailed(false)
      setError(null)
    }).catch(() => {
      if (!controller.signal.aborted) { setLoadFailed(true); setError('occurrences_load_failed'); setLoading(false) }
    })
    return () => { mounted.current = false; controller.abort() }
  }, [initial.fields.primeRwyCauseCodeId, initial.occNo, language, retry, userId])

  useEffect(() => {
    const typeId = draft.fields.occTypeId
    if (typeId == null || typeId === 2) return
    const controller = new AbortController()
    getOccurrenceSearchLookup('accIncType', language, controller.signal, typeId).then(options => {
      if (!controller.signal.aborted) setAccidentLookup({ typeId, language, retry, options })
    }).catch(() => {
      if (!controller.signal.aborted) setError('occurrences_load_failed')
    })
    return () => controller.abort()
  }, [draft.fields.occTypeId, language, retry])

  const accidentLoading = draft.fields.occTypeId != null && draft.fields.occTypeId !== 2 &&
    (accidentLookup?.typeId !== draft.fields.occTypeId || accidentLookup.language !== language || accidentLookup.retry !== retry)
  const accidentOptions = accidentLoading ? [] : accidentLookup?.options ?? []

  useEffect(() => {
    const cityId = draft.fields.cityTownId
    if (cityId === initial.fields.cityTownId || cityId == null) return
    const controller = new AbortController()
    getOccurrenceCityCoordinates(cityId, controller.signal).then(result => {
      if (!controller.signal.aborted) { setCityCoordinates({ cityId, ...result }); setCityError(null) }
    }).catch(() => {
      if (!controller.signal.aborted) setCityError(cityId)
    })
    return () => controller.abort()
  }, [draft.fields.cityTownId, initial.fields.cityTownId, retry])

  const coordinates = draft.fields.cityTownId === initial.fields.cityTownId
    ? { latitude: labels.latitude, longitude: labels.longitude }
    : draft.fields.cityTownId == null ? { latitude: 0, longitude: 0 }
      : cityCoordinates?.cityId === draft.fields.cityTownId ? cityCoordinates : { latitude: null, longitude: null }
  const cityOptions = useMemo(() => {
    const options = (lists.cityTown ?? []).filter(option =>
      (option.status === 0 || option.status === undefined || option.id === original.fields.cityTownId) &&
      option.parentId === draft.fields.provinceId)
    const query = cityQuery.trim().toLocaleLowerCase(language)
    const matching = options.filter(option => !query || option.label.toLocaleLowerCase(language).includes(query)).slice(0, 100)
    const selected = options.find(option => option.id === draft.fields.cityTownId)
    if (selected && !matching.some(option => option.id === selected.id)) matching.unshift(selected)
    return matching.map(option => ({ ID: option.id, Display: option.label }))
  }, [cityQuery, draft.fields.cityTownId, draft.fields.provinceId, language, lists.cityTown, original.fields.cityTownId])

  const dirty = canEditTypes && (JSON.stringify(draft) !== JSON.stringify(original) ||
    JSON.stringify(numeric) !== JSON.stringify(numericFrom(original)))
  const disabled = loading || saving || loadFailed || !canWrite
  const typeDisabled = loading || saving || loadFailed || !canEditTypes
  const invalid = numericFields.some(name => !numberValid(name, numeric[name]))
  const requiredFields: RequiredField[] = ['occTypeId', 'activityTypeId', 'noTrainInvolved', 'subdOwnerId',
    'subdNameId', 'subdMileage', 'provinceId', 'placeId', 'cityTownId', 'totRsInvolved']
  if (draft.fields.occTypeId !== 2) requiredFields.push('accIncTypeId')
  if ([29, 31, 33, 49].includes(draft.fields.accIncTypeId ?? -1)) requiredFields.push('collisionTypeId')
  const missing = (name: RequiredField) => name === 'noTrainInvolved' || name === 'subdMileage' || name === 'totRsInvolved'
    ? numeric[name] === '' : draft.fields[name] == null
  const missingFields = requiredFields.filter(name =>
    (canWrite || name === 'occTypeId' || name === 'accIncTypeId') && missing(name))
  const focusField = (name: RequiredField) => {
    const target = document.getElementById(`overview-${name}`)
    target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
    target?.focus({ preventScroll: true })
  }
  const setField = (name: OccurrenceOverviewNumberField, value: number | null) => {
    setSaved(false)
    if (name === 'accIncTypeId') previewType(value, draft.fields.occTypeId)
    if (name === 'occTypeId') previewType(null, value)
    if (name === 'provinceId') setCityQuery('')
    setDraft(current => ({ ...current, fields: {
      ...current.fields, [name]: value,
      ...(name === 'provinceId' ? { placeId: null, cityTownId: null } : {}),
      ...(name === 'occTypeId' ? { accIncTypeId: null,
        ...(canWrite && current.fields.afterDerailInd !== 1 ? { collisionTypeId: null } : {}) } : {}),
      ...(canWrite && name === 'accIncTypeId' && ![29, 31, 33, 49].includes(value ?? -1) &&
        current.fields.afterDerailInd !== 1 ? { collisionTypeId: null } : {}),
      ...(name === 'subdOwnerId' ? { subdNameId: null } : {}),
      ...(name === 'runawayRollingStockInd' && value !== 1 ? {
        wlDerailInd: null, wlSecurementInd: null, wlSwitchingWithoutAirInd: null, wlLossOfControlInd: null,
      } : {}),
      ...(name === 'afterDerailInd' && value !== 1 &&
        ![29, 31, 33, 49].includes(current.fields.accIncTypeId ?? -1) ? { collisionTypeId: null } : {}),
    } }))
    if (name === 'subdOwnerId' || name === 'subdNameId') setNumeric(current => ({ ...current, subdMileage: '' }))
    const quantity = quantities.find(([indicator]) => indicator === name)?.[1]
    if (quantity && value !== 1) setNumeric(current => ({ ...current, [quantity]: '0' }))
  }
  const discard = () => {
    clearPreview()
    setDraft(original); setNumeric(numericFrom(original)); setError(null); setSaved(false); setShowRequired(false)
  }
  const validate = () => {
    setShowRequired(true)
    if (missingFields.length) {
      if (!causeSelection && removeCause == null) focusField(missingFields[0])
      return false
    }
    return !canWrite || !invalid
  }
  const save = async (contributingCauseChange?: ContributingCauseChange): Promise<boolean> => {
    if (!canEditTypes || loading || loadFailed || inFlight.current) return false
    if (!validate()) {
      if (causeSelection || removeCause != null) setError('overview_required')
      else if (invalid && !missingFields.length) setError('overview_numeric_invalid')
      return false
    }
    if (canWrite && draft.fields.primeRwyCauseCodeId != null &&
      (contributingCauseChange?.addCauseCodeId === draft.fields.primeRwyCauseCodeId ||
       (contributing.includes(draft.fields.primeRwyCauseCodeId) &&
        contributingCauseChange?.removeCauseCodeId !== draft.fields.primeRwyCauseCodeId))) {
      setError('overview_primary_contributing_conflict'); return false
    }
    if (accidentLoading) { setError('occurrences_load_failed'); return false }
    if (!dirty && !contributingCauseChange) return true
    inFlight.current = true; setSaving(true); setError(null); setSaved(false)
    try {
      const { fields } = draft
      const input = {
        occTypeId: fields.occTypeId, accIncTypeId: fields.accIncTypeId,
        subdOwnerId: fields.subdOwnerId, subdNameId: fields.subdNameId,
        activityTypeId: fields.activityTypeId,
        collisionTypeId: [29, 31, 33, 49].includes(fields.accIncTypeId ?? -1) || fields.afterDerailInd === 1
          ? fields.collisionTypeId : null,
        provinceId: fields.provinceId, placeId: fields.placeId, cityTownId: fields.cityTownId,
        primeRwyCauseCodeId: fields.primeRwyCauseCodeId,
        contributingCauseChange: contributingCauseChange ?? null,
        spurName: draft.spurName,
        ...Object.fromEntries(numericFields.map(name => [name, numeric[name] ? Number(numeric[name]) : null])),
        ...Object.fromEntries([...indicators, ...watchlist, ...quantities.map(([name, , label]) => [name, label] as const)]
          .map(([name]) => [name, fields[name]])),
      }
      await saveOccurrenceOverview(userId, initial.occNo, canWrite ? input : {
        occTypeId: input.occTypeId, accIncTypeId: input.accIncTypeId,
      }, !canWrite)
      onSaved()
      if (mounted.current && contributingCauseChange) {
        setContributing(current => [
          ...current.filter(id => id !== contributingCauseChange.removeCauseCodeId),
          ...(contributingCauseChange.addCauseCodeId == null ? [] : [contributingCauseChange.addCauseCodeId]),
        ])
      }
      updateSavedType(initial.occNo, input.accIncTypeId, input.occTypeId)
      try {
        const result = await openOccurrenceOverview(userId, initial.occNo, new AbortController().signal)
        if (mounted.current) {
          setOriginal(result); setDraft(result); setNumeric(numericFrom(result)); setSaved(true); setShowRequired(false)
        }
      } catch {
        if (mounted.current) {
          const persisted = canWrite ? { ...draft, fields: {
            ...draft.fields, collisionTypeId: input.collisionTypeId,
            ...Object.fromEntries(numericFields.map(name => [name, numeric[name] ? Number(numeric[name]) : null])),
          } } : draft
          setOriginal(persisted); setDraft(persisted); setNumeric(numericFrom(persisted))
          setError('overview_saved_reload_failed')
        }
      }
      return true
    } catch (reason) {
      if (mounted.current) setError(reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'overview_save_failed')
      return false
    } finally { inFlight.current = false; if (mounted.current) setSaving(false) }
  }
  useNavigationGuard({ dirty: dirty || saving, save, discard })
  useRegisterOccurrenceSave(() => { void save() }, canEditTypes && !loading && !loadFailed && !saving)
  useRegisterOccurrenceMandatory(() => { validate() }, !loading && !saving && canEditTypes)
  useRegisterOccurrenceCancel(discard, dirty && !saving)

  const field = (label: MessageKey, value: string | number | null | undefined) => (
    <div className="overview-field" key={label}><dt>{translate(label)}</dt>
      <dd>{value == null || value === '' ? '—' : value}</dd></div>
  )
  const selectLookup = (name: Lookup, fieldName: RequiredField, label: MessageKey, extraDisabled = false) => {
    const selected = draft.fields[fieldName]
    const options = (lists[name] ?? []).filter(option =>
      (option.status === 0 || option.status === undefined || option.id === original.fields[fieldName]) &&
      ((name !== 'station' && name !== 'cityTown') || option.parentId === draft.fields.provinceId) &&
      (name !== 'subdName' || option.parentId === draft.fields.subdOwnerId))
    const isRequired = requiredFields.includes(fieldName)
    const isMissing = isRequired && missing(fieldName)
    return <div className={`overview-field${isMissing ? ' tsb-field-invalid' : ''}`} key={fieldName}>
      <label htmlFor={`overview-${fieldName}`}>{translate(label)}{isRequired && <span className="overview-required-mark"> *</span>}</label>
      <Select id={`overview-${fieldName}`} value={selected?.toString() ?? ''} aria-required={isRequired}
        aria-invalid={showRequired && isMissing} disabled={(fieldName === 'occTypeId' ? typeDisabled : disabled) || extraDisabled ||
        ((name === 'station' || name === 'cityTown') && !draft.fields.provinceId) ||
        (name === 'subdName' && !draft.fields.subdOwnerId)}
        onChange={event => setField(fieldName, event.target.value ? Number(event.target.value) : null)}>
        <option value="" disabled={fieldName === 'occTypeId'}>{translate('search_select')}</option>
        {options.map(option => <option key={option.id} value={option.id}>{option.label}</option>)}
      </Select>
      {showRequired && isMissing && <span className="overview-field-error">{translate('overview_required')}</span>}
    </div>
  }
  const numericInput = (name: Numeric, label: MessageKey, extraDisabled = false, quantity = false) => {
    const invalidValue = !numberValid(name, numeric[name])
    const isRequired = requiredFields.some(field => field === name)
    const isMissing = isRequired && numeric[name] === ''
    const errorMessage: MessageKey = name === 'spurMileage' || name === 'subdMileage' ? 'overview_mileage_range'
      : name === 'noTrainInvolved' ? 'overview_count_9'
        : name === 'totDgCarsInvolved' || name === 'totDgReleasedCar' ? 'overview_count_99' : 'overview_count_999'
    return <div className={`overview-field${isMissing || invalidValue ? ' tsb-field-invalid' : ''}`} key={name}>
      <label htmlFor={`overview-${name}`}>{quantity ? `${translate(label)} — ${translate('overview_quantity')}` : translate(label)}
        {isRequired && <span className="overview-required-mark"> *</span>}</label>
      <Input id={`overview-${name}`} value={numeric[name]} inputMode={name === 'spurMileage' || name === 'subdMileage' ? 'decimal' : 'numeric'}
        aria-required={isRequired} aria-invalid={invalidValue || (showRequired && isMissing)}
        aria-describedby={invalidValue || (showRequired && isMissing) ? `overview-${name}-error` : undefined}
        disabled={disabled || extraDisabled}
        onChange={(_event, data) => { setNumeric(current => ({ ...current, [name]: data.value })); setSaved(false) }} />
      {invalidValue && <span className="overview-field-error" id={`overview-${name}-error`}>{translate(errorMessage)}</span>}
      {!invalidValue && showRequired && isMissing && <span className="overview-field-error" id={`overview-${name}-error`}>{translate('overview_required')}</span>}
    </div>
  }
  const indicator = ([name, label]: [OccurrenceOverviewNumberField, MessageKey], extraDisabled = false) => {
    const actualLabel = name === 'fireInd'
      ? draft.fields.occTypeId === 1 ? 'overview_fire_accident' : draft.fields.occTypeId === 3 ? 'overview_fire_incident' : label
      : label
    const value = draft.fields[name]
    return <div className="overview-indicator" key={name}>
      <span>{translate(actualLabel)}</span>
      <TSBSegmentedControl
        ariaLabel={translate(actualLabel)}
        options={[
          { ID: 1, Display: translate('btn_yes') },
          { ID: 0, Display: translate('btn_no') },
          { ID: 'unanswered', Display: translate('overview_not_answered') },
        ]}
        value={value === null ? 'unanswered' : value}
        disabled={disabled || extraDisabled}
        invalid={value !== null && value !== 0 && value !== 1}
        allowDeselect={false}
        onChange={selected => {
          if (selected === 'unanswered') setField(name, null)
          else if (selected === 0 || selected === 1) setField(name, selected)
          else throw new Error('Invalid occurrence indicator selection.')
        }}
      />
      {value !== null && value !== 0 && value !== 1 &&
        <span className="overview-field-error">{translate('overview_invalid_value')} ({value})</span>}
    </div>
  }
  const f = draft.fields
  const primaryCause = causes.find(cause => cause.id === f.primeRwyCauseCodeId)
  return <section className="occurrence-overview" aria-label={`${translate('nav_occurrence')} ${draft.occNo}`}>
    <header className="overview-title">
      <div>
        <p>{translate('nav_occurrence')}</p>
        <h1 aria-label={`${translate('nav_occurrence')} ${draft.occNo}`}>{draft.occNo}</h1>
      </div>
      <div className="overview-status" role="status">
        {saving ? translate('overview_saving') : dirty ? translate('overview_unsaved') : null}
      </div>
    </header>
    {loading && <Spinner label={translate('occurrences_opening')} />}
    {error && <MessageBar intent="error"><MessageBarBody>{translate(error)}{' '}
      {error === 'occurrences_load_failed' && <Button onClick={() => { setLoading(true); setRetry(value => value + 1) }}>{translate('search_retry')}</Button>}
    </MessageBarBody></MessageBar>}
    <ValidationSummaryBanner items={showRequired ? missingFields.map(name => ({
      key: name, label: translate(requiredLabels[name]), message: translate('overview_required'),
      href: `#overview-${name}`, onSelect: () => focusField(name),
    })) : []} />
    {saved && <MessageBar intent="success"><MessageBarBody>{translate('overview_saved')}</MessageBarBody></MessageBar>}
    {!loading && !error && <MessageBar intent="info"><MessageBarBody>{
      translate(canWrite ? 'overview_partial_edit' : canEditTypes ? 'overview_closed_types_only' : 'overview_read_only')
    }</MessageBarBody></MessageBar>}
    {cityError === draft.fields.cityTownId && cityError != null && draft.fields.cityTownId !== initial.fields.cityTownId &&
      <MessageBar intent="error"><MessageBarBody>{translate('occurrences_load_failed')}{' '}
        <Button onClick={() => setRetry(value => value + 1)}>{translate('search_retry')}</Button>
      </MessageBarBody></MessageBar>}
    <dl className="overview-header">
      {field('search_class', labels.className)}
      {field('lbl_date', draft.occDt.slice(0, 10))}
      {field('notification_time', [f.occTime === null ? '0:00' : formatTime(f.occTime), labels.timezone].filter(Boolean).join(' '))}
    </dl>
    <div className="overview-layout">
      <div className="overview-column">
      <section className="overview-panel" id="overview-information"><h2>{translate('overview_information')}</h2>
        <div className="overview-form-grid">
          {selectLookup('occType', 'occTypeId', 'search_occurrence_type')}
          <div className={`overview-field${requiredFields.includes('accIncTypeId') && missing('accIncTypeId') ? ' tsb-field-invalid' : ''}`}>
            <label htmlFor="overview-accIncTypeId">{translate('search_accident_type')}
              {requiredFields.includes('accIncTypeId') && <span className="overview-required-mark"> *</span>}</label>
            <Select id="overview-accIncTypeId" value={f.accIncTypeId?.toString() ?? ''}
              aria-required={requiredFields.includes('accIncTypeId')}
              aria-invalid={showRequired && requiredFields.includes('accIncTypeId') && missing('accIncTypeId')}
              disabled={typeDisabled || accidentLoading || f.occTypeId == null || f.occTypeId === 2}
              onChange={event => setField('accIncTypeId', event.target.value ? Number(event.target.value) : null)}>
              <option value="">{translate('search_select')}</option>
              {accidentOptions.filter(option => option.status === 0 || option.status === undefined ||
                option.id === original.fields.accIncTypeId).map(option =>
                  <option key={option.id} value={option.id}>{option.label}</option>)}
            </Select>
            {showRequired && requiredFields.includes('accIncTypeId') && missing('accIncTypeId') &&
              <span className="overview-field-error">{translate('overview_required')}</span>}
          </div>
          {selectLookup('activityType', 'activityTypeId', 'overview_activity')}
          {selectLookup('collisionType', 'collisionTypeId', 'overview_collision_type',
            ![29, 31, 33, 49].includes(f.accIncTypeId ?? -1) && f.afterDerailInd !== 1)}
          {numericInput('noTrainInvolved', 'overview_train_count')}
        </div>
      </section>
      <section className="overview-panel" id="overview-location"><h2>{translate('overview_location')}</h2>
        <div className="overview-form-grid">
          {selectLookup('subdOwner', 'subdOwnerId', 'search_subdivision_owner')}
          {selectLookup('subdName', 'subdNameId', 'search_subdivision_name')}
          {numericInput('subdMileage', 'search_subdivision_mileage', !f.subdNameId)}
          <div className="overview-field"><label htmlFor="overview-spurName">{translate('overview_spur_name')}</label>
            <Input id="overview-spurName" value={draft.spurName ?? ''} maxLength={30} disabled={disabled}
              onChange={(_event, data) => { setDraft(current => ({ ...current, spurName: data.value })); setSaved(false) }} /></div>
          {numericInput('spurMileage', 'overview_spur_mileage')}
          {selectLookup('province', 'provinceId', 'search_province')}
          {selectLookup('station', 'placeId', 'overview_station')}
          <TSBField label={translate('search_nearest_location')} translator={translateMessage} orientation="vertical"
            required={requiredFields.includes('cityTownId')}
            validationState={showRequired && missingFields.includes('cityTownId') ? 'error' : 'none'}
            className={`overview-field${requiredFields.includes('cityTownId') && missing('cityTownId') ? ' tsb-field-invalid' : ''}`}>
            <div onInputCapture={event => {
              if (event.target instanceof HTMLInputElement) setCityQuery(event.target.value)
            }} onFocusCapture={event => {
              if (event.target instanceof HTMLInputElement) setCityQuery(event.target.value)
            }} onKeyDownCapture={event => { if (event.key === 'Escape') setCityQuery('') }}>
              <TSBDropdown id="overview-cityTownId" options={cityOptions} value={f.cityTownId ?? undefined}
                placeholder={translate('search_select')} translator={translateMessage} valueType="number" clearable
                ariaRequired={requiredFields.includes('cityTownId')}
                style={{ width: '100%' }} disabled={disabled || !f.provinceId}
                onChange={value => { setCityQuery(''); setField('cityTownId', value == null ? null : Number(value)) }} />
            </div>
            {showRequired && missingFields.includes('cityTownId') &&
              <span className="overview-field-error">{translate('overview_required')}</span>}
          </TSBField>
        </div>
        <dl className="overview-readonly-grid overview-coordinates">
          {field('admin_latitude', coordinates.latitude)}{field('admin_longitude', coordinates.longitude)}
        </dl>
        {!f.provinceId && <p className="overview-hint">{translate('overview_choose_province')}</p>}
      </section>
      <section className="overview-panel" id="overview-cause">
        <h2>{translate('overview_assigned_causes')}</h2>
        <h3>{translate('overview_cause')}</h3>
        <div className="overview-causes">
          <p>{primaryCause
            ? causeLabel(primaryCause, language)
            : f.primeRwyCauseCodeId == null ? '—' : labels.primaryCause}</p>
          {canWrite && <div className="overview-cause-actions">
            <Button size="small" disabled={disabled} onClick={() => { setError(null); setCauseSelection({ kind: 'primary', id: f.primeRwyCauseCodeId }) }}>
              {translate('overview_cause_select')}
            </Button>
            <Button size="small" disabled={disabled || f.primeRwyCauseCodeId == null} aria-label={translate('overview_cause_clear')}
              onClick={() => setField('primeRwyCauseCodeId', null)}>
              {translate('overview_cause_clear_short')}
            </Button>
          </div>}
        </div>
        <h3>{translate('overview_contributing_causes')}</h3>
        {canWrite && <p className="overview-hint">{translate('overview_cause_save_hint')}</p>}
        {causesLoaded && <div className="overview-causes">
          {canWrite && <div><Button disabled={disabled} onClick={() => {
            setError(null); setCauseSelection({ kind: 'contributing', id: null })
          }}>{translate('overview_cause_add')}</Button></div>}
          <OccurrenceContributingCauses causes={contributing.map(id => {
            const cause = causes.find(item => item.id === id)
            if (!cause) throw new Error('Contributing cause code was not loaded.')
            return cause
          })} canWrite={canWrite} disabled={loading || saving || loadFailed}
            onEdit={id => { setError(null); setCauseSelection({ kind: 'contributing', id }) }}
            onRemove={id => { setError(null); setRemoveCause(id) }}
            onRefresh={() => { setLoading(true); setRetry(value => value + 1) }} />
        </div>}
      </section>
      </div>
      <div className="overview-column overview-column-indicators">
      <section className="overview-panel" id="overview-characteristics"><h2>{translate('overview_characteristics')}</h2>
        <div className="overview-indicator-grid">{indicators.map(row => indicator(row))}</div>
        <h3>{translate('overview_watchlist')}</h3>
        {f.runawayRollingStockInd !== 1 && <p className="overview-hint">{translate('overview_watchlist_hint')}</p>}
        <div className="overview-indicator-grid">{watchlist.map(row => indicator(row, f.runawayRollingStockInd !== 1))}</div>
      </section>
      <section className="overview-panel" id="overview-rolling-stock"><h2>{translate('overview_rolling_stock')}</h2>
        <div className="overview-form-grid">{numericInput('totRsInvolved', 'overview_total_rs')}</div>
        <div className="overview-quantity-grid">
          {quantities.map(([name, quantity, label]) => <div className="overview-quantity" key={name}>
            {indicator([name, label])}{numericInput(quantity, label, f[name] !== 1, true)}
          </div>)}
        </div>
      </section>
      </div>
    </div>
    {causeSelection && <OccurrenceCauseSelector
      causes={causes} selected={causeSelection.id} disabled={disabled} error={error}
      title={translate(causeSelection.kind === 'primary' ? 'overview_cause' : 'overview_contributing_causes')}
      onClose={() => setCauseSelection(null)}
      onSelect={async id => {
        if (causeSelection.kind === 'primary') {
          if (contributing.includes(id)) { setError('overview_primary_contributing_conflict'); return false }
          setField('primeRwyCauseCodeId', id); return true
        }
        if (id === f.primeRwyCauseCodeId) { setError('overview_primary_contributing_conflict'); return false }
        if (contributing.includes(id) && id !== causeSelection.id) { setError('overview_cause_duplicate'); return false }
        return save({ addCauseCodeId: id, removeCauseCodeId: causeSelection.id })
      }} />}
    {removeCause != null && <Dialog open onOpenChange={(_event, data) => { if (!data.open && !saving) setRemoveCause(null) }}>
      <DialogSurface><DialogBody>
        <DialogTitle>{translate('overview_contributing_causes')}</DialogTitle>
        <DialogContent>
          <p>{translate('overview_cause_remove_confirm')}</p>
          {error && <MessageBar intent="error"><MessageBarBody>{translate(error)}</MessageBarBody></MessageBar>}
        </DialogContent>
        <DialogActions>
          <Button disabled={saving} onClick={() => setRemoveCause(null)}>{translate('lbl_cancel')}</Button>
          <Button appearance="primary" disabled={saving} onClick={() => {
            void save({ addCauseCodeId: null, removeCauseCodeId: removeCause }).then(success => {
              if (success) setRemoveCause(null)
            })
          }}>{translate('overview_cause_remove')}</Button>
        </DialogActions>
      </DialogBody></DialogSurface>
    </Dialog>}
  </section>
}
