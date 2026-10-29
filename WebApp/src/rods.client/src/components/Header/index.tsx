import { Image, SearchBox, Switch } from '@fluentui/react-components'
import { useState } from 'react'
import { Link } from 'react-router-dom'
import rodsLogo from '../../assets/rods-logo.png'
import { useLanguage } from '../../contexts/LanguageContext'
import { UserInfo } from '../UserInfo'
import './Header.css'

export const Header = () => {
  const { language, setLanguage, translate } = useLanguage()
  const [searchValue, setSearchValue] = useState('')

  return (
    <header className="header">
      <div className="logo-section">
        <Link to="/" className="logo-home-link" aria-label={translate('header_home')}>
          <div className="logo-circle">
            <Image src={rodsLogo} alt={translate('header_logo_alt')} height={40} />
          </div>
        </Link>
        <div>
          <span className="title">{translate('header_title')}</span>
          <span className="version"> v0.0.0</span>
        </div>
      </div>

      <div className="tools-section" role="search">
        <SearchBox
          className="search-box"
          aria-label={translate('header_search')}
          placeholder={translate('header_search_placeholder')}
          value={searchValue}
          dismiss={
            searchValue ? { 'aria-label': translate('header_clear_search') } : undefined
          }
          onChange={(_event, data) => setSearchValue(data.value)}
        />
      </div>

      <div className="profile-section">
        <Switch
          className="language-switch"
          label={{
            children:
              language === 'fr' ? translate('header_lang_en') : translate('header_lang_fr'),
          }}
          aria-label={translate('header_language')}
          checked={language === 'fr'}
          onChange={(_event, data) => setLanguage(data.checked ? 'fr' : 'en')}
        />
        <UserInfo />
      </div>
    </header>
  )
}
