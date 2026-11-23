import { RouterProvider, createBrowserRouter } from 'react-router-dom'
import { MainLayout } from './components/Layout'
import { CurrentUserProvider } from './contexts/CurrentUserContext'
import { useLanguage } from './contexts/LanguageContext'
import { AdministrationPage } from './pages/AdministrationPage'
import { MyOccurrencesPage } from './pages/MyOccurrencesPage'
import { OccurrenceLayout } from './pages/OccurrenceLayout'
import { OccurrencePage } from './pages/OccurrencePage'
import { OccurrenceSummaryPage } from './pages/OccurrenceSummaryPage'
import { ReportsPage } from './pages/ReportsPage'
import './App.css'

const ContentPlaceholder = () => {
  const { translate } = useLanguage()

  return (
    <section className="content-placeholder" aria-label={translate('lbl_application_content')}>
      {translate('lbl_content_placeholder')}
    </section>
  )
}

const router = createBrowserRouter([
  {
    element: <MainLayout />,
    children: [
      { path: '/', element: <MyOccurrencesPage /> },
      { path: '/reports', element: <ReportsPage /> },
      { path: '/administration', element: <AdministrationPage /> },
      ...['/occurrence/:occNo', '/Occurrence/:occNo'].map((path) => ({
        path,
        element: <OccurrenceLayout />,
        children: [
          { index: true, element: <OccurrencePage /> },
          { path: 'summary', element: <OccurrenceSummaryPage /> },
        ],
      })),
      { path: '*', element: <ContentPlaceholder /> },
    ],
  },
])

function App() {
  return (
    <CurrentUserProvider>
      <RouterProvider router={router} />
    </CurrentUserProvider>
  )
}

export default App
