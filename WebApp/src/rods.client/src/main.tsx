import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { FluentProvider, webLightTheme } from '@fluentui/react-components'
import { PublicClientApplication } from '@azure/msal-browser'
import { MsalProvider } from '@azure/msal-react'
import { msalConfig } from './auth/authConfig'
import {
  MsalAuthenticationProvider,
  UnconfiguredAuthenticationProvider,
} from './contexts/AuthenticationContext'
import { LanguageProvider, formatTranslatedMessage } from './contexts/LanguageContext'
import './index.css'
import './components/TSB/validation.css'
import App from './App.tsx'

const preloadReloadKey = 'rods:preload-reload'
let preloadReloadRequested = false

window.addEventListener('vite:preloadError', (event) => {
  if (preloadReloadRequested) {
    event.preventDefault()
    return
  }

  try {
    // Allow one recovery per entry bundle in this tab, including across reloads.
    if (sessionStorage.getItem(preloadReloadKey) === import.meta.url) return
    sessionStorage.setItem(preloadReloadKey, import.meta.url)
  } catch {
    // Without persistent storage, leave the error visible instead of risking a reload loop.
    return
  }

  preloadReloadRequested = true
  event.preventDefault()
  window.location.reload()
})

const root = createRoot(document.getElementById('root')!)

const app = (
  <StrictMode>
    <FluentProvider theme={webLightTheme}>
      <LanguageProvider>
        <App />
      </LanguageProvider>
    </FluentProvider>
  </StrictMode>
)

const initializeApplication = async () => {
  if (!msalConfig) {
    root.render(
      <LanguageProvider>
        <UnconfiguredAuthenticationProvider>{app}</UnconfiguredAuthenticationProvider>
      </LanguageProvider>,
    )
    return
  }

  try {
    const msalInstance = new PublicClientApplication(msalConfig)
    await msalInstance.initialize()
    const response = await msalInstance.handleRedirectPromise()
    const activeAccount = response?.account ?? msalInstance.getAllAccounts()[0]
    if (activeAccount) msalInstance.setActiveAccount(activeAccount)

    root.render(
      <LanguageProvider>
        <MsalProvider instance={msalInstance}>
          <MsalAuthenticationProvider>{app}</MsalAuthenticationProvider>
        </MsalProvider>
      </LanguageProvider>,
    )
  } catch (reason: unknown) {
    const message = formatTranslatedMessage(
      reason instanceof Error ? reason.message : 'msg_auth_init_failed',
    )
    root.render(
      <LanguageProvider>
        <UnconfiguredAuthenticationProvider error={message}>{app}</UnconfiguredAuthenticationProvider>
      </LanguageProvider>,
    )
  }
}

void initializeApplication()
