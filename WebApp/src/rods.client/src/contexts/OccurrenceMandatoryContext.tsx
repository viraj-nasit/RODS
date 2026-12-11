/* eslint-disable react-refresh/only-export-components */
import { createContext, useCallback, useContext, useEffect, useMemo, useRef, useState, type ReactNode } from 'react'
import { useLocation } from 'react-router-dom'
import { getMissingMandatories, type MissingMandatory } from '../api/missingMandatory'
import { openOccurrence } from '../api/occurrenceSearch'
import { useCurrentUser } from './CurrentUserContext'
import { useLanguage } from './LanguageContext'

interface OccurrenceMandatoryValue {
  trackMissing: boolean
  tiePlateMissing: boolean
  tiePlateMissingConditions: number[]
  geometryMissing: boolean
  geometryMissingConditions: number[]
  railMissing: boolean
  railMissingConditions: number[]
  trainMissing: boolean
  trainMissingItems: MissingMandatory[]
  crewMissing: boolean
  crewMissingItems: MissingMandatory[]
  crossingMissing: boolean
  crossingMissingItems: MissingMandatory[]
  awdMissing: boolean
  awdMissingItems: MissingMandatory[]
  equipmentMissingItems: MissingMandatory[]
  crossingVehicleMissing: boolean
  error: boolean
  refresh: (occId?: number, signal?: AbortSignal) => Promise<void>
}

const OccurrenceMandatoryContext = createContext<OccurrenceMandatoryValue | null>(null)

export const OccurrenceMandatoryProvider = ({ children }: { children: ReactNode }) => {
  const { pathname } = useLocation()
  const { user, isLoading, error: profileError } = useCurrentUser()
  const { language } = useLanguage()
  const encodedOccurrence = pathname.match(/^\/occurrence\/([^/]+)(?:\/|$)/i)?.[1]
  const occNo = encodedOccurrence ? decodeURIComponent(encodedOccurrence) : ''
  const userId = user?.userId ?? ''
  const scope = JSON.stringify([userId, user?.rodsUserClassString, occNo, language])
  const canRead = !isLoading && !profileError && Boolean(occNo) &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [state, setState] = useState<{ scope: string; items: MissingMandatory[]; error: boolean }>({
    scope: '', items: [], error: false,
  })
  const requestId = useRef(0)
  const refresh = useCallback(async (occId?: number, signal?: AbortSignal) => {
    if (!canRead) return
    const currentRequest = ++requestId.current
    try {
      // Resolve the occurrence through the existing authorized read before using the mandatory framework.
      const id = occId ?? (await openOccurrence(userId, occNo, signal ?? new AbortController().signal)).occId
      const items = await getMissingMandatories(id, language, signal)
      if (!signal?.aborted && currentRequest === requestId.current) setState({ scope, items, error: false })
    } catch {
      if (!signal?.aborted && currentRequest === requestId.current) setState({ scope, items: [], error: true })
    }
  }, [canRead, language, occNo, scope, userId])

  useEffect(() => {
    const controller = new AbortController()
    void Promise.resolve().then(() => {
      if (!controller.signal.aborted) return refresh(undefined, controller.signal)
    })
    return () => controller.abort()
  }, [refresh])

  const value = useMemo<OccurrenceMandatoryValue>(() => ({
    trackMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '6'),
    tiePlateMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '8'),
    tiePlateMissingConditions: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '8').map(item => item.conditionId) : [],
    geometryMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '9'),
    geometryMissingConditions: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '9').map(item => item.conditionId) : [],
    railMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '7'),
    railMissingConditions: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '7').map(item => item.conditionId) : [],
    trainMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '10'),
    trainMissingItems: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '10') : [],
    crewMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '12'),
    crewMissingItems: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '12') : [],
    crossingMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '24'),
    crossingMissingItems: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '24') : [],
    awdMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '25'),
    awdMissingItems: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '25') : [],
    equipmentMissingItems: canRead && state.scope === scope ? state.items.filter(item => item.screenId === '15') : [],
    crossingVehicleMissing: canRead && state.scope === scope && state.items.some(item => item.screenId === '26'),
    error: canRead && state.scope === scope && state.error,
    refresh,
  }), [canRead, refresh, scope, state])
  return <OccurrenceMandatoryContext.Provider value={value}>{children}</OccurrenceMandatoryContext.Provider>
}

export const useOccurrenceMandatory = () => useContext(OccurrenceMandatoryContext)
