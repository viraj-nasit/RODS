import { useContext, useEffect, useLayoutEffect, useRef } from 'react'
import { NavigationGuardContext } from '../contexts/NavigationGuardState'

export const useNavigationGuard = ({ dirty, save, discard }: {
  dirty: boolean
  save: () => Promise<boolean>
  discard: () => void
}) => {
  const context = useContext(NavigationGuardContext)
  const current = useRef({ dirty, save, discard })
  useLayoutEffect(() => { current.current = { dirty, save, discard } }, [dirty, save, discard])
  useEffect(() => {
    if (!context) throw new Error('useNavigationGuard requires NavigationGuardProvider')
    return context.register({
      isDirty: () => current.current.dirty,
      save: () => current.current.save(),
      discard: () => current.current.discard(),
    })
  }, [context, dirty])
}
