import { useState } from 'react'
import { Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle, MessageBar, MessageBarBody, Select } from '@fluentui/react-components'
import type { CauseCode } from '../api/occurrenceOverview'
import { useLanguage, type MessageKey } from '../contexts/LanguageContext'

export const OccurrenceCauseSelector = ({ causes, selected, title, disabled, error, onClose, onSelect }: {
  causes: CauseCode[]
  selected: number | null
  title: string
  disabled: boolean
  error: MessageKey | null
  onClose: () => void
  onSelect: (id: number) => Promise<boolean>
}) => {
  const { translate } = useLanguage()
  const initialThird = causes.find(cause => cause.id === selected)
  const initialSecond = causes.find(cause => cause.id === initialThird?.parentId)
  const initialFirst = causes.find(cause => cause.id === initialSecond?.parentId && cause.parentId === null)
  const [first, setFirst] = useState<number | null>(initialFirst?.id ?? null)
  const [second, setSecond] = useState<number | null>(initialFirst ? initialSecond?.id ?? null : null)
  const [third, setThird] = useState<number | null>(initialFirst ? selected : null)
  const options = (parentId: number | null) => causes.filter(cause => cause.parentId === parentId)
    .sort((a, b) => a.english.localeCompare(b.english, 'en'))
  const select = (level: number, value: number | null, choices: CauseCode[], isDisabled: boolean, update: (id: number | null) => void) =>
    <div className="overview-field">
      <label htmlFor={`cause-level-${level}`}>{translate('overview_cause_level')} {level}</label>
      <Select id={`cause-level-${level}`} value={value?.toString() ?? ''} disabled={disabled || isDisabled}
        onChange={event => update(event.target.value ? Number(event.target.value) : null)}>
        <option value="">{translate('search_select')}</option>
        {choices.map(cause => <option key={cause.id} value={cause.id}>
          {level === 3 ? [cause.code, cause.english].filter(Boolean).join(' - ') : cause.english}
        </option>)}
      </Select>
    </div>

  return <Dialog open onOpenChange={(_event, data) => { if (!data.open && !disabled) onClose() }}>
    <DialogSurface>
      <DialogBody>
        <DialogTitle>{title}</DialogTitle>
        <DialogContent className="overview-cause-selector">
          {error && <MessageBar intent="error"><MessageBarBody>{translate(error)}</MessageBarBody></MessageBar>}
          {select(1, first, options(null), false, id => { setFirst(id); setSecond(null); setThird(null) })}
          {select(2, second, first === null ? [] : options(first), first === null, id => { setSecond(id); setThird(null) })}
          {select(3, third, second === null ? [] : options(second), second === null, setThird)}
        </DialogContent>
        <DialogActions>
          <Button disabled={disabled} onClick={onClose}>{translate('lbl_cancel')}</Button>
          <Button appearance="primary" disabled={disabled || third === null} onClick={() => {
            if (third !== null) void onSelect(third).then(success => { if (success) onClose() })
          }}>{translate('overview_cause_select')}</Button>
        </DialogActions>
      </DialogBody>
    </DialogSurface>
  </Dialog>
}
