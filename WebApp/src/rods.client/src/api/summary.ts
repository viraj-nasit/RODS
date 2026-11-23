const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL?.trim() || '/api').replace(/\/$/, '')

export interface SummaryLookupOption {
  id: number
  label: string
}

export interface SummaryDetails {
  occId: number
  occNo: string
  summary: string
  railwaySummary: string
  iicNotes: string
  deployed: boolean
  class1Number: string
  class2Number: string
  class3Number: string
}

export interface PropertyDamageRecord {
  seq: number
  propertyTypeId: number
  propertyType: string
  damageLevelId: number
  damageLevel: string
  quantity: number
}

const read = (record: Record<string, unknown>, name: string) =>
  record[name] ?? record[name[0].toUpperCase() + name.slice(1)]

const text = (value: unknown) => (typeof value === 'string' ? value : '')

const request = async (path: string, signal: AbortSignal) => {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    headers: { Accept: 'application/json' },
    signal,
  })
  if (response.status === 404) return null
  if (!response.ok) throw new Error('summary_load_failed')
  return await response.json() as unknown
}

const asRecord = (value: unknown) =>
  value && typeof value === 'object' && !Array.isArray(value)
    ? value as Record<string, unknown>
    : null

export const getSummaryDetails = async (
  occurrenceNumber: string,
  signal: AbortSignal,
): Promise<SummaryDetails> => {
  const occurrence = asRecord(await request(
    `/Occurrence/${encodeURIComponent(occurrenceNumber)}`,
    signal,
  ))
  if (!occurrence) throw new Error('occurrences_not_found')

  const occId = Number(read(occurrence, 'occId'))
  const team = Number.isFinite(occId) && occId > 0
    ? asRecord(await request(`/notificationdetails/investgationTeam/${occId}`, signal).catch(() => null))
    : null
  const classNumber = (name: string) => text(team ? read(team, name) : '').trim()
  const deployed = team ? read(team, 'deployedInd') : null

  return {
    occId: Number.isFinite(occId) ? occId : 0,
    occNo: text(read(occurrence, 'occNo')),
    summary: text(read(occurrence, 'currentSummary')),
    railwaySummary: text(read(occurrence, 'railwaySummary')),
    iicNotes: text(team ? read(team, 'iicNotes') : ''),
    deployed: deployed === 1 || deployed === true,
    class1Number: classNumber('class1No1'),
    class2Number: classNumber('class1No2'),
    class3Number: classNumber('class1No3'),
  }
}

const accepted = async (response: Response, error: string) => {
  if (!response.ok) throw new Error(error)
  const body = (await response.text()).trim().toLowerCase()
  if (body && body !== 'true') throw new Error(error)
}

export const getPropertyDamages = async (
  occId: number,
  language: string,
  signal: AbortSignal,
): Promise<PropertyDamageRecord[]> => {
  if (!occId) return []
  const value = await request(`/Summary/propertyDamages/${occId}`, signal)
  if (!Array.isArray(value)) return []
  return value.flatMap((item) => {
    const record = asRecord(item)
    if (!record) return []
    const propertyType = language === 'fr'
      ? text(read(record, 'propertyTypeFre')) || text(read(record, 'propertyTypeEng'))
      : text(read(record, 'propertyTypeEng'))
    const damageLevel = language === 'fr'
      ? text(read(record, 'damageLevelFre')) || text(read(record, 'damageLevelEng'))
      : text(read(record, 'damageLevelEng'))
    return [{
      seq: Number(read(record, 'propertyDamageSeq')) || 0,
      propertyTypeId: Number(read(record, 'propertyTypeId')) || 0,
      propertyType,
      damageLevelId: Number(read(record, 'damageLevelId')) || 0,
      damageLevel,
      quantity: Number(read(record, 'damageQty')) || 0,
    }]
  })
}

export const saveSummary = async (
  occId: number,
  summary: {
    summary: string
    railwaySummary: string
    iicNotes: string
    deployed: boolean
    class1Number: string
    class2Number: string
    class3Number: string
  },
  user: string,
) => {
  const response = await fetch(`${apiBaseUrl}/Summary/${occId}`, {
    method: 'PUT',
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    body: JSON.stringify({
      Summary: summary.summary,
      RailwaySummary: summary.railwaySummary,
      IicNotes: summary.iicNotes,
      Deployed: summary.deployed,
      Class1Number: summary.class1Number,
      Class2Number: summary.class2Number,
      Class3Number: summary.class3Number,
      LastUpdateUser: user,
    }),
  })
  await accepted(response, 'summary_save_failed')
}

const damageBody = (damage: {
  occId: number
  occNo: string
  seq: number
  propertyTypeId: number
  damageLevelId: number
  quantity: number
  user: string
}) => JSON.stringify({
  OccId: damage.occId,
  OccNo: damage.occNo,
  PropertyDamageSeq: damage.seq,
  PropertyTypeId: damage.propertyTypeId,
  DamageLevelId: damage.damageLevelId,
  DamageQty: damage.quantity,
  LastUpdateUser: damage.user,
})

export const addPropertyDamage = async (damage: {
  occId: number
  occNo: string
  propertyTypeId: number
  damageLevelId: number
  quantity: number
  user: string
}) => {
  const response = await fetch(`${apiBaseUrl}/Summary/propertyDamage`, {
    method: 'POST',
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    body: damageBody({ ...damage, seq: 0 }),
  })
  await accepted(response, 'summary_damage_failed')
}

export const updatePropertyDamage = async (damage: {
  occId: number
  occNo: string
  seq: number
  propertyTypeId: number
  damageLevelId: number
  quantity: number
  user: string
}) => {
  const response = await fetch(`${apiBaseUrl}/Summary/propertyDamage`, {
    method: 'PUT',
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    body: damageBody(damage),
  })
  await accepted(response, 'summary_damage_failed')
}

export const deletePropertyDamage = async (occId: number, seq: number) => {
  const response = await fetch(`${apiBaseUrl}/Summary/propertyDamage/${occId}/${seq}`, {
    method: 'DELETE',
    headers: { Accept: 'application/json' },
  })
  await accepted(response, 'summary_damage_delete_failed')
}

const lookupOptions = (value: unknown, language: string): SummaryLookupOption[] => {
  if (!Array.isArray(value)) return []
  return value.flatMap((item) => {
    const record = asRecord(item)
    if (!record) return []
    const id = Number(read(record, 'propertyTypeId') ?? read(record, 'damageLevelId'))
    const label = language === 'fr'
      ? text(read(record, 'descFre')) || text(read(record, 'descEng'))
      : text(read(record, 'descEng'))
    return Number.isFinite(id) && label ? [{ id, label }] : []
  })
}

export const getSummaryLookups = async (language: string, signal: AbortSignal) => {
  const query = `filter=ActiveOnly&lang=${encodeURIComponent(language)}`
  const [propertyTypes, damageLevels] = await Promise.all([
    request(`/lookups/propertyType?${query}`, signal),
    request(`/lookups/damageLevel?${query}`, signal),
  ])
  return {
    propertyTypes: lookupOptions(propertyTypes, language),
    damageLevels: lookupOptions(damageLevels, language),
  }
}
