import { useContext, useEffect, useLayoutEffect, useRef } from 'react'
import { NavigationGuardContext } from '../contexts/NavigationGuardState'

export const useNavigationGuard = ({ dirty, save, discard, confirmationMode = 'save' }: {
  dirty: boolean
  save: () => Promise<boolean>
  discard: () => void
  confirmationMode?: 'save' | 'discard'
}) => {
  const context = useContext(NavigationGuardContext)
  const current = useRef({ dirty, save, discard, confirmationMode })
  useLayoutEffect(() => { current.current = { dirty, save, discard, confirmationMode } }, [dirty, save, discard, confirmationMode])
  useEffect(() => {
    if (!context) throw new Error('useNavigationGuard requires NavigationGuardProvider')
    return context.register({
      isDirty: () => current.current.dirty,
      save: () => current.current.save(),
      discard: () => current.current.discard(),
      confirmationMode: current.current.confirmationMode,
    })
  }, [context, dirty, confirmationMode])
}
