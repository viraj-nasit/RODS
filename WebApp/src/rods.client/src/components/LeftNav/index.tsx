import { Button, Tooltip } from '@fluentui/react-components'
import {
  PanelLeftContractRegular,
  PanelLeftExpandRegular,
  PinOffRegular,
  PinRegular,
} from '@fluentui/react-icons'
import { useEffect, useMemo, useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { useCurrentUser } from '../../contexts/CurrentUserContext'
import { useLanguage, type MessageKey } from '../../contexts/LanguageContext'
import { TSBNav, type NavItem } from '../TSB/TSBNav'
import './LeftNav.css'

interface LeftNavProps {
  isOpen: boolean
  isPinned: boolean
  onToggle: (isOpen: boolean) => void
  onTogglePin: () => void
}

const findNavItemByPath = (
  items: NavItem[],
  pathname: string,
  ancestors: NavItem[] = [],
): { item: NavItem; ancestors: NavItem[] } | null => {
  for (const item of items) {
    if (item.url && item.url.toLowerCase() === pathname.toLowerCase()) {
      return { item, ancestors }
    }

    if (item.children?.length) {
      const match = findNavItemByPath(item.children, pathname, [...ancestors, item])
      if (match) return match
    }
  }

  return null
}

const occurrenceItems: Array<{ nameKey: MessageKey; path: string }> = [
  { nameKey: 'nav_occurrence', path: '' },
  { nameKey: 'nav_track', path: '/track' },
  { nameKey: 'nav_train', path: '/train' },
  { nameKey: 'nav_rolling_stock', path: '/rolling-stock' },
  { nameKey: 'nav_injuries', path: '/injuries' },
  { nameKey: 'nav_components', path: '/components' },
  { nameKey: 'nav_environmental_conditions', path: '/environmental-conditions' },
  { nameKey: 'nav_area_evacuation', path: '/area-evacuation' },
  { nameKey: 'nav_individual_medical', path: '/individual-medical' },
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
    user?.rodsUserClassString === 'RODS_USERS' || user?.rodsUserClassString === 'RODS_ADMIN'
  const [expandedKeys, setExpandedKeys] = useState<Set<string>>(() => new Set())

  const items: NavItem[] = useMemo(
    () => [
      {
        name: translate('nav_view_my_occurrences'),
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
        ? [{ name: translate('nav_reports'), url: '/reports', key: 'reports' }]
        : []),
      ...(user?.rodsUserClassString === 'RODS_ADMIN'
        ? [{ name: translate('nav_administration'), url: '/administration', key: 'administration' }]
        : []),
    ],
    [hasReportAccess, occurrenceBasePath, translate, user?.rodsUserClassString],
  )

  const selectedKey =
    pathname === '/' ? 'occurrences' : (findNavItemByPath(items, pathname)?.item.key ?? '')

  useEffect(() => {
    const match = findNavItemByPath(items, pathname)
    const keysToExpand =
      match?.ancestors.filter((ancestor) => ancestor.expandable).map((ancestor) => ancestor.key) ??
      []
    if (keysToExpand.length === 0) return

    setExpandedKeys((current) => {
      if (keysToExpand.every((key) => current.has(key))) return current
      const next = new Set(current)
      keysToExpand.forEach((key) => next.add(key))
      return next
    })
  }, [items, pathname])

  const openNavItem = (item: NavItem) => {
    if (item.url) navigate(item.url)
  }

  return (
    <aside
      className={`app-left-nav ${isVisible ? 'is-open' : 'is-collapsed'}`}
      onMouseEnter={() => setIsHovered(true)}
      onMouseLeave={() => setIsHovered(false)}
    >
      <div className="left-nav-controls">
        <Tooltip
          content={isVisible ? translate('nav_slide_in') : translate('nav_slide_out')}
          relationship="label"
        >
          <Button
            appearance="subtle"
            aria-controls="primary-navigation"
            aria-expanded={isVisible}
            aria-label={isVisible ? translate('nav_slide_in') : translate('nav_slide_out')}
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
            content={isPinned ? translate('nav_unpin') : translate('nav_pin')}
            relationship="label"
          >
            <Button
              appearance="subtle"
              aria-label={isPinned ? translate('nav_unpin') : translate('nav_pin')}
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
        aria-label={translate('nav_primary')}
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
          expandedKeys={expandedKeys}
          onToggleExpand={(key) => {
            setExpandedKeys((current) => {
              const next = new Set(current)
              if (next.has(key)) next.delete(key)
              else next.add(key)
              return next
            })
          }}
          onLinkClick={(_event, item) => openNavItem(item)}
        />
      </nav>
    </aside>
  )
}
