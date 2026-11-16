import { Toolbar, ToolbarButton, ToolbarDivider, Tooltip } from '@fluentui/react-components'
import { DocumentRegular, SearchRegular } from '@fluentui/react-icons'
import { useLanguage } from '../../contexts/LanguageContext'
import { useSearch } from '../../contexts/SearchContext'
import './ToolBar.css'

export const ToolBar = () => {
  const { language, translate } = useLanguage()
  const { openFind, openResults, isFindOpen } = useSearch()
  const advancedSearchUrl =
    (language === 'fr'
      ? import.meta.env.VITE_POWER_BI_ADVANCED_SEARCH_URL_FR
      : import.meta.env.VITE_POWER_BI_ADVANCED_SEARCH_URL_EN
    )?.trim() ||
    import.meta.env.VITE_ADVANCED_SEARCH_URL?.trim() ||
    ''

  return (
    <Toolbar className="app-toolbar" aria-label={translate('text_toolbar')}>
      <ToolbarDivider />
      <Tooltip content={translate('btn_viewresults_tooltip')} relationship="label">
        <ToolbarButton
          className="toolbar-action-btn"
          appearance="subtle"
          icon={<DocumentRegular />}
          aria-label={translate('btn_viewresults_tooltip')}
          onClick={openResults}
        />
      </Tooltip>
      <ToolbarDivider />
      <Tooltip content={translate('btn_search_tooltip')} relationship="label">
        <ToolbarButton
          className="toolbar-action-btn"
          appearance="subtle"
          icon={<SearchRegular />}
          aria-label={translate('btn_search_tooltip')}
          aria-haspopup="dialog"
          aria-expanded={isFindOpen}
          onClick={openFind}
        />
      </Tooltip>
      <ToolbarDivider />
      <Tooltip content={translate('btn_searchadvanced_tooltip')} relationship="label">
        <ToolbarButton
          className="toolbar-action-btn"
          appearance="subtle"
          icon={
            <span className="toolbar-advanced-search-icon" aria-hidden="true">
              <SearchRegular />
            </span>
          }
          aria-label={translate('btn_searchadvanced_tooltip')}
          disabled={!advancedSearchUrl}
          onClick={() => {
            if (advancedSearchUrl) {
              window.open(advancedSearchUrl, '_blank', 'noopener,noreferrer')
            }
          }}
        />
      </Tooltip>
    </Toolbar>
  )
}
