import { Text } from '@fluentui/react-components'
import { useAuthentication } from '../../contexts/AuthenticationContext'
import { useCurrentUser } from '../../contexts/CurrentUserContext'
import { useLanguage } from '../../contexts/LanguageContext'

const getInitials = (name: string) =>
  name
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => part.charAt(0).toUpperCase())
    .join('')

const UserGlyph = () => (
  <svg viewBox="0 0 24 24" aria-hidden="true">
    <path d="M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8Zm0 2c-4.42 0-8 2.24-8 5v1h16v-1c0-2.76-3.58-5-8-5Z" />
  </svg>
)

export const UserInfo = () => {
  const authentication = useAuthentication()
  const { user, isLoading, error: profileError } = useCurrentUser()
  const { translate, translateMessage } = useLanguage()
  const displayName = user?.userFullName || authentication.identity?.displayName || ''
  const secondaryText =
    user?.rodsUserClassString ||
    authentication.identity?.username ||
    (authentication.isConfigured
      ? translate('msg_signing_in')
      : translate('msg_auth_not_configured'))
  const error = profileError
    ? translateMessage(profileError)
    : authentication.error
      ? translateMessage(authentication.error)
      : undefined
  const accessibleStatus = error || (isLoading ? translate('msg_loading_profile') : undefined)

  return (
    <div
      className="userinfo"
      aria-label={translate('lbl_user_profile')}
      title={accessibleStatus}
    >
      <span className="userIcon" aria-hidden="true">
        {getInitials(displayName) || <UserGlyph />}
      </span>
      <span className="userinfo-details">
        <Text>{displayName || translate('lbl_user_profile')}</Text>
        <Text>{secondaryText}</Text>
      </span>
    </div>
  )
}

