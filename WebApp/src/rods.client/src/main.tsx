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
import './index.css'
import App from './App.tsx'

const root = createRoot(document.getElementById('root')!)

const app = (
  <StrictMode>
    <FluentProvider theme={webLightTheme}>
      <App />
    </FluentProvider>
  </StrictMode>
)

const initializeApplication = async () => {
  if (!msalConfig) {
    root.render(
      <UnconfiguredAuthenticationProvider>
        {app}
      </UnconfiguredAuthenticationProvider>,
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
      <MsalProvider instance={msalInstance}>
        <MsalAuthenticationProvider>{app}</MsalAuthenticationProvider>
      </MsalProvider>,
    )
  } catch (reason: unknown) {
    const message =
      reason instanceof Error
        ? reason.message
        : 'Unable to initialize authentication.'
    root.render(
      <UnconfiguredAuthenticationProvider error={message}>
        {app}
      </UnconfiguredAuthenticationProvider>,
    )
  }
}

void initializeApplication()
