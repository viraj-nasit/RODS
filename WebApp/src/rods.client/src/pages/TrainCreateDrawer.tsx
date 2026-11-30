import { useEffect, useRef, useState } from 'react'
import { Button, Input, MessageBar, MessageBarBody, Spinner } from '@fluentui/react-components'
import { TSBDrawer, TSBField } from '@tsb/common-components'
import { blankTrain, saveTrainScreen, type TrainScreen } from '../api/train'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useNavigationGuard } from '../hooks/useNavigationGuard'
import { UnsavedChangesDialog } from '../components/UnsavedChangesDialog'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'
import '../components/TSB/DrawerForm.css'

interface TrainCreateDrawerProps {
  userId: string
  occId: number
  occNo: string
  canWrite: boolean
  onSaved: (data: TrainScreen) => void
  onClose: () => void
}

export const TrainCreateDrawer = ({ userId, occId, occNo, canWrite, onSaved, onClose }: TrainCreateDrawerProps) => {
  const { translate } = useLanguage()
  const [name, setName] = useState('')
  const [showValidation, setShowValidation] = useState(false)
  const [error, setError] = useState<MessageKey | null>(null)
  const [busy, setBusy] = useState(false)
  const [pendingClose, setPendingClose] = useState(false)
  const inFlight = useRef(false)
  const mounted = useRef(true)
  const nameInput = useRef<HTMLInputElement>(null)
  const dirty = name.length > 0
  const nameError = !name.trim() ? 'train_name_required' : name.trim().length > 30 ? 'train_name_too_long' : null
  const focusName = () => nameInput.current?.focus()
  useEffect(() => {
    mounted.current = true
    const frame = window.requestAnimationFrame(focusName)
    return () => { mounted.current = false; window.cancelAnimationFrame(frame) }
  }, [])
  const close = () => { if (!inFlight.current) onClose() }
  const requestClose = () => {
    if (inFlight.current) return
    if (dirty) setPendingClose(true)
    else close()
  }
  const save = async (addAnother = false): Promise<boolean> => {
    if (!canWrite || inFlight.current) return false
    setShowValidation(true)
    if (nameError) { focusName(); return false }
    inFlight.current = true; setBusy(true); setError(null)
    try {
      const input = blankTrain(occId, occNo)
      input.train.TRAIN_NO_NAME = name.trim()
      const data = await saveTrainScreen(userId, occNo, input)
      if (mounted.current) {
        onSaved(data)
        setName(''); setShowValidation(false); setPendingClose(false)
        if (addAnother) window.requestAnimationFrame(focusName)
        else onClose()
      }
      return true
    } catch (reason) {
      if (mounted.current) setError(reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'train_save_failed')
      return false
    } finally { inFlight.current = false; if (mounted.current) setBusy(false) }
  }
  useNavigationGuard({ dirty: dirty || busy, save: () => save(), discard: close })
  return <>
    <TSBDrawer title={translate('train_create_title')} isOpen onSave={() => { void save() }} onClose={requestClose} saveDisabled={busy || !canWrite}>
      <form className="occurrence-drawer-form" onSubmit={event => { event.preventDefault(); void save() }}>
        {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}</MessageBarBody></MessageBar>}
        <ValidationSummaryBanner items={showValidation && nameError ? [{ key: 'name', label: translate('train_name'),
          message: translate(nameError), href: '#new-train-name', onSelect: focusName }] : []} />
        <TSBField label={translate('train_name')} fieldId="new-train-name-field"
          validationState={showValidation && nameError ? 'error' : 'none'}
          className={showValidation && nameError ? 'tsb-field-invalid' : undefined}>
          <Input id="new-train-name" ref={nameInput} value={name} maxLength={30} disabled={busy || !canWrite} aria-required
            aria-invalid={Boolean(showValidation && nameError)}
            onChange={(_, data) => { setName(data.value); setError(null) }} />
        </TSBField>
        {busy && <Spinner label={translate('train_saving')} />}
        <div className="occurrence-drawer-actions">
          <Button type="submit" appearance="primary" disabled={busy || !canWrite}>{translate('btn_save_tooltip')}</Button>
          <Button type="button" disabled={busy || !canWrite} onClick={() => { void save(true) }}>{translate('btn_save_add_another')}</Button>
          <Button type="button" disabled={busy} onClick={requestClose}>{translate('lbl_cancel')}</Button>
        </div>
      </form>
    </TSBDrawer>
    <UnsavedChangesDialog open={pendingClose} busy={busy} onYes={() => { void save() }}
      onNo={() => { setPendingClose(false); close() }} onCancel={() => setPendingClose(false)} />
  </>
}
