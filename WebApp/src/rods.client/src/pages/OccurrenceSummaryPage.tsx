import { useCallback, useEffect, useMemo, useState } from 'react'
import {
  Button,
  Checkbox,
  Dialog,
  DialogActions,
  DialogBody,
  DialogContent,
  DialogSurface,
  DialogTitle,
  Dropdown,
  Field,
  Label,
  MessageBar,
  MessageBarBody,
  Option,
  Spinner,
  Tooltip,
} from '@fluentui/react-components'
import { DeleteRegular, EditRegular } from '@fluentui/react-icons'
import { TSBDrawer } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import {
  addPropertyDamage,
  deletePropertyDamage,
  getPropertyDamages,
  getSummaryDetails,
  getSummaryLookups,
  saveSummary,
  updatePropertyDamage,
  type PropertyDamageRecord,
  type SummaryLookupOption,
} from '../api/summary'
import ValidationSummaryBanner from '../components/ValidationSummaryBanner'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import {
  useRegisterOccurrenceCancel,
  useRegisterOccurrenceSave,
} from '../contexts/OccurrencePageActions'
import './OccurrenceSummaryPage.css'

interface SummaryDraft {
  summary: string
  railwaySummary: string
  iicNotes: string
  deployed: boolean
  class1Number: string
  class2Number: string
  class3Number: string
  damages: PropertyDamageRecord[]
}

const wholeQuantity = (value: string) => /^\d+$/.test(value.trim())

const damageFieldMessages = {
  type: 'summary_property_type_required',
  level: 'summary_damage_level_required',
  quantity: 'summary_quantity_required',
} as const

const classFields = [
  ['class1Number', 'summary_class_1'],
  ['class2Number', 'summary_class_2'],
  ['class3Number', 'summary_class_3'],
] as const

const emptyDraft: SummaryDraft = {
  summary: '',
  railwaySummary: '',
  iicNotes: '',
  deployed: false,
  class1Number: '',
  class2Number: '',
  class3Number: '',
  damages: [],
}

const windowsUserId = (userId: string) =>
  userId.replace(/^TSB\\/i, '').slice(0, 10).toUpperCase()

const sameDraft = (left: SummaryDraft, right: SummaryDraft) =>
  JSON.stringify(left) === JSON.stringify(right)

export const OccurrenceSummaryPage = () => {
  const { occNo = '' } = useParams()
  const occurrenceNumber = decodeURIComponent(occNo)
  const { user, isLoading: profileLoading, error: profileError } = useCurrentUser()
  const { language, translate } = useLanguage()
  const canEdit = !profileLoading && !profileError &&
    (user?.rodsUserClassString === 'RODS_ADMIN' || user?.rodsUserClassString === 'RODS_USERS')
  const [retry, setRetry] = useState(0)
  const [loadError, setLoadError] = useState<MessageKey | null>(null)
  const [loading, setLoading] = useState(true)
  const [propertyTypes, setPropertyTypes] = useState<SummaryLookupOption[]>([])
  const [damageLevels, setDamageLevels] = useState<SummaryLookupOption[]>([])
  const [saved, setSaved] = useState<SummaryDraft>(emptyDraft)
  const [draft, setDraft] = useState<SummaryDraft>(emptyDraft)
  const [occId, setOccId] = useState(0)
  const [storedOccNo, setStoredOccNo] = useState('')
  const [saving, setSaving] = useState(false)
  const [savedMessage, setSavedMessage] = useState(false)
  const [saveError, setSaveError] = useState(false)
  const [editingSeq, setEditingSeq] = useState<number | null>(null)
  const [deleteSeq, setDeleteSeq] = useState<number | null>(null)
  const [propertyTypeId, setPropertyTypeId] = useState('')
  const [damageLevelId, setDamageLevelId] = useState('')
  const [quantity, setQuantity] = useState('')
  const [damageError, setDamageError] = useState<MessageKey | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Array<keyof typeof damageFieldMessages>>([])

  useEffect(() => {
    if (!canEdit) return
    const controller = new AbortController()
    setLoading(true)
    setLoadError(null)
    setSavedMessage(false)
    getSummaryDetails(occurrenceNumber, controller.signal)
      .then(async (details) => {
        if (controller.signal.aborted) return null
        const [lookups, damages] = await Promise.all([
          getSummaryLookups(language, controller.signal).catch(() => ({
            propertyTypes: [] as SummaryLookupOption[],
            damageLevels: [] as SummaryLookupOption[],
          })),
          getPropertyDamages(details.occId, language, controller.signal),
        ])
        return { details, lookups, damages }
      })
      .then((loaded) => {
      if (!loaded || controller.signal.aborted) return
      const next = {
        summary: loaded.details.summary,
        railwaySummary: loaded.details.railwaySummary,
        iicNotes: loaded.details.iicNotes,
        deployed: loaded.details.deployed,
        class1Number: loaded.details.class1Number,
        class2Number: loaded.details.class2Number,
        class3Number: loaded.details.class3Number,
        damages: loaded.damages,
      }
      setOccId(loaded.details.occId)
      setStoredOccNo(loaded.details.occNo)
      setPropertyTypes(loaded.lookups.propertyTypes)
      setDamageLevels(loaded.lookups.damageLevels)
      setSaved(next)
      setDraft(next)
      setLoading(false)
    }).catch((reason: unknown) => {
      if (controller.signal.aborted) return
      const error = reason instanceof Error && isMessageKey(reason.message)
        ? reason.message
        : 'summary_load_failed'
      setLoadError(error)
      setLoading(false)
    })
    return () => controller.abort()
  }, [canEdit, language, occurrenceNumber, retry])

  const canEditClassification = user?.rodsUserClassString === 'RODS_ADMIN'
  const dirty = useMemo(() => !sameDraft(draft, saved), [draft, saved])
  const userId = windowsUserId(user?.username || user?.userId || '')
  const save = useCallback(() => {
    if (!occId || saving) return
    setSaving(true)
    setSaveError(false)
    saveSummary(occId, draft, userId)
      .then(() => {
        setSaved(draft)
        setSavedMessage(true)
        setEditingSeq(null)
      })
      .catch(() => {
        setSavedMessage(false)
        setSaveError(true)
      })
      .finally(() => setSaving(false))
  }, [draft, occId, saving, userId])
  const cancel = useCallback(() => {
    setDraft(saved)
    setSavedMessage(false)
    setEditingSeq(null)
    setDamageError(null)
    setFieldErrors([])
  }, [saved])

  useRegisterOccurrenceSave(canEdit && !loading && !loadError ? save : null, dirty && !saving)
  useRegisterOccurrenceCancel(canEdit && !loading && !loadError ? cancel : null, dirty)

  const replaceDamages = (damages: PropertyDamageRecord[]) => {
    setDraft((current) => ({ ...current, damages }))
    setSaved((current) => ({ ...current, damages }))
  }
  const saveDamage = () => {
    const type = propertyTypes.find((item) => String(item.id) === propertyTypeId)
    const level = damageLevels.find((item) => String(item.id) === damageLevelId)
    const parsedQuantity = Number(quantity)
    const quantityValid = wholeQuantity(quantity)
    if (!occId || !type || !level || !quantityValid) {
      setFieldErrors([
        ...(type ? [] : ['type' as const]),
        ...(level ? [] : ['level' as const]),
        ...(quantityValid ? [] : ['quantity' as const]),
      ])
      setDamageError(null)
      return
    }
    const damage = {
      occId,
      occNo: storedOccNo || occurrenceNumber,
      propertyTypeId: type.id,
      damageLevelId: level.id,
      quantity: parsedQuantity,
      user: userId,
    }
    const request = editingSeq
      ? updatePropertyDamage({ ...damage, seq: editingSeq })
      : addPropertyDamage(damage)
    request
      .then(() => getPropertyDamages(occId, language, new AbortController().signal))
      .then((damages) => {
        replaceDamages(damages)
        setPropertyTypeId('')
        setDamageLevelId('')
        setQuantity('')
        setDamageError(null)
        setFieldErrors([])
        setEditingSeq(null)
      })
      .catch(() => setDamageError('summary_damage_failed'))
  }
  const openDamage = (row?: PropertyDamageRecord) => {
    setPropertyTypeId(row ? String(row.propertyTypeId) : '')
    setDamageLevelId(row ? String(row.damageLevelId) : '')
    setQuantity(row ? String(row.quantity) : '')
    setDamageError(null)
    setFieldErrors([])
    setEditingSeq(row ? row.seq : 0)
  }
  const removeDamage = () => {
    if (!occId || deleteSeq == null) return
    const seq = deleteSeq
    deletePropertyDamage(occId, seq)
      .then(() => getPropertyDamages(occId, language, new AbortController().signal))
      .then((damages) => {
        replaceDamages(damages)
        setDeleteSeq(null)
      })
      .catch(() => {
        setDeleteSeq(null)
        setDamageError('summary_damage_delete_failed')
      })
  }

  if (profileLoading) return <Spinner label={translate('user_loading_profile')} />
  if (!canEdit) {
    return (
      <MessageBar intent="warning">
        <MessageBarBody>
          {translate(profileError ? 'user_load_failed' : user ? 'occurrences_no_access' : 'occurrences_sign_in')}
        </MessageBarBody>
      </MessageBar>
    )
  }
  if (loading) return <Spinner label={translate('summary_loading')} />
  if (loadError) {
    return (
      <MessageBar intent="error">
        <MessageBarBody>
          {translate(loadError)}{' '}
          <Button onClick={() => setRetry((value) => value + 1)}>{translate('search_retry')}</Button>
        </MessageBarBody>
      </MessageBar>
    )
  }

  return (
    <section className="summary-page" aria-label={translate('nav_summary')}>
      {savedMessage ? (
        <MessageBar intent="success">
          <MessageBarBody>{translate('summary_saved')}</MessageBarBody>
        </MessageBar>
      ) : null}
      {saveError ? (
        <MessageBar intent="error">
          <MessageBarBody>{translate('summary_save_failed')}</MessageBarBody>
        </MessageBar>
      ) : null}

      <div className="summary-layout">
        <div className="summary-main">
          {([
            ['summary', 'summary_summary', 4000],
            ['railwaySummary', 'summary_railway', 4000],
            ['iicNotes', 'summary_iic_notes', 2000],
          ] as const).map(([field, label, maxLength]) => (
            <section key={field} className="summary-section" aria-label={translate(label)}>
              <header className="summary-section-head">
                <Label className="summary-section-title" weight="semibold">{translate(label)}</Label>
              </header>
              <div className="summary-section-body">
                <textarea
                  className="summary-section-input"
                  aria-label={translate(label)}
                  value={draft[field]}
                  maxLength={maxLength}
                  rows={4}
                  onChange={(event) => setDraft((current) => ({ ...current, [field]: event.target.value }))}
                />
              </div>
            </section>
          ))}
        </div>

        <aside className="summary-classification" aria-label={translate('summary_classification')}>
          <Checkbox
            checked={draft.deployed}
            label={translate('summary_deployed')}
            onChange={(_event, data) => setDraft((current) => ({ ...current, deployed: data.checked === true }))}
          />
          <h2>{translate('summary_classification')}</h2>
          {classFields.map(([field, label]) => (
            <Field key={field} label={translate(label)}>
              <input
                className="summary-class-number"
                aria-label={translate(label)}
                value={draft[field]}
                readOnly={!canEditClassification}
                maxLength={5}
                placeholder="#####"
                onChange={(event) => setDraft((current) => ({
                  ...current,
                  [field]: event.target.value,
                }))}
              />
            </Field>
          ))}
        </aside>

        <section className="summary-panel" aria-label={translate('summary_damage_title')}>
        <div className="summary-panel-heading">
          <h2>{translate('summary_damage_title')}</h2>
          <Button className="summary-primary" appearance="primary" onClick={() => openDamage()}>
            {translate('summary_add_damage')}
          </Button>
        </div>
        {editingSeq == null && damageError ? (
          <MessageBar intent="error">
            <MessageBarBody>{translate(damageError)}</MessageBarBody>
          </MessageBar>
        ) : null}

        <table className="summary-grid">
          <thead>
            <tr>
              <th>{translate('summary_property_type')}</th>
              <th>{translate('summary_damage_level')}</th>
              <th>{translate('summary_quantity')}</th>
              <th className="summary-grid-actions" />
            </tr>
          </thead>
          <tbody>
            {draft.damages.length === 0 ? (
              <tr>
                <td colSpan={4}>{translate('summary_no_records')}</td>
              </tr>
            ) : draft.damages.map((row) => (
              <tr key={row.seq}>
                <td>{row.propertyType}</td>
                <td>{row.damageLevel}</td>
                <td>{row.quantity}</td>
                <td className="summary-grid-actions">
                  <Tooltip content={translate('admin_edit')} relationship="label">
                    <Button
                      appearance="subtle"
                      aria-label={translate('admin_edit')}
                      icon={<EditRegular />}
                      onClick={() => openDamage(row)}
                    />
                  </Tooltip>
                  <Tooltip content={translate('summary_delete_damage')} relationship="label">
                    <Button
                      appearance="subtle"
                      aria-label={translate('summary_delete_damage')}
                      icon={<DeleteRegular />}
                      onClick={() => setDeleteSeq(row.seq)}
                    />
                  </Tooltip>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        </section>
      </div>

      <TSBDrawer
        title={translate(editingSeq ? 'summary_edit_damage' : 'summary_add_damage')}
        isOpen={editingSeq != null}
        onClose={() => { setEditingSeq(null); setDamageError(null); setFieldErrors([]) }}
        onSave={saveDamage}
      >
        <div className="summary-damage-form">
          {fieldErrors.length > 0 ? (
            <ValidationSummaryBanner
              listClassName="summary-damage-validation"
              items={fieldErrors.map((field) => ({
                key: field,
                message: translate(damageFieldMessages[field]),
              }))}
            />
          ) : damageError ? (
            <MessageBar intent="error">
              <MessageBarBody>{translate(damageError)}</MessageBarBody>
            </MessageBar>
          ) : null}
          <Field
            label={translate('summary_property_type')}
            className={fieldErrors.includes('type') ? 'summary-damage-invalid' : undefined}
          >
            <Dropdown
              aria-label={translate('summary_property_type')}
              value={propertyTypes.find((item) => String(item.id) === propertyTypeId)?.label ?? ''}
              selectedOptions={propertyTypeId ? [propertyTypeId] : []}
              onOptionSelect={(_event, data) => {
                const next = data.optionValue ?? ''
                setPropertyTypeId(next)
                if (next) setFieldErrors((current) => current.filter((field) => field !== 'type'))
              }}
            >
              {propertyTypes.map((item) => (
                <Option key={item.id} value={String(item.id)}>{item.label}</Option>
              ))}
            </Dropdown>
          </Field>
          <Field
            label={translate('summary_damage_level')}
            className={fieldErrors.includes('level') ? 'summary-damage-invalid' : undefined}
          >
            <Dropdown
              aria-label={translate('summary_damage_level')}
              value={damageLevels.find((item) => String(item.id) === damageLevelId)?.label ?? ''}
              selectedOptions={damageLevelId ? [damageLevelId] : []}
              onOptionSelect={(_event, data) => {
                const next = data.optionValue ?? ''
                setDamageLevelId(next)
                if (next) setFieldErrors((current) => current.filter((field) => field !== 'level'))
              }}
            >
              {damageLevels.map((item) => (
                <Option key={item.id} value={String(item.id)}>{item.label}</Option>
              ))}
            </Dropdown>
          </Field>
          <Field label={translate('summary_quantity')}>
            <input
              className={fieldErrors.includes('quantity') ? 'summary-quantity summary-damage-invalid' : 'summary-quantity'}
              aria-label={translate('summary_quantity')}
              inputMode="numeric"
              value={quantity}
              onChange={(event) => {
                const next = event.target.value
                setQuantity(next)
                if (wholeQuantity(next)) setFieldErrors((current) => current.filter((field) => field !== 'quantity'))
              }}
            />
          </Field>
        </div>
      </TSBDrawer>
      <Dialog open={deleteSeq != null} onOpenChange={(_event, data) => { if (!data.open) setDeleteSeq(null) }}>
        <DialogSurface>
          <DialogBody>
            <DialogTitle>{translate('summary_delete_damage')}</DialogTitle>
            <DialogContent>{translate('summary_delete_confirm')}</DialogContent>
            <DialogActions>
              <Button appearance="primary" onClick={removeDamage}>{translate('btn_yes')}</Button>
              <Button appearance="secondary" onClick={() => setDeleteSeq(null)}>{translate('btn_no')}</Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </section>
  )
}
