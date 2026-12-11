import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import { useOutletContext, useParams } from 'react-router-dom'
import {
  equipmentErrorKey, equipmentLookupFields, getEquipmentLookups, getEquipmentScreen, saveEquipmentScreen,
  type Equipment, type EquipmentLookup, type EquipmentLookupField, type EquipmentLookups,
  type EquipmentScreen,
} from '../api/equipment'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import {
  useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh,
  useRegisterOccurrenceSave,
} from '../contexts/OccurrencePageActions'
import { useTrainSelection } from '../contexts/TrainSelectionContext'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import '../components/TSB/Section.css'
import './EquipmentPage.css'

type EquipmentFormField = EquipmentLookupField | 'TRUCK_HUNTING_IND' | 'AXLE_LUBE_DT'
type PendingAction = { kind: 'train'; sequence: number; rsSequence?: number; focusField?: EquipmentLookupField } |
  { kind: 'stock'; sequence: number } | { kind: 'refresh' | 'cancel' }
interface EquipmentFieldDefinition { field: EquipmentFormField; label: MessageKey }

const fieldLabels: Record<EquipmentFormField, MessageKey> = {
  CAR_ORIGIN_ID: 'equipment_car_origin',
  STATION_LAST_CERT_CAR_ID: 'equipment_car_inspection',
  SILL_TYPE_ID: 'equipment_sill_type',
  BRAKE_STATION_LAST_TEST_ID: 'equipment_brake_station',
  BRAKE_TEST_TYPE_ID: 'equipment_brake_test_type',
  BRAKE_BEAM_TYPE_ID: 'equipment_brake_beam',
  HANDBRAKE_TYPE_ID: 'equipment_handbrake',
  BRAKE_LOCATION_ID: 'equipment_brake_location',
  DRAFT_GEAR_TYPE_ID: 'equipment_draft_gear',
  DRAFT_LOCATION_ID: 'equipment_draft_location',
  COUPLER_TYPE_ID: 'equipment_coupler',
  TRUCK_HUNTING_IND: 'equipment_truck_hunting',
  TRUCK_LOCATION_ID: 'equipment_truck_location',
  AXLE_JOURNAL_SIZE_ID: 'equipment_axle_size',
  AXLE_LUBE_DT: 'equipment_axle_lube_date',
  AXLE_LOCATION_ID: 'equipment_axle_location',
  WHEEL_DIAMETER_ID: 'equipment_wheel_diameter',
  WHEEL_CLASS_ID: 'equipment_wheel_class',
  WHEEL_TYPE_ID: 'equipment_wheel_type',
  WHEEL_LOCATION_ID: 'equipment_wheel_location',
}

const sections: Array<{ title: MessageKey; fields: EquipmentFieldDefinition[] }> = [
  { title: 'equipment_car', fields: [
    { field: 'CAR_ORIGIN_ID', label: fieldLabels.CAR_ORIGIN_ID },
    { field: 'STATION_LAST_CERT_CAR_ID', label: fieldLabels.STATION_LAST_CERT_CAR_ID },
  ] },
  { title: 'equipment_superstructure', fields: [
    { field: 'SILL_TYPE_ID', label: fieldLabels.SILL_TYPE_ID },
  ] },
  { title: 'equipment_brakes', fields: [
    { field: 'BRAKE_STATION_LAST_TEST_ID', label: fieldLabels.BRAKE_STATION_LAST_TEST_ID },
    { field: 'BRAKE_BEAM_TYPE_ID', label: fieldLabels.BRAKE_BEAM_TYPE_ID },
    { field: 'BRAKE_LOCATION_ID', label: fieldLabels.BRAKE_LOCATION_ID },
    { field: 'BRAKE_TEST_TYPE_ID', label: fieldLabels.BRAKE_TEST_TYPE_ID },
    { field: 'HANDBRAKE_TYPE_ID', label: fieldLabels.HANDBRAKE_TYPE_ID },
  ] },
  { title: 'equipment_draft_system', fields: [
    { field: 'DRAFT_GEAR_TYPE_ID', label: fieldLabels.DRAFT_GEAR_TYPE_ID },
    { field: 'DRAFT_LOCATION_ID', label: fieldLabels.DRAFT_LOCATION_ID },
    { field: 'COUPLER_TYPE_ID', label: fieldLabels.COUPLER_TYPE_ID },
  ] },
  { title: 'equipment_truck', fields: [
    { field: 'TRUCK_HUNTING_IND', label: fieldLabels.TRUCK_HUNTING_IND },
    { field: 'TRUCK_LOCATION_ID', label: fieldLabels.TRUCK_LOCATION_ID },
  ] },
  { title: 'equipment_axle', fields: [
    { field: 'AXLE_JOURNAL_SIZE_ID', label: fieldLabels.AXLE_JOURNAL_SIZE_ID },
    { field: 'AXLE_LUBE_DT', label: fieldLabels.AXLE_LUBE_DT },
    { field: 'AXLE_LOCATION_ID', label: fieldLabels.AXLE_LOCATION_ID },
  ] },
  { title: 'equipment_wheel', fields: [
    { field: 'WHEEL_DIAMETER_ID', label: fieldLabels.WHEEL_DIAMETER_ID },
    { field: 'WHEEL_CLASS_ID', label: fieldLabels.WHEEL_CLASS_ID },
    { field: 'WHEEL_TYPE_ID', label: fieldLabels.WHEEL_TYPE_ID },
    { field: 'WHEEL_LOCATION_ID', label: fieldLabels.WHEEL_LOCATION_ID },
  ] },
]

const blankEquipment = (screen: EquipmentScreen): Equipment => ({
  OCC_ID: screen.occId,
  TRAIN_SEQ: screen.selectedTrainSeq ?? 0,
  RS_INITIAL_SEQ: screen.selectedRsInitialSeq ?? 0,
  OCC_NO: screen.occNo,
  RS_INITIAL_NO: screen.rollingStocks.find(stock => stock.rsInitialSeq === screen.selectedRsInitialSeq)?.rsInitialNo ?? '',
  CAR_ORIGIN_ID: null,
  STATION_LAST_CERT_CAR_ID: null,
  SILL_TYPE_ID: null,
  BRAKE_STATION_LAST_TEST_ID: null,
  BRAKE_TEST_TYPE_ID: null,
  BRAKE_BEAM_TYPE_ID: null,
  HANDBRAKE_TYPE_ID: null,
  BRAKE_LOCATION_ID: null,
  DRAFT_GEAR_TYPE_ID: null,
  COUPLER_TYPE_ID: null,
  DRAFT_LOCATION_ID: null,
  TRUCK_HUNTING_IND: null,
  TRUCK_LOCATION_ID: null,
  AXLE_JOURNAL_SIZE_ID: null,
  AXLE_LUBE_DT: null,
  AXLE_LOCATION_ID: null,
  WHEEL_TYPE_ID: null,
  WHEEL_DIAMETER_ID: null,
  WHEEL_CLASS_ID: null,
  WHEEL_LOCATION_ID: null,
  LAST_UPDATE_USER: null,
  LAST_UPDATE_DT: null,
})

const optionText = (row: EquipmentLookup, language: 'en' | 'fr', translate: (key: MessageKey) => string) =>
  `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}`

export const EquipmentPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <EquipmentForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const EquipmentForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, language } = useLanguage()
  const outlet = useOutletContext<{ refreshLastUpdate?: () => void } | undefined>()
  const mandatory = useOccurrenceMandatory()
  const refreshMandatory = mandatory?.refresh
  const selection = useTrainSelection()
  const rememberTrain = selection?.selectTrain
  const initialTrainSeq = useRef(selection?.sequence)
  const [model, setModel] = useState<EquipmentScreen | null>(null)
  const [draft, setDraft] = useState<Equipment | null>(null)
  const [original, setOriginal] = useState<Equipment | null>(null)
  const [lookups, setLookups] = useState<EquipmentLookups | null>(null)
  const [lookupsLoading, setLookupsLoading] = useState(true)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [saved, setSaved] = useState(false)
  const [showMandatory, setShowMandatory] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [pending, setPending] = useState<PendingAction | null>(null)
  const mounted = useRef(true)
  const inFlight = useRef(false)
  const requestId = useRef(0)
  const currentModel = useRef<EquipmentScreen | null>(null)

  const apply = useCallback((data: EquipmentScreen) => {
    currentModel.current = data
    setModel(data)
    if (data.selectedTrainSeq !== null) rememberTrain?.(data.selectedTrainSeq)
    const equipment = data.equipment ?? blankEquipment(data)
    setDraft(structuredClone(equipment))
    setOriginal(structuredClone(equipment))
    setSaved(false)
    setError(null)
  }, [rememberTrain])

  const load = useCallback(async (signal: AbortSignal) => {
    const initial = await getEquipmentScreen(userId, occNo, undefined, undefined, signal)
    let data = initial
    const preferredTrain = initialTrainSeq.current
    if (preferredTrain === 0) {
      data = await getEquipmentScreen(userId, occNo, 0, 0, signal)
    } else if (preferredTrain !== null && preferredTrain !== undefined &&
      initial.trains.some(train => train.trainSeq === preferredTrain) &&
      preferredTrain !== initial.selectedTrainSeq) {
      data = await getEquipmentScreen(userId, occNo, preferredTrain, undefined, signal)
    }
    if (!mounted.current || signal.aborted) return
    apply(data)
  }, [apply, occNo, userId])

  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(equipmentErrorKey(reason, 'equipment_load_failed'))
    }).finally(() => {
      if (!controller.signal.aborted) setLoading(false)
    })
    return () => { mounted.current = false; controller.abort() }
  }, [load])

  const loadLookups = useCallback(async (signal: AbortSignal) => {
    try {
      const lists = await getEquipmentLookups(language, signal)
      if (!signal.aborted) {
        setLookups(lists)
      }
    } finally {
      if (!signal.aborted) setLookupsLoading(false)
    }
  }, [language])

  useEffect(() => {
    const controller = new AbortController()
    void loadLookups(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(equipmentErrorKey(reason, 'equipment_load_failed'))
    })
    return () => controller.abort()
  }, [loadLookups])

  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  const dirty = Boolean(model?.canWrite && draft && original && JSON.stringify(draft) !== JSON.stringify(original))
  const disabled = loading || busy

  const runAction = async (action: PendingAction) => {
    const active = currentModel.current
    if (!active) return
    if (action.kind === 'cancel') {
      if (original) setDraft(structuredClone(original))
      setError(null)
      setSaved(false)
      return
    }
    if (inFlight.current) return
    inFlight.current = true
    const currentRequest = ++requestId.current
    setBusy(true)
    setError(null)
    setSaved(false)
    try {
      const data = action.kind === 'refresh'
        ? await getEquipmentScreen(userId, occNo, active.selectedTrainSeq ?? 0, active.selectedRsInitialSeq ?? 0)
        : await getEquipmentScreen(userId, occNo,
          action.kind === 'train' ? action.sequence : active.selectedTrainSeq ?? 0,
          action.kind === 'stock' ? action.sequence : action.kind === 'train' ? action.rsSequence : undefined)
      if (mounted.current && currentRequest === requestId.current) {
        apply(data)
        if (action.kind === 'train' && action.focusField) {
          window.requestAnimationFrame(() => document.getElementById(`equipment-${action.focusField}`)?.focus())
        }
      }
    } catch (reason) {
      if (mounted.current && currentRequest === requestId.current)
        setError(equipmentErrorKey(reason, 'equipment_load_failed'))
    } finally {
      inFlight.current = false
      if (mounted.current && currentRequest === requestId.current) setBusy(false)
    }
  }

  const requestAction = (action: PendingAction) => {
    if (disabled) return
    if (dirty) setPending(action)
    else void runAction(action)
  }

  const checkMandatory = async () => {
    if (!model || disabled || inFlight.current) return
    if (model.canWrite && !await save()) return
    setShowMandatory(true)
    await refreshMandatory?.(model.occId)
  }

  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !draft || disabled || inFlight.current) return false
    inFlight.current = true
    setBusy(true)
    setSaved(false)
    setError(null)
    try {
      const data = await saveEquipmentScreen(userId, occNo, draft)
      if (mounted.current) {
        apply(data)
        setSaved(true)
        outlet?.refreshLastUpdate?.()
        void refreshMandatory?.(data.occId)
      }
      return true
    } catch (reason) {
      if (mounted.current) setError(equipmentErrorKey(reason, 'equipment_save_failed'))
      return false
    } finally {
      inFlight.current = false
      if (mounted.current) setBusy(false)
    }
  }

  useNavigationGuard({ dirty: dirty || busy, save, discard: () => { if (original) setDraft(structuredClone(original)) } })
  useRegisterOccurrenceSave(draft ? () => { void save() } : null, Boolean(draft && model?.canWrite && !disabled))
  useRegisterOccurrenceCancel(draft ? () => requestAction({ kind: 'cancel' }) : null, dirty && !disabled)
  useRegisterOccurrenceRefresh(() => requestAction({ kind: 'refresh' }), Boolean(model && !disabled))
  useRegisterOccurrenceMandatory(model ? () => { void checkMandatory() } : null,
    Boolean(model?.canWrite && !disabled))

  const update = (field: EquipmentFormField, value: string | number | null) => {
    setSaved(false)
    setDraft(current => current ? { ...current, [field]: value } : current)
  }

  const renderField = ({ field, label }: EquipmentFieldDefinition) => {
    const controlId = `equipment-${field}`
    const controlDisabled = disabled || !model?.canWrite || !draft
    if (field === 'AXLE_LUBE_DT') {
      return <TSBField key={field} label={translate(label)} fieldId={`${controlId}-field`}>
        <Input id={controlId} type="date" min="1800-01-01"
          max={model?.occurrenceDate.slice(0, 10)} disabled={controlDisabled}
          value={draft?.AXLE_LUBE_DT?.slice(0, 10) ?? ''}
          onChange={event => update(field, event.target.value || null)} />
      </TSBField>
    }
    if (field === 'TRUCK_HUNTING_IND') {
      return <TSBField key={field} label={translate(label)} fieldId={`${controlId}-field`}>
        <TSBDropdown id={controlId}
          value={draft?.TRUCK_HUNTING_IND ?? null}
          options={[{ ID: 0, Display: translate('btn_no') }, { ID: 1, Display: translate('btn_yes') }]}
          clearable disabled={controlDisabled} placeholder={translate('search_select')}
          onChange={value => update(field, value === null ? null : Number(value))} />
      </TSBField>
    }
    const definition = equipmentLookupFields.find(item => item.field === field)
    const rows = definition && lookups ? lookups[definition.lookup] : []
    const selected = draft?.[field] as number | null | undefined
    const options = (rows ?? []).filter(row => row.status === 0 || row.id === selected)
      .map(row => ({ ID: row.id, Display: optionText(row, language, translate) }))
      .sort((left, right) => left.Display.localeCompare(right.Display, language))
    return <TSBField key={field} label={translate(label)} fieldId={`${controlId}-field`}>
      <TSBDropdown id={controlId} value={selected ?? null} options={options} clearable searchable
        disabled={controlDisabled || !lookups} placeholder={translate('search_select')}
        noResultsLabel={translate('notification_no_matches')}
        onChange={value => update(field, value === null ? null : Number(value))} />
    </TSBField>
  }

  const selectedTrain = model?.trains.find(train => train.trainSeq === model.selectedTrainSeq)
  const noRollingStock = Boolean(selectedTrain && model?.rollingStocks.length === 0)
  const mandatorySummary: ValidationSummaryItem[] = showMandatory
    ? (mandatory?.equipmentMissingItems ?? []).map(item => {
      const field = item.conditionId === 185 ? 'AXLE_LOCATION_ID' : item.conditionId === 186 ? 'WHEEL_LOCATION_ID' : null
      const trainSeq = item.trainSeq, rsSeq = item.rsSeq
      return {
        key: `equipment-mandatory-${item.conditionId}-${item.trainSeq ?? ''}-${item.rs ?? ''}`,
        label: [item.train, item.rs, item.field].filter(Boolean).join(' - '),
        message: item.message || translate('notification_required'),
        href: field ? `#equipment-${field}` : undefined,
        onSelect: field && trainSeq !== undefined && rsSeq !== undefined
          ? () => requestAction({
            kind: 'train', sequence: trainSeq, rsSequence: rsSeq, focusField: field,
          })
          : undefined,
      }
    })
    : []
  return <section className="equipment-page" aria-label={translate('nav_equipment')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('equipment_saved')}</MessageBarBody></MessageBar>}
    {mandatory?.error && showMandatory && <MessageBar intent="warning"><MessageBarBody>
      {translate('track_mandatory_load_failed')}{' '}
      <Button onClick={() => { void refreshMandatory?.(model?.occId) }}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    <ValidationSummaryBanner title={translate('equipment_missing_mandatory')} items={mandatorySummary} intent="warning" />
    {(loading || busy || lookupsLoading) && <Spinner label={translate(busy ? 'equipment_saving' : 'equipment_loading')} />}
    {model && <>
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('equipment_read_only')}</MessageBarBody></MessageBar>}
      <div className="equipment-selection-grid">
        <TSBField label={translate('train_selected')} fieldId="equipment-train-field">
          <TSBDropdown id="equipment-train" value={model.selectedTrainSeq} clearable searchable
            options={model.trains.map(train => ({ ID: train.trainSeq, Display: train.trainNoName }))}
            disabled={disabled || model.trains.length === 0} placeholder={translate('search_select')}
            onChange={value => requestAction({ kind: 'train', sequence: value === null ? 0 : Number(value) })} />
        </TSBField>
        <TSBField label={translate('equipment_rolling_stock')} fieldId="equipment-stock-field">
          <TSBDropdown id="equipment-stock" value={model.selectedRsInitialSeq} clearable searchable
            options={model.rollingStocks.map(stock => ({ ID: stock.rsInitialSeq, Display: stock.rsInitialNo }))}
            disabled={disabled || model.rollingStocks.length === 0} placeholder={translate('search_select')}
            onChange={value => requestAction({ kind: 'stock', sequence: value === null ? 0 : Number(value) })} />
        </TSBField>
      </div>
      {noRollingStock && <MessageBar intent="info"><MessageBarBody>{translate('equipment_no_rolling_stock')}</MessageBarBody></MessageBar>}
      {model.selectedTrainSeq === null && <MessageBar intent="info"><MessageBarBody>{translate('equipment_select_train')}</MessageBarBody></MessageBar>}
      {selectedTrain && model.rollingStocks.length > 0 && model.selectedRsInitialSeq === null &&
        <MessageBar intent="info"><MessageBarBody>{translate('equipment_select_rolling_stock')}</MessageBarBody></MessageBar>}
      {model.selectedRsInitialSeq !== null && draft && sections.map(section =>
        <section className="occurrence-form-section" key={section.title} aria-labelledby={`${section.title}-heading`}>
          <h2 className="section-head" id={`${section.title}-heading`}>{translate(section.title)}</h2>
          <div className="equipment-fields occurrence-form-section-body">{section.fields.map(renderField)}</div>
        </section>)}
    </>}
    <UnsavedChangesDialog open={pending !== null} busy={busy} onCancel={() => setPending(null)}
      onYes={() => { void (async () => { const action = pending; if (action && await save()) { setPending(null); await runAction(action) } })() }}
      onNo={() => { const action = pending; setPending(null); if (original) setDraft(structuredClone(original)); setError(null); if (action) void runAction(action) }} />
  </section>
}
