export interface Component {
  [key: string]: number | string | null;
  occId: number; occNo: string; componentSeq: number; suspectedFailureInd: number | null; testedInd: number | null;
  partNameId: number | null; manufacturer: string | null; partModel: string | null;
  trainSeq: number | null; rsInitialSeq: number | null; rsInitialNo: string | null;
  manufacturedDt: string | null; lastOverhaulDt: string | null;
  labNameId: number | null; projectNo: string | null; dateSent: string | null;
}
export interface ComponentLookup { id: number; descEng: string; descFre: string | null; status: number }
export interface ComponentsScreen {
  occId: number; occNo: string; occDt: string; canWrite: boolean; components: Component[];
  trains: { trainSeq: number; trainNoName: string }[];
  rollingStocks: { trainSeq: number; rsInitialSeq: number; rsInitialNo: string }[];
  parts: ComponentLookup[]; labs: ComponentLookup[]; manufacturers: ComponentLookup[];
}
const base = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')
const normalize = (value: unknown): unknown => Array.isArray(value) ? value.map(normalize) : value && typeof value === 'object'
  ? Object.fromEntries(Object.entries(value).map(([key, item]) => [key === 'OCC_NO' ? 'occNo' : key[0].toLowerCase() + key.slice(1), normalize(item)])) : value
const path = (userId: string, occNo: string) => `${base}/componentsScreen/${encodeURIComponent(userId)}/${encodeURIComponent(occNo)}`
const request = async (url: string, method: string, body?: Component, signal?: AbortSignal) => {
  const response = await fetch(url, { method, signal, headers: { Accept: 'application/json', ...(body ? { 'Content-Type': 'application/json' } : {}) }, body: body ? JSON.stringify(body) : undefined })
  const data = normalize(await response.json()) as { error?: string; saved?: boolean; canWrite: boolean; data: ComponentsScreen }
  if (!response.ok) throw new Error(data.error || (method === 'GET' ? 'components_load_failed' : 'components_save_failed'))
  return data
}
export const getComponentsScreen = async (userId: string, occNo: string, signal?: AbortSignal): Promise<ComponentsScreen> => {
  const result = await request(path(userId, occNo), 'GET', undefined, signal)
  return { ...result.data, canWrite: result.canWrite }
}
export const saveComponent = async (userId: string, occNo: string, component: Component) => {
  const result = await request(path(userId, occNo), 'PUT', component)
  if (!result.saved) throw new Error('components_save_failed')
}
export const deleteComponent = async (userId: string, occNo: string, componentSeq: number) => {
  const result = await request(`${path(userId, occNo)}/${componentSeq}`, 'DELETE')
  if (!result.saved) throw new Error('components_delete_failed')
}
export const blankComponent = (screen: ComponentsScreen): Component => ({
  occId: screen.occId, occNo: screen.occNo, componentSeq: 0, suspectedFailureInd: null, testedInd: null,
  partNameId: null, manufacturer: null, partModel: null, trainSeq: null, rsInitialSeq: null, rsInitialNo: null,
  manufacturedDt: null, lastOverhaulDt: null, labNameId: null, projectNo: null, dateSent: null,
})
