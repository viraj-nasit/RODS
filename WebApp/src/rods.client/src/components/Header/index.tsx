import { Button, Image, SearchBox, Switch } from '@fluentui/react-components'
import { SearchRegular } from '@fluentui/react-icons'
import { useState, type Ref } from 'react'
import { Link, useMatch } from 'react-router-dom'
import rodsLogo from '../../assets/rods-logo.png'
import { useLanguage } from '../../contexts/LanguageContext'
import { useSearch } from '../../contexts/SearchContext'
import { ToolBar } from '../ToolBar'
import { UserInfo } from '../UserInfo'
import { SearchOccurrencesDialog } from '../SearchOccurrences'
import type { SearchOccurrencesHandler } from '../../api/occurrenceSearch'
import './Header.css'

// Match configured hosts exactly; an unknown configuration must not look like production.
const occurrenceEnvironmentSuffix = (() => {
  try {
    const hostname = new URL(import.meta.env.VITE_REDIRECT_URI).hostname
    switch (hostname) {
      case 'localhost':
      case '127.0.0.1':
      case '[::1]':
        return '-DEV'
      default:
        if (hostname.includes('-dev.')) return '-DEV'
        if (hostname.includes('-stg.')) return '-STG'
        if (hostname.includes('-prd.')) return ''
        return '-UNKNOWN'
    }
  } catch {
    return '-UNKNOWN'
  }
})()

interface HeaderProps {
  onSearchOccurrences: SearchOccurrencesHandler
  searchInputRef: Ref<HTMLInputElement>
}

export const Header = ({ onSearchOccurrences, searchInputRef }: HeaderProps) => {
  const [isSearchOpen, setIsSearchOpen] = useState(false)
  const { language, setLanguage, translate } = useLanguage()
  const [searchValue, setSearchValue] = useState('')
  const { isSearching, search } = useSearch()
  const occurrenceMatch = useMatch('/Occurrence/:occNo')
  const occurrenceNumber = occurrenceMatch?.params.occNo
    ? decodeURIComponent(occurrenceMatch.params.occNo)
    : ''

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
          <span className="occurrence-number">
            {occurrenceNumber}
            {occurrenceEnvironmentSuffix}
          </span>
        ) : null}
      </div>

      <div className="tools-section" role="search">
        <SearchBox
          className="search-box"
          aria-label={translate('text-search-placeholder')}
          placeholder={translate('text-search-placeholder')}
          value={searchValue}
          maxLength={20}
          input={{ ref: searchInputRef }}
          contentBefore={<Button appearance="transparent" icon={<SearchRegular />}
            aria-haspopup="dialog" aria-expanded={isSearchOpen}
            aria-label={translate('search_title')} onClick={() => setIsSearchOpen(true)} />}
          disabled={isSearching}
          dismiss={searchValue ? { 'aria-label': translate('btn_clear') } : undefined}
          onChange={(_event, data) => setSearchValue(data.value)}
          onKeyDown={(event) => {
            if (event.key !== 'Enter') return
            event.preventDefault()
            void search(searchValue)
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
      {isSearchOpen && <SearchOccurrencesDialog open={isSearchOpen} onOpenChange={setIsSearchOpen}
        initialOccurrenceNumber={searchValue} onSearch={onSearchOccurrences} />}
    </header>
  )
}
