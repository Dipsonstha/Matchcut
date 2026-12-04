"use client";

import { create } from "zustand";
import { createJSONStorage, persist } from "zustand/middleware";

export type PostWatchFeedback = "loved" | "fine" | "not-finished";

interface FeedbackState {
  /** Movie the user just deep-linked out to watch, awaiting a response. */
  pendingMovieId: string | null;
  feedbackByMovieId: Record<string, PostWatchFeedback>;
  hasHydrated: boolean;
  markPendingFeedback: (movieId: string) => void;
  submitFeedback: (movieId: string, feedback: PostWatchFeedback) => void;
  dismissPending: () => void;
  setHasHydrated: (value: boolean) => void;
}

/**
 * Backs FR-7 (post-watch feedback) - the completion-rate signal in the Watch
 * Confidence Score's rationale is meant to be fed by exactly this loop.
 */
export const useFeedbackStore = create<FeedbackState>()(
  persist(
    (set) => ({
      pendingMovieId: null,
      feedbackByMovieId: {},
      hasHydrated: false,

      markPendingFeedback: (movieId) => set({ pendingMovieId: movieId }),

      submitFeedback: (movieId, feedback) =>
        set((state) => ({
          feedbackByMovieId: {
            ...state.feedbackByMovieId,
            [movieId]: feedback,
          },
          pendingMovieId:
            state.pendingMovieId === movieId ? null : state.pendingMovieId,
        })),

      dismissPending: () => set({ pendingMovieId: null }),

      setHasHydrated: (value) => set({ hasHydrated: value }),
    }),
    {
      name: "matchcut-feedback",
      storage: createJSONStorage(() => localStorage),
      partialize: (state) => ({
        pendingMovieId: state.pendingMovieId,
        feedbackByMovieId: state.feedbackByMovieId,
      }),
      onRehydrateStorage: () => (state) => {
        state?.setHasHydrated(true);
      },
    },
  ),
);
