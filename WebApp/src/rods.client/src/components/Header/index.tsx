import { Image, SearchBox, Switch, Tooltip } from '@fluentui/react-components'
import { SearchRegular } from '@fluentui/react-icons'
import { useEffect, useMemo, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { getOccurrenceStatusDates } from '../../api/occurrenceSearch'
import rodsLogo from '../../assets/rods-logo.png'
import { useLanguage } from '../../contexts/LanguageContext'
import { ToolBar } from '../ToolBar'
import { UserInfo } from '../UserInfo'
import './Header.css'

// Match configured hosts exactly; an unknown configuration must not look like production.
const occurrenceEnvironmentSuffix = (() => {
  try {
    const hostname = new URL(import.meta.env.VITE_REDIRECT_URI).hostname.toLowerCase()
    if (
      hostname === 'localhost' ||
      hostname === '127.0.0.1' ||
      hostname === '[::1]' ||
      hostname.includes('-dev.') ||
      hostname.includes('-dev-')
    ) return '-DEV'
    if (hostname.includes('-stg.') || hostname.includes('-stg-')) return '-STG'
    if (hostname.includes('-prd.') || hostname.includes('-prd-')) return ''
    return '-UNKNOWN'
  } catch {
    return '-UNKNOWN'
  }
})()

type OccurrenceStatus = 'open' | 'closed' | 'released'

export const Header = () => {
  const { language, setLanguage, translate } = useLanguage()
  const [searchValue, setSearchValue] = useState('')
  const [occurrenceStatus, setOccurrenceStatus] = useState<OccurrenceStatus>('open')
  const { pathname } = useLocation()
  const occurrenceId = pathname.match(/^\/occurrence\/([^/]+)(?:\/|$)/i)?.[1]
  const occurrenceNumber = occurrenceId ? decodeURIComponent(occurrenceId) : ''

  useEffect(() => {
    const controller = new AbortController()
    queueMicrotask(() => setOccurrenceStatus('open'))
    if (!occurrenceNumber) return () => controller.abort()

    getOccurrenceStatusDates(occurrenceNumber, controller.signal)
      .then((dates) => {
        if (!dates?.closeoutIicDt && !dates?.releaseDt) {
          setOccurrenceStatus('open')
        } else if (dates.closeoutIicDt) {
          setOccurrenceStatus('closed')
        } else {
          setOccurrenceStatus('released')
        }
      })
      .catch((error: unknown) => {
        if ((error as Error).name !== 'AbortError') setOccurrenceStatus('open')
      })

    return () => controller.abort()
  }, [occurrenceNumber])

  const statusTooltip = useMemo(() => {
    if (occurrenceStatus === 'closed') {
      return {
        title: translate('tt_occurrence_status_closed'),
        detail: translate('tt_occurrence_closed'),
      }
    }
    if (occurrenceStatus === 'released') {
      return {
        title: translate('tt_occurrence_status_released'),
        detail: translate('tt_occurrence_released'),
      }
    }
    return {
      title: translate('tt_occurrence_status_open'),
      detail: translate('tt_occurrence_not_released'),
    }
  }, [occurrenceStatus, translate])

  return (
    <header className="header">
      <div className="logo-section">
        <Link to="/" className="logo-home-link" aria-label={translate('lbl_rods_home')}>
          <div className="logo-circle">
            <Image src={rodsLogo} alt={translate('header_logo_alt')} height={40} />
          </div>
        </Link>
        <div>
          <span className="title">{translate('header_title')}</span>
          <span className="version"> v0.0.0</span>
        </div>
      </div>

      <div
        className={`header-occurrence-slot${occurrenceNumber ? '' : ' header-occurrence-slot--hidden'}`}
      >
        {occurrenceNumber ? (
          <div className="occurrence-number-row">
            <Tooltip
              content={(
                <div>
                  <div className="tool-tip-title">{statusTooltip.title}</div>
                  <div className="tool-tip-content">{statusTooltip.detail}</div>
                </div>
              )}
              relationship="description"
              withArrow
            >
              <span
                className={`occurrence-status occurrence-status--${occurrenceStatus}`}
                tabIndex={0}
                aria-label={`${statusTooltip.title} ${statusTooltip.detail}`}
              />
            </Tooltip>
            <span className="occurrence-number">
              {occurrenceNumber}
              {occurrenceEnvironmentSuffix}
            </span>
          </div>
        ) : null}
      </div>

      <div className="tools-section" role="search">
        <SearchBox
          className="search-box"
          aria-label={translate('text-search-placeholder')}
          placeholder={translate('text-search-placeholder')}
          value={searchValue}
          maxLength={20}
          contentBefore={<SearchRegular aria-hidden="true" />}
          dismiss={searchValue ? { 'aria-label': translate('btn_clear') } : undefined}
          onChange={(_event, data) => setSearchValue(data.value)}
          onKeyDown={(event) => {
            if (event.key !== 'Enter') return
            event.preventDefault()
          }}
        />
        <ToolBar />
      </div>

      <div className="profile-section">
        <Switch
          className="language-switch"
          label={{
            children:
              language === 'fr' ? translate('lbl_language_en') : translate('lbl_language_fr'),
          }}
          aria-label={translate('lbl_language')}
          checked={language === 'fr'}
          onChange={(_event, data) => setLanguage(data.checked ? 'fr' : 'en')}
        />
        <UserInfo />
      </div>
    </header>
  )
}
