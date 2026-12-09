import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Checkbox, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { getCrossingLookups, getCrossingVehicle, saveCrossingVehicle, type CrossingLookup, type CrossingLookupName, type CrossingVehicleRecord } from '../api/crossingVehicle'
import { openOccurrence } from '../api/occurrenceSearch'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import './CrossingVehiclePage.css'

interface CrossingVehicleDraft {
  vehicle: CrossingVehicleRecord
  unNo: string
}

const wholeNumber = /^\d{0,3}$/

const errorKey = (reason: unknown): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'crossing_vehicle_load_failed'

const focusControl = (field: string) => {
  const target = document.getElementById(`crossing-${field}`)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  const control = target?.matches('input,button,[tabindex]') ? target : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  control?.focus({ preventScroll: true })
}

const unNumberFor = (vehicle: CrossingVehicleRecord, products: CrossingLookup[]) =>
  products.find(row => row.id === vehicle.ProductTypeId)?.unnaNo ?? ''

export const CrossingVehiclePage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()

  if (isLoading) {
    return <Spinner label={translate('user_loading_profile')} />
  }
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? '')) {
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  }

  return <CrossingVehicleForm key={`${user.userId}:${occNo}`} userId={user.userId} username={user.username || user.userId} occNo={occNo} />
}

const CrossingVehicleForm = ({ userId, username, occNo }: { userId: string; username: string; occNo: string }) => {
  const { translate, language } = useLanguage()
  const mandatory = useOccurrenceMandatory()
  const refreshMandatory = mandatory?.refresh
  const [form, setForm] = useState<CrossingVehicleDraft | null>(null)
  const [savedForm, setSavedForm] = useState<CrossingVehicleDraft | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<CrossingLookupName, CrossingLookup[]>>>({})
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showAll, setShowAll] = useState(false)
  const [pendingAction, setPendingAction] = useState<'cancel' | 'refresh' | null>(null)
  const inFlight = useRef(false)
  const mounted = useRef(true)

  const apply = useCallback((data: CrossingVehicleRecord, products: CrossingLookup[]) => {
    const next = { vehicle: structuredClone(data), unNo: unNumberFor(data, products) }
    setForm(structuredClone(next))
    setSavedForm(structuredClone(next))
    setShowAll(false)
    void refreshMandatory?.(data.OccId)
  }, [refreshMandatory])

  const load = useCallback(async (signal: AbortSignal) => {
    const occurrence = await openOccurrence(userId, occNo, signal)
    const [data, lists] = await Promise.all([
      getCrossingVehicle(occurrence.occId, occurrence.occNo, signal),
      getCrossingLookups(signal),
    ])
    if (!mounted.current || signal.aborted) return
    setLookups(lists)
    apply(data, lists.productType)
  }, [apply, userId, occNo])

  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(errorKey(reason))
    }).finally(() => {
      if (!controller.signal.aborted) setLoading(false)
    })
    return () => {
      mounted.current = false
      controller.abort()
    }
  }, [load])

  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  const vehicle = form?.vehicle
  const carryingDg = vehicle?.VehicleCarryingDgInd === 1
  const visibilityObstructed = vehicle?.DriverVisibilityObstructInd === 1
  const dirty = Boolean(form && savedForm && JSON.stringify(form) !== JSON.stringify(savedForm))
  const formDisabled = loading || busy

  const changeVehicle = (field: keyof CrossingVehicleRecord, value: string | number | null) => {
    setSaved(false)
    setForm(current => {
      if (!current) return current
      return {
        ...current,
        vehicle: {
          ...current.vehicle,
          [field]: value,
        },
      }
    })
  }

  const changeVehicles = (raw: string) => {
    if (wholeNumber.test(raw)) changeVehicle('NoVehiclesInvolved', raw)
  }

  const changeOccupants = (raw: string) => {
    if (wholeNumber.test(raw)) changeVehicle('NoOccupants', raw)
  }

  const changeDriverAge = (raw: string) => {
    if (wholeNumber.test(raw)) changeVehicle('DriverAge', raw)
  }

  const selectProduct = (id: number | null) => {
    const product = (lookups.productType ?? []).find(row => row.id === id)
    setSaved(false)
    setForm(current => current ? {
      unNo: product?.unnaNo ?? '',
      vehicle: { ...current.vehicle, ProductTypeId: id },
    } : current)
  }

  const changeUnNo = (raw: string) => {
    const next = raw.slice(0, 6)
    const typed = next.trim().toLowerCase()
    const matches = (lookups.productType ?? []).filter(row => typed !== '' && row.unnaNo.toLowerCase() === typed)
    setSaved(false)
    setForm(current => current ? {
      unNo: next,
      vehicle: { ...current.vehicle, ProductTypeId: matches.length === 1 ? matches[0].id : null },
    } : current)
  }

  const vehiclesError = (): MessageKey | undefined => {
    const value = vehicle?.NoVehiclesInvolved.trim() ?? ''
    if (!value) return undefined
    if (!/^\d+$/.test(value)) return 'crossing_whole_number'
    const amount = Number(value)
    if (amount < 1 || amount > 999) return 'crossing_vehicles_range'
    return undefined
  }

  const occupantsError = (): MessageKey | undefined => {
    const value = vehicle?.NoOccupants.trim() ?? ''
    if (!value) return undefined
    if (!/^\d+$/.test(value)) return 'crossing_whole_number'
    if (Number(value) > 999) return 'crossing_occupants_range'
    return undefined
  }

  const driverAgeError = (): MessageKey | undefined => {
    const value = vehicle?.DriverAge.trim() ?? ''
    if (!value) return undefined
    if (!/^\d+$/.test(value)) return 'crossing_whole_number'
    const amount = Number(value)
    if (amount < 14 || amount > 120) return 'crossing_age_range'
    return undefined
  }

  const unError = (): MessageKey | undefined => {
    if (carryingDg && !form?.unNo.trim()) return 'crossing_un_required'
    return undefined
  }

  const productError = (): MessageKey | undefined => {
    if (carryingDg && vehicle?.ProductTypeId == null) return 'crossing_product_required'
    return undefined
  }

  const visibilityError = (): MessageKey | undefined => {
    if (visibilityObstructed && vehicle?.DriverVisibilityTypeId == null) return 'crossing_visibility_required'
    return undefined
  }

  const discard = () => {
    if (savedForm) {
      setForm(structuredClone(savedForm))
      setShowAll(false)
    }
    setError(null)
    setSaved(false)
  }

  const firstInvalidField = () => {
    if (vehiclesError()) return 'NoVehiclesInvolved'
    if (occupantsError()) return 'NoOccupants'
    if (driverAgeError()) return 'DriverAge'
    if (unError()) return 'UnNo'
    if (productError()) return 'ProductTypeId'
    if (visibilityError()) return 'DriverVisibilityTypeId'
    return undefined
  }

  const save = async (): Promise<boolean> => {
    if (!form || loading || inFlight.current) return false
    setShowAll(true)
    const invalid = firstInvalidField()
    if (invalid) {
      focusControl(invalid)
      return false
    }

    const lastUpdateUser = username.replace(/^TSB\\/i, '').slice(0, 10).toUpperCase()
    inFlight.current = true
    setBusy(true)
    setError(null)
    setSaved(false)
    try {
      await saveCrossingVehicle(form.vehicle, lastUpdateUser)
      const data = await getCrossingVehicle(form.vehicle.OccId, form.vehicle.OccNo)
      if (mounted.current) {
        apply(data, lookups.productType ?? [])
        setSaved(true)
      }
      return true
    } catch (reason) {
      if (mounted.current) {
        const key = errorKey(reason)
        setError(key === 'crossing_vehicle_load_failed' ? 'crossing_vehicle_save_failed' : key)
      }
      return false
    } finally {
      inFlight.current = false
      if (mounted.current) setBusy(false)
    }
  }

  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true)
    setError(null)
    setSaved(false)
    try {
      await load(new AbortController().signal)
    } catch (reason) {
      if (mounted.current) setError(errorKey(reason))
    } finally {
      if (mounted.current) setLoading(false)
    }
  }

  const requestAction = (action: 'cancel' | 'refresh') => {
    if (busy || loading) return
    if (dirty) setPendingAction(action)
    else if (action === 'refresh') void refresh()
    else discard()
  }

  const acceptPending = async () => {
    const action = pendingAction
    if (!await save()) return
    setPendingAction(null)
    if (action === 'refresh') await refresh()
  }

  const declinePending = () => {
    const action = pendingAction
    setPendingAction(null)
    discard()
    if (action === 'refresh') void refresh()
  }

  const checkMandatory = async () => {
    setShowAll(true)
    if (dirty && !await save()) return
    await refreshMandatory?.(vehicle?.OccId)
  }

  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(form ? () => { void save() } : null, Boolean(form) && !busy && !loading)
  useRegisterOccurrenceCancel(form ? () => requestAction('cancel') : null, dirty && !busy && !loading)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !busy && !loading)
  useRegisterOccurrenceMandatory(form ? () => { void checkMandatory() } : null, !busy && !loading)

  const lookupOptions = (name: CrossingLookupName, selected: number | null) => (lookups[name] ?? [])
    .filter(row => row.status === 0 || row.id === selected)
    .map(row => {
      const description = language === 'fr' ? row.descFre || row.descEng : row.descEng
      const inactive = row.status === 0 ? '' : `${translate('notification_inactive')} `
      return { ID: row.id, Display: `${inactive}${description}`.trim() }
    })
    .sort((left, right) => left.Display.localeCompare(right.Display, language))

  const yesOrNo = [
    { ID: 1, Display: translate('btn_yes') },
    { ID: 0, Display: translate('btn_no') },
  ]

  const vehiclesMessage = showAll ? vehiclesError() : undefined
  const occupantsMessage = showAll ? occupantsError() : undefined
  const driverAgeMessage = showAll ? driverAgeError() : undefined
  const unMessage = showAll ? unError() : undefined
  const productMessage = showAll ? productError() : undefined
  const visibilityMessage = showAll ? visibilityError() : undefined

  const summary: ValidationSummaryItem[] = []
  if (vehiclesMessage) summary.push({
    key: 'NoVehiclesInvolved',
    label: translate('crossing_vehicle_count'),
    message: translate(vehiclesMessage),
    href: '#crossing-NoVehiclesInvolved',
    onSelect: () => focusControl('NoVehiclesInvolved'),
  })
  if (occupantsMessage) summary.push({
    key: 'NoOccupants',
    label: translate('crossing_occupants'),
    message: translate(occupantsMessage),
    href: '#crossing-NoOccupants',
    onSelect: () => focusControl('NoOccupants'),
  })
  if (driverAgeMessage) summary.push({
    key: 'DriverAge',
    label: translate('crossing_driver_age'),
    message: translate(driverAgeMessage),
    href: '#crossing-DriverAge',
    onSelect: () => focusControl('DriverAge'),
  })
  if (unMessage) summary.push({
    key: 'UnNo',
    label: translate('crossing_un_no'),
    message: translate(unMessage),
    href: '#crossing-UnNo',
    onSelect: () => focusControl('UnNo'),
  })
  if (productMessage) summary.push({
    key: 'ProductTypeId',
    label: translate('crossing_product'),
    message: translate(productMessage),
    href: '#crossing-ProductTypeId',
    onSelect: () => focusControl('ProductTypeId'),
  })
  if (visibilityMessage) summary.push({
    key: 'DriverVisibilityTypeId',
    label: translate('crossing_visibility_type'),
    message: translate(visibilityMessage),
    href: '#crossing-DriverVisibilityTypeId',
    onSelect: () => focusControl('DriverVisibilityTypeId'),
  })

  return (
    <section className="crossing-vehicle-page" aria-label={translate('nav_crossing_vehicle')} aria-busy={loading || busy}>
      {error && (
        <MessageBar intent="error">
          <MessageBarBody role="alert">
            {translate(error)}{' '}
            <Button onClick={() => requestAction('refresh')} disabled={loading || busy}>{translate('search_retry')}</Button>
          </MessageBarBody>
        </MessageBar>
      )}
      {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('crossing_vehicle_saved')}</MessageBarBody></MessageBar>}
      {mandatory?.error && (
        <MessageBar intent="warning">
          <MessageBarBody>
            {translate('track_mandatory_load_failed')}{' '}
            <Button onClick={() => { void refreshMandatory?.(vehicle?.OccId) }}>{translate('search_retry')}</Button>
          </MessageBarBody>
        </MessageBar>
      )}
      {(loading || busy) && <Spinner label={translate(busy ? 'crossing_vehicle_saving' : 'crossing_vehicle_loading')} />}
      {vehicle && form && (
        <>
          <ValidationSummaryBanner items={summary} />
          <section className="crossing-vehicle-panel" aria-labelledby="crossing-vehicle-title">
            <h2 id="crossing-vehicle-title" className="section-head">{translate('crossing_vehicle_section')}</h2>
            <div className="crossing-vehicle-grid crossing-vehicle-fields">
              <TSBField label={translate('crossing_vehicle_count')} fieldId="crossing-NoVehiclesInvolved-field"
                validationState={vehiclesMessage ? 'error' : 'none'}
                className={vehiclesMessage ? 'tsb-field-invalid' : undefined}>
                <Input id="crossing-NoVehiclesInvolved" value={vehicle.NoVehiclesInvolved} disabled={formDisabled} inputMode="numeric" maxLength={3}
                  onChange={(_, data) => changeVehicles(data.value)} />
              </TSBField>
              <TSBField label={translate('crossing_driver_action')} fieldId="crossing-DriverActionId-field">
                <TSBDropdown id="crossing-DriverActionId" value={vehicle.DriverActionId} options={lookupOptions('driverAction', vehicle.DriverActionId)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('DriverActionId', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_occupants')} fieldId="crossing-NoOccupants-field"
                validationState={occupantsMessage ? 'error' : 'none'}
                className={occupantsMessage ? 'tsb-field-invalid' : undefined}>
                <Input id="crossing-NoOccupants" value={vehicle.NoOccupants} disabled={formDisabled} inputMode="numeric" maxLength={3}
                  onChange={(_, data) => changeOccupants(data.value)} />
              </TSBField>
              <TSBField label={translate('crossing_driver_age')} fieldId="crossing-DriverAge-field"
                validationState={driverAgeMessage ? 'error' : 'none'}
                className={driverAgeMessage ? 'tsb-field-invalid' : undefined}>
                <Input id="crossing-DriverAge" value={vehicle.DriverAge} disabled={formDisabled} inputMode="numeric" maxLength={3}
                  onChange={(_, data) => changeDriverAge(data.value)} />
              </TSBField>
              <TSBField label={translate('crossing_gender')} fieldId="crossing-GenderId-field">
                <TSBDropdown id="crossing-GenderId" value={vehicle.GenderId} options={lookupOptions('gender', vehicle.GenderId)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('GenderId', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_vehicle_type')} fieldId="crossing-VehicleTypeId-field">
                <TSBDropdown id="crossing-VehicleTypeId" value={vehicle.VehicleTypeId} options={lookupOptions('vehicleType', vehicle.VehicleTypeId)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('VehicleTypeId', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_vehicle_direction')} fieldId="crossing-VehicleDirectionId-field">
                <TSBDropdown id="crossing-VehicleDirectionId" value={vehicle.VehicleDirectionId} options={lookupOptions('direction', vehicle.VehicleDirectionId)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('VehicleDirectionId', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_road_conditions')} fieldId="crossing-RoadConditionId-field">
                <TSBDropdown id="crossing-RoadConditionId" value={vehicle.RoadConditionId} options={lookupOptions('roadCondition', vehicle.RoadConditionId)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('RoadConditionId', value === null ? null : Number(value))} />
              </TSBField>
              <Checkbox id="crossing-VehicleAbandonedInd" label={translate('crossing_abandoned')}
                checked={vehicle.VehicleAbandonedInd === 1} disabled={formDisabled}
                onChange={(_, data) => changeVehicle('VehicleAbandonedInd', data.checked ? 1 : 0)} />
              <TSBField label={translate('crossing_skid_marks')} fieldId="crossing-SkidMarksInd-field">
                <TSBDropdown id="crossing-SkidMarksInd" value={vehicle.SkidMarksInd} options={yesOrNo}
                  disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('SkidMarksInd', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_seat_belts')} fieldId="crossing-SeatBeltsInd-field">
                <TSBDropdown id="crossing-SeatBeltsInd" value={vehicle.SeatBeltsInd} options={yesOrNo}
                  disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('SeatBeltsInd', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_radio')} fieldId="crossing-RadioTapeOnInd-field">
                <TSBDropdown id="crossing-RadioTapeOnInd" value={vehicle.RadioTapeOnInd} options={yesOrNo}
                  disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('RadioTapeOnInd', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_climate')} fieldId="crossing-HeatAcOnInd-field">
                <TSBDropdown id="crossing-HeatAcOnInd" value={vehicle.HeatAcOnInd} options={yesOrNo}
                  disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('HeatAcOnInd', value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('crossing_windows')} fieldId="crossing-WindowsClosedInd-field">
                <TSBDropdown id="crossing-WindowsClosedInd" value={vehicle.WindowsClosedInd} options={yesOrNo}
                  disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('WindowsClosedInd', value === null ? null : Number(value))} />
              </TSBField>
            </div>
          </section>
          <section className="crossing-vehicle-panel" aria-labelledby="crossing-dg-title">
            <h2 id="crossing-dg-title" className="section-head">{translate('crossing_dg_section')}</h2>
            <div className="crossing-vehicle-grid crossing-vehicle-fields">
              <Checkbox id="crossing-VehicleCarryingDgInd" label={translate('crossing_carrying_dg')}
                checked={vehicle.VehicleCarryingDgInd === 1} disabled={formDisabled}
                onChange={(_, data) => changeVehicle('VehicleCarryingDgInd', data.checked ? 1 : 0)} />
              <Checkbox id="crossing-VehicleReleasedDgInd" label={translate('crossing_released_dg')}
                checked={vehicle.VehicleReleasedDgInd === 1} disabled={formDisabled}
                onChange={(_, data) => changeVehicle('VehicleReleasedDgInd', data.checked ? 1 : 0)} />
              <TSBField label={translate('crossing_un_no')} fieldId="crossing-UnNo-field"
                validationState={unMessage ? 'error' : 'none'}
                className={unMessage ? 'tsb-field-invalid' : undefined}>
                <Input id="crossing-UnNo" value={form.unNo} disabled={formDisabled || !carryingDg} maxLength={6}
                  onChange={(_, data) => changeUnNo(data.value)} />
              </TSBField>
              <TSBField label={translate('crossing_product')} fieldId="crossing-ProductTypeId-field"
                validationState={productMessage ? 'error' : 'none'}
                className={productMessage ? 'tsb-field-invalid' : undefined}>
                <TSBDropdown id="crossing-ProductTypeId" value={vehicle.ProductTypeId} options={lookupOptions('productType', vehicle.ProductTypeId)}
                  searchable disabled={formDisabled || !carryingDg} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => selectProduct(value === null ? null : Number(value))} />
              </TSBField>
            </div>
          </section>
          <section className="crossing-vehicle-panel" aria-labelledby="crossing-visibility-title">
            <h2 id="crossing-visibility-title" className="section-head">{translate('crossing_visibility_section')}</h2>
            <div className="crossing-vehicle-grid crossing-vehicle-fields">
              <Checkbox id="crossing-DriverVisibilityObstructInd" label={translate('crossing_visibility_obstructed')}
                checked={vehicle.DriverVisibilityObstructInd === 1} disabled={formDisabled}
                onChange={(_, data) => changeVehicle('DriverVisibilityObstructInd', data.checked ? 1 : 0)} />
              <TSBField label={translate('crossing_visibility_type')} fieldId="crossing-DriverVisibilityTypeId-field"
                validationState={visibilityMessage ? 'error' : 'none'}
                className={visibilityMessage ? 'tsb-field-invalid' : undefined}>
                <TSBDropdown id="crossing-DriverVisibilityTypeId" value={vehicle.DriverVisibilityTypeId} options={lookupOptions('driverVisibilityType', vehicle.DriverVisibilityTypeId)}
                  searchable disabled={formDisabled || !visibilityObstructed} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeVehicle('DriverVisibilityTypeId', value === null ? null : Number(value))} />
              </TSBField>
            </div>
          </section>
        </>
      )}
      <UnsavedChangesDialog
        open={pendingAction !== null}
        busy={busy}
        onCancel={() => setPendingAction(null)}
        onYes={() => { void acceptPending() }}
        onNo={declinePending}
      />
    </section>
  )
}
