import {
  Toolbar,
  ToolbarButton,
  ToolbarDivider,
  Tooltip,
  type ToolbarButtonProps,
} from '@fluentui/react-components'
import {
  CheckmarkRegular,
  FolderRegular,
  PersonArrowRightRegular,
  SaveRegular,
  WarningRegular,
} from '@fluentui/react-icons'
import { useLanguage } from '../../contexts/LanguageContext'
import { useOccurrenceToolbarActions } from '../../contexts/OccurrencePageActions'

// Temporarily hide these header actions pending UX review; retain their handlers.
const showCancelAndRefresh = false

const DisabledAction = ({
  label,
  icon,
}: {
  label: string
  icon: ToolbarButtonProps['icon']
}) => (
  <Tooltip content={label} relationship="label">
    <span>
      <ToolbarButton
        className="toolbar-action-btn"
        appearance="subtle"
        icon={icon}
        aria-label={label}
        disabled
      />
    </span>
  </Tooltip>
)

const PageAction = ({
  label,
  enabled,
  onClick,
}: {
  label: string
  enabled: boolean
  onClick: () => void
}) => (
  <Tooltip content={label} relationship="label">
    <ToolbarButton
      className="toolbar-action-btn toolbar-action-btn--text"
      appearance="subtle"
      aria-label={label}
      disabled={!enabled}
      onClick={onClick}
    >
      {label}
    </ToolbarButton>
  </Tooltip>
)

export const OccurrenceTools = () => {
  const {
    showCancel, cancelEnabled, showRefresh, refreshEnabled, showSave, saveEnabled,
    mandatoryEnabled, cancel, refresh, save, checkMandatory,
  } = useOccurrenceToolbarActions()
  const { translate } = useLanguage()

  return (
    <div className="occurrence-tools">
      <Toolbar className="app-toolbar" aria-label={translate('lbl_occurrence_toolbar')}>
        {showCancelAndRefresh && showCancel ? (
          <PageAction label={translate('lbl_cancel')} enabled={cancelEnabled} onClick={cancel} />
        ) : null}
        {showCancelAndRefresh && showRefresh ? (
          <PageAction label={translate('btn_refresh')} enabled={refreshEnabled} onClick={refresh} />
        ) : null}
        {showSave ? (
          <Tooltip content={translate('btn_save_tooltip')} relationship="label">
            <ToolbarButton
              className="toolbar-action-btn"
              appearance="subtle"
              icon={<SaveRegular />}
              aria-label={translate('btn_save_tooltip')}
              disabled={!saveEnabled}
              onClick={save}
            />
          </Tooltip>
        ) : (
          <DisabledAction label={translate('btn_save_tooltip')} icon={<SaveRegular />} />
        )}
        <ToolbarDivider />
        <Tooltip content={translate('btn_warning_tooltip')} relationship="label">
          <ToolbarButton className="toolbar-action-btn" appearance="subtle" icon={<WarningRegular />}
            aria-label={translate('btn_warning_tooltip')} disabled={!mandatoryEnabled} onClick={checkMandatory} />
        </Tooltip>
        <ToolbarDivider />
        <DisabledAction
          label={translate('btn_release')}
          icon={<PersonArrowRightRegular fontSize={24} aria-hidden="true" />}
        />
        <ToolbarDivider />
        <DisabledAction
          label={translate('btn_closeout_tooltip')}
          icon={
            <span className="toolbar-status-icon" aria-hidden="true">
              <FolderRegular />
              <CheckmarkRegular className="toolbar-status-check" />
            </span>
          }
        />
      </Toolbar>
    </div>
  )
}
