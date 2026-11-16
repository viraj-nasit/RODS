import {
  MessageBar,
  MessageBarBody,
  type MessageBarProps,
} from "@fluentui/react-components";
import { ErrorCircleRegular } from "@fluentui/react-icons";
import type { MouseEvent } from "react";
import "./ValidationSummaryBanner.css";

export interface ValidationSummaryItem {
  key: string;
  message: string;
  label?: string;
  href?: string;
  onSelect?: () => void;
}

interface ValidationSummaryBannerProps {
  title?: string;
  items: readonly ValidationSummaryItem[];
  intent?: MessageBarProps["intent"];
  className?: string;
  listClassName?: string;
}

const ValidationSummaryBanner: React.FC<ValidationSummaryBannerProps> = ({
  title,
  items,
  intent = "error",
  className,
  listClassName,
}) => {
  if (!items.length) return null;

  const select = (
    event: MouseEvent<HTMLAnchorElement>,
    item: ValidationSummaryItem,
  ) => {
    if (!item.onSelect) return;
    event.preventDefault();
    item.onSelect();
  };

  return (
    <MessageBar
      intent={intent}
      icon={null}
      className={["validation-summary-banner", className]
        .filter(Boolean)
        .join(" ")}
    >
      <MessageBarBody>
        {title && <strong>{title}</strong>}
        <ul
          className={["validation-summary-list", listClassName]
            .filter(Boolean)
            .join(" ")}
        >
          {items.map((item) => {
            const content = (
              <>
                <ErrorCircleRegular
                  className="validation-summary-icon"
                  aria-hidden="true"
                />
                <span>
                  {item.label ? `${item.label}: ` : ""}
                  {item.message}
                </span>
              </>
            );
            return (
              <li key={item.key}>
                {item.href || item.onSelect ? (
                  <a
                    className="validation-summary-entry validation-summary-entry--link"
                    href={item.href ?? "#"}
                    onClick={(event) => select(event, item)}
                  >
                    {content}
                  </a>
                ) : (
                  <span className="validation-summary-entry">{content}</span>
                )}
              </li>
            );
          })}
        </ul>
      </MessageBarBody>
    </MessageBar>
  );
};

export default ValidationSummaryBanner;
