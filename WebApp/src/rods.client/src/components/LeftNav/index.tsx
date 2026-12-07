import { Button, Tooltip } from '@fluentui/react-components'
import {
  DocumentFilled,
  PanelLeftContractRegular,
  PanelLeftExpandRegular,
  PinOffRegular,
  PinRegular,
  RoadFilled,
  VehicleSubwayFilled,
  VehicleTruckCubeFilled,
  WarningFilled,
} from '@fluentui/react-icons'
import { useEffect, useMemo, useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { useCurrentUser } from '../../contexts/CurrentUserContext'
import { useLanguage, type MessageKey } from '../../contexts/LanguageContext'
import { useOccurrenceMandatory } from '../../contexts/OccurrenceMandatoryContext'
import { useOccurrenceNavigation } from '../../contexts/OccurrenceNavigationContext'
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

const occurrenceItems: Array<{
  nameKey: MessageKey
  path: string
  key: string
  icon?: React.JSX.Element
  children?: Array<{ nameKey: MessageKey; path: string; key: string }>
  accidentTypes?: number[]
  occurrenceTypes?: number[]
}> = [
  {
    nameKey: 'nav_occurrence',
    path: '',
    key: 'occurrence',
    icon: <DocumentFilled />,
    children: [
      { nameKey: 'nav_summary', path: '/summary', key: 'occurrence-summary' },
      {
        nameKey: 'nav_notification_details',
        path: '/notification-details',
        key: 'occurrence-notification-details',
      },
      { nameKey: 'nav_team_roles', path: '/team-roles', key: 'occurrence-team-roles' },
    ],
  },
  {
    nameKey: 'nav_track',
    path: '/track',
    key: 'occurrence-track',
    icon: <RoadFilled />,
    children: [
      { nameKey: 'nav_rail', path: '/track/rail', key: 'occurrence-track-rail' },
      {
        nameKey: 'nav_tieplates_turnout',
        path: '/track/tieplates',
        key: 'occurrence-track-tieplates',
      },
      { nameKey: 'nav_geometry', path: '/track/geometry', key: 'occurrence-track-geometry' },
    ],
  },
  {
    nameKey: 'nav_train',
    path: '/train',
    key: 'occurrence-train',
    icon: <VehicleSubwayFilled />,
    children: [
      { nameKey: 'nav_operation', path: '/train/operation', key: 'occurrence-train-operation' },
      {
        nameKey: 'nav_crew_workload',
        path: '/train/crew-workload',
        key: 'occurrence-train-crew',
      },
      { nameKey: 'nav_signals', path: '/train/signals', key: 'occurrence-train-signals' },
    ],
  },
  {
    nameKey: 'nav_rolling_stock',
    path: '/rolling-stock',
    key: 'occurrence-rolling-stock',
    icon: <VehicleTruckCubeFilled />,
    children: [
      {
        nameKey: 'nav_equipment',
        path: '/rolling-stock/equipment',
        key: 'occurrence-rolling-stock-equipment',
      },
      {
        nameKey: 'nav_dg_cargo',
        path: '/rolling-stock/dg-cargo',
        key: 'occurrence-rolling-stock-dg-cargo',
      },
      {
        nameKey: 'nav_crashworthiness',
        path: '/rolling-stock/crashworthiness',
        key: 'occurrence-rolling-stock-crashworthiness',
      },
      {
        nameKey: 'nav_rolling_stock_summary',
        path: '/rolling-stock/summary',
        key: 'occurrence-rolling-stock-summary',
      },
    ],
  },
  { nameKey: 'nav_injuries', path: '/injuries', key: 'occurrence-injuries' },
  { nameKey: 'nav_components', path: '/components', key: 'occurrence-components' },
  {
    nameKey: 'nav_environmental_conditions',
    path: '/environmental-conditions',
    key: 'occurrence-environmental-conditions',
  },
  {
    nameKey: 'nav_area_evacuation',
    path: '/area-evacuation',
    key: 'occurrence-area-evacuation',
  },
  {
    nameKey: 'nav_individual_medical',
    path: '/individual-medical',
    key: 'occurrence-individual-medical',
  },
  {
    nameKey: 'nav_crossing',
    path: '/crossing',
    key: 'occurrence-crossing',
    icon: <RoadFilled />,
    occurrenceTypes: [1, 3, 4],
    accidentTypes: [15],
    children: [
      { nameKey: 'nav_awd', path: '/crossing/awd', key: 'occurrence-crossing-awd' },
      { nameKey: 'nav_crossing_vehicle', path: '/crossing/crossing-vehicle', key: 'occurrence-crossing-vehicle' },
    ],
  },
  { nameKey: 'nav_trespasser', path: '/trespasser', key: 'occurrence-trespasser', accidentTypes: [23, 44] },
]

export const LeftNav = ({ isOpen, isPinned, onToggle, onTogglePin }: LeftNavProps) => {
  const [isHovered, setIsHovered] = useState(false)
  const [isContentFocused, setIsContentFocused] = useState(false)
  const isVisible = isOpen || (!isPinned && (isHovered || isContentFocused))
  const { user } = useCurrentUser()
  const { translate } = useLanguage()
  const mandatory = useOccurrenceMandatory()
  const occurrenceNavigation = useOccurrenceNavigation()
  const { pathname } = useLocation()
  const navigate = useNavigate()
  const occurrenceId = pathname.match(/^\/occurrence\/([^/]+)(?:\/|$)/i)?.[1]
  const occurrenceBasePath = occurrenceId ? `/occurrence/${occurrenceId}` : null
  const hasReportAccess =
    user?.rodsUserClassString === 'RODS_USERS' || user?.rodsUserClassString === 'RODS_ADMIN'
  const [expandedKeys, setExpandedKeys] = useState<Set<string>>(
    () =>
      new Set([
        'occurrence',
        'occurrence-track',
        'occurrence-train',
        'occurrence-rolling-stock',
      ]),
  )

  const items: NavItem[] = useMemo(
    () => [
      {
        name: translate('nav_view_my_occurrences'),
        url: '/',
        key: 'occurrences',
      },
      ...(occurrenceBasePath
        ? occurrenceItems.filter(item =>
          (!item.occurrenceTypes || (occurrenceNavigation.occurrenceTypeId != null && item.occurrenceTypes.includes(occurrenceNavigation.occurrenceTypeId))) &&
          (!item.accidentTypes || (occurrenceNavigation.accidentTypeId != null && item.accidentTypes.includes(occurrenceNavigation.accidentTypeId))))
          .map(({ nameKey, path, key, icon, children }) => ({
            name: translate(nameKey),
            url: `${occurrenceBasePath}${path}`,
            key,
            iconBeforeText: icon,
            mandatoryIndicator: key === 'occurrence-train' && mandatory?.trainMissing ? (
              <Tooltip content={translate('train_missing_navigation')} relationship="label">
                <span role="img" aria-label={translate('train_missing_navigation')} className="nav-mandatory-warning">
                  <WarningFilled aria-hidden="true" />
                </span>
              </Tooltip>
            ) : key === 'occurrence-track' && mandatory?.trackMissing ? (
              <Tooltip content={translate('track_missing_navigation')} relationship="label">
                <span role="img" aria-label={translate('track_missing_navigation')} className="nav-mandatory-warning">
                  <WarningFilled aria-hidden="true" />
                </span>
              </Tooltip>
            ) : key === 'occurrence-crossing' && mandatory?.crossingMissing ? (
              <Tooltip content={translate('crossing_missing_navigation')} relationship="label">
                <span role="img" aria-label={translate('crossing_missing_navigation')} className="nav-mandatory-warning"><WarningFilled aria-hidden="true" /></span>
              </Tooltip>
            ) : undefined,
            expandable: Boolean(children),
            navigateOnClick: Boolean(children),
            children: children?.map((child) => ({
              name: translate(child.nameKey),
              url: `${occurrenceBasePath}${child.path}`,
              key: child.key,
              mandatoryIndicator: child.key === 'occurrence-track-tieplates' && mandatory?.tiePlateMissing ? (
                <Tooltip content={translate('tie_missing_navigation')} relationship="label">
                  <span role="img" aria-label={translate('tie_missing_navigation')} className="nav-mandatory-warning">
                    <WarningFilled aria-hidden="true" />
                  </span>
                </Tooltip>
              ) : child.key === 'occurrence-train-crew' && mandatory?.crewMissing ? (
                <Tooltip content={translate('crew_missing_navigation')} relationship="label">
                  <span role="img" aria-label={translate('crew_missing_navigation')} className="nav-mandatory-warning">
                    <WarningFilled aria-hidden="true" />
                  </span>
                </Tooltip>
              ) : child.key === 'occurrence-track-rail' && mandatory?.railMissing ? (
                <Tooltip content={translate('rail_missing_navigation')} relationship="label">
                  <span role="img" aria-label={translate('rail_missing_navigation')} className="nav-mandatory-warning">
                    <WarningFilled aria-hidden="true" />
                  </span>
                </Tooltip>
              ) : child.key === 'occurrence-track-geometry' && mandatory?.geometryMissing ? (
                <Tooltip content={translate('geometry_missing_navigation')} relationship="label">
                  <span role="img" aria-label={translate('geometry_missing_navigation')} className="nav-mandatory-warning">
                    <WarningFilled aria-hidden="true" />
                  </span>
                </Tooltip>
              ) : child.key === 'occurrence-crossing-awd' && mandatory?.awdMissing ? (
                <Tooltip content={translate('awd_missing_navigation')} relationship="label">
                  <span role="img" aria-label={translate('awd_missing_navigation')} className="nav-mandatory-warning"><WarningFilled aria-hidden="true" /></span>
                </Tooltip>
              ) : child.key === 'occurrence-crossing-vehicle' && mandatory?.crossingVehicleMissing ? (
                <Tooltip content={translate('crossing_vehicle_missing_navigation')} relationship="label">
                  <span role="img" aria-label={translate('crossing_vehicle_missing_navigation')} className="nav-mandatory-warning"><WarningFilled aria-hidden="true" /></span>
                </Tooltip>
              ) : undefined,
            })),
          }))
        : []),
      ...(hasReportAccess
        ? [{ name: translate('nav_reports'), url: '/reports', key: 'reports' }]
        : []),
      ...(user?.rodsUserClassString === 'RODS_ADMIN'
        ? [{ name: translate('nav_administration'), url: '/administration', key: 'administration' }]
        : []),
    ],
    [hasReportAccess, mandatory?.trackMissing, mandatory?.tiePlateMissing, mandatory?.geometryMissing, mandatory?.railMissing, mandatory?.trainMissing,
      mandatory?.crossingMissing, mandatory?.awdMissing, mandatory?.crossingVehicleMissing, mandatory?.crewMissing,
      occurrenceBasePath, occurrenceNavigation.accidentTypeId, occurrenceNavigation.occurrenceTypeId, translate, user?.rodsUserClassString],
  )

  const selectedKey =
    pathname === '/' ? 'occurrences' : (findNavItemByPath(items, pathname)?.item.key ?? '')

  useEffect(() => {
    const match = findNavItemByPath(items, pathname)
    const keysToExpand =
      match?.ancestors.filter((ancestor) => ancestor.expandable).map((ancestor) => ancestor.key) ??
      []
    if (keysToExpand.length === 0) return

    let cancelled = false
    queueMicrotask(() => {
      if (cancelled) return
      setExpandedKeys((current) => {
        if (keysToExpand.every((key) => current.has(key))) return current
        const next = new Set(current)
        keysToExpand.forEach((key) => next.add(key))
        return next
      })
    })
    return () => { cancelled = true }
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
        {occurrenceNavigation.error && <div role="alert">
          {translate('occurrences_load_failed')}{' '}
          <Button size="small" onClick={occurrenceNavigation.retry}>{translate('search_retry')}</Button>
        </div>}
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
