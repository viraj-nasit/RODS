import { useState } from 'react'
import {
  Button,
  DrawerBody,
  DrawerHeader,
  DrawerHeaderTitle,
  Field,
  Input,
  OverlayDrawer,
} from '@fluentui/react-components'
import { DismissRegular, SearchRegular } from '@fluentui/react-icons'
import { useLanguage } from '../../contexts/LanguageContext'
import { useSearch } from '../../contexts/SearchContext'

export const FindOccurrence = () => {
  const { isFindOpen, closeFind, isSearching, search } = useSearch()
  const { translate } = useLanguage()
  const [criteria, setCriteria] = useState('')

  const submit = () => {
    void search(criteria)
  }

  return (
    <OverlayDrawer
      open={isFindOpen}
      position="end"
      size="medium"
      modalType="modal"
      onOpenChange={(_event, data) => {
        if (!data.open) closeFind()
      }}
    >
      <DrawerHeader>
        <DrawerHeaderTitle
          action={
            <Button
              appearance="subtle"
              icon={<DismissRegular />}
              aria-label={translate('btn_close')}
              onClick={closeFind}
            />
          }
        >
          {translate('lbl_find_occurrence')}
        </DrawerHeaderTitle>
      </DrawerHeader>
      <DrawerBody>
        <form
          className="find-occurrence-form"
          onSubmit={(event) => {
            event.preventDefault()
            submit()
          }}
        >
          <Field
            label={translate('lbl_occurrence_number')}
            hint={translate('lbl_find_occurrence_hint')}
          >
            <Input
              aria-label={translate('lbl_occurrence_number')}
              value={criteria}
              disabled={isSearching}
              onChange={(_event, data) => setCriteria(data.value)}
            />
          </Field>
          <Button
            type="submit"
            appearance="primary"
            icon={<SearchRegular />}
            disabled={isSearching}
          >
            {isSearching ? translate('lbl_searching') : translate('lbl_search')}
          </Button>
        </form>
      </DrawerBody>
    </OverlayDrawer>
  )
}
