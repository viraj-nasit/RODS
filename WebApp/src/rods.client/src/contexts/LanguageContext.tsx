/* eslint-disable react-refresh/only-export-components */
import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import en from '../resources/en.json'
import fr from '../resources/fr.json'

export type AppLanguage = 'en' | 'fr'

const translations: Record<AppLanguage, Record<string, string>> = { en, fr }

const storageKey = 'rods-language'

export const getLanguage = (): AppLanguage =>
  localStorage.getItem(storageKey) === 'fr' ? 'fr' : 'en'

export const translateText = (key: string, language: AppLanguage = getLanguage()) =>
  translations[language][key] || key

export const formatTranslatedMessage = (
  value: string,
  language: AppLanguage = getLanguage(),
) => {
  const separator = value.indexOf('|')
  const key = separator === -1 ? value : value.slice(0, separator)
  const detail = separator === -1 ? undefined : value.slice(separator + 1)
  const text = translateText(key, language)
  return detail === undefined ? text : text.replace('{0}', detail)
}

interface LanguageContextValue {
  language: AppLanguage
  setLanguage: (language: AppLanguage) => void
  translate: (key: string) => string
  translateMessage: (value: string) => string
}

const LanguageContext = createContext<LanguageContextValue | null>(null)

const applyLanguage = (language: AppLanguage) => {
  localStorage.setItem(storageKey, language)
  document.documentElement.lang = language
}

export const LanguageProvider = ({ children }: { children: ReactNode }) => {
  const [language, setLanguageState] = useState<AppLanguage>(() => {
    const initialLanguage = getLanguage()
    document.documentElement.lang = initialLanguage
    return initialLanguage
  })

  const setLanguage = useCallback((nextLanguage: AppLanguage) => {
    applyLanguage(nextLanguage)
    setLanguageState(nextLanguage)
  }, [])

  const value = useMemo<LanguageContextValue>(
    () => ({
      language,
      setLanguage,
      translate: (key: string) => translateText(key, language),
      translateMessage: (value: string) => formatTranslatedMessage(value, language),
    }),
    [language, setLanguage],
  )

  return (
    <LanguageContext.Provider value={value}>{children}</LanguageContext.Provider>
  )
}

export const useLanguage = () => {
  const context = useContext(LanguageContext)
  if (!context) {
    throw new Error('useLanguage must be used within a LanguageProvider.')
  }
  return context
}
