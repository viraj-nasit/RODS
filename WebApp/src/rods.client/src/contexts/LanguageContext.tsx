/* eslint-disable react-refresh/only-export-components */
import {
  createContext,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import en from '../resources/en.json'
import fr from '../resources/fr.json'

export type Language = 'en' | 'fr'
export type AppLanguage = Language
export type MessageKey = keyof typeof en

const translations: Record<Language, Record<MessageKey, string>> = { en, fr }
const storageKey = 'rods-language'

export const getLanguage = (): Language =>
  localStorage.getItem(storageKey) === 'fr' ? 'fr' : 'en'

export const isMessageKey = (value: string): value is MessageKey =>
  Object.prototype.hasOwnProperty.call(en, value)

export const translateText = (key: string, language: Language = getLanguage()) => {
  if (!isMessageKey(key)) return key
  return translations[language][key] ?? en[key]
}

export const formatTranslatedMessage = (
  value: string,
  language: Language = getLanguage(),
) => {
  const separator = value.indexOf('|')
  const key = separator === -1 ? value : value.slice(0, separator)
  const detail = separator === -1 ? undefined : value.slice(separator + 1)
  const message = translateText(key, language)
  return detail === undefined ? message : message.replace('{0}', detail)
}

interface LanguageContextValue {
  language: Language
  setLanguage: (language: Language) => void
  translate: (key: MessageKey) => string
  formatMessage: (key: MessageKey, ...values: Array<string | number>) => string
  translateMessage: (value: string) => string
  text: (value: string | null | undefined) => string
}

const LanguageContext = createContext<LanguageContextValue | null>(null)

export const LanguageProvider = ({ children }: { children: ReactNode }) => {
  const [language, setLanguage] = useState<Language>(getLanguage)

  useEffect(() => {
    localStorage.setItem(storageKey, language)
    document.documentElement.lang = language
    document.title = translations[language].header_title
  }, [language])

  const value = useMemo<LanguageContextValue>(() => {
    const translate = (key: MessageKey) => translations[language][key] ?? en[key]

    return {
      language,
      setLanguage,
      translate,
      formatMessage: (key, ...values) =>
        values.reduce<string>(
          (message, item, index) => message.replaceAll(`{${index}}`, String(item)),
          translate(key),
        ),
      translateMessage: (item) => formatTranslatedMessage(item, language),
      text: (item) => {
        if (!item) return ''
        return isMessageKey(item) ? translate(item) : item
      },
    }
  }, [language])

  return <LanguageContext.Provider value={value}>{children}</LanguageContext.Provider>
}

export const useLanguage = () => {
  const context = useContext(LanguageContext)
  if (!context) {
    throw new Error('useLanguage must be used within a LanguageProvider.')
  }
  return context
}
