import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { geometryFields, getGeometryLookups, getGeometryScreen, saveGeometryScreen,
  type GeometryField, type GeometryFieldDefinition, type GeometryLookupName, type GeometryScreen } from '../api/geometry'
import type { TrackLookup } from '../api/track'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceCancel, useRegisterOccurrenceMandatory, useRegisterOccurrenceRefresh, useRegisterOccurrenceSave } from '../contexts/OccurrencePageActions'
import { useOccurrenceMandatory } from '../contexts/OccurrenceMandatoryContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner, { type ValidationSummaryItem } from '../components/ValidationSummaryBanner'
import '../components/TSB/Section.css'
import './GeometryPage.css'

const errorKey = (reason: unknown, fallback: MessageKey): MessageKey =>
  reason instanceof Error && isMessageKey(reason.message) ? reason.message : fallback
const focusControl = (field: GeometryField) => {
  const target = document.getElementById(`geometry-${field}`)
  target?.scrollIntoView({ block: 'center', behavior: 'smooth' })
  const control = target?.matches('input,button,[tabindex]') ? target : target?.querySelector<HTMLElement>('input,button,[tabindex]')
  ;(control as HTMLElement | null)?.focus({ preventScroll: true })
}
// Map the existing mandatory service results to controls; business conditions stay on the server.
const mandatoryFields: Partial<Record<number, GeometryField>> = {
  92: 'CURVATURE_ID', 94: 'TRACK_GRADIENT_ID', 95: 'TRACK_GRADE_PCT', 96: 'CURVATURE_DEGREE',
  97: 'TRACK_GRADIENT_ID', 98: 'TRACK_GRADE_PCT', 187: 'CURVATURE_ID', 201: 'BALLAST_TYPE_ID', 202: 'SUBGRADE_TYPE_ID',
}

export const GeometryPage = () => {
  const { occNo = '' } = useParams()
  const { user, isLoading, error } = useCurrentUser()
  const { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <GeometryForm key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const GeometryForm = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, language } = useLanguage()
  const mandatory = useOccurrenceMandatory()
  const refreshMandatory = mandatory?.refresh
  const [model, setModel] = useState<GeometryScreen | null>(null)
  const [original, setOriginal] = useState<GeometryScreen | null>(null)
  const [lookups, setLookups] = useState<Partial<Record<GeometryLookupName, TrackLookup[]>>>({})
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [saved, setSaved] = useState(false)
  const [showAll, setShowAll] = useState(false)
  const [touched, setTouched] = useState<Partial<Record<GeometryField, boolean>>>({})
  const [pendingAction, setPendingAction] = useState<'cancel' | 'refresh' | null>(null)
  const inFlight = useRef(false)
  const mounted = useRef(true)
  const apply = useCallback((data: GeometryScreen) => {
    setModel(structuredClone(data)); setOriginal(structuredClone(data))
    setTouched({}); setShowAll(false)
    void refreshMandatory?.(data.geometry.OCC_ID)
  }, [refreshMandatory])
  const load = useCallback(async (signal: AbortSignal) => {
    const [data, lists] = await Promise.all([getGeometryScreen(userId, occNo, signal), getGeometryLookups(signal)])
    if (!mounted.current || signal.aborted) return
    apply(data); setLookups(lists)
  }, [apply, userId, occNo])
  useEffect(() => {
    mounted.current = true
    const controller = new AbortController()
    void load(controller.signal).catch(reason => {
      if (!controller.signal.aborted) setError(errorKey(reason, 'geometry_load_failed'))
    }).finally(() => { if (!controller.signal.aborted) setLoading(false) })
    return () => { mounted.current = false; controller.abort() }
  }, [load])
  useEffect(() => {
    if (!saved) return
    const timer = window.setTimeout(() => setSaved(false), 5000)
    return () => window.clearTimeout(timer)
  }, [saved])

  const geometry = model?.geometry
  const disabled = loading || busy || !model?.canWrite || Boolean(model.requiresDatabaseUpdate)
  const dirty = Boolean(model?.canWrite && original && geometry && JSON.stringify(geometry) !== JSON.stringify(original.geometry))
  const validation: Partial<Record<GeometryField, MessageKey>> = {}
  for (const { field, lookup } of geometryFields) {
    const text = String(geometry?.[field] ?? '').trim()
    if (!text) continue
    if (lookup) {
      const selected = lookups[lookup]?.find(row => row.id === Number(text))
      if (!selected || (selected.status !== 0 && original?.geometry[field] !== Number(text))) validation[field] = 'geometry_invalid_lookup'
    } else if (!/^(?:\d+(?:\.\d{1,2})?|\.\d{1,2})$/.test(text) || !Number.isFinite(Number(text)))
      validation[field] = 'geometry_invalid_number'
    else if (Number(text) < 0 || Number(text) > 99) validation[field] = 'geometry_out_of_range'
  }
  const update = (field: GeometryField, value: string | number | null) => {
    setSaved(false); setModel(data => data ? { ...data, geometry: { ...data.geometry, [field]: value,
      ...(field === 'CURVATURE_ID' && value !== 2 ? { CURVATURE_DIR_ID: null } : {}) } } : data)
  }
  const discard = () => { if (original) apply(original); setError(null); setSaved(false) }
  const save = async (): Promise<boolean> => {
    if (!model?.canWrite || !geometry || loading || inFlight.current) return false
    if (model.requiresDatabaseUpdate) { setError('geometry_database_update_required'); return false }
    setShowAll(true)
    const first = geometryFields.find(({ field }) => validation[field])
    if (first) { focusControl(first.field); return false }
    inFlight.current = true; setBusy(true); setError(null); setSaved(false)
    try {
      const data = await saveGeometryScreen(userId, occNo, geometry)
      if (mounted.current) { apply(data); setSaved(true) }
      return true
    } catch (reason) { if (mounted.current) setError(errorKey(reason, 'geometry_save_failed')); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  const refresh = async () => {
    if (inFlight.current) return
    setLoading(true); setError(null); setSaved(false)
    try { await load(new AbortController().signal) }
    catch (reason) { if (mounted.current) setError(errorKey(reason, 'geometry_load_failed')) }
    finally { if (mounted.current) setLoading(false) }
  }
  const requestAction = (action: 'cancel' | 'refresh') => {
    if (busy || loading) return
    if (dirty) setPendingAction(action)
    else if (action === 'refresh') void refresh()
    else discard()
  }
  const checkMandatory = async () => {
    setShowAll(true)
    if (model?.canWrite && dirty && !await save()) return
    await refreshMandatory?.(geometry?.OCC_ID)
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard })
  useRegisterOccurrenceSave(model ? () => { void save() } : null, !disabled)
  useRegisterOccurrenceCancel(model ? () => requestAction('cancel') : null, dirty && !busy && !loading)
  useRegisterOccurrenceRefresh(() => requestAction('refresh'), !busy && !loading)
  useRegisterOccurrenceMandatory(model ? () => { void checkMandatory() } : null, !busy && !loading)

  const fieldError = (field: GeometryField) => showAll || touched[field] ? validation[field] : undefined
  const summary: ValidationSummaryItem[] = geometryFields.flatMap(({ field, label }) => {
    const message = fieldError(field)
    return message ? [{ key: field, label: translate(label), message: translate(message),
      href: `#geometry-${field}`, onSelect: () => focusControl(field) }] : []
  })
  for (const condition of mandatory?.geometryMissingConditions ?? []) {
    const field = mandatoryFields[condition]
    const definition = geometryFields.find(item => item.field === field)
    if (field && definition) summary.push({ key: `mandatory-${condition}`, label: translate(definition.label),
      message: translate('geometry_closeout_required'), href: `#geometry-${field}`, onSelect: () => focusControl(field) })
  }
  const renderField = ({ field, label, lookup }: GeometryFieldDefinition) => {
    const id = `geometry-${field}`
    const selected = geometry?.[field] ?? null
    const message = fieldError(field)
    const options = lookup ? (lookups[lookup] ?? []).filter(row => row.status === 0 || row.id === Number(original?.geometry[field]))
      .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
      .sort((a, b) => a.Display.localeCompare(b.Display, language)) : []
    // The shared dropdown does not expose native input attributes. Apply this
    // browser hint to its input only, keeping lookup search and numeric fields intact.
    return <div key={field}
      ref={lookup ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}
      onBlur={() => {
      setTouched(value => ({ ...value, [field]: true }))
      if (!lookup && /^\d+\.$/.test(String(selected ?? ''))) update(field, String(selected).slice(0, -1))
    }}>
      <TSBField label={translate(label)} fieldId={`${id}-field`} validationState={message ? 'error' : 'none'}
        className={message ? 'tsb-field-invalid' : undefined}>
        {lookup ? <TSBDropdown id={id} value={selected === null ? null : Number(selected)} options={options} searchable
          disabled={disabled || (field === 'CURVATURE_DIR_ID' && Number(geometry?.CURVATURE_ID) !== 2)}
          placeholder={translate('search_select')} noResultsLabel={translate('notification_no_matches')}
          onChange={value => update(field, value === null ? null : Number(value))} /> :
          <Input id={id} value={String(selected ?? '')} disabled={disabled} inputMode="decimal" maxLength={5} aria-invalid={Boolean(message)}
            onChange={(_, data) => { if (/^\d{0,2}(?:\.\d{0,2})?$/.test(data.value)) update(field, data.value) }} />}
      </TSBField>
    </div>
  }
  const column = (start: number, end: number) => <div className="geometry-fields">{geometryFields.slice(start, end).map(renderField)}</div>
  return <section className="geometry-page" aria-label={translate('nav_geometry')} aria-busy={loading || busy}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}{' '}
      <Button onClick={() => requestAction('refresh')} disabled={loading || busy}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {saved && <MessageBar intent="success"><MessageBarBody role="status">{translate('geometry_saved')}</MessageBarBody></MessageBar>}
    {mandatory?.error && <MessageBar intent="warning"><MessageBarBody>{translate('track_mandatory_load_failed')}{' '}
      <Button onClick={() => { void refreshMandatory?.(geometry?.OCC_ID) }}>{translate('search_retry')}</Button>
    </MessageBarBody></MessageBar>}
    {(loading || busy) && <Spinner label={translate(busy ? 'track_saving' : 'track_loading')} />}
    {model && <>
      {model.requiresDatabaseUpdate && <MessageBar intent="warning"><MessageBarBody>{translate('geometry_database_update_required')}</MessageBarBody></MessageBar>}
      {!model.canWrite && <MessageBar intent="info"><MessageBarBody>{translate('track_read_only')}</MessageBarBody></MessageBar>}
      <ValidationSummaryBanner items={summary} />
      <section className="occurrence-form-section" aria-labelledby="geometry-track-title">
        <h2 className="section-head" id="geometry-track-title">{translate('geometry_track')}</h2>
        <div className="geometry-grid occurrence-form-section-body">{column(0, 3)}{column(3, 5)}</div>
      </section>
      <section className="occurrence-form-section" aria-labelledby="geometry-ballast-title">
        <h2 className="section-head" id="geometry-ballast-title">{translate('geometry_ballast')}</h2>
        <div className="geometry-grid occurrence-form-section-body">{column(5, 7)}{column(7, 10)}</div>
      </section>
      <section className="occurrence-form-section" aria-labelledby="geometry-structure-title">
        <h2 className="section-head" id="geometry-structure-title">{translate('geometry_structure')}</h2>
        <div className="geometry-grid occurrence-form-section-body">{column(10, 11)}</div>
      </section>
    </>}
    <UnsavedChangesDialog open={pendingAction !== null} busy={busy} onCancel={() => setPendingAction(null)}
      onYes={() => { void (async () => { const action = pendingAction; if (await save()) {
        setPendingAction(null); if (action === 'refresh') void refresh()
      } })() }}
      onNo={() => { const action = pendingAction; setPendingAction(null); discard(); if (action === 'refresh') void refresh() }} />
  </section>
}
