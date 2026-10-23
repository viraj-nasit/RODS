import { Outlet, useParams } from 'react-router-dom'
import { OccurrenceTools } from '../components/ToolBar/OccurrenceTools'
import { useLanguage } from '../contexts/LanguageContext'
import { OccurrencePageActionsProvider } from '../contexts/OccurrencePageActions'
import '../components/ToolBar/ToolBar.css'

export const OccurrenceLayout = () => {
  const { occNo = '' } = useParams()
  const occurrenceNumber = decodeURIComponent(occNo)
  const { translate } = useLanguage()

  return (
    <OccurrencePageActionsProvider>
      <div className="occurrence-layout">
        <div className="occurrence-page-tools">
          <div className="occurrence-page-tools-heading">
            <div className="occurrence-page-title">
              {translate('lbl_view_occurrence')}
              {occurrenceNumber ? ` - ${occurrenceNumber}` : ''}
            </div>
          </div>
          <div className="occurrence-page-tools-actions">
            <OccurrenceTools />
          </div>
        </div>
        <Outlet />
      </div>
    </OccurrencePageActionsProvider>
  )
}
