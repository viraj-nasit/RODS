import { useLanguage } from '../../contexts/LanguageContext'
import { useSearch } from '../../contexts/SearchContext'
import { OccurrencesGrid } from '../OccurrencesGrid'
import { SearchOccurrencesPanel } from '../SearchOccurrences'

export const FindOccurrence = () => {
  const { isFindOpen, closeFind, search, searchResults, clearResults,
    occurrenceNumber, setOccurrenceNumber } = useSearch()
  const { translate } = useLanguage()

  return (
    <SearchOccurrencesPanel open={isFindOpen} onOpenChange={(open) => { if (!open) closeFind() }}
      onSearch={search} onClear={clearResults}
      occurrenceNumber={occurrenceNumber} onOccurrenceNumberChange={setOccurrenceNumber}>
      {searchResults && (
        <section className="occurrence-search-results" aria-label={translate('lbl_search_results')}>
          <OccurrencesGrid key={JSON.stringify(searchResults.criteria)} criteria={searchResults.criteria}
            initialResult={searchResults.initialResult} onOpen={closeFind} />
        </section>
      )}
    </SearchOccurrencesPanel>
  )
}
