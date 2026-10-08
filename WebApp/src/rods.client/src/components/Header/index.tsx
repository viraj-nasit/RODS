import { Image, SearchBox, Switch } from '@fluentui/react-components'
import { useState } from 'react'
import { Link } from 'react-router-dom'
import rodsLogo from '../../assets/rods-logo.png'
import { UserInfo } from '../UserInfo'
import './Header.css'

type Language = 'en' | 'fr'

const getInitialLanguage = (): Language =>
  localStorage.getItem('rods-language') === 'fr' ? 'fr' : 'en'

export const Header = () => {
  const [language, setLanguage] = useState<Language>(getInitialLanguage)
  const [searchValue, setSearchValue] = useState('')

  const selectLanguage = (nextLanguage: Language) => {
    setLanguage(nextLanguage)
    localStorage.setItem('rods-language', nextLanguage)
    document.documentElement.lang = nextLanguage
  }

  return (
    <header className="header">
      <div className="logo-section">
        <Link to="/" className="logo-home-link" aria-label="RODS home">
          <div className="logo-circle">
            <Image src={rodsLogo} alt="RODS" height={40} />
          </div>
        </Link>
        <div>
          <span className="title">RODS</span>
          <span className="version"> v0.0.0</span>
        </div>
      </div>

      <div className="tools-section" role="search">
        <SearchBox
          className="search-box"
          aria-label="Global search"
          placeholder="Search"
          value={searchValue}
          dismiss={searchValue ? { 'aria-label': 'Clear search' } : undefined}
          onChange={(_event, data) => setSearchValue(data.value)}
        />
      </div>

      <div className="profile-section">
        <Switch
          className="language-switch"
          label={{ children: language === 'fr' ? 'EN' : 'FR' }}
          aria-label="Language"
          checked={language === 'fr'}
          onChange={(_event, data) => selectLanguage(data.checked ? 'fr' : 'en')}
        />
        <UserInfo />
      </div>
    </header>
  )
}
