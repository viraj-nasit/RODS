import { UnsavedChangesDialog } from "../components/UnsavedChangesDialog";
import {
  type ReactNode,
  useCallback,
  useEffect,
  useMemo,
  useRef,
  useState,
} from "react";
import { useBlocker } from "react-router-dom";
import {
  NavigationGuardContext,
  type DirtyFormRegistration,
} from "./NavigationGuardState";

export const NavigationGuardProvider = ({
  children,
}: {
  children: ReactNode;
}) => {
  const registrations = useRef(new Map<symbol, DirtyFormRegistration>());
  const [saving, setSaving] = useState(false);
  const [confirmationMode, setConfirmationMode] = useState<"save" | "discard">("save");
  const activeDirtyRegistration = useCallback(() => {
    const values = Array.from(registrations.current.values());
    // Nested forms register after their parent page. A clean nested form must not
    // mask unsaved work in an earlier registration.
    return values.reverse().find((registration) => registration.isDirty());
  }, []);
  // Same-location state clears (e.g. mandatory-field highlight cleanup) must not trigger the guard.
  const blocker = useBlocker(
    ({ currentLocation, nextLocation }) =>
      activeDirtyRegistration() !== undefined &&
      (currentLocation.pathname !== nextLocation.pathname ||
        currentLocation.search !== nextLocation.search),
  );

  const register = useCallback((registration: DirtyFormRegistration) => {
    const key = Symbol();
    registrations.current.set(key, registration);
    setConfirmationMode(activeDirtyRegistration()?.confirmationMode ?? "save");
    return () => {
      registrations.current.delete(key);
      setConfirmationMode(activeDirtyRegistration()?.confirmationMode ?? "save");
    };
  }, [activeDirtyRegistration]);

  useEffect(() => {
    const handleBeforeUnload = (event: BeforeUnloadEvent) => {
      if (!activeDirtyRegistration()) return;
      event.preventDefault();
      event.returnValue = "";
    };
    window.addEventListener("beforeunload", handleBeforeUnload);
    return () => window.removeEventListener("beforeunload", handleBeforeUnload);
  }, [activeDirtyRegistration]);

  const saveAndContinue = async () => {
    const registration = activeDirtyRegistration();
    if (!registration) {
      blocker.proceed?.();
      return;
    }
    setSaving(true);
    try {
      if (await registration.save()) blocker.proceed?.();
      else blocker.reset?.();
    } finally {
      setSaving(false);
    }
  };

  const discardAndContinue = () => {
    activeDirtyRegistration()?.discard();
    blocker.proceed?.();
  };

  const value = useMemo(() => ({ register }), [register]);
  const discardOnly = confirmationMode === "discard";

  return (
    <NavigationGuardContext.Provider value={value}>
      {children}
      <UnsavedChangesDialog
        open={blocker.state === "blocked"}
        busy={saving}
        mode={confirmationMode}
        onYes={discardOnly ? discardAndContinue : () => void saveAndContinue()}
        onNo={discardOnly ? () => blocker.reset?.() : discardAndContinue}
        onCancel={() => blocker.reset?.()}
      />
    </NavigationGuardContext.Provider>
  );
};
