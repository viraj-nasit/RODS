import { Fragment, useState } from 'react'
import { Link } from '@fluentui/react-components'
import { ChevronDownRegular, ChevronUpRegular } from '@fluentui/react-icons'

import './TSBNav.css'

export type NavItem = {
  name: string
  url: string
  key: string
  actAs?: string
  expandable?: boolean
  navigateOnClick?: boolean
  alwaysExpanded?: boolean
  subtitle?: string
  subtitleIcon?: React.JSX.Element
  iconBeforeText?: React.JSX.Element
  mandatoryIndicator?: React.JSX.Element
  iconAfterText?: React.JSX.Element
  iconClassName?: string
  children?: NavItem[]
  disabled?: boolean
  showExpandIndicator?: boolean
}

export interface TSBNavProps {
  items: NavItem[]
  selectedKey: string
  onLinkClick?: (
    ev: React.MouseEvent<HTMLAnchorElement>,
    item: NavItem,
  ) => void
  level?: number
  expandedKeys?: Set<string>
  onToggleExpand?: (key: string) => void
}

export const TSBNav: React.FC<TSBNavProps> = ({
  items,
  selectedKey,
  onLinkClick,
  level = 0,
  expandedKeys: expandedKeysProp,
  onToggleExpand: onToggleExpandProp,
}) => {
  const [localExpandedKeys, setLocalExpandedKeys] = useState<Set<string>>(
    new Set(),
  )
  const expandedKeys = expandedKeysProp ?? localExpandedKeys

  const toggleExpanded = (key: string) => {
    if (onToggleExpandProp) {
      onToggleExpandProp(key)
      return
    }

    setLocalExpandedKeys((prev) => {
      const next = new Set(prev)
      if (next.has(key)) {
        next.delete(key)
      } else {
        next.add(key)
      }
      return next
    })
  }

  return (
    <div className={`nav-container${level > 0 ? ' nav-container--nested' : ''}`}>
      {items.map((nav) => {
        const isExpandable = nav.expandable && nav.children && nav.children.length > 0
        const isExpanded = isExpandable && expandedKeys.has(nav.key)
        const showExpandIndicator =
          !nav.navigateOnClick && (nav.showExpandIndicator || isExpandable)

        const linkContent = (
          <div className="nav-items">
            {nav.iconBeforeText && (
              <span className={nav.iconClassName}>{nav.iconBeforeText}</span>
            )}
            {nav.mandatoryIndicator && (
              <span className="nav-mandatory-indicator">{nav.mandatoryIndicator}</span>
            )}
            <span className="nav-item-text">
              <span className="nav-item-name">
                <span>{nav.name}</span>
                {!nav.subtitle && nav.subtitleIcon && (
                  <span className="nav-item-subtitle-icon">{nav.subtitleIcon}</span>
                )}
              </span>
              {nav.subtitle && (
                <span className="nav-item-subtitle">
                  {nav.subtitleIcon && (
                    <span className="nav-item-subtitle-icon">{nav.subtitleIcon}</span>
                  )}
                  <span>{nav.subtitle}</span>
                </span>
              )}
            </span>
            {nav.iconAfterText && (
              <span className={nav.iconClassName}>{nav.iconAfterText}</span>
            )}
            {showExpandIndicator && (
              <span className="nav-expand-icon" aria-hidden="true">
                {isExpanded ? <ChevronUpRegular /> : <ChevronDownRegular />}
              </span>
            )}
          </div>
        )

        const handleClick = (ev: React.MouseEvent<HTMLAnchorElement>) => {
          ev.preventDefault()
          if (nav.disabled) return

          if (isExpandable && !nav.navigateOnClick) {
            toggleExpanded(nav.key)
            return
          }

          if (isExpandable && !isExpanded) toggleExpanded(nav.key)
          onLinkClick?.(ev, nav)
        }

        return (
          <Fragment key={nav.key}>
            {nav.disabled ? (
              <span className="nav-link nav-disabled" aria-disabled="true">
                {linkContent}
              </span>
            ) : isExpandable && nav.navigateOnClick ? (
              <div
                className={`nav-link-row ${nav.key === selectedKey ? 'nav-selected' : ''}`}
              >
                <Link
                  className="nav-link nav-link-row__link"
                  aria-current={nav.key === selectedKey ? 'page' : undefined}
                  href="#"
                  onClick={handleClick}
                >
                  {linkContent}
                </Link>
                <button
                  className="nav-expand-button"
                  type="button"
                  aria-label={nav.name}
                  aria-expanded={Boolean(isExpanded)}
                  onClick={() => toggleExpanded(nav.key)}
                >
                  <span className="nav-expand-icon">
                    {isExpanded ? <ChevronUpRegular /> : <ChevronDownRegular />}
                  </span>
                </button>
              </div>
            ) : (
              <Link
                className={`nav-link ${nav.key === selectedKey ? 'nav-selected' : ''} ${nav.key === 'occurrenceoverview' ? 'nav-overview' : ''}`}
                aria-expanded={isExpandable ? Boolean(isExpanded) : undefined}
                aria-current={nav.key === selectedKey ? 'page' : undefined}
                href="#"
                onClick={handleClick}
              >
                {linkContent}
              </Link>
            )}

            {nav.children?.length &&
              (nav.alwaysExpanded || (isExpandable && isExpanded)) && (
                <TSBNav
                  items={nav.children}
                  selectedKey={selectedKey}
                  onLinkClick={onLinkClick}
                  level={level + 1}
                  expandedKeys={expandedKeys}
                  onToggleExpand={onToggleExpandProp ?? toggleExpanded}
                />
              )}
          </Fragment>
        )
      })}
    </div>
  )
}
