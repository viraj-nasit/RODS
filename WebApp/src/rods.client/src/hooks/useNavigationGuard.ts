import { useContext, useEffect, useLayoutEffect, useRef } from 'react'
import { NavigationGuardContext } from '../contexts/NavigationGuardState'

export const useNavigationGuard = ({ dirty, save, discard, saveDisabled = false }: {
  dirty: boolean
  save: () => Promise<boolean>
  discard: () => void
  saveDisabled?: boolean
}) => {
  const context = useContext(NavigationGuardContext)
  const current = useRef({ dirty, save, discard, saveDisabled })
  useLayoutEffect(() => { current.current = { dirty, save, discard, saveDisabled } }, [dirty, save, discard, saveDisabled])
  useEffect(() => {
    if (!context) throw new Error('useNavigationGuard requires NavigationGuardProvider')
    return context.register({
      isDirty: () => current.current.dirty,
      save: () => current.current.save(),
      discard: () => current.current.discard(),
      saveDisabled: current.current.saveDisabled,
    })
  }, [context, dirty, saveDisabled])
}
