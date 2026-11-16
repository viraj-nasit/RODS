import { useMemo, useState } from 'react'
import {
  Button,
  DrawerBody,
  DrawerHeader,
  DrawerHeaderTitle,
  OverlayDrawer,
  SearchBox,
  Tooltip,
} from '@fluentui/react-components'
import { ArrowRightRegular, DismissRegular } from '@fluentui/react-icons'
import { useLanguage } from '../../contexts/LanguageContext'
import { useSearch } from '../../contexts/SearchContext'
import './Search.css'

const formatDate = (value: string | null) => (value ? value.slice(0, 10) : '')

export const SearchResultsPanel = () => {
  const { results, isResultsOpen, closeResults, openOccurrence } = useSearch()
  const { translate } = useLanguage()
  const [filter, setFilter] = useState('')

  const visibleResults = useMemo(() => {
    const criterion = filter.trim().toLocaleLowerCase()
    if (!criterion) return results
    return results.filter((item) =>
      [item.occNo, item.occDate, item.accidentType, item.summary].some((value) =>
        (value ?? '').toLocaleLowerCase().includes(criterion),
      ),
    )
  }, [filter, results])

  return (
    <OverlayDrawer
      open={isResultsOpen}
      position="end"
      size="large"
      modalType="modal"
      onOpenChange={(_event, data) => {
        if (!data.open) {
          setFilter('')
          closeResults()
        }
      }}
    >
      <DrawerHeader>
        <DrawerHeaderTitle
          action={
            <Button
              appearance="subtle"
              icon={<DismissRegular />}
              aria-label={translate('btn_close')}
              onClick={() => {
                setFilter('')
                closeResults()
              }}
            />
          }
        >
          {translate('lbl_search_results')}
        </DrawerHeaderTitle>
      </DrawerHeader>
      <DrawerBody>
        <div className="search-results-panel">
          <SearchBox
            placeholder={translate('lbl_filter_search_results')}
            aria-label={translate('lbl_filter_search_results')}
            value={filter}
            onChange={(_event, data) => setFilter(data.value)}
          />
          {visibleResults.length > 0 ? (
            <table className="search-results-table">
              <thead>
                <tr>
                  <th scope="col">{translate('lbl_occurrence')}</th>
                  <th scope="col">{translate('lbl_date')}</th>
                  <th scope="col">{translate('lbl_type')}</th>
                  <th scope="col">
                    <span className="visually-hidden">{translate('lbl_open')}</span>
                  </th>
                </tr>
              </thead>
              <tbody>
                {visibleResults.map((item) => (
                  <tr key={item.occNo} title={item.summary ?? undefined}>
                    <td>{item.occNo}</td>
                    <td>{formatDate(item.occDate)}</td>
                    <td>{item.accidentType ?? ''}</td>
                    <td>
                      <Tooltip content={translate('btn_open_occurrence')} relationship="label">
                        <Button
                          appearance="subtle"
                          size="small"
                          icon={<ArrowRightRegular />}
                          aria-label={`${translate('btn_open_occurrence')} ${item.occNo}`}
                          onClick={() => openOccurrence(item.occNo)}
                        />
                      </Tooltip>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : (
            <p className="search-results-empty" role="status">
              {translate('msg_no_search_results')}
            </p>
          )}
        </div>
      </DrawerBody>
    </OverlayDrawer>
  )
}
