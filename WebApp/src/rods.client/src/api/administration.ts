import type { MessageKey } from '../contexts/LanguageContext'

const configuredApiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()
const apiBaseUrl = (configuredApiBaseUrl || '/api').replace(/\/$/, '')

export type AdminFieldKind = 'text' | 'number' | 'decimal' | 'province' | 'subdOwner'

export interface AdminField {
  name: string
  labelKey: MessageKey
  kind: AdminFieldKind
}

export interface AdminTable {
  key: string
  labelKey: MessageKey
  idName: string
  descriptionName: string
  frenchName: string | null
  fields: AdminField[]
}

export interface AdminRecord {
  id: number
  descEng: string
  descFre: string
  status: number
  lastUpdateUser: string
  lastUpdateDt: string | null
  fields: Record<string, string>
}

const textField = (name: string, labelKey: MessageKey): AdminField => ({
  name,
  labelKey,
  kind: 'text',
})

export const adminTables: AdminTable[] = [
  {
    key: 'yardOwner',
    labelKey: 'admin_table_yard_owner',
    idName: 'YardOwnerId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'trackOwner',
    labelKey: 'admin_table_track_owner',
    idName: 'TrackOwnerId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'railManufacturer',
    labelKey: 'admin_table_rail_manufacturer',
    idName: 'RailManufacturerId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'trainOperator',
    labelKey: 'admin_table_train_operator',
    idName: 'TrainOperatorId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'componentManufacturer',
    labelKey: 'admin_table_component_manufacturer',
    idName: 'ComponentManufacturerId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'labName',
    labelKey: 'admin_table_lab_name',
    idName: 'LabNameId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'reportedBy',
    labelKey: 'admin_table_reported_by',
    idName: 'ReportedById',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'reportingCo',
    labelKey: 'admin_table_reporting_co',
    idName: 'ReportingCoId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'trainControl',
    labelKey: 'admin_table_train_control',
    idName: 'TrainControlId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'vehicleType',
    labelKey: 'admin_table_vehicle_type',
    idName: 'VehicleTypeId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
  {
    key: 'province',
    labelKey: 'admin_table_province',
    idName: 'ProvinceId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [
      textField('ProvinceAbbrevEng', 'admin_abbrev_eng'),
      textField('ProvinceAbbrevFre', 'admin_abbrev_fre'),
    ],
  },
  {
    key: 'station',
    labelKey: 'admin_table_station',
    idName: 'StationId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [{ name: 'ProvinceId', labelKey: 'admin_province', kind: 'province' }],
  },
  {
    key: 'subdOwner',
    labelKey: 'admin_table_subd_owner',
    idName: 'SubdOwnerId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [
      textField('SubdOwnerAbbrevEng', 'admin_abbrev_eng'),
      textField('SubdOwnerAbbrevFre', 'admin_abbrev_fre'),
    ],
  },
  {
    key: 'subdName',
    labelKey: 'admin_table_subd_name',
    idName: 'SubdNameId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [
      { name: 'SubdOwnerId', labelKey: 'admin_subd_owner', kind: 'subdOwner' },
      { name: 'SubdStartMile', labelKey: 'admin_start_mile', kind: 'decimal' },
      { name: 'SubdEndMile', labelKey: 'admin_end_mile', kind: 'decimal' },
    ],
  },
  {
    key: 'productType',
    labelKey: 'admin_table_product_type',
    idName: 'ProductTypeId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [
      textField('DgClass', 'admin_dg_class'),
      textField('UnnaNo', 'admin_un_number'),
    ],
  },
  {
    key: 'partName',
    labelKey: 'admin_table_part_name',
    idName: 'PartNameId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [
      textField('CategoryEng', 'admin_category_eng'),
      textField('CategoryFre', 'admin_category_fre'),
    ],
  },
  {
    key: 'cityTown',
    labelKey: 'admin_table_city_town',
    idName: 'CityTownId',
    descriptionName: 'CityTownName',
    frenchName: null,
    fields: [
      textField('EmrNo', 'admin_emr_no'),
      { name: 'ProvinceId', labelKey: 'admin_province', kind: 'province' },
      { name: 'Longitude', labelKey: 'admin_longitude', kind: 'number' },
      { name: 'Latitude', labelKey: 'admin_latitude', kind: 'number' },
    ],
  },
  {
    key: 'rsType',
    labelKey: 'admin_table_rs_type',
    idName: 'RsTypeId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [
      textField('CategoryEng', 'admin_category_eng'),
      textField('CategoryFre', 'admin_category_fre'),
    ],
  },
  {
    key: 'yardName',
    labelKey: 'admin_table_yard_name',
    idName: 'YardNameId',
    descriptionName: 'DescEng',
    frenchName: 'DescFre',
    fields: [],
  },
]

const text = (value: unknown) => {
  if (typeof value === 'string') return value
  if (typeof value === 'number' && Number.isFinite(value)) return String(value)
  return ''
}

const idValue = (value: unknown) => {
  const number = typeof value === 'number' ? value : Number(value)
  return Number.isFinite(number) ? number : 0
}

const toRecord = (table: AdminTable, row: Record<string, unknown>): AdminRecord => ({
  id: idValue(row[table.idName]),
  descEng: text(row[table.descriptionName]),
  descFre: table.frenchName ? text(row[table.frenchName]) : '',
  status: idValue(row.Status),
  lastUpdateUser: text(row.LastUpdateUser),
  lastUpdateDt: text(row.LastUpdateDt) || null,
  fields: Object.fromEntries(table.fields.map((field) => [field.name, text(row[field.name])])),
})

const fieldValue = (field: AdminField, value: string) => {
  if (field.kind === 'text') return value
  if (!value.trim()) return field.kind === 'province' || field.kind === 'number' ? null : 0
  const number = Number(value)
  return Number.isFinite(number) ? number : 0
}

const toPayload = (table: AdminTable, record: AdminRecord) => {
  const payload: Record<string, unknown> = {
    [table.idName]: record.id,
    [table.descriptionName]: record.descEng,
    Status: record.status,
  }

  if (table.frenchName) payload[table.frenchName] = record.descFre
  if (record.lastUpdateUser) payload.LastUpdateUser = record.lastUpdateUser
  if (record.lastUpdateDt) payload.LastUpdateDt = record.lastUpdateDt

  table.fields.forEach((field) => {
    payload[field.name] = fieldValue(field, record.fields[field.name] ?? '')
  })

  return payload
}

const readJson = async (path: string, signal?: AbortSignal) => {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    headers: { Accept: 'application/json' },
    signal,
  })
  if (!response.ok) throw new Error(`Request failed (${response.status}).`)
  return response.json() as Promise<unknown>
}

export const getAdminRecords = async (table: AdminTable, signal?: AbortSignal) => {
  const data = await readJson(`/lookups/${table.key}?filter=All`, signal)
  if (!Array.isArray(data)) return []
  return data
    .filter((row): row is Record<string, unknown> => !!row && typeof row === 'object')
    .map((row) => toRecord(table, row))
}

// These lookup ids are not identity columns, so a new row has to bring its own id.
const assignNewId = async (table: AdminTable, record: AdminRecord) => {
  if (record.id > 0) return record
  const rows = await getAdminRecords(table)
  const nextId = rows.reduce((max, row) => Math.max(max, row.id), 0) + 1
  return { ...record, id: nextId }
}

export const saveAdminRecord = async (table: AdminTable, record: AdminRecord) => {
  const saving = await assignNewId(table, record)
  const response = await fetch(`${apiBaseUrl}/v2/administration/${table.key}`, {
    method: record.id > 0 ? 'PUT' : 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(toPayload(table, saving)),
  })
  if (!response.ok) throw new Error(`Request failed (${response.status}).`)

  // The function returns the word True, not JSON true.
  const body = (await response.text()).trim().toLowerCase()
  return body === '' || body === 'true'
}
