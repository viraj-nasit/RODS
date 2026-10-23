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
import { useLanguage } from '../../contexts/LanguageContext'
import { TSBNav, type NavItem } from '../TSB/TSBNav'
import './LeftNav.css'

interface LeftNavProps {
  isOpen: boolean
  isPinned: boolean
  onToggle: (isOpen: boolean) => void
  onTogglePin: () => void
}

const occurrenceItems = [
  { nameKey: 'lbl_nav_occurrence', path: '' },
  { nameKey: 'lbl_nav_track', path: '/track' },
  { nameKey: 'lbl_nav_train', path: '/train' },
  { nameKey: 'lbl_nav_rolling_stock', path: '/rolling-stock' },
  { nameKey: 'lbl_nav_injuries', path: '/injuries' },
  { nameKey: 'lbl_nav_components', path: '/components' },
  { nameKey: 'lbl_nav_environmental', path: '/environmental-conditions' },
  { nameKey: 'lbl_nav_area_evacuation', path: '/area-evacuation' },
  { nameKey: 'lbl_nav_individual_medical', path: '/individual-medical' },
]

export const LeftNav = ({ isOpen, isPinned, onToggle, onTogglePin }: LeftNavProps) => {
  const [isHovered, setIsHovered] = useState(false)
  const [isContentFocused, setIsContentFocused] = useState(false)
  const isVisible = isOpen || (!isPinned && (isHovered || isContentFocused))
  const { user } = useCurrentUser()
  const { translate } = useLanguage()
  const { pathname } = useLocation()
  const navigate = useNavigate()
  const occurrenceId = pathname.match(/^\/occurrence\/([^/]+)(?:\/|$)/i)?.[1]
  const occurrenceBasePath = occurrenceId ? `/occurrence/${occurrenceId}` : null
  const hasReportAccess =
    user?.rodsUserClassString === 'RODS_USERS' ||
    user?.rodsUserClassString === 'RODS_ADMIN'

  const items: NavItem[] = [
    {
      name: translate('lbl_nav_my_occurrences'),
      url: '/',
      key: 'occurrences',
    },
    ...occurrenceItems.map(({ nameKey, path }, index) => ({
      name: translate(nameKey),
      url: occurrenceBasePath ? `${occurrenceBasePath}${path}` : '',
      key: index === 0 ? 'occurrence' : `occurrence-${path.slice(1)}`,
      disabled: !occurrenceBasePath,
      expandable: index === 0,
      showExpandIndicator: index === 0,
    })),
    ...(hasReportAccess
      ? [{ name: translate('lbl_nav_reports'), url: '/reports', key: 'reports' }]
      : []),
    ...(user?.rodsUserClassString === 'RODS_ADMIN'
      ? [{ name: translate('lbl_nav_administration'), url: '/administration', key: 'administration' }]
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
          content={isVisible ? translate('lbl_slide_navigation_in') : translate('lbl_slide_navigation_out')}
          relationship="label"
        >
          <Button
            appearance="subtle"
            aria-controls="primary-navigation"
            aria-expanded={isVisible}
            aria-label={isVisible ? translate('lbl_slide_navigation_in') : translate('lbl_slide_navigation_out')}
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
            content={isPinned ? translate('lbl_unpin_navigation') : translate('lbl_pin_navigation')}
            relationship="label"
          >
            <Button
              appearance="subtle"
              aria-label={isPinned ? translate('lbl_unpin_navigation') : translate('lbl_pin_navigation')}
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
        aria-label={translate('lbl_primary_navigation')}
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
