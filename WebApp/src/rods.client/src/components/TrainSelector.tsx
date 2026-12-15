import type { ReactNode } from 'react'
import { Button } from '@fluentui/react-components'
import { ChevronLeftRegular, ChevronRightRegular } from '@fluentui/react-icons'
import { TSBDropdown, TSBField } from '@tsb/common-components'
import type { TrainDetails } from '../api/train'
import { useLanguage, type MessageKey } from '../contexts/LanguageContext'
import './TrainSelector.css'

export const TrainSelector = ({ trains, sequence, name, label, disabled, onSelect, actions }: {
  trains: { train: Pick<TrainDetails['train'], 'TRAIN_SEQ' | 'TRAIN_NO_NAME'> }[]; sequence: number | null; name?: string; label?: MessageKey; disabled: boolean;
  onSelect: (sequence: number) => void; actions?: ReactNode
}) => {
  const { translate } = useLanguage()
  const options = trains.map(item => ({ ID: item.train.TRAIN_SEQ,
    Display: item.train.TRAIN_SEQ === sequence && name !== undefined ? name.toUpperCase() : String(item.train.TRAIN_NO_NAME).toUpperCase() }))
  // The shared dropdown sorts by display text with natural number ordering.
  const ordered = [...options].sort((a, b) => a.Display.localeCompare(b.Display, undefined, { numeric: true, sensitivity: 'base' }))
  const index = ordered.findIndex(item => item.ID === sequence)
  const move = (offset: -1 | 1) => { const target = ordered[index + offset]; if (target) onSelect(target.ID) }
  return <div className="train-record-bar">
    <div className="train-record-picker">
      <div className="train-record-selector" ref={element => { element?.querySelector('input')?.setAttribute('autocomplete', 'off') }}>
        <TSBField label={translate(label ?? 'train_selected')} fieldId="train-selector-field">
          <TSBDropdown id="train-selector" value={sequence} options={options} searchable clearable disabled={disabled || !trains.length}
            placeholder={translate('search_select')} onChange={value => {
              const next = value === null ? 0 : Number(value)
              if (next !== (sequence ?? 0)) onSelect(next)
            }} />
        </TSBField>
      </div>
      <div className="train-record-navigation" role="group" aria-label={translate('train_selected')}>
        <Button icon={<ChevronLeftRegular />} disabled={disabled || index <= 0} onClick={() => move(-1)}>{translate('occurrences_previous')}</Button>
        <Button icon={<ChevronRightRegular />} disabled={disabled || !ordered.length || index >= ordered.length - 1} onClick={() => move(1)}>{translate('occurrences_next')}</Button>
      </div>
    </div>
    {actions && <div className="occurrence-section-actions">{actions}</div>}
  </div>
}
