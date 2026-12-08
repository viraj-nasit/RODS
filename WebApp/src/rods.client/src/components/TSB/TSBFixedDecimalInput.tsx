import { forwardRef, useRef, useState } from 'react'
import { flushSync } from 'react-dom'
import { Input, type InputProps } from '@fluentui/react-components'

type Props = Omit<InputProps, 'value' | 'defaultValue' | 'onChange' | 'type' | 'inputMode'> & {
  value: string | number | null
  onChange: (value: string) => void
  integerDigits?: number
}

/** Insert a decimal after the integer digits; pad to two places on blur. */
export const TSBFixedDecimalInput = forwardRef<HTMLInputElement, Props>(function TSBFixedDecimalInput(
  { value, onChange, onFocus, onBlur, integerDigits = 3, readOnly, ...props }, ref,
) {
  const selectOnMouseUp = useRef(false)
  const [focused, setFocused] = useState(false)
  const raw = String(value ?? '')
  const display = raw === '' || focused || !Number.isFinite(Number(raw)) ? raw : Number(raw).toFixed(2)
  return <Input {...props} ref={ref} readOnly={readOnly} inputMode="decimal" value={display}
    onMouseDown={event => {
      selectOnMouseUp.current = event.target instanceof HTMLInputElement && event.target !== document.activeElement
      props.onMouseDown?.(event)
    }}
    onMouseUp={event => {
      // The initial click otherwise replaces the focus selection with a caret.
      if (!readOnly && selectOnMouseUp.current && event.target instanceof HTMLInputElement) event.target.select()
      selectOnMouseUp.current = false
      props.onMouseUp?.(event)
    }}
    onFocus={event => {
      if (!readOnly) {
        flushSync(() => setFocused(true))
        if (event.target instanceof HTMLInputElement) event.target.select()
      }
      onFocus?.(event)
    }}
    onBlur={event => {
      setFocused(false)
      if (!readOnly && raw === '.') onChange('')
      else if (!readOnly && (raw.startsWith('.') || raw.endsWith('.'))) onChange(String(Number(raw)))
      onBlur?.(event)
    }}
    onChange={(event, data) => {
      if (new RegExp(`^\\d{${integerDigits + 1},${integerDigits + 2}}$`).test(data.value)) {
        const input = event.target as HTMLInputElement
        const caret = input.selectionStart ?? data.value.length
        const next = `${data.value.slice(0, integerDigits)}.${data.value.slice(integerDigits)}`
        flushSync(() => onChange(next))
        const nextCaret = caret > integerDigits ? caret + 1 : caret
        input.setSelectionRange(nextCaret, nextCaret)
        return
      }
      if (new RegExp(`^\\d{0,${integerDigits}}(?:\\.\\d{0,2})?$`).test(data.value)) onChange(data.value)
    }} />
})
