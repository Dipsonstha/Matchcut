"use client";

import { useReducedMotion as useFramerReducedMotion } from "framer-motion";

import { useSettingsStore } from "@/store/settings-store";

/**
 * Combines the OS-level `prefers-reduced-motion` signal with MatchCut's own
 * in-app "Reduce Motion" accessibility toggle (Profile -> Accessibility) -
 * either source is enough to simplify an animation.
 */
export function useReduceMotion(): boolean {
  const systemPrefersReduced = useFramerReducedMotion();
  const userPrefersReduced = useSettingsStore((state) => state.reduceMotion);
  return Boolean(systemPrefersReduced) || userPrefersReduced;
}
