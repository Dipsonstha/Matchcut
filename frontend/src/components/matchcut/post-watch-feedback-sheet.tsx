"use client";

import { Dialog } from "radix-ui";

import { useMoviesByIds } from "@/lib/queries/movies";
import { useFeedbackStore } from "@/store/feedback-store";
import { useToastStore } from "@/store/toast-store";
import type { PostWatchFeedback } from "@/store/feedback-store";

const OPTIONS: { value: PostWatchFeedback; label: string; emoji: string }[] = [
  { value: "loved", label: "Loved it", emoji: "🥰" },
  { value: "fine", label: "It was fine", emoji: "🙂" },
  { value: "not-finished", label: "Didn't finish it", emoji: "🤷" },
];

/**
 * FR-7: a lightweight, dismissible post-watch prompt - deliberately three
 * blunt tap targets rather than a star rating, to maximize response rate.
 * Feeds the completion-rate signal behind the Watch Confidence Score.
 */
export function PostWatchFeedbackSheet() {
  const pendingMovieId = useFeedbackStore((state) => state.pendingMovieId);
  const submitFeedback = useFeedbackStore((state) => state.submitFeedback);
  const dismissPending = useFeedbackStore((state) => state.dismissPending);
  const showToast = useToastStore((state) => state.show);

  const pendingMovieQuery = useMoviesByIds(pendingMovieId ? [pendingMovieId] : []);
  const movie = pendingMovieQuery.data?.[0];

  if (!movie) return null;

  const movieId = movie.id;

  function handleSelect(feedback: PostWatchFeedback) {
    submitFeedback(movieId, feedback);
    showToast("Thanks for the feedback");
  }

  return (
    <Dialog.Root
      open
      onOpenChange={(open) => {
        if (!open) dismissPending();
      }}
    >
      <Dialog.Portal>
        <Dialog.Overlay className="data-[state=open]:animate-in data-[state=open]:fade-in data-[state=closed]:animate-out data-[state=closed]:fade-out fixed inset-0 z-50 bg-black/50" />
        <Dialog.Content className="bg-surface-2 shadow-elevation-2 data-[state=open]:animate-in data-[state=open]:slide-in-from-bottom data-[state=closed]:animate-out data-[state=closed]:slide-out-to-bottom fixed inset-x-0 bottom-0 z-50 rounded-t-2xl p-6 pb-8">
          <div
            className="bg-border-subtle rounded-pill mx-auto mb-4 h-1 w-10"
            aria-hidden="true"
          />
          <Dialog.Title className="text-foreground text-lg font-semibold">
            How was {movie.title}?
          </Dialog.Title>
          <Dialog.Description className="text-text-secondary mt-1 text-sm">
            Your answer helps us recommend better next time.
          </Dialog.Description>

          <div className="mt-5 flex flex-col gap-3">
            {OPTIONS.map((option) => (
              <button
                key={option.value}
                type="button"
                onClick={() => handleSelect(option.value)}
                className="border-border-subtle bg-surface-1 hover:bg-surface-2 text-foreground flex items-center gap-3 rounded-lg border px-4 py-3.5 text-left text-[15px] font-medium transition-colors active:scale-[0.98]"
              >
                <span className="text-xl" aria-hidden="true">
                  {option.emoji}
                </span>
                {option.label}
              </button>
            ))}
          </div>
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  );
}
