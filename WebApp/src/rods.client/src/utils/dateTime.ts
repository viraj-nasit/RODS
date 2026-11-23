const MONTH_ABBREVIATIONS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'] as const

export const toLocalDate = (value: string | null | undefined): Date | undefined => {
  if (!value) return undefined
  const [year, month, day] = value.slice(0, 10).split('-').map(Number)
  return year && month && day ? new Date(year, month - 1, day) : undefined
}

export const formatTsbDate = (value?: Date) => value
  ? `${String(value.getDate()).padStart(2, '0')} ${MONTH_ABBREVIATIONS[value.getMonth()]} ${value.getFullYear()}` : ''

export const parseTsbDate = (text: string) => {
  const match = text.trim().match(/^(\d{1,2})\s+([A-Za-z]{3})\s+(\d{4})$/)
  if (!match) return null
  const month = MONTH_ABBREVIATIONS.findIndex(abbr => abbr.toLowerCase() === match[2].toLowerCase())
  if (month < 0) return null
  const day = Number(match[1]), year = Number(match[3])
  const parsed = new Date(year, month, day)
  return parsed.getFullYear() === year && parsed.getMonth() === month && parsed.getDate() === day ? parsed : null
}

// The database stores HHmm as an integer, including midnight (0).
export const parseTime = (value: string): number | null => {
  const match = /^(\d{1,2}):?(\d{2})$/.exec(value.trim())
  if (!match) return null
  const hours = Number(match[1]), minutes = Number(match[2])
  return hours <= 23 && minutes <= 59 ? hours * 100 + minutes : null
}

export const formatTime = (value: number | null) => value === null ? '' :
  `${String(Math.floor(value / 100)).padStart(2, '0')}:${String(value % 100).padStart(2, '0')}`
