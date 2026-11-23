import { createContext } from "react";

export type DirtyFormRegistration = {
  isDirty: () => boolean;
  save: () => Promise<boolean>;
  discard: () => void;
  confirmationMode?: "save" | "discard";
};

export type NavigationGuardContextValue = {
  register: (registration: DirtyFormRegistration) => () => void;
};

export const NavigationGuardContext =
  createContext<NavigationGuardContextValue | null>(null);
