import { forwardRef, useState } from 'react'
import { flushSync } from 'react-dom'
import { Input, type InputProps } from '@fluentui/react-components'
import { formatInteger } from '../../utils/numberFormat'

type TSBIntegerInputProps = Omit<InputProps, 'value' | 'defaultValue' | 'onChange' | 'type' | 'inputMode'> & {
  value: string | number | null
  onChange: (value: string) => void
  formatWhileTyping?: boolean
  maxDigits?: number
}

/** Keep the controlled value unformatted; grouping is only a display concern. */
export const TSBIntegerInput = forwardRef<HTMLInputElement, TSBIntegerInputProps>(function TSBIntegerInput(
  { value, onChange, onFocus, onBlur, readOnly, formatWhileTyping = false, maxDigits, ...props }, ref,
) {
  const [focused, setFocused] = useState(false)
  const raw = String(value ?? '')
  return <Input {...props} ref={ref} readOnly={readOnly} inputMode="numeric" value={focused && !formatWhileTyping ? raw : formatInteger(raw)}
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
    onChange={(event, data) => {
      if (maxDigits !== undefined && data.value.replace(/,/g, '').length > maxDigits) return
      if (formatWhileTyping) {
        if (!/^[\d,]*$/.test(data.value)) return
        const input = event.target as HTMLInputElement
        const digitsAfterCaret = data.value.slice(input.selectionStart ?? data.value.length).replace(/,/g, '').length
        const next = data.value.replace(/,/g, '')
        flushSync(() => onChange(next))
        const formatted = formatInteger(next)
        let caret = formatted.length
        for (let remaining = digitsAfterCaret; caret > 0 && remaining > 0; caret--) {
          if (/\d/.test(formatted[caret - 1])) remaining--
        }
        input.setSelectionRange(caret, caret)
        return
      }
      if (/^\d*$/.test(data.value)) onChange(data.value)
      // Accept pasted, correctly grouped values without storing separators.
      else if (/^\d{1,3}(?:,\d{3})+$/.test(data.value)) onChange(data.value.replace(/,/g, ''))
    }} />
})
