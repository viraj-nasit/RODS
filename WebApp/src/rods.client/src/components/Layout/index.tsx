import { useEffect, useState } from 'react'
import { Outlet } from 'react-router-dom'
import { SearchProvider } from '../../contexts/SearchContext'
import { FindOccurrence } from '../Search/FindOccurrence'
import { SearchResultsPanel } from '../Search/SearchResultsPanel'
import { Header } from '../Header'
import { Sidebar } from '../Sidebar'
import './Layout.css'

const desktopSidebarQuery = '(min-width: 48rem)'

export const MainLayout = () => {
  const [isSidebarOpen, setIsSidebarOpen] = useState(() =>
    window.matchMedia(desktopSidebarQuery).matches,
  )

  useEffect(() => {
    const mediaQuery = window.matchMedia(desktopSidebarQuery)
    const handleViewportChange = (event: MediaQueryListEvent) => {
      setIsSidebarOpen(event.matches)
    }

    mediaQuery.addEventListener('change', handleViewportChange)
    return () => mediaQuery.removeEventListener('change', handleViewportChange)
  }, [])

  return (
    <SearchProvider>
      <div className={`layout-shell ${isSidebarOpen ? 'sidebar-open' : 'sidebar-collapsed'}`}>
        <Header />
        <Sidebar
          isOpen={isSidebarOpen}
          onToggle={() => setIsSidebarOpen((current) => !current)}
        />
        <main id="main-content" className="main-content">
          <Outlet />
        </main>
      </div>
      <SearchResultsPanel />
      <FindOccurrence />
    </SearchProvider>
  )
}
