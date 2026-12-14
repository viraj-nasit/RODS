import { useCallback, useEffect, useRef, useState } from 'react'
import { Button, MessageBar, MessageBarBody, Spinner, createTableColumn } from '@fluentui/react-components'
import { TSBDataGrid } from '@tsb/common-components'
import { useParams } from 'react-router-dom'
import { getRollingStockSummary, type RollingStockSummary, type RollingStockSummaryRow } from '../api/rollingStockSummary'
import { TrainSelector } from '../components/TrainSelector'
import { useCurrentUser } from '../contexts/CurrentUserContext'
import { isMessageKey, useLanguage, type MessageKey } from '../contexts/LanguageContext'
import { useRegisterOccurrenceRefresh } from '../contexts/OccurrencePageActions'
import { useTrainSelection } from '../contexts/TrainSelectionContext'
import '../components/TSB/Section.css'
import './TrainPage.css'
import './RollingStockSummaryPage.css'

export const RollingStockSummaryPage = () => {
  const { occNo = '' } = useParams(), { user, isLoading, error } = useCurrentUser(), { translate } = useLanguage()
  if (isLoading) return <Spinner label={translate('user_loading_profile')} />
  if (error || !user || !['RODS_ADMIN', 'RODS_USERS'].includes(user.rodsUserClassString ?? ''))
    return <MessageBar intent="warning"><MessageBarBody>{translate('occurrences_no_access')}</MessageBarBody></MessageBar>
  return <Summary key={`${user.userId}:${occNo}`} userId={user.userId} occNo={occNo} />
}

const Summary = ({ userId, occNo }: { userId: string; occNo: string }) => {
  const { translate, language } = useLanguage(), selection = useTrainSelection(), rememberTrain = selection?.selectTrain
  const sequence = useRef(selection?.sequence ?? null), controller = useRef<AbortController | null>(null)
  const [model, setModel] = useState<RollingStockSummary | null>(null), [loading, setLoading] = useState(true)
  const [error, setError] = useState<MessageKey | null>(null), [selectedRow, setSelectedRow] = useState<number | null>(null)
  const load = useCallback(async (trainSeq: number | null) => {
    controller.current?.abort()
    const request = new AbortController(); controller.current = request
    setLoading(true); setError(null)
    try {
      const data = await getRollingStockSummary(userId, occNo, trainSeq, request.signal)
      if (request.signal.aborted) return
      sequence.current = data.trains.length ? data.selectedTrainSeq ?? 0 : null
      rememberTrain?.(data.selectedTrainSeq ?? 0)
      setModel(data)
      setSelectedRow(current => trainSeq === data.selectedTrainSeq && data.rollingStocks.some(row => row.RS_INITIAL_SEQ === current)
        ? current : data.rollingStocks[0]?.RS_INITIAL_SEQ ?? null)
    } catch (reason) {
      if (!request.signal.aborted) {
        const key = reason instanceof Error && isMessageKey(reason.message) ? reason.message : 'rs_summary_load_failed'
        setError(key)
        // Do not leave previously loaded occurrence data visible after access is lost.
        if (key === 'train_no_access' || key === 'train_not_found') setModel(null)
      }
    } finally { if (!request.signal.aborted) setLoading(false) }
  }, [userId, occNo, rememberTrain])
  useEffect(() => {
    void load(sequence.current)
    return () => controller.current?.abort()
  }, [load])
  const refresh = () => { if (!loading) void load(sequence.current) }
  useRegisterOccurrenceRefresh(refresh, !loading)

  const typeDescription = (row: RollingStockSummaryRow) => language === 'fr' ? row.typeDescFre : row.typeDescEng
  const indicator = (value: number | null) => value === null ? '?' : translate(value === 0 ? 'btn_no' : 'btn_yes')
  const compareNullable = (a: number | null, b: number | null) => a === b ? 0 : a === null ? -1 : b === null ? 1 : a - b
  const columns = [
    createTableColumn<RollingStockSummaryRow>({ columnId: 'RS_INITIAL_NO', renderHeaderCell: () => translate('rs_summary_number'),
      compare: (a, b) => a.RS_INITIAL_NO.localeCompare(b.RS_INITIAL_NO, language, { numeric: true }),
      renderCell: row => row.RS_INITIAL_NO }),
    createTableColumn<RollingStockSummaryRow>({ columnId: 'type', renderHeaderCell: () => translate('rs_summary_type'),
      compare: (a, b) => typeDescription(a).localeCompare(typeDescription(b), language), renderCell: typeDescription }),
    createTableColumn<RollingStockSummaryRow>({ columnId: 'POSITION_IN_TRAIN', renderHeaderCell: () => translate('rs_summary_position'),
      compare: (a, b) => compareNullable(a.POSITION_IN_TRAIN, b.POSITION_IN_TRAIN), renderCell: row => row.POSITION_IN_TRAIN ?? '' }),
    ...([
      ['DERAILED_RS_IND', 'rs_summary_derailed'], ['DG_CAR_IND', 'rs_summary_dg'], ['DG_RELEASED_CAR_IND', 'rs_summary_released'],
    ] as const).map(([field, label]) => createTableColumn<RollingStockSummaryRow>({ columnId: field, renderHeaderCell: () => translate(label),
      compare: (a, b) => compareNullable(a[field], b[field]), renderCell: row => indicator(row[field]) })),
  ]
  const totals: Array<[MessageKey, number]> = [
    ['rs_summary_total_involved', model?.totalInvolved ?? 0], ['rs_summary_total_derailed', model?.totalDerailed ?? 0],
    ['rs_summary_total_dg', model?.totalDgInvolved ?? 0], ['rs_summary_total_released', model?.totalDgReleased ?? 0],
  ]
  return <section className="train-page" aria-label={translate('nav_rolling_stock_summary')} aria-busy={loading}>
    {error && <MessageBar intent="error"><MessageBarBody role="alert">{translate(error)}{' '}<Button disabled={loading} onClick={refresh}>{translate('search_retry')}</Button></MessageBarBody></MessageBar>}
    {loading && <Spinner label={translate('rs_summary_loading')} />}
    {model && <>
      <TrainSelector trains={model.trains.map(train => ({ train }))} sequence={model.selectedTrainSeq} disabled={loading}
        onSelect={next => { setSelectedRow(null); void load(next) }} />
      {model.selectedTrainSeq === null && <MessageBar intent="info"><MessageBarBody>{translate(model.trains.length ? 'train_no_selection' : 'train_no_records')}</MessageBarBody></MessageBar>}
      {model.hasInconsistentDgRelease && <MessageBar intent="warning"><MessageBarBody>{translate('rs_summary_inconsistent_dg')}</MessageBarBody></MessageBar>}
      <section className="occurrence-form-section rs-summary-totals-section" aria-labelledby="rs-summary-totals-title">
        <h2 className="section-head" id="rs-summary-totals-title">{translate('rs_summary_totals')}</h2>
        <dl className="occurrence-form-section-body rs-summary-totals" aria-live="polite">
          {totals.map(([label, value]) => <div key={label}><dt>{translate(label)}</dt><dd>{value}</dd></div>)}
        </dl>
      </section>
      <section className="occurrence-form-section" aria-labelledby="rs-summary-grid-title">
        <h2 className="section-head" id="rs-summary-grid-title">{translate('rs_summary_grid')}</h2>
        <div className="occurrence-form-section-body occurrence-grid-body">
          <TSBDataGrid<RollingStockSummaryRow> key={model.selectedTrainSeq ?? 0} columns={columns} items={model.rollingStocks}
            rowId="RS_INITIAL_SEQ" selectedKeyField="RS_INITIAL_SEQ" selectedKeys={selectedRow === null ? [] : [selectedRow]}
            onRowClicked={row => setSelectedRow(row.RS_INITIAL_SEQ)} defaultSortColumn="POSITION_IN_TRAIN" defaultSortDirection="ascending"
            onRefresh={refresh} perPageLabel={translate('search_results_per_page')} itemLabel={translate('rs_summary_grid')} refreshLabel={translate('btn_refresh')} />
          {!model.rollingStocks.length && <p role="status">{translate('signals_no_records')}</p>}
        </div>
      </section>
    </>}
  </section>
}
