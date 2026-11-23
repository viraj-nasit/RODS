/* eslint-disable react-refresh/only-export-components */
import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useRef,
  useState,
  type ReactNode,
} from 'react'

type PageAction = () => void

interface OccurrencePageActionsValue {
  showCancel: boolean
  cancelEnabled: boolean
  showRefresh: boolean
  refreshEnabled: boolean
  showSave: boolean
  saveEnabled: boolean
  mandatoryEnabled: boolean
  registerCancel: (handler: PageAction | null, enabled: boolean) => void
  registerRefresh: (handler: PageAction | null, enabled: boolean) => void
  registerSave: (handler: PageAction | null, enabled: boolean) => void
  registerMandatory: (handler: PageAction | null, enabled: boolean) => void
  cancel: () => void
  refresh: () => void
  save: () => void
  checkMandatory: () => void
}

const OccurrencePageActionsContext =
  createContext<OccurrencePageActionsValue | null>(null)

export const OccurrencePageActionsProvider = ({
  children,
}: {
  children: ReactNode
}) => {
  const cancelRef = useRef<PageAction | null>(null)
  const refreshRef = useRef<PageAction | null>(null)
  const saveRef = useRef<PageAction | null>(null)
  const mandatoryRef = useRef<PageAction | null>(null)
  const [showCancel, setShowCancel] = useState(false)
  const [cancelEnabled, setCancelEnabled] = useState(false)
  const [showRefresh, setShowRefresh] = useState(false)
  const [refreshEnabled, setRefreshEnabled] = useState(false)
  const [showSave, setShowSave] = useState(false)
  const [saveEnabled, setSaveEnabled] = useState(false)
  const [mandatoryEnabled, setMandatoryEnabled] = useState(false)

  const registerCancel = useCallback((handler: PageAction | null, enabled: boolean) => {
    cancelRef.current = handler
    setShowCancel(handler !== null)
    setCancelEnabled(handler !== null && enabled)
  }, [])

  const registerRefresh = useCallback((handler: PageAction | null, enabled: boolean) => {
    refreshRef.current = handler
    setShowRefresh(handler !== null)
    setRefreshEnabled(handler !== null && enabled)
  }, [])

  const registerSave = useCallback((handler: PageAction | null, enabled: boolean) => {
    saveRef.current = handler
    setShowSave(handler !== null)
    setSaveEnabled(handler !== null && enabled)
  }, [])

  const registerMandatory = useCallback((handler: PageAction | null, enabled: boolean) => {
    mandatoryRef.current = handler
    setMandatoryEnabled(handler !== null && enabled)
  }, [])

  const value = useMemo<OccurrencePageActionsValue>(
    () => ({
      showCancel,
      cancelEnabled,
      showRefresh,
      refreshEnabled,
      showSave,
      saveEnabled,
      mandatoryEnabled,
      registerCancel,
      registerRefresh,
      registerSave,
      registerMandatory,
      cancel: () => cancelRef.current?.(),
      refresh: () => refreshRef.current?.(),
      save: () => saveRef.current?.(),
      checkMandatory: () => mandatoryRef.current?.(),
    }),
    [
      cancelEnabled,
      mandatoryEnabled,
      refreshEnabled,
      registerCancel,
      registerMandatory,
      registerRefresh,
      registerSave,
      saveEnabled,
      showCancel,
      showRefresh,
      showSave,
    ],
  )

  return (
    <OccurrencePageActionsContext.Provider value={value}>
      {children}
    </OccurrencePageActionsContext.Provider>
  )
}

const useOccurrencePageActions = () => {
  const context = useContext(OccurrencePageActionsContext)
  if (!context) {
    throw new Error(
      'Occurrence page actions must be used within OccurrencePageActionsProvider.',
    )
  }
  return context
}

export const useOccurrenceToolbarActions = () => {
  const {
    showCancel, cancelEnabled, showRefresh, refreshEnabled, showSave, saveEnabled,
    mandatoryEnabled, cancel, refresh, save, checkMandatory,
  } = useOccurrencePageActions()
  return {
    showCancel, cancelEnabled, showRefresh, refreshEnabled, showSave, saveEnabled,
    mandatoryEnabled, cancel, refresh, save, checkMandatory,
  }
}

const useRegisterPageAction = (
  handler: PageAction | null,
  enabled: boolean,
  register: (handler: PageAction | null, enabled: boolean) => void,
) => {
  const handlerRef = useRef(handler)
  useEffect(() => {
    handlerRef.current = handler
  }, [handler])

  useEffect(() => {
    if (!handler) {
      register(null, false)
      return
    }

    register(() => handlerRef.current?.(), enabled)
    return () => register(null, false)
  }, [enabled, handler, register])
}

export const useRegisterOccurrenceCancel = (
  handler: PageAction | null,
  enabled = true,
) => {
  const { registerCancel } = useOccurrencePageActions()
  useRegisterPageAction(handler, enabled, registerCancel)
}

export const useRegisterOccurrenceRefresh = (
  handler: PageAction | null,
  enabled = true,
) => {
  const { registerRefresh } = useOccurrencePageActions()
  useRegisterPageAction(handler, enabled, registerRefresh)
}

export const useRegisterOccurrenceSave = (
  handler: PageAction | null,
  enabled = true,
) => {
  const { registerSave } = useOccurrencePageActions()
  useRegisterPageAction(handler, enabled, registerSave)
}

export const useRegisterOccurrenceMandatory = (
  handler: PageAction | null,
  enabled = true,
) => {
  const { registerMandatory } = useOccurrencePageActions()
  useRegisterPageAction(handler, enabled, registerMandatory)
}
