/* eslint-disable react-refresh/only-export-components */
import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from 'react'
import {
  defaultOccurrenceQuery, getOccurrencesPage,
  type OccurrencePage, type OccurrenceSearchCriteria, type SearchOccurrencesHandler,
} from '../api/occurrenceSearch'
import { useCurrentUser } from './CurrentUserContext'
import { useLanguage, type Language } from './LanguageContext'

interface SearchResults {
  criteria: OccurrenceSearchCriteria
  initialResult: { data: OccurrencePage; userId: string; language: Language }
}

interface SearchContextValue {
  occurrenceNumber: string
  setOccurrenceNumber: (value: string) => void
  isFindOpen: boolean
  searchResults: SearchResults | null
  openFind: () => void
  closeFind: () => void
  openResults: () => void
  clearResults: () => void
  search: SearchOccurrencesHandler
}

const SearchContext = createContext<SearchContextValue | null>(null)

export const SearchProvider = ({ children }: { children: ReactNode }) => {
  const { user, isLoading, error } = useCurrentUser()
  const { language } = useLanguage()
  const [isFindOpen, setIsFindOpen] = useState(false)
  const [occurrenceNumber, setOccurrenceNumber] = useState('')
  const [searchResults, setSearchResults] = useState<SearchResults | null>(null)
  const search = useCallback<SearchOccurrencesHandler>(async (criteria, signal) => {
    if (!user || isLoading || error ||
        (user.rodsUserClassString !== 'RODS_ADMIN' && user.rodsUserClassString !== 'RODS_USERS')) {
      throw new Error('occurrences_no_access')
    }
    setSearchResults(null)
    const data = await getOccurrencesPage(user.userId, defaultOccurrenceQuery, language, signal, criteria)
    if (!signal.aborted) {
      setSearchResults({ criteria, initialResult: { data, userId: user.userId, language } })
    }
  }, [error, isLoading, language, user])

  const value = useMemo<SearchContextValue>(() => ({
    occurrenceNumber,
    setOccurrenceNumber,
    isFindOpen,
    searchResults,
    openFind: () => setIsFindOpen(true),
    closeFind: () => {
      setIsFindOpen(false)
      setOccurrenceNumber('')
      setSearchResults(null)
    },
    openResults: () => setIsFindOpen(true),
    clearResults: () => { setSearchResults(null); setOccurrenceNumber('') },
    search,
  }), [isFindOpen, occurrenceNumber, search, searchResults])

  return <SearchContext.Provider value={value}>{children}</SearchContext.Provider>
}

export const useSearch = () => {
  const context = useContext(SearchContext)
  if (!context) throw new Error('useSearch must be used within SearchProvider.')
  return context
}
