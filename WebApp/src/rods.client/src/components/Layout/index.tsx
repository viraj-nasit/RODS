import { useEffect, useState } from 'react'
import { Outlet } from 'react-router-dom'
import { SearchProvider } from '../../contexts/SearchContext'
import { NavigationGuardProvider } from '../../contexts/NavigationGuardContext'
import { OccurrenceMandatoryProvider } from '../../contexts/OccurrenceMandatoryContext'
import { OccurrenceNavigationProvider } from '../../contexts/OccurrenceNavigationContext'
import { FindOccurrence } from '../Search/FindOccurrence'
import { Header } from '../Header'
import { LeftNav } from '../LeftNav'
import './Layout.css'

const desktopLeftNavQuery = '(min-width: 48rem)'

export const MainLayout = () => {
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
    <NavigationGuardProvider><SearchProvider><OccurrenceMandatoryProvider><OccurrenceNavigationProvider>
      <div className={`layout-shell ${isLeftNavPinned && isLeftNavOpen ? 'left-nav-open' : 'left-nav-collapsed'}`}>
        <Header />
        <LeftNav
          isOpen={isLeftNavOpen}
          isPinned={isLeftNavPinned}
          onToggle={setIsLeftNavOpen}
          onTogglePin={() => {
            setIsLeftNavPinned(!isLeftNavPinned)
            setIsLeftNavOpen(!isLeftNavPinned)
          }}
        />
        <main id="main-content" className="main-content"><Outlet /></main>
      </div>
      <FindOccurrence />
    </OccurrenceNavigationProvider></OccurrenceMandatoryProvider></SearchProvider></NavigationGuardProvider>
  )
}
