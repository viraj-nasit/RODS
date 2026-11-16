/* eslint-disable react-refresh/only-export-components */
import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import { useNavigate } from 'react-router-dom'
import {
  searchOccurrences,
  type OccurrenceSearchResult,
} from '../api/occurrence'
import { useCurrentUser } from './CurrentUserContext'
import { useLanguage } from './LanguageContext'

interface SearchContextValue {
  results: OccurrenceSearchResult[]
  isResultsOpen: boolean
  isFindOpen: boolean
  isSearching: boolean
  openResults: () => void
  closeResults: () => void
  openFind: () => void
  closeFind: () => void
  search: (criteria: string) => Promise<void>
  openOccurrence: (occNo: string) => void
}

const SearchContext = createContext<SearchContextValue | null>(null)

export const SearchProvider = ({ children }: { children: ReactNode }) => {
  const navigate = useNavigate()
  const { user } = useCurrentUser()
  const { language, translate, translateMessage } = useLanguage()
  const [results, setResults] = useState<OccurrenceSearchResult[]>([])
  const [isResultsOpen, setIsResultsOpen] = useState(false)
  const [isFindOpen, setIsFindOpen] = useState(false)
  const [isSearching, setIsSearching] = useState(false)

  const openOccurrence = useCallback(
    (occNo: string) => {
      setIsResultsOpen(false)
      setIsFindOpen(false)
      navigate(`/Occurrence/${encodeURIComponent(occNo)}`)
    },
    [navigate],
  )

  const search = useCallback(
    async (criteria: string) => {
      const query = criteria.trim().toUpperCase()
      if (!query) {
        window.alert(translate('msg_quick_search_required'))
        return
      }

      setIsSearching(true)
      try {
        const matches = await searchOccurrences(query, user, language)
        setResults(matches)
        if (matches.length === 1) {
          openOccurrence(matches[0].occNo)
        } else if (matches.length > 1) {
          setIsFindOpen(false)
          setIsResultsOpen(true)
        } else {
          setIsResultsOpen(false)
          window.alert(translate('msg_quick_search_no_results').replace('{0}', query))
        }
      } catch (reason: unknown) {
        window.alert(
          translateMessage(
            reason instanceof Error ? reason.message : 'msg_quick_search_failed',
          ),
        )
      } finally {
        setIsSearching(false)
      }
    },
    [language, openOccurrence, translate, translateMessage, user],
  )

  const value = useMemo<SearchContextValue>(
    () => ({
      results,
      isResultsOpen,
      isFindOpen,
      isSearching,
      openResults: () => setIsResultsOpen(true),
      closeResults: () => setIsResultsOpen(false),
      openFind: () => setIsFindOpen(true),
      closeFind: () => setIsFindOpen(false),
      search,
      openOccurrence,
    }),
    [isFindOpen, isResultsOpen, isSearching, openOccurrence, results, search],
  )

  return (
    <SearchContext.Provider value={value}>{children}</SearchContext.Provider>
  )
}

export const useSearch = () => {
  const context = useContext(SearchContext)
  if (!context) {
    throw new Error('useSearch must be used within SearchProvider.')
  }
  return context
}
