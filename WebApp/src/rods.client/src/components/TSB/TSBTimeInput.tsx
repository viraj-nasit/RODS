import { Input, type InputProps } from '@fluentui/react-components'
import { parseTime, formatTime } from '../../utils/dateTime'

export const TSBTimeInput = ({ value, onChange, onBlur, ...rest }: Omit<InputProps, 'value' | 'onChange'> & {
  value: string
  onChange: (value: string) => void
}) => <Input {...rest} type="text" inputMode="numeric" placeholder="HH:mm" value={value}
  onChange={(_event, data) => onChange(data.value)}
  onBlur={event => {
    const parsed = parseTime(value)
    if (parsed !== null) onChange(formatTime(parsed))
    onBlur?.(event)
  }} />
