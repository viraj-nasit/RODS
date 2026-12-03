/* eslint-disable react-refresh/only-export-components */
import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from 'react'

interface TrainSelection { sequence: number | null; selectTrain: (sequence: number) => void }
const TrainSelectionContext = createContext<TrainSelection | null>(null)

export const TrainSelectionProvider = ({ scope, children }: { scope: string; children: ReactNode }) => {
  const [selection, setSelection] = useState<{ scope: string; sequence: number | null }>({ scope: '', sequence: null })
  const sequence = selection.scope === scope ? selection.sequence : null
  const selectTrain = useCallback((next: number) => {
    setSelection(current => current.scope === scope && current.sequence === next ? current : { scope, sequence: next })
  }, [scope])
  const value = useMemo(() => ({ sequence, selectTrain }), [sequence, selectTrain])
  return <TrainSelectionContext.Provider value={value}>{children}</TrainSelectionContext.Provider>
}

export const useTrainSelection = () => useContext(TrainSelectionContext)
