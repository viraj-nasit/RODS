import { RouterProvider, createBrowserRouter } from 'react-router-dom'
import { MainLayout } from './components/Layout'
import { CurrentUserProvider } from './contexts/CurrentUserContext'
import { useLanguage } from './contexts/LanguageContext'
import { OccurrenceLayout } from './pages/OccurrenceLayout'
import { OccurrencePage } from './pages/OccurrencePage'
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
      {
        path: '/Occurrence/:occNo',
        element: <OccurrenceLayout />,
        children: [{ index: true, element: <OccurrencePage /> }],
      },
      {
        path: '*',
        element: <ContentPlaceholder />,
      },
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
