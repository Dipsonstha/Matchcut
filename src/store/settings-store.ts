"use client";

import { create } from "zustand";
import { createJSONStorage, persist } from "zustand/middleware";

export type BooleanSettingKey =
  | "pushNotifications"
  | "leavingSoonAlerts"
  | "groupPickInvites"
  | "reduceMotion"
  | "autoAdvance"
  | "familyFiltersEnabled";

interface SettingsState {
  pushNotifications: boolean;
  leavingSoonAlerts: boolean;
  groupPickInvites: boolean;
  reduceMotion: boolean;
  autoAdvance: boolean;
  familyFiltersEnabled: boolean;
  hasHydrated: boolean;
  toggle: (key: BooleanSettingKey) => void;
  setHasHydrated: (value: boolean) => void;
}

export const useSettingsStore = create<SettingsState>()(
  persist(
    (set) => ({
      pushNotifications: true,
      leavingSoonAlerts: true,
      groupPickInvites: true,
      reduceMotion: false,
      autoAdvance: true,
      familyFiltersEnabled: false,
      hasHydrated: false,

      toggle: (key) => set((state) => ({ [key]: !state[key] })),

      setHasHydrated: (value) => set({ hasHydrated: value }),
    }),
    {
      name: "matchcut-settings",
      storage: createJSONStorage(() => localStorage),
      partialize: (state) => ({
        pushNotifications: state.pushNotifications,
        leavingSoonAlerts: state.leavingSoonAlerts,
        groupPickInvites: state.groupPickInvites,
        reduceMotion: state.reduceMotion,
        autoAdvance: state.autoAdvance,
        familyFiltersEnabled: state.familyFiltersEnabled,
      }),
      onRehydrateStorage: () => (state) => {
        state?.setHasHydrated(true);
      },
    },
  ),
);
