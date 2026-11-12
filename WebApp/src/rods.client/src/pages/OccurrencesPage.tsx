import { OccurrencesGrid } from '../components/OccurrencesGrid'
import { useLanguage } from '../contexts/LanguageContext'

export const OccurrencesPage = () => {
  const { translate } = useLanguage()
  return <section className="occurrences-page" aria-label={translate('nav_view_my_occurrences')}>
    <h1>{translate('nav_view_my_occurrences')}</h1>
    <OccurrencesGrid />
  </section>
}
