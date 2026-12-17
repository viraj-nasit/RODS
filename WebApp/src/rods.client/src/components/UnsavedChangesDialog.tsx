import {
  Button,
  Dialog,
  DialogActions,
  DialogBody,
  DialogContent,
  DialogSurface,
  DialogTitle,
} from "@fluentui/react-components";
import { useLanguage } from "../contexts/LanguageContext";

interface UnsavedChangesDialogProps {
  open: boolean;
  busy?: boolean;
  saveDisabled?: boolean;
  onYes: () => void;
  onNo: () => void;
  onCancel: () => void;
}

export const UnsavedChangesDialog = ({
  open,
  busy = false,
  saveDisabled = false,
  onYes,
  onNo,
  onCancel,
}: UnsavedChangesDialogProps) => {
  const { translate } = useLanguage();

  return (
    <Dialog
      open={open}
      onOpenChange={(_, data) => {
        if (!data.open && !busy) onCancel();
      }}
    >
      <DialogSurface>
        <DialogBody>
          <DialogTitle>{translate("dlg_unsaved_title")}</DialogTitle>
          <DialogContent>
            {translate("dlg_unsaved_save_message")}
          </DialogContent>
          <DialogActions>
            <Button appearance="primary" disabled={busy || saveDisabled} onClick={onYes}>
              {translate("btn_yes")}
            </Button>
            <Button appearance="secondary" disabled={busy} onClick={onNo}>
              {translate("btn_no")}
            </Button>
          </DialogActions>
        </DialogBody>
      </DialogSurface>
    </Dialog>
  );
};
