/* eslint-disable react-refresh/only-export-components */
import {
  InteractionStatus,
  type AccountInfo,
} from '@azure/msal-browser'
import { useIsAuthenticated, useMsal } from '@azure/msal-react'
import {
  createContext,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
// import { loginRequest } from '../auth/authConfig'

export interface AuthenticatedIdentity {
  userId: string
  username: string
  displayName: string
}

interface AuthenticationContextValue {
  identity: AuthenticatedIdentity | null
  isAuthenticated: boolean
  isConfigured: boolean
  isLoading: boolean
  error: string | null
}

const AuthenticationContext = createContext<AuthenticationContextValue | null>(
  null,
)

const getObjectId = (account: AccountInfo) => {
  const objectId = account.idTokenClaims?.oid
  return typeof objectId === 'string' && objectId ? objectId : account.localAccountId
}

const toIdentity = (account: AccountInfo): AuthenticatedIdentity => ({
  userId: getObjectId(account),
  username: account.username,
  displayName: account.name?.trim() || account.username,
})

export const UnconfiguredAuthenticationProvider = ({
  children,
  error = null,
}: {
  children: ReactNode
  error?: string | null
}) => (
  <AuthenticationContext.Provider
    value={{
      identity: null,
      isAuthenticated: false,
      isConfigured: false,
      isLoading: false,
      error,
    }}
  >
    {children}
  </AuthenticationContext.Provider>
)

export const MsalAuthenticationProvider = ({
  children,
}: {
  children: ReactNode
}) => {
  const { accounts, inProgress, instance } = useMsal()
  const isAuthenticated = useIsAuthenticated()
  const [error] = useState<string | null>(null)
  const account = instance.getActiveAccount() ?? accounts[0] ?? null

  useEffect(() => {
    if (
      isAuthenticated ||
      inProgress !== InteractionStatus.None ||
      sessionStorage.getItem('rods-login-requested') === 'true'
    ) {
      return
    }

    // sessionStorage.setItem('rods-login-requested', 'true')
    // instance.loginRedirect(loginRequest).catch((reason: unknown) => {
    //   sessionStorage.removeItem('rods-login-requested')
    //   setError(
    //     reason instanceof Error ? reason.message : 'Unable to start sign-in.',
    //   )
    // })
  }, [inProgress, instance, isAuthenticated])

  useEffect(() => {
    if (isAuthenticated) sessionStorage.removeItem('rods-login-requested')
  }, [isAuthenticated])

  const value = useMemo<AuthenticationContextValue>(
    () => ({
      identity: account ? toIdentity(account) : null,
      isAuthenticated,
      isConfigured: true,
      isLoading: inProgress !== InteractionStatus.None,
      error,
    }),
    [account, error, inProgress, isAuthenticated],
  )

  return (
    <AuthenticationContext.Provider value={value}>
      {children}
    </AuthenticationContext.Provider>
  )
}

export const useAuthentication = () => {
  const context = useContext(AuthenticationContext)
  if (!context) {
    throw new Error(
      'useAuthentication must be used within an authentication provider.',
    )
  }
  return context
}

