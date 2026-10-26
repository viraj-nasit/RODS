import type { Configuration } from '@azure/msal-browser'

const clientId = import.meta.env.VITE_CLIENT_ID?.trim()
const authority = import.meta.env.VITE_AUTHORITY?.trim()
const redirectUri = import.meta.env.VITE_REDIRECT_URI?.trim()

export const isAuthenticationConfigured = Boolean(
  clientId && authority && redirectUri,
)

export const msalConfig: Configuration | null = isAuthenticationConfigured
  ? {
      auth: {
        clientId,
        authority,
        redirectUri,
      },
      cache: {
        cacheLocation: 'sessionStorage',
      },
    }
  : null
