/* eslint-disable react-refresh/only-export-components */
import {
  createContext,
  useContext,
  useEffect,
  useState,
  type ReactNode,
} from 'react'
import { getCurrentUser } from '../api/currentUser'
import { useAuthentication } from './AuthenticationContext'

export interface CurrentUser {
  userId: string
  userFullName: string
  username: string
  cassIndividualId: number | null
  rodsUserClass: number | null
  rodsUserClassString: string | null
}

interface CurrentUserContextValue {
  user: CurrentUser | null
  isLoading: boolean
  error: string | null
}

const CurrentUserContext = createContext<CurrentUserContextValue | null>(null)

interface ProfileState {
  userId: string | null
  profile: CurrentUser | null
  isLoading: boolean
  error: string | null
}

export const CurrentUserProvider = ({ children }: { children: ReactNode }) => {
  const { identity } = useAuthentication()
  const [profileState, setProfileState] = useState<ProfileState>({
    userId: null,
    profile: null,
    isLoading: false,
    error: null,
  })

  useEffect(() => {
    if (!identity) return

    const controller = new AbortController()

    queueMicrotask(() => {
      if (controller.signal.aborted) return
      setProfileState({
        userId: identity.userId,
        profile: null,
        isLoading: true,
        error: null,
      })
    })

    getCurrentUser(identity.userId, controller.signal)
      .then((profile) => {
        setProfileState({
          userId: identity.userId,
          profile: {
            userId: profile.UserID || identity.userId,
            userFullName: profile.UserFullName || identity.displayName,
            username: profile.UserWindowsID || identity.username,
            cassIndividualId: profile.CASSIndividualID ?? null,
            rodsUserClass: profile.RODSUserClass ?? null,
            rodsUserClassString: profile.RODSUserClassString ?? null,
          },
          isLoading: false,
          error: null,
        })
      })
      .catch((reason: unknown) => {
        if (reason instanceof DOMException && reason.name === 'AbortError') return
        setProfileState({
          userId: identity.userId,
          profile: null,
          isLoading: false,
          error:
            reason instanceof Error
              ? reason.message
              : 'Unable to load the RODS user profile.',
        })
      })

    return () => controller.abort()
  }, [identity])

  const fallbackUser: CurrentUser | null = identity
    ? {
        userId: identity.userId,
        userFullName: identity.displayName,
        username: identity.username,
        cassIndividualId: null,
        rodsUserClass: null,
        rodsUserClassString: null,
      }
    : null
  const hasCurrentProfile = profileState.userId === identity?.userId
  const user = hasCurrentProfile
    ? profileState.profile ?? fallbackUser
    : fallbackUser
  const isLoading = Boolean(identity) && (!hasCurrentProfile || profileState.isLoading)
  const error = hasCurrentProfile ? profileState.error : null

  return (
    <CurrentUserContext.Provider value={{ user, isLoading, error }}>
      {children}
    </CurrentUserContext.Provider>
  )
}

export const useCurrentUser = () => {
  const context = useContext(CurrentUserContext)
  if (!context) {
    throw new Error('useCurrentUser must be used within CurrentUserProvider.')
  }
  return context
}
