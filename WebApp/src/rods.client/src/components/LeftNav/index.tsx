import { Button, Tooltip } from '@fluentui/react-components'
import {
  PanelLeftContractRegular,
  PanelLeftExpandRegular,
  PinOffRegular,
  PinRegular,
} from '@fluentui/react-icons'
import { useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { useCurrentUser } from '../../contexts/CurrentUserContext'
import { TSBNav, type NavItem } from '../TSB/TSBNav'
import './LeftNav.css'

interface LeftNavProps {
  isOpen: boolean
  isPinned: boolean
  onToggle: (isOpen: boolean) => void
  onTogglePin: () => void
}

const occurrenceItems = [
  { name: 'Occurrence', path: '' },
  { name: 'Track', path: '/track' },
  { name: 'Train', path: '/train' },
  { name: 'Rolling Stock', path: '/rolling-stock' },
  { name: 'Injuries', path: '/injuries' },
  { name: 'Components', path: '/components' },
  { name: 'Environmental Conditions', path: '/environmental-conditions' },
  { name: 'Area Evacuation', path: '/area-evacuation' },
  { name: 'Individual / Medical', path: '/individual-medical' },
]

export const LeftNav = ({ isOpen, isPinned, onToggle, onTogglePin }: LeftNavProps) => {
  const [isHovered, setIsHovered] = useState(false)
  const [isContentFocused, setIsContentFocused] = useState(false)
  const isVisible = isOpen || (!isPinned && (isHovered || isContentFocused))
  const { user } = useCurrentUser()
  const { pathname } = useLocation()
  const navigate = useNavigate()
  const occurrenceId = pathname.match(/^\/occurrence\/([^/]+)(?:\/|$)/i)?.[1]
  const occurrenceBasePath = occurrenceId ? `/occurrence/${occurrenceId}` : null
  const hasReportAccess =
    user?.rodsUserClassString === 'RODS_USERS' ||
    user?.rodsUserClassString === 'RODS_ADMIN'

  const items: NavItem[] = [
    {
      name: 'View my occurrences',
      url: '/',
      key: 'occurrences',
    },
    ...occurrenceItems.map(({ name, path }, index) => ({
      name,
      url: occurrenceBasePath ? `${occurrenceBasePath}${path}` : '',
      key: index === 0 ? 'occurrence' : `occurrence-${path.slice(1)}`,
      disabled: !occurrenceBasePath,
      expandable: index === 0,
      showExpandIndicator: index === 0,
    })),
    ...(hasReportAccess
      ? [{ name: 'Reports', url: '/reports', key: 'reports' }]
      : []),
    ...(user?.rodsUserClassString === 'RODS_ADMIN'
      ? [{ name: 'Administration', url: '/administration', key: 'administration' }]
      : []),
  ]

  const navigableItems = items.filter((item) => !item.disabled && item.url !== '/')
  const selectedItem =
    navigableItems.find(
      (item) => pathname.toLowerCase() === item.url.toLowerCase(),
    ) ??
    navigableItems.find((item) =>
      pathname.toLowerCase().startsWith(`${item.url.toLowerCase()}/`),
    )
  const selectedKey = pathname === '/' ? 'occurrences' : selectedItem?.key ?? ''

  return (
    <aside
      className={`app-left-nav ${isVisible ? 'is-open' : 'is-collapsed'}`}
      onMouseEnter={() => setIsHovered(true)}
      onMouseLeave={() => setIsHovered(false)}
    >
      <div className="left-nav-controls">
        <Tooltip
          content={isVisible ? 'Slide navigation in' : 'Slide navigation out'}
          relationship="label"
        >
          <Button
            appearance="subtle"
            aria-controls="primary-navigation"
            aria-expanded={isVisible}
            aria-label={isVisible ? 'Slide navigation in' : 'Slide navigation out'}
            icon={isVisible ? <PanelLeftContractRegular /> : <PanelLeftExpandRegular />}
            onClick={() => {
              setIsHovered(false)
              setIsContentFocused(false)
              onToggle(!isVisible)
            }}
          />
        </Tooltip>
        {isVisible && (
          <Tooltip
            content={isPinned ? 'Unpin navigation' : 'Pin navigation'}
            relationship="label"
          >
            <Button
              appearance="subtle"
              aria-label={isPinned ? 'Unpin navigation' : 'Pin navigation'}
              aria-pressed={isPinned}
              icon={isPinned ? <PinOffRegular /> : <PinRegular />}
              onClick={onTogglePin}
            />
          </Tooltip>
        )}
      </div>

      <nav
        id="primary-navigation"
        className="left-nav-content"
        aria-label="Primary navigation"
        inert={!isVisible}
        onFocus={() => setIsContentFocused(true)}
        onBlur={(event) => {
          if (!event.currentTarget.contains(event.relatedTarget)) {
            setIsContentFocused(false)
          }
        }}
      >
        <TSBNav
          items={items}
          selectedKey={selectedKey}
          onLinkClick={(_event, item) => navigate(item.url)}
        />
      </nav>
    </aside>
  )
}
