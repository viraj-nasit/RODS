import {
  DatePicker,
  registerIcons,
  type ICalloutProps,
  type IDatePickerProps,
} from "@fluentui/react";
import { CalendarRegular } from '@fluentui/react-icons';
import { useMemo } from 'react';

import "./TSBDatePickerV9.css";
import { toLocalDate, formatTsbDate, parseTsbDate } from '../../utils/dateTime';

registerIcons({ icons: { Calendar: <CalendarRegular /> } });

const toIsoDate = (value: Date | null | undefined): string | null =>
  value
    ? `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, "0")}-${String(value.getDate()).padStart(2, "0")}`
    : null;

type InheritedDatePickerProps = Omit<
  IDatePickerProps,
  "value" | "onChange" | "onSelectDate" | "formatDate" | "parseDateFromString"
>;

export interface TSBDatePickerV9Props extends InheritedDatePickerProps {
  /** ISO date string (`YYYY-MM-DD`) or null/empty. */
  value?: string | null;
  /** Called with ISO `YYYY-MM-DD` or null when cleared. */
  onChange?: (value: string | null) => void;
  /**
   * When true (default), calendar renders in-place so Fluent v9 drawers/modals
   * do not trap focus away from the popup.
   */
  doNotLayer?: boolean;
}

export const TSBDatePickerV9: React.FC<TSBDatePickerV9Props> = ({
  value = null,
  onChange,
  placeholder = "dd MMM yyyy",
  allowTextInput = true,
  doNotLayer = true,
  className,
  calloutProps,
  styles,
  ...rest
}) => {
  // Fluent resets typed text when the Date object changes, even for the same day.
  const selectedDate = useMemo(() => toLocalDate(value), [value]);
  const mergedCalloutProps: ICalloutProps = {
    doNotLayer,
    ...calloutProps,
  };

  return (
    <DatePicker
      {...rest}
      className={["tsb-datepicker-v9", className].filter(Boolean).join(" ")}
      styles={{
        root: { width: "100%", minWidth: 0 },
        textField: { width: "100%", minWidth: 0 },
        ...(typeof styles === "object" ? styles : undefined),
      }}
      value={selectedDate}
      formatDate={formatTsbDate}
      parseDateFromString={parseTsbDate}
      placeholder={placeholder}
      allowTextInput={allowTextInput}
      calloutProps={mergedCalloutProps}
      onSelectDate={(date) => onChange?.(toIsoDate(date))}
    />
  );
};

export default TSBDatePickerV9;
