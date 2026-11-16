import {
  DatePicker,
  type ICalloutProps,
  type IDatePickerProps,
} from "@fluentui/react";

import "./TSBDatePickerV9.css";

const MONTH_ABBREVIATIONS = [
  "Jan",
  "Feb",
  "Mar",
  "Apr",
  "May",
  "Jun",
  "Jul",
  "Aug",
  "Sep",
  "Oct",
  "Nov",
  "Dec",
] as const;

const toLocalDate = (value: string | null | undefined): Date | undefined => {
  if (!value) return undefined;
  const [year, month, day] = value.slice(0, 10).split("-").map(Number);
  return year && month && day ? new Date(year, month - 1, day) : undefined;
};

const toIsoDate = (value: Date | null | undefined): string | null =>
  value
    ? `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, "0")}-${String(value.getDate()).padStart(2, "0")}`
    : null;

const formatTsbDate = (value?: Date) =>
  value
    ? `${String(value.getDate()).padStart(2, "0")} ${MONTH_ABBREVIATIONS[value.getMonth()]} ${value.getFullYear()}`
    : "";

const parseTsbDate = (text: string) => {
  const match = text.trim().match(/^(\d{1,2})\s+([A-Za-z]{3})\s+(\d{4})$/);
  if (!match) return null;
  const month = MONTH_ABBREVIATIONS.findIndex(
    (abbr) => abbr.toLowerCase() === match[2].toLowerCase(),
  );
  if (month < 0) return null;
  const day = Number(match[1]);
  const year = Number(match[3]);
  const parsed = new Date(year, month, day);
  return parsed.getFullYear() === year &&
    parsed.getMonth() === month &&
    parsed.getDate() === day
    ? parsed
    : null;
};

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
      value={toLocalDate(value)}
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
