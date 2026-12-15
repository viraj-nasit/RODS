import { useCallback, useEffect, useRef, useState } from 'react'
import { Checkbox, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField, type DropdownOption } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { getDgCargo, getDgLookups, getRollingStock, saveDgCargo, type DgCargoRecord, type DgLookup, type DgLookupName, type RollingStockCar } from '../api/dgCargo'
import { getTrainScreen, type TrainDetails } from '../api/train'
import { TrainSelector } from '../components/TrainSelector'
import { TSBVirtualizedDropdown } from '../components/TSB/TSBVirtualizedDropdown'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useTrainSelection } from '../contexts/TrainSelectionContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import '../components/TSB/Section.css'
import '../components/TrainSelector.css'
import './DgCargoPage.css'

type WholeField = 'NO_DG_PRODUCTS_INVOLVED' | 'NO_DG_PRODUCTS_RELEASED' | 'POSITION_CLOSEST_OCCUPIED'
type YearField = 'TANK_LAST_TEST_YR' | 'TANK_TEST_DUE_YR' | 'VALVE_LAST_TEST_YR' | 'VALVE_TEST_DUE_YR'
type DecimalField = 'QTY_CARRIED' | 'RATE_OF_RELEASE' | 'RATE_OF_LEAKAGE'
type FlagField = 'SAFETY_MARKINGS_CORRECT_IND' | 'DOC_COMPLETE_IND' | 'INSULATED_IND' | 'OFFLOAD_IND' | 'TANK_DAMAGE_IND'
type LookupField = 'SHIPPING_TYPE_ID' | 'DG_MOVEMENT_AUTHORITY_ID' | 'SILL_TYPE_ID' | 'NON_DG_CARGO_ID' | 'RELEASE_LOCATION_ID' | 'RELEASE_TYPE_ID' | 'LEAK_TYPE_ID' | 'DISCOVERED_BY_ID'

const lastTestMin = 1800
const lastTestMax = 2026
const dueMin = 2026
const dueMax = 9999
const decimalValue = /^(?:\d+(?:\.\d+)?|\.\d+)$/

const errorKey = (reason: unknown): MessageKey =>
  reason instanceof Error && reason.message.startsWith('dg_') && isMessageKey(reason.message)
    ? reason.message
    : 'dg_load_failed'

const unDigits = (unnaNo: string) => unnaNo.trim().replace(/^un/i, '')

const focusControl = (field: string) => {
  const target = document.getElementById(`dg-${field}`)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  const control = target?.matches('input,button,[tabindex]')
    ? target
    : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  control?.focus({ preventScroll: true })
}

export const DgCargoPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()

  if (isLoading) {
    return <Spinner label={translate('user_loading_profile')} />
  }
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? '')) {
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  }

  return <DgCargoForm key={`${user.userId}:${occNo}`} userId={user.userId} username={user.username || user.userId} occNo={occNo} />
}

const DgCargoForm = ({ userId, username, occNo }: { userId: string; username: string; occNo: string }) => {
  const { translate, language } = useLanguage()
  const trainSelection = useTrainSelection()
  const [trains, setTrains] = useState<TrainDetails[]>([])
  const [cars, setCars] = useState<RollingStockCar[]>([])
  const [carSeq, setCarSeq] = useState<number | null>(null)
  const [cargo, setCargo] = useState<DgCargoRecord | null>(null)
  const [savedCargo, setSavedCargo] = useState<DgCargoRecord | null>(null)
  const [unNo, setUnNo] = useState('')
  const [savedUn, setSavedUn] = useState('')
  const [lookups, setLookups] = useState<Partial<Record<DgLookupName, DgLookup[]>>>({})
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showAll, setShowAll] = useState(false)
  const [pendingAction, setPendingAction] = useState<'cancel' | 'refresh' | null>(null)
  const [pendingCar, setPendingCar] = useState<number | null>(null)
  const [pendingTrain, setPendingTrain] = useState<number | null>(null)
  const inFlight = useRef(false)
  const mounted = useRef(true)
  const selectionRef = useRef(trainSelection)
  const carSeqRef = useRef<number | null>(null)
  const lookupsRef = useRef(lookups)
  selectionRef.current = trainSelection
  lookupsRef.current = lookups
  const trainSeq = trainSelection?.sequence && trainSelection.sequence > 0 ? trainSelection.sequence : null

  const digitsFor = (products: DgLookup[], productId: number | null) => {
    const product = products.find(row => row.id === productId)
    return product ? unDigits(product.unnaNo) : ''
  }

  const remember = (next: DgCargoRecord, products: DgLookup[]) => {
    const digits = digitsFor(products, next.PRODUCT_TYPE_ID)
    setCargo(structuredClone(next))
    setSavedCargo(structuredClone(next))
    setUnNo(digits)
    setSavedUn(digits)
    setShowAll(false)
  }

  const clearCar = () => {
    carSeqRef.current = null
    setCarSeq(null)
    setCargo(null)
    setSavedCargo(null)
    setUnNo('')
    setSavedUn('')
    setShowAll(false)
  }

  const loadCargo = useCallback(async (car: RollingStockCar, products: DgLookup[], signal?: AbortSignal) => {
    const data = await getDgCargo(car, signal)
    if (signal?.aborted || !mounted.current) return
    carSeqRef.current = car.rsInitialSeq
    setCarSeq(car.rsInitialSeq)
    const digits = digitsFor(products, data.PRODUCT_TYPE_ID)
    setCargo(structuredClone(data))
    setSavedCargo(structuredClone(data))
    setUnNo(digits)
    setSavedUn(digits)
    setShowAll(false)
  }, [])

  const loadCars = useCallback(async (occId: number, sequence: number, signal?: AbortSignal) => {
    const list = await getRollingStock(occId, sequence, signal)
    if (signal?.aborted || !mounted.current) return []
    setCars(list)
    return list
  }, [])

  const load = useCallback(async (signal: AbortSignal) => {
    const [screen, lists] = await Promise.all([
      getTrainScreen(userId, occNo, signal),
      getDgLookups(signal),
    ])
    if (signal.aborted || !mounted.current) return
    setLookups(lists)
    lookupsRef.current = lists
    setTrains(screen.trains)
    const selection = selectionRef.current
    let sequence = selection?.sequence && selection.sequence > 0
      ? selection.sequence
      : screen.savedTrainSeq ?? screen.trains[0]?.train.TRAIN_SEQ ?? null
    if (sequence != null && selection && selection.sequence !== sequence) selection.selectTrain(sequence)
    if (sequence == null) {
      setCars([])
      clearCar()
      return
    }
    const list = await loadCars(screen.occId, sequence, signal)
    const car = list.find(item => item.rsInitialSeq === carSeqRef.current) ?? list[0]
    if (car) await loadCargo(car, lists.productType, signal)
    else if (mounted.current) clearCar()
  }, [loadCars, loadCargo, occNo, userId])

  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted && mounted.current) setError(errorKey(reason))
    }).finally(() => {
      if (!controller.signal.aborted && mounted.current) setLoading(false)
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

  const dirty = Boolean(cargo && savedCargo && (JSON.stringify(cargo) !== JSON.stringify(savedCargo) || unNo !== savedUn))
  const formDisabled = loading || busy
  const products = lookups.productType ?? []

  const changeCargo = (field: keyof DgCargoRecord, value: string | number | null) => {
    setSaved(false)
    setCargo(current => current ? { ...current, [field]: value } : current)
  }

  const productDigits = (productId: number | null) => digitsFor(products, productId)

  const matchProduct = (digits: string) => {
    if (!/^\d{1,4}$/.test(digits)) return null
    const matches = products.filter(row => row.status === 0 && unDigits(row.unnaNo) === digits)
    return matches.length === 1 ? matches[0].id : null
  }

  const changeUnNo = (raw: string) => {
    if (!/^\d{0,4}$/.test(raw)) return
    setSaved(false)
    setUnNo(raw)
  }

  const leaveUnNo = () => {
    if (!cargo) return
    const digits = unNo.trim()
    if (digits !== '' && digits === productDigits(cargo.PRODUCT_TYPE_ID)) return
    const nextId = matchProduct(digits)
    if (nextId === cargo.PRODUCT_TYPE_ID) return
    setSaved(false)
    setCargo({ ...cargo, PRODUCT_TYPE_ID: nextId })
  }

  const selectProduct = (id: number | null) => {
    setSaved(false)
    setUnNo(id == null ? '' : productDigits(id))
    setCargo(current => current ? { ...current, PRODUCT_TYPE_ID: id } : current)
  }

  const changeInitial = (value: number | null) => {
    setSaved(false)
    setCargo(current => current ? {
      ...current,
      TANK_SPEC_INIT_ID: value,
      TANK_SPEC_ID: value == null ? null : current.TANK_SPEC_ID,
    } : current)
  }

  const wholeError = (field: WholeField): MessageKey | undefined => {
    const value = cargo?.[field].trim() ?? ''
    if (!value) return undefined
    if (!/^\d+$/.test(value) || Number(value) > 2147483647) return 'dg_whole_number'
    return undefined
  }

  const decimalError = (field: DecimalField, maxLength: number): MessageKey | undefined => {
    const value = cargo?.[field].trim() ?? ''
    if (!value) return undefined
    if (value.length > maxLength || !decimalValue.test(value) || Number(value) < 0) return 'dg_number'
    return undefined
  }

  const involvedExceeds = (): MessageKey | undefined => {
    const involved = cargo?.NO_DG_PRODUCTS_INVOLVED.trim() ?? ''
    const carried = cargo?.QTY_CARRIED.trim() ?? ''
    if (!/^\d+$/.test(involved) || !decimalValue.test(carried)) return undefined
    if (Number(involved) > Number(carried)) return 'dg_involved_exceeds'
    return undefined
  }

  const releasedExceeds = (): MessageKey | undefined => {
    const released = cargo?.NO_DG_PRODUCTS_RELEASED.trim() ?? ''
    if (!/^\d+$/.test(released)) return undefined
    const involved = cargo?.NO_DG_PRODUCTS_INVOLVED.trim() ?? ''
    const cap = /^\d+$/.test(involved) ? Number(involved) : 0
    if (Number(released) > cap) return 'dg_released_exceeds'
    return undefined
  }

  const releasedCount = /^\d+$/.test(cargo?.NO_DG_PRODUCTS_RELEASED.trim() ?? '')
    ? Number(cargo?.NO_DG_PRODUCTS_RELEASED)
    : 0
  const leakEntered = (cargo?.RATE_OF_LEAKAGE.trim() ?? '') !== ''

  const yearError = (field: YearField): MessageKey | undefined => {
    const value = cargo?.[field].trim() ?? ''
    if (!value) return undefined
    const year = Number(value)
    const lastTest = field === 'TANK_LAST_TEST_YR' || field === 'VALVE_LAST_TEST_YR'
    if (!/^\d{4}$/.test(value)) return lastTest ? 'dg_last_test_year' : 'dg_due_year'
    if (lastTest && (year < lastTestMin || year > lastTestMax)) return 'dg_last_test_year'
    if (!lastTest && (year < dueMin || year > dueMax)) return 'dg_due_year'
    return undefined
  }

  const releaseLocationError = (): MessageKey | undefined =>
    releasedCount > 0 && cargo?.RELEASE_LOCATION_ID == null ? 'dg_release_location_required' : undefined
  const releaseTypeError = (): MessageKey | undefined =>
    releasedCount > 0 && cargo?.RELEASE_TYPE_ID == null ? 'dg_release_type_required' : undefined
  const leakTypeError = (): MessageKey | undefined =>
    leakEntered && cargo?.LEAK_TYPE_ID == null ? 'dg_leak_type_required' : undefined
  const discoveredError = (): MessageKey | undefined =>
    leakEntered && cargo?.DISCOVERED_BY_ID == null ? 'dg_discovered_required' : undefined

  const problems: Array<[string, MessageKey | undefined]> = [
    ['QTY_CARRIED', decimalError('QTY_CARRIED', 10)],
    ['NO_DG_PRODUCTS_INVOLVED', wholeError('NO_DG_PRODUCTS_INVOLVED') ?? involvedExceeds()],
    ['NO_DG_PRODUCTS_RELEASED', wholeError('NO_DG_PRODUCTS_RELEASED') ?? releasedExceeds()],
    ['RELEASE_LOCATION_ID', releaseLocationError()],
    ['RELEASE_TYPE_ID', releaseTypeError()],
    ['RATE_OF_RELEASE', decimalError('RATE_OF_RELEASE', 20)],
    ['POSITION_CLOSEST_OCCUPIED', wholeError('POSITION_CLOSEST_OCCUPIED')],
    ['TANK_LAST_TEST_YR', yearError('TANK_LAST_TEST_YR')],
    ['VALVE_LAST_TEST_YR', yearError('VALVE_LAST_TEST_YR')],
    ['TANK_TEST_DUE_YR', yearError('TANK_TEST_DUE_YR')],
    ['VALVE_TEST_DUE_YR', yearError('VALVE_TEST_DUE_YR')],
    ['LEAK_TYPE_ID', leakTypeError()],
    ['DISCOVERED_BY_ID', discoveredError()],
    ['RATE_OF_LEAKAGE', decimalError('RATE_OF_LEAKAGE', 20)],
  ]
  const shown = (field: string) => showAll ? problems.find(item => item[0] === field)?.[1] : undefined

  const discard = () => {
    if (savedCargo) remember(savedCargo, products)
    setError(null)
    setSaved(false)
  }

  const save = async (): Promise<boolean> => {
    if (!cargo || trainSeq == null || loading || inFlight.current) return false
    setShowAll(true)
    const invalid = problems.find(item => item[1])?.[0]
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
      await saveDgCargo(cargo, lastUpdateUser)
      const car = cars.find(item => item.rsInitialSeq === cargo.RS_INITIAL_SEQ)
      if (car && mounted.current) {
        await loadCargo(car, lookupsRef.current.productType ?? [])
        setSaved(true)
      }
      return true
    } catch (reason) {
      if (mounted.current) {
        const key = errorKey(reason)
        setError(key === 'dg_load_failed' ? 'dg_save_failed' : key)
      }
      return false
    } finally {
      inFlight.current = false
      if (mounted.current) setBusy(false)
    }
  }

  const showCar = async (sequence: number | null) => {
    if (sequence == null) {
      clearCar()
      return
    }
    const car = cars.find(item => item.rsInitialSeq === sequence)
    if (!car) return
    setLoading(true)
    setError(null)
    try {
      await loadCargo(car, lookupsRef.current.productType ?? [])
    } catch (reason) {
      if (mounted.current) setError(errorKey(reason))
    } finally {
      if (mounted.current) setLoading(false)
    }
  }

  const chooseCar = (sequence: number | null) => {
    if (sequence === carSeq) return
    if (dirty) setPendingCar(sequence ?? 0)
    else void showCar(sequence)
  }

  const chooseTrain = async (sequence: number) => {
    clearCar()
    if (sequence <= 0 || !trains.length) {
      trainSelection?.selectTrain(sequence)
      setCars([])
      return
    }
    const screenOccId = trains[0].train.OCC_ID
    setLoading(true)
    setError(null)
    try {
      const list = await loadCars(screenOccId, sequence)
      trainSelection?.selectTrain(sequence)
      if (list[0]) await loadCargo(list[0], lookupsRef.current.productType ?? [])
    } catch (reason) {
      if (mounted.current) setError(errorKey(reason))
    } finally {
      if (mounted.current) setLoading(false)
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

  const requestTrain = (sequence: number) => {
    if (sequence === (trainSeq ?? 0) || formDisabled) return
    if (dirty) setPendingTrain(sequence)
    else void chooseTrain(sequence)
  }

  const acceptPending = async () => {
    const action = pendingAction
    const nextCar = pendingCar
    const nextTrain = pendingTrain
    if (!await save()) return
    setPendingAction(null)
    setPendingCar(null)
    setPendingTrain(null)
    if (action === 'refresh') await refresh()
    else if (nextCar != null) await showCar(nextCar === 0 ? null : nextCar)
    else if (nextTrain != null) await chooseTrain(nextTrain)
  }

  const declinePending = () => {
    const action = pendingAction
    const nextCar = pendingCar
    const nextTrain = pendingTrain
    setPendingAction(null)
    setPendingCar(null)
    setPendingTrain(null)
    discard()
    if (action === 'refresh') void refresh()
    else if (nextCar != null) void showCar(nextCar === 0 ? null : nextCar)
    else if (nextTrain != null) void chooseTrain(nextTrain)
  }

  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(cargo ? () => { void save() } : null, Boolean(cargo) && !busy && !loading)
  useRegisterOccurrenceCancel(cargo ? () => requestAction('cancel') : null, dirty && !busy && !loading)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !busy && !loading)

  const lookupOptions = (name: DgLookupName, selected: number | null): DropdownOption[] => (lookups[name] ?? [])
    .filter(row => row.status === 0 || row.id === selected)
    .map(row => {
      const description = language === 'fr' ? row.descFre || row.descEng : row.descEng
      const inactive = row.status === 0 ? '' : `${translate('notification_inactive')} `
      return { ID: row.id, Display: `${inactive}${description}`.trim() }
    })
    .sort((left, right) => left.Display.localeCompare(right.Display, language))

  const summaryLabels: Record<string, MessageKey> = {
    QTY_CARRIED: 'dg_quantity_carried',
    NO_DG_PRODUCTS_INVOLVED: 'dg_products_involved',
    NO_DG_PRODUCTS_RELEASED: 'dg_products_released',
    RELEASE_LOCATION_ID: 'dg_release_location',
    RELEASE_TYPE_ID: 'dg_release_type',
    RATE_OF_RELEASE: 'dg_release_quantity',
    POSITION_CLOSEST_OCCUPIED: 'dg_closest_occupied',
    TANK_LAST_TEST_YR: 'dg_tank_last_test',
    VALVE_LAST_TEST_YR: 'dg_valve_last_test',
    TANK_TEST_DUE_YR: 'dg_tank_test_due',
    VALVE_TEST_DUE_YR: 'dg_valve_test_due',
    LEAK_TYPE_ID: 'dg_leak_type',
    DISCOVERED_BY_ID: 'dg_discovered_by',
    RATE_OF_LEAKAGE: 'dg_leak_quantity',
  }
  const summary: ValidationSummaryItem[] = problems.flatMap(([field, message]) => message ? [{
    key: field,
    label: translate(summaryLabels[field]),
    message: translate(message),
    href: `#dg-${field}`,
    onSelect: () => focusControl(field),
  }] : [])

  const lookup = (field: LookupField, label: MessageKey, name: DgLookupName) => (
    <TSBField label={translate(label)} fieldId={`dg-${field}-field`}
      validationState={shown(field) ? 'error' : 'none'} className={shown(field) ? 'tsb-field-invalid' : undefined}>
      <TSBDropdown id={`dg-${field}`} value={cargo?.[field] ?? null} options={lookupOptions(name, cargo?.[field] ?? null)}
        searchable disabled={formDisabled || !cargo} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
        onChange={value => changeCargo(field, value === null ? null : Number(value))} />
    </TSBField>
  )

  const flag = (field: FlagField, label: MessageKey) => (
    <Checkbox id={`dg-${field}`} className="dg-cargo-check" label={translate(label)}
      checked={cargo?.[field] === 1} disabled={formDisabled || !cargo}
      onChange={(_, data) => changeCargo(field, data.checked ? 1 : 0)} />
  )

  const wholeBox = (field: WholeField, label: MessageKey, maxLength: number) => (
    <TSBField label={translate(label)} fieldId={`dg-${field}-field`}
      validationState={shown(field) ? 'error' : 'none'} className={shown(field) ? 'tsb-field-invalid' : undefined}>
      <Input id={`dg-${field}`} value={cargo?.[field] ?? ''} disabled={formDisabled || !cargo} inputMode="numeric" maxLength={maxLength}
        onChange={(_, data) => { if (/^\d*$/.test(data.value)) changeCargo(field, data.value) }} />
    </TSBField>
  )

  const yearBox = (field: YearField, label: MessageKey) => (
    <TSBField label={translate(label)} fieldId={`dg-${field}-field`}
      validationState={shown(field) ? 'error' : 'none'} className={shown(field) ? 'tsb-field-invalid' : undefined}>
      <Input id={`dg-${field}`} value={cargo?.[field] ?? ''} disabled={formDisabled || !cargo} inputMode="numeric" maxLength={4}
        onChange={(_, data) => { if (/^\d{0,4}$/.test(data.value)) changeCargo(field, data.value) }} />
    </TSBField>
  )

  const decimalBox = (field: DecimalField, label: MessageKey, maxLength: number) => (
    <TSBField label={translate(label)} fieldId={`dg-${field}-field`}
      validationState={shown(field) ? 'error' : 'none'} className={shown(field) ? 'tsb-field-invalid' : undefined}>
      <Input id={`dg-${field}`} value={cargo?.[field] ?? ''} disabled={formDisabled || !cargo} inputMode="decimal" maxLength={maxLength}
        onChange={(_, data) => { if (data.value.length <= maxLength && /^\d*\.?\d*$/.test(data.value)) changeCargo(field, data.value) }} />
    </TSBField>
  )

  return (
    <section className="dg-cargo-page" aria-label={translate('nav_dg_cargo')} aria-busy={loading || busy}>
      {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
      {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('dg_saved')}</MessageBarBody></MessageBar>}
      {(loading || busy) && <Spinner label={translate(busy ? 'dg_saving' : 'dg_loading')} />}
      <TrainSelector trains={trains} sequence={trainSeq} label="dg_train" disabled={formDisabled} onSelect={requestTrain} />
      <div className="dg-cargo-picker">
        <TSBField label={translate('dg_rolling_stock')} fieldId="dg-car-field">
          <TSBDropdown id="dg-car" value={carSeq} options={cars.map(car => ({ ID: car.rsInitialSeq, Display: car.label }))}
            searchable disabled={formDisabled || trainSeq == null || cars.length === 0} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
            onChange={value => chooseCar(value === null ? null : Number(value))} />
        </TSBField>
      </div>
      {!loading && trainSeq != null && cars.length === 0 && (
        <MessageBar intent="info"><MessageBarBody>{translate('dg_no_stock')}</MessageBarBody></MessageBar>
      )}
      {cargo && (
        <>
          <ValidationSummaryBanner items={showAll ? summary : []} />
          <section className="occurrence-form-section" aria-labelledby="dg-products-title">
            <h2 id="dg-products-title" className="section-head">{translate('dg_section_products')}</h2>
            <div className="dg-cargo-grid">
              <TSBField label={translate('dg_un_no')} fieldId="dg-UN_NO-field">
                <Input id="dg-UN_NO" value={unNo} disabled={formDisabled} maxLength={4} inputMode="numeric" contentBefore="##"
                  onChange={(_, data) => changeUnNo(data.value)} onBlur={leaveUnNo} />
              </TSBField>
              <TSBField label={translate('dg_product')} fieldId="dg-PRODUCT_TYPE_ID-field">
                <TSBVirtualizedDropdown id="dg-PRODUCT_TYPE_ID" value={cargo.PRODUCT_TYPE_ID}
                  options={lookupOptions('productType', cargo.PRODUCT_TYPE_ID)} disabled={formDisabled}
                  onChange={value => selectProduct(value === null ? null : Number(value))} />
              </TSBField>
              {decimalBox('QTY_CARRIED', 'dg_quantity_carried', 10)}
              {wholeBox('NO_DG_PRODUCTS_INVOLVED', 'dg_products_involved', 9)}
              {wholeBox('NO_DG_PRODUCTS_RELEASED', 'dg_products_released', 9)}
            </div>
          </section>
          <section className="occurrence-form-section" aria-labelledby="dg-cargo-title">
            <h2 id="dg-cargo-title" className="section-head">{translate('dg_section_cargo')}</h2>
            <div className="dg-cargo-grid">
              {lookup('SHIPPING_TYPE_ID', 'dg_shipping_type', 'shippingType')}
              <TSBField label={translate('dg_shipper')} fieldId="dg-SHIPPER_NAME-field">
                <Input id="dg-SHIPPER_NAME" value={cargo.SHIPPER_NAME} disabled={formDisabled} maxLength={60}
                  onChange={(_, data) => changeCargo('SHIPPER_NAME', data.value)} />
              </TSBField>
              {lookup('DG_MOVEMENT_AUTHORITY_ID', 'dg_movement_authority', 'dgMovementAuthority')}
              <TSBField label={translate('dg_consignee')} fieldId="dg-CONSIGNEE_NAME-field">
                <Input id="dg-CONSIGNEE_NAME" value={cargo.CONSIGNEE_NAME} disabled={formDisabled} maxLength={60}
                  onChange={(_, data) => changeCargo('CONSIGNEE_NAME', data.value)} />
              </TSBField>
              <TSBField label={translate('dg_tank_spec_initial')} fieldId="dg-TANK_SPEC_INIT_ID-field">
                <TSBDropdown id="dg-TANK_SPEC_INIT_ID" value={cargo.TANK_SPEC_INIT_ID}
                  options={lookupOptions('tankSpecInit', cargo.TANK_SPEC_INIT_ID)}
                  searchable disabled={formDisabled} placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeInitial(value === null ? null : Number(value))} />
              </TSBField>
              <TSBField label={translate('dg_tank_spec')} fieldId="dg-TANK_SPEC_ID-field">
                <TSBDropdown id="dg-TANK_SPEC_ID" value={cargo.TANK_SPEC_ID}
                  options={lookupOptions('tankSpec', cargo.TANK_SPEC_ID)}
                  searchable disabled={formDisabled || cargo.TANK_SPEC_INIT_ID == null}
                  placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
                  onChange={value => changeCargo('TANK_SPEC_ID', value === null ? null : Number(value))} />
              </TSBField>
              {lookup('SILL_TYPE_ID', 'dg_sill_type', 'sillType')}
              {lookup('NON_DG_CARGO_ID', 'dg_non_dg_cargo', 'nonDgCargo')}
            </div>
            <div className="dg-cargo-flags">
              {flag('SAFETY_MARKINGS_CORRECT_IND', 'dg_safety_markings')}
              {flag('DOC_COMPLETE_IND', 'dg_documents_complete')}
              {flag('INSULATED_IND', 'dg_insulated')}
              {flag('OFFLOAD_IND', 'dg_offloaded')}
            </div>
          </section>
          <section className="occurrence-form-section" aria-labelledby="dg-accident-title">
            <h2 id="dg-accident-title" className="section-head">{translate('dg_section_accident')}</h2>
            <div className="dg-cargo-grid">
              {lookup('RELEASE_LOCATION_ID', 'dg_release_location', 'dgReleaseLocation')}
              {lookup('RELEASE_TYPE_ID', 'dg_release_type', 'releaseType')}
              {decimalBox('RATE_OF_RELEASE', 'dg_release_quantity', 20)}
              {wholeBox('POSITION_CLOSEST_OCCUPIED', 'dg_closest_occupied', 9)}
              {yearBox('TANK_LAST_TEST_YR', 'dg_tank_last_test')}
              {yearBox('VALVE_LAST_TEST_YR', 'dg_valve_last_test')}
              {yearBox('TANK_TEST_DUE_YR', 'dg_tank_test_due')}
              {yearBox('VALVE_TEST_DUE_YR', 'dg_valve_test_due')}
            </div>
            <div className="dg-cargo-flags">
              {flag('TANK_DAMAGE_IND', 'dg_tank_damage')}
            </div>
          </section>
          <section className="occurrence-form-section" aria-labelledby="dg-leak-title">
            <h2 id="dg-leak-title" className="section-head">{translate('dg_section_leak')}</h2>
            <div className="dg-cargo-grid">
              {lookup('LEAK_TYPE_ID', 'dg_leak_type', 'releaseType')}
              {lookup('DISCOVERED_BY_ID', 'dg_discovered_by', 'discoveredBy')}
              {decimalBox('RATE_OF_LEAKAGE', 'dg_leak_quantity', 20)}
            </div>
          </section>
        </>
      )}
      <UnsavedChangesDialog
        open={pendingAction !== null || pendingCar !== null || pendingTrain !== null}
        busy={busy}
        onCancel={() => { setPendingAction(null); setPendingCar(null); setPendingTrain(null) }}
        onYes={() => { void acceptPending() }}
        onNo={declinePending}
      />
    </section>
  )
}
