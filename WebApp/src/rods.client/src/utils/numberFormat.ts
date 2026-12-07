// Match Legacy RadNumericTextBox grouping, including on French screens.
const integerDisplay = new Intl.NumberFormat('en-US', { useGrouping: true, maximumFractionDigits: 0 })

export const formatInteger = (value: string): string => /^[+-]?\d+$/.test(value) && Number.isSafeInteger(Number(value))
  ? integerDisplay.format(Number(value)) : value
