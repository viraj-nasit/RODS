import { RouterProvider, createBrowserRouter } from 'react-router-dom'
import { MainLayout } from './components/Layout'
import { CurrentUserProvider } from './contexts/CurrentUserContext'
import { useLanguage, type MessageKey } from './contexts/LanguageContext'
import { AdministrationPage } from './pages/AdministrationPage'
import { MyOccurrencesPage } from './pages/MyOccurrencesPage'
import { OccurrenceLayout } from './pages/OccurrenceLayout'
import { NotificationDetailsPage } from './pages/NotificationDetailsPage'
import { OccurrencePage } from './pages/OccurrencePage'
import { OccurrenceSummaryPage } from './pages/OccurrenceSummaryPage'
import { ReportsPage } from './pages/ReportsPage'
import { TeamRolesPage } from './pages/TeamRolesPage'
import { TrackPage } from './pages/TrackPage'
import { TiePlatePage } from './pages/TiePlatePage'
import { GeometryPage } from './pages/GeometryPage'
import { RailPage } from './pages/RailPage'
import { CrossingVehiclePage } from './pages/CrossingVehiclePage'
import { DgCargoPage } from './pages/DgCargoPage'
import { TrainPage } from './pages/TrainPage'
import { TrainOperationPage } from './pages/TrainOperationPage'
import { TrainSignalsPage } from './pages/TrainSignalsPage'
import { EquipmentPage } from './pages/EquipmentPage'
import { RollingStockSummaryPage } from './pages/RollingStockSummaryPage'
import { CrewWorkloadPage } from './pages/CrewWorkloadPage'
import { CrossingPage } from './pages/CrossingPage'
import { AwdPage } from './pages/AwdPage'
import { ComponentsPage } from './pages/ComponentsPage'
import './App.css'

const ContentPlaceholder = () => {
  const { translate } = useLanguage()

  return (
    <section className="content-placeholder" aria-label={translate('lbl_application_content')}>
      {translate('lbl_content_placeholder')}
    </section>
  )
}

const OccurrenceSectionPlaceholder = ({ title }: { title: MessageKey }) => {
  const { translate } = useLanguage()
  return <section><h1>{translate(title)}</h1><p>{translate('nav_section_unavailable')}</p></section>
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
          { path: 'notification-details', element: <NotificationDetailsPage /> },
          { path: 'team-roles', element: <TeamRolesPage /> },
          { path: 'track', element: <TrackPage /> },
          { path: 'track/rail', element: <RailPage /> },
          { path: 'track/tieplates', element: <TiePlatePage /> },
          { path: 'track/geometry', element: <GeometryPage /> },
          { path: 'train', element: <TrainPage /> },
          { path: 'train/operation', element: <TrainOperationPage /> },
          { path: 'train/signals', element: <TrainSignalsPage /> },
          { path: 'train/crew-workload', element: <CrewWorkloadPage /> },
          { path: 'rolling-stock/equipment', element: <EquipmentPage /> },
          { path: 'rolling-stock/summary', element: <RollingStockSummaryPage /> },
          { path: 'crossing', element: <CrossingPage /> },
          { path: 'crossing/awd', element: <AwdPage /> },
          { path: 'crossing/crossing-vehicle', element: <CrossingVehiclePage /> },
          { path: 'rolling-stock/dg-cargo', element: <DgCargoPage /> },
          { path: 'trespasser', element: <OccurrenceSectionPlaceholder title="nav_trespasser" /> },
          { path: 'components', element: <ComponentsPage /> },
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
