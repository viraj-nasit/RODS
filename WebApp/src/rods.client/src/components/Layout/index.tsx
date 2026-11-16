import { useEffect, useRef, useState } from 'react'
import { Outlet } from 'react-router-dom'
import { SearchProvider } from '../../contexts/SearchContext'
import { FindOccurrence } from '../Search/FindOccurrence'
import { SearchResultsPanel } from '../Search/SearchResultsPanel'
import { Button, Dialog, DialogActions, DialogBody, DialogContent, DialogSurface, DialogTitle } from '@fluentui/react-components'
import { defaultOccurrenceQuery, getOccurrencesPage, type OccurrencePage, type OccurrenceSearchCriteria } from '../../api/occurrenceSearch'
import { useCurrentUser } from '../../contexts/CurrentUserContext'
import { useLanguage, type Language } from '../../contexts/LanguageContext'
import { OccurrencesGrid } from '../OccurrencesGrid'
import { Header } from '../Header'
import { LeftNav } from '../LeftNav'
import './Layout.css'

const desktopLeftNavQuery = '(min-width: 48rem)'

export const MainLayout = () => {
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const { language, translate } = useLanguage()
  const searchInputRef = useRef<HTMLInputElement>(null)
  const closeSearchResults = () => {
    setSearchResults(null)
    requestAnimationFrame(() => searchInputRef.current?.focus())
  }
  const [searchResults, setSearchResults] = useState<{
    criteria: OccurrenceSearchCriteria
    initialResult: { data: OccurrencePage; userId: string; language: Language }
  } | null>(null)
  const searchOccurrences = async (criteria: OccurrenceSearchCriteria, signal: AbortSignal) => {
    if (!user || profileLoading || profileError ||
        (user.rodsUserClassString !== 'RODS_ADMIN' && user.rodsUserClassString !== 'RODS_USERS')) {
      throw new Error('occurrences_no_access')
    }
    const data = await getOccurrencesPage(user.userId, defaultOccurrenceQuery, language, signal, criteria)
    if (!signal.aborted) setSearchResults({ criteria, initialResult: { data, userId: user.userId, language } })
  }
  const [isLeftNavOpen, setIsLeftNavOpen] = useState(() =>
    window.matchMedia(desktopLeftNavQuery).matches,
  )
  const [isLeftNavPinned, setIsLeftNavPinned] = useState(() =>
    window.matchMedia(desktopLeftNavQuery).matches,
  )

  useEffect(() => {
    const mediaQuery = window.matchMedia(desktopLeftNavQuery)
    const handleViewportChange = (event: MediaQueryListEvent) => {
      setIsLeftNavOpen(event.matches)
      setIsLeftNavPinned(event.matches)
    }

    mediaQuery.addEventListener('change', handleViewportChange)
    return () => mediaQuery.removeEventListener('change', handleViewportChange)
  }, [])

  return (
    <SearchProvider>
    <div className={`layout-shell ${isLeftNavPinned && isLeftNavOpen ? 'left-nav-open' : 'left-nav-collapsed'}`}>
      <Header onSearchOccurrences={searchOccurrences} searchInputRef={searchInputRef} />
      <LeftNav
        isOpen={isLeftNavOpen}
        isPinned={isLeftNavPinned}
        onToggle={setIsLeftNavOpen}
        onTogglePin={() => {
          setIsLeftNavPinned(!isLeftNavPinned)
          setIsLeftNavOpen(!isLeftNavPinned)
        }}
      />
      <main id="main-content" className="main-content">
        <Outlet />
      </main>
      <Dialog open={searchResults !== null} onOpenChange={(_event, data) => {
        if (!data.open) closeSearchResults()
      }}>
        <DialogSurface className="occurrences-results-dialog">
          <DialogBody>
            <DialogTitle>{translate('search_title')}</DialogTitle>
            <DialogContent>
              {searchResults && <OccurrencesGrid criteria={searchResults.criteria}
                initialResult={searchResults.initialResult} onOpen={() => setSearchResults(null)} />}
            </DialogContent>
            <DialogActions>
              <Button onClick={closeSearchResults}>{translate('search_close')}</Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </div>
    <SearchResultsPanel />
    <FindOccurrence />
    </SearchProvider>
  )
}
