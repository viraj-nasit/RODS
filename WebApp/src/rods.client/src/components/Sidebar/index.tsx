import { Button, Tooltip } from '@fluentui/react-components'
import { useLanguage } from '../../contexts/LanguageContext'
import './Sidebar.css'

interface SidebarProps {
  isOpen: boolean
  onToggle: () => void
}

const SidebarToggleIcon = ({ isOpen }: { isOpen: boolean }) => (
  <svg viewBox="0 0 24 24" aria-hidden="true">
    <path d="M4 5h16v14H4V5Zm2 2v10h4V7H6Zm6 0v10h6V7h-6Z" />
    <path
      d={
        isOpen
          ? 'm8.8 9.2-2.8 2.8 2.8 2.8 1.4-1.4L8.8 12l1.4-1.4-1.4-1.4Z'
          : 'm7.2 9.2 2.8 2.8-2.8 2.8-1.4-1.4L7.2 12l-1.4-1.4 1.4-1.4Z'
      }
    />
  </svg>
)

export const Sidebar = ({ isOpen, onToggle }: SidebarProps) => {
  const { translate } = useLanguage()
  const toggleLabel = isOpen
    ? translate('lbl_collapse_navigation')
    : translate('lbl_expand_navigation')

  return (
    <aside className={`app-sidebar ${isOpen ? 'is-open' : 'is-collapsed'}`}>
      <div className="sidebar-controls">
        <Tooltip content={toggleLabel} relationship="label">
          <Button
            appearance="subtle"
            aria-controls="primary-navigation"
            aria-expanded={isOpen}
            aria-label={toggleLabel}
            icon={<SidebarToggleIcon isOpen={isOpen} />}
            onClick={onToggle}
          />
        </Tooltip>
      </div>

      <nav
        id="primary-navigation"
        className="sidebar-content"
        aria-label={translate('lbl_primary_navigation')}
        inert={!isOpen}
      >
        <span>{translate('lbl_navigation_placeholder')}</span>
      </nav>
    </aside>
  )
}
