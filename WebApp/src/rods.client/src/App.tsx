import { RouterProvider, createBrowserRouter } from 'react-router-dom'
import { MainLayout } from './components/Layout'
import { CurrentUserProvider } from './contexts/CurrentUserContext'
import { useLanguage } from './contexts/LanguageContext'
import { ReportsPage } from './pages/ReportsPage'
import { MyOccurrencesPage } from './pages/MyOccurrencesPage'
import './App.css'

const ContentPlaceholder = () => {
  const { translate } = useLanguage()

  return (
    <section className="content-placeholder" aria-label={translate('content_label')}>
      {translate('content_placeholder')}
    </section>
  )
}

const router = createBrowserRouter([
  {
    element: <MainLayout />,
    children: [
      { path: '/', element: <MyOccurrencesPage /> },
      { path: '/reports', element: <ReportsPage /> },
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
