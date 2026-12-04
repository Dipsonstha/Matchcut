"use client";

import { create } from "zustand";

interface ToastState {
  message: string | null;
  show: (message: string, durationMs?: number) => void;
}

let hideTimer: ReturnType<typeof setTimeout> | null = null;
const DEFAULT_DURATION_MS = 2200;

export const useToastStore = create<ToastState>((set) => ({
  message: null,
  show: (message, durationMs = DEFAULT_DURATION_MS) => {
    if (hideTimer) clearTimeout(hideTimer);
    set({ message });
    hideTimer = setTimeout(() => set({ message: null }), durationMs);
  },
}));
