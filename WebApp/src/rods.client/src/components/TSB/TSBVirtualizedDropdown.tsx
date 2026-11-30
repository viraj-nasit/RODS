import { useMemo, useState } from 'react'
import { Combobox, Option, makeStyles, useMergedRefs, useTimeout } from '@fluentui/react-components'
import { Virtualizer, useStaticVirtualizerMeasure } from '@fluentui/react-components/unstable'
import type { DropdownOption } from '@tsb/common-components'
import { useLanguage } from '../../contexts/LanguageContext'

interface TSBVirtualizedDropdownProps {
  id: string
  value: number | string | null
  options: DropdownOption[]
  onChange: (value: number | string | null) => void
  disabled?: boolean
  invalid?: boolean
  loading?: boolean
}

const itemHeight = 32
const gap = 2
const useStyles = makeStyles({
  listbox: { maxHeight: '250px' },
  option: { height: `${itemHeight}px`, minHeight: `${itemHeight}px`, boxSizing: 'border-box', whiteSpace: 'nowrap' },
})

// The same Fluent Combobox/Option controls as TSBDropdown, using Fluent's
// virtualized combobox pattern to keep the complete list inexpensive to render.
export function TSBVirtualizedDropdown({ id, value, options, onChange, disabled, invalid, loading }: TSBVirtualizedDropdownProps) {
  const { translate, language } = useLanguage()
  const styles = useStyles()
  const [open, setOpen] = useState(false)
  const [text, setText] = useState<string | null>(null)
  const indexed = useMemo(() => options.map(option => ({ option, search: option.Display.toLocaleLowerCase(language) })), [options, language])
  const byId = useMemo(() => new Map(options.map(option => [String(option.ID), option])), [options])
  const selected = value === null ? undefined : byId.get(String(value))
  const query = text?.trim().toLocaleLowerCase(language) ?? ''
  const filtered = useMemo(() => query ? indexed.filter(row => row.search.includes(query)).map(row => row.option) : options, [query, indexed, options])
  const { virtualizerLength, bufferItems, bufferSize, scrollRef, containerSizeRef } = useStaticVirtualizerMeasure({
    defaultItemSize: itemHeight, direction: 'vertical', bufferItems: 11, bufferSize: itemHeight * 10 + 1,
  })
  const listRef = useMergedRefs(scrollRef)
  const [setScrollTimer, clearScrollTimer] = useTimeout()
  const close = () => { clearScrollTimer(); setOpen(false); setText(null) }
  const clear = () => { onChange(null); close() }

  return <Combobox id={id} value={text ?? selected?.Display ?? ''} selectedOptions={selected ? [String(selected.ID)] : []}
    disabled={disabled || loading} clearable open={open && !disabled && !loading} aria-invalid={invalid} aria-busy={loading}
    input={{ autoComplete: 'off' }} style={{ width: '100%' }} placeholder={translate(loading ? 'train_stations_loading' : 'search_select')}
    positioning={{ autoSize: true }} listbox={{ ref: listRef, className: styles.listbox }}
    clearIcon={{ role: 'button', 'aria-hidden': false, 'aria-label': translate('btn_clear'), tabIndex: selected && !disabled && !loading ? 0 : undefined,
      onKeyDown: event => {
        if (event.key === 'Enter' || event.key === ' ') { event.preventDefault(); clear(); document.getElementById(id)?.focus() }
      } }}
    onInput={event => { setText((event.target as HTMLInputElement).value); setOpen(true); setScrollTimer(() => listRef.current?.scrollTo({ top: 0 }), 0) }}
    onOpenChange={(_, data) => {
      clearScrollTimer(); setOpen(data.open)
      if (!data.open) setText(null)
      else setScrollTimer(() => listRef.current?.scrollTo({ top: (itemHeight + gap) * Math.max(0, filtered.findIndex(option => String(option.ID) === String(value))) }), 0)
    }}
    onOptionSelect={(event, data) => {
      if (data.optionValue === undefined) {
        // Typing is a search, not a change to the saved selection.
        if (event.type === 'change' || event.type === 'input') return
        clear()
      } else {
        const option = byId.get(data.optionValue)
        if (option) { onChange(option.ID); close() }
      }
    }}>
    {open && (filtered.length ? <Virtualizer key={query} numItems={filtered.length} virtualizerLength={virtualizerLength}
      bufferItems={bufferItems} bufferSize={bufferSize} itemSize={itemHeight} containerSizeRef={containerSizeRef} gap={gap}>
      {index => { const option = filtered[index]; return <Option key={String(option.ID)} value={String(option.ID)} text={option.Display}
        className={styles.option} aria-posinset={index + 1} aria-setsize={filtered.length}>{option.Display}</Option> }}
    </Virtualizer> : <Option disabled text={translate('notification_no_matches')}>{translate('notification_no_matches')}</Option>)}
  </Combobox>
}
