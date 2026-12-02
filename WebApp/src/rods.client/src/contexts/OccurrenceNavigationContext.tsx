/* eslint-disable react-refresh/only-export-components */
import { createContext, useCallback, useContext, useEffect, useMemo, useRef, useState, type ReactNode } from 'react'
import { useLocation } from 'react-router-dom'
import { openOccurrenceOverview } from '../api/occurrenceSearch'
import { useCurrentUser } from './CurrentUserContext'

interface OccurrenceNavigationValue {
  occurrenceTypeId: number | null
  accidentTypeId: number | null
  error: boolean
  retry: () => void
  updateSavedType: (occNo: string, accidentTypeId: number | null, occurrenceTypeId: number | null) => void
  previewType: (accidentTypeId: number | null, occurrenceTypeId: number | null) => void
  clearPreview: () => void
}

const OccurrenceNavigationContext = createContext<OccurrenceNavigationValue | null>(null)

export const OccurrenceNavigationProvider = ({ children }: { children: ReactNode }) => {
  const { pathname } = useLocation()
  const { user, isLoading, error: profileError } = useCurrentUser()
  const encoded = pathname.match(/^\/occurrence\/([^/]+)(?:\/|$)/i)?.[1]
  const occNo = encoded ? decodeURIComponent(encoded) : ''
  const userId = user?.userId ?? ''
  const canRead = !isLoading && !profileError && Boolean(occNo) &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const scope = JSON.stringify([userId, user?.rodsUserClassString, occNo])
  const [attempt, setAttempt] = useState(0)
  const [state, setState] = useState<{ scope: string; occurrenceTypeId: number | null; accidentTypeId: number | null; error: boolean }>({
    scope: '', occurrenceTypeId: null, accidentTypeId: null, error: false,
  })
  const [preview, setPreview] = useState<{ scope: string; occurrenceTypeId: number | null; accidentTypeId: number | null } | null>(null)
  const requestId = useRef(0)
  const activeScope = useRef('')

  useEffect(() => {
    if (!canRead) return
    const controller = new AbortController()
    const request = ++requestId.current
    activeScope.current = scope
    openOccurrenceOverview(userId, occNo, controller.signal).then(occurrence => {
      if (!controller.signal.aborted && request === requestId.current)
        setState({ scope, occurrenceTypeId: occurrence.fields.occTypeId, accidentTypeId: occurrence.fields.accIncTypeId, error: false })
    }).catch(() => {
      if (!controller.signal.aborted && request === requestId.current)
        setState({ scope, occurrenceTypeId: null, accidentTypeId: null, error: true })
    })
    return () => {
      controller.abort()
      if (activeScope.current === scope) activeScope.current = ''
    }
  }, [attempt, canRead, occNo, scope, userId])

  const retry = useCallback(() => setAttempt(value => value + 1), [])
  const previewType = useCallback((accidentTypeId: number | null, occurrenceTypeId: number | null) => {
    if (canRead) setPreview({ scope, occurrenceTypeId, accidentTypeId })
  }, [canRead, scope])
  const clearPreview = useCallback(() => {
    setPreview(current => current?.scope === scope ? null : current)
  }, [scope])
  const updateSavedType = useCallback((savedOccNo: string, accidentTypeId: number | null, occurrenceTypeId: number | null) => {
    if (!canRead || activeScope.current !== scope || savedOccNo.toUpperCase() !== occNo.toUpperCase()) return
    ++requestId.current
    setState({ scope, occurrenceTypeId, accidentTypeId, error: false })
    clearPreview()
  }, [canRead, clearPreview, occNo, scope])
  const value = useMemo(() => ({
    occurrenceTypeId: canRead && preview?.scope === scope ? preview.occurrenceTypeId
      : canRead && state.scope === scope ? state.occurrenceTypeId : null,
    accidentTypeId: canRead && preview?.scope === scope ? preview.accidentTypeId
      : canRead && state.scope === scope ? state.accidentTypeId : null,
    error: canRead && state.scope === scope && state.error,
    retry,
    updateSavedType,
    previewType,
    clearPreview,
  }), [canRead, clearPreview, preview, previewType, retry, scope, state, updateSavedType])

  return <OccurrenceNavigationContext.Provider value={value}>{children}</OccurrenceNavigationContext.Provider>
}

export const useOccurrenceNavigation = () => {
  const context = useContext(OccurrenceNavigationContext)
  if (!context) throw new Error('Occurrence navigation must be used within OccurrenceNavigationProvider.')
  return context
}
