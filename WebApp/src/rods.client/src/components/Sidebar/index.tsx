import { Button, Tooltip } from '@fluentui/react-components'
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

export const Sidebar = ({ isOpen, onToggle }: SidebarProps) => (
  <aside className={`app-sidebar ${isOpen ? 'is-open' : 'is-collapsed'}`}>
    <div className="sidebar-controls">
      <Tooltip
        content={isOpen ? 'Collapse navigation' : 'Expand navigation'}
        relationship="label"
      >
        <Button
          appearance="subtle"
          aria-controls="primary-navigation"
          aria-expanded={isOpen}
          aria-label={isOpen ? 'Collapse navigation' : 'Expand navigation'}
          icon={<SidebarToggleIcon isOpen={isOpen} />}
          onClick={onToggle}
        />
      </Tooltip>
    </div>

    <nav
      id="primary-navigation"
      className="sidebar-content"
      aria-label="Primary navigation"
      inert={!isOpen}
    >
      <span>Navigation Component Placeholder</span>
    </nav>
  </aside>
)
