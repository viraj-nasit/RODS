import { forwardRef, useState } from 'react'
import { flushSync } from 'react-dom'
import { Input, type InputProps } from '@fluentui/react-components'

type TSBIntegerInputProps = Omit<InputProps, 'value' | 'defaultValue' | 'onChange' | 'type' | 'inputMode'> & {
  value: string | number | null
  onChange: (value: string) => void
}

// Legacy RadNumericTextBox uses en-US grouping, including on French screens.
const displayFormat = new Intl.NumberFormat('en-US', { useGrouping: true, maximumFractionDigits: 0 })
const formatInteger = (value: string) => /^[+-]?\d+$/.test(value) && Number.isSafeInteger(Number(value))
  ? displayFormat.format(Number(value)) : value

/** Keep the controlled value unformatted; grouping is only a display concern. */
export const TSBIntegerInput = forwardRef<HTMLInputElement, TSBIntegerInputProps>(function TSBIntegerInput(
  { value, onChange, onFocus, onBlur, readOnly, ...props }, ref,
) {
  const [focused, setFocused] = useState(false)
  const raw = String(value ?? '')
  return <Input {...props} ref={ref} readOnly={readOnly} inputMode="numeric" value={focused ? raw : formatInteger(raw)}
    onFocus={event => {
      if (!readOnly) {
        // RadNumericTextBox defaults to SelectAll on focus. Select only after
        // the raw text is rendered so replacement does not append to old digits.
        flushSync(() => setFocused(true))
        if (event.target instanceof HTMLInputElement) event.target.select()
      }
      onFocus?.(event)
    }}
    onBlur={event => { setFocused(false); onBlur?.(event) }}
    onChange={(_, data) => {
      if (/^\d*$/.test(data.value)) onChange(data.value)
      // Accept pasted, correctly grouped values without storing separators.
      else if (/^\d{1,3}(?:,\d{3})+$/.test(data.value)) onChange(data.value.replace(/,/g, ''))
    }} />
})
