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
export type MessageKey = keyof typeof en

const translations: Record<Language, Record<MessageKey, string>> = { en, fr }
const storageKey = 'rods-language'

const readLanguage = (): Language =>
  localStorage.getItem(storageKey) === 'fr' ? 'fr' : 'en'

interface LanguageContextValue {
  language: Language
  setLanguage: (language: Language) => void
  translate: (key: MessageKey) => string
  formatMessage: (key: MessageKey, ...values: Array<string | number>) => string
  text: (value: string | null | undefined) => string
}

const LanguageContext = createContext<LanguageContextValue | null>(null)

export const isMessageKey = (value: string): value is MessageKey =>
  Object.prototype.hasOwnProperty.call(en, value)

export const LanguageProvider = ({ children }: { children: ReactNode }) => {
  const [language, setLanguageState] = useState<Language>(readLanguage)

  useEffect(() => {
    document.documentElement.lang = language
    document.title = translations[language].header_title
  }, [language])

  const value = useMemo<LanguageContextValue>(() => {
    const translate = (key: MessageKey) => translations[language][key] ?? en[key]

    return {
      language,
      setLanguage: (nextLanguage) => {
        localStorage.setItem(storageKey, nextLanguage)
        setLanguageState(nextLanguage)
      },
      translate,
      formatMessage: (key, ...values) =>
        values.reduce<string>(
          (message, item, index) => message.replaceAll(`{${index}}`, String(item)),
          translate(key),
        ),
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
