import type { Configuration, RedirectRequest } from '@azure/msal-browser'

const clientId = import.meta.env.VITE_CLIENT_ID?.trim()
const authority = import.meta.env.VITE_AUTHORITY?.trim()
const redirectUri = import.meta.env.VITE_REDIRECT_URI?.trim()
const configuredScopes = import.meta.env.VITE_AUTH_SCOPES?.split(',')
  .map((scope: string) => scope.trim())
  .filter(Boolean)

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

export const loginRequest: RedirectRequest = {
  scopes:
    configuredScopes && configuredScopes.length > 0
      ? configuredScopes
      : ['User.Read', 'GroupMember.Read.All'],
}

