import { useEffect, useRef, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDrawer, TSBDropdown, TSBField } from '@tsb/common-components'
import { waysideFields, type Wayside, type WaysideField } from '../api/trainSignals'
import type { TrackLookup } from '../api/track'
import { TSBIntegerInput } from '../components/TSB/TSBIntegerInput'
import { TSBFixedDecimalInput } from '../components/TSB/TSBFixedDecimalInput'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import '../components/TSB/DrawerForm.css'

export const WaysideEditorDrawer = ({ initial, installationTypes, canWrite, onSave, onClose }: {
  initial: Wayside; installationTypes: TrackLookup[]; canWrite: boolean; onSave: (row: Wayside) => Promise<void>; onClose: () => void
}) => {
  const { translate, language } = useLanguage()
  const [draft, setDraft] = useState(() => structuredClone(initial)), [busy, setBusy] = useState(false)
  const [showAll, setShowAll] = useState(false), [touched, setTouched] = useState<Partial<Record<WaysideField, boolean>>>({})
  const [error, setError] = useState<MessageKey | null>(null), [pendingClose, setPendingClose] = useState(false)
  const mounted = useRef(true), inFlight = useRef(false)
  const dirty = canWrite && JSON.stringify(draft) !== JSON.stringify(initial)
  const focus = (field: WaysideField) => document.getElementById(`wayside-${field}`)?.focus()
  useEffect(() => {
    mounted.current = true; const frame = window.requestAnimationFrame(() => focus('WAYSIDE_INSTALL_TYPE_ID'))
    return () => { mounted.current = false; window.cancelAnimationFrame(frame) }
  }, [])
  const validation: Partial<Record<WaysideField, MessageKey>> = {}
  for (const { field } of waysideFields) {
    const text = String(draft[field] ?? '').trim(), value = Number(text)
    if (!text) { if (field === 'WAYSIDE_INSTALL_TYPE_ID') validation[field] = 'signals_installation_required'; continue }
    if (field === 'WAYSIDE_INSTALL_TYPE_ID') {
      const row = installationTypes.find(row => row.id === value)
      if (!row || (row.status !== 0 && initial[field] !== value)) validation[field] = 'train_invalid_lookup'
    } else if (field === 'WAYSIDE_SIGNAL_MILES') {
      if (!/^\d+(?:\.\d{1,2})?$/.test(text) || !Number.isFinite(value) || value < 0 || value > 999.99) validation[field] = 'signals_mileage_invalid'
    } else if (field === 'WAYSIDE_READINGS') {
      if (!/^\d+$/.test(text) || !Number.isSafeInteger(value) || value < 0 || value > 9999) validation[field] = 'signals_readings_invalid'
    } else if (value !== 0 && value !== 1) validation[field] = 'train_operation_indicator_invalid'
  }
  const close = () => { if (!inFlight.current) onClose() }
  const requestClose = () => { if (inFlight.current) return; if (dirty) setPendingClose(true); else close() }
  const save = async (): Promise<boolean> => {
    if (!canWrite || inFlight.current) return false
    setShowAll(true)
    const first = waysideFields.find(({ field }) => validation[field])
    if (first) { focus(first.field); return false }
    inFlight.current = true; setBusy(true); setError(null)
    try { await onSave(draft); return true }
    catch (reason) { if (mounted.current) setError(reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'signals_save_failed'); return false }
    finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  useNavigationGuard({ dirty: dirty || busy, save, discard: onClose })
  const options = installationTypes.filter(row => row.status === 0 || row.id === initial.WAYSIDE_INSTALL_TYPE_ID)
    .map(row => ({ ID: row.id, Display: `${row.status === 0 ? '' : `${translate('notification_inactive')} `}${language === 'fr' ? row.descFre || row.descEng : row.descEng}` }))
    .sort((a, b) => a.Display.localeCompare(b.Display, language))
  return <>
    <TSBDrawer title={translate(initial.WAYSIDE_EQUIPMENT_SEQ ? 'signals_edit' : 'signals_new')} isOpen onSave={() => { void save() }} onClose={requestClose} saveDisabled={busy || !canWrite}>
      <form className="occurrence-drawer-form" onSubmit={event => { event.preventDefault(); void save() }}>
        {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
        <ValidationSummaryBanner items={waysideFields.flatMap(({ field, label }) => (showAll || touched[field]) && validation[field]
          ? [{ key: field, label: translate(label), message: translate(validation[field]!), href: `#wayside-${field}`, onSelect: () => focus(field) }] : [])} />
        {waysideFields.map(({ field, label }) => {
          const invalid = Boolean((showAll || touched[field]) && validation[field]), value = draft[field], id = `wayside-${field}`
          const indicator = field === 'WAYSIDE_WORK_IND' || field === 'WAYSIDE_LINKED_IND'
          return <div key={field} onBlur={() => {
            setTouched(previous => ({ ...previous, [field]: true }))
            if (field === 'WAYSIDE_SIGNAL_MILES' && /^\d+\.$/.test(String(value ?? ''))) setDraft(row => ({ ...row, [field]: String(value).slice(0, -1) }))
          }} ref={field === 'WAYSIDE_INSTALL_TYPE_ID' || indicator ? element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') } : undefined}>
            <TSBField label={translate(label)} fieldId={`${id}-field`} validationState={invalid ? 'error' : 'none'} className={invalid ? 'tsb-field-invalid' : undefined}>
              {field === 'WAYSIDE_INSTALL_TYPE_ID' || indicator ? <TSBDropdown id={id} value={value === null ? null : Number(value)} options={indicator
                ? [{ ID: 1, Display: translate('btn_yes') }, { ID: 0, Display: translate('btn_no') }] : options}
                clearable searchable={!indicator} disabled={busy || !canWrite} placeholder={translate('search_select')}
                onChange={next => setDraft(row => ({ ...row, [field]: next === null ? null : Number(next) }))} /> :
                field === 'WAYSIDE_READINGS' ? <TSBIntegerInput id={id} value={value} formatWhileTyping maxDigits={4} disabled={busy || !canWrite} aria-invalid={invalid}
                  onChange={next => { setTouched(previous => ({ ...previous, [field]: true })); setDraft(row => ({ ...row, [field]: next })) }} /> :
                <TSBFixedDecimalInput id={id} value={value} disabled={busy || !canWrite} aria-invalid={invalid}
                  onChange={next => setDraft(row => ({ ...row, [field]: next }))} />}
            </TSBField>
          </div>
        })}
        {busy && <Spinner label={translate('signals_saving')} />}
        <div className="occurrence-drawer-actions">
          <Button type="submit" appearance="primary" disabled={busy || !canWrite}>{translate('btn_save_tooltip')}</Button>
          <Button type="button" disabled={busy} onClick={requestClose}>{translate('lbl_cancel')}</Button>
        </div>
      </form>
    </TSBDrawer>
    <UnsavedChangesDialog open={pendingClose} busy={busy} onCancel={() => setPendingClose(false)}
      onYes={() => { void save() }} onNo={() => { setPendingClose(false); close() }} />
  </>
}
