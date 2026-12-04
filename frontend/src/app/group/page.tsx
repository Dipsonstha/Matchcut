"use client";

import { useEffect, useMemo, useRef, useState } from "react";
import { useRouter } from "next/navigation";
import { AnimatePresence, motion } from "framer-motion";
import { Copy, QrCode, UsersRound, X } from "lucide-react";

import { ConfirmDialog } from "@/components/matchcut/confirm-dialog";
import { CountdownBar } from "@/components/matchcut/countdown-bar";
import { MoviePoster } from "@/components/matchcut/movie-poster";
import { ShortlistVoteCard } from "@/components/matchcut/shortlist-vote-card";
import { Avatar } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import { useReduceMotion } from "@/hooks/use-reduce-motion";
import { computeWatchConfidence } from "@/lib/matchcut/confidence";
import { generateJoinCode } from "@/lib/matchcut/join-code";
import { getFavoriteGenreIds } from "@/lib/matchcut/taste-profile";
import { getRecommendations } from "@/lib/matchcut/recommend";
import { useMovies, useMoviesByIds } from "@/lib/queries/movies";
import { getStreamingService } from "@/lib/mock/streaming-services";
import { cn } from "@/lib/utils";
import { useFeedbackStore } from "@/store/feedback-store";
import { type GroupParticipantSim, useGroupStore } from "@/store/group-store";
import { useRecommendationStore } from "@/store/recommendation-store";
import { useToastStore } from "@/store/toast-store";
import { useUserStore } from "@/store/user-store";
import type { RecommendationContext } from "@/types/matchcut";
import type { MovieSummary } from "@/types/movie";

const SIMULATED_PARTICIPANTS: Array<
  Pick<GroupParticipantSim, "name" | "avatarColor">
> = [
  { name: "Maya", avatarColor: "#12A9A0" },
  { name: "Jordan", avatarColor: "#E5A400" },
];

const JOIN_SIMULATION_BASE_DELAY_MS = 1400;
const JOIN_SIMULATION_STAGGER_MS = 1500;
const VOTE_SIMULATION_BASE_DELAY_MS = 2200;
const VOTE_SIMULATION_STAGGER_MS = 1800;
const VOTE_SIMULATION_JITTER_MS = 1500;

export default function GroupQuickPickPage() {
  const router = useRouter();

  const name = useUserStore((state) => state.name);
  const subscribedServices = useUserStore((state) => state.subscribedServices);
  const favoriteMovieIds = useUserStore((state) => state.favoriteMovieIds);
  const time = useRecommendationStore((state) => state.time);
  const moods = useRecommendationStore((state) => state.moods);
  const showToast = useToastStore((state) => state.show);
  const reduceMotion = useReduceMotion();

  const code = useGroupStore((state) => state.code);
  const phase = useGroupStore((state) => state.phase);
  const participants = useGroupStore((state) => state.participants);
  const shortlistMovieIds = useGroupStore((state) => state.shortlistMovieIds);
  const votes = useGroupStore((state) => state.votes);
  const countdownSeconds = useGroupStore((state) => state.countdownSeconds);
  const winnerMovieId = useGroupStore((state) => state.winnerMovieId);

  const initSession = useGroupStore((state) => state.initSession);
  const addParticipant = useGroupStore((state) => state.addParticipant);
  const setShortlist = useGroupStore((state) => state.setShortlist);
  const startVoting = useGroupStore((state) => state.startVoting);
  const castVote = useGroupStore((state) => state.castVote);
  const decrementCountdown = useGroupStore((state) => state.decrementCountdown);
  const finishVoting = useGroupStore((state) => state.finishVoting);
  const resetSession = useGroupStore((state) => state.reset);

  const [showQr, setShowQr] = useState(false);
  const [confirmExitOpen, setConfirmExitOpen] = useState(false);
  const votingParticipantsRef = useRef<GroupParticipantSim[]>([]);

  const moviesQuery = useMovies();
  const favoritesQuery = useMoviesByIds(favoriteMovieIds);
  const shortlistQuery = useMoviesByIds(shortlistMovieIds);
  const shortlistMovies = useMemo(
    () => shortlistQuery.data ?? [],
    [shortlistQuery.data],
  );

  const context: RecommendationContext = useMemo(
    () => (time ? { time, moods } : { time: "any", moods: [] }),
    [time, moods],
  );
  const favoriteGenreIds = useMemo(
    () => getFavoriteGenreIds(favoritesQuery.data ?? []),
    [favoritesQuery.data],
  );

  // Start a fresh simulated session each time this screen is entered.
  useEffect(() => {
    initSession(generateJoinCode(), name);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  // Simulate other participants joining, staggered, while in the lobby.
  useEffect(() => {
    if (phase !== "lobby") return;
    const timers = SIMULATED_PARTICIPANTS.map((participant, index) =>
      setTimeout(
        () => {
          addParticipant({
            id: `sim-${index}`,
            name: participant.name,
            avatarColor: participant.avatarColor,
            isHost: false,
            isLocalUser: false,
            hasVoted: false,
          });
        },
        JOIN_SIMULATION_BASE_DELAY_MS + index * JOIN_SIMULATION_STAGGER_MS,
      ),
    );
    return () => timers.forEach(clearTimeout);
  }, [phase, addParticipant]);

  // Countdown ticks once per second during voting.
  useEffect(() => {
    if (phase !== "voting") return;
    const interval = setInterval(decrementCountdown, 1000);
    return () => clearInterval(interval);
  }, [phase, decrementCountdown]);

  // Snapshot who needs a simulated vote the moment voting begins.
  useEffect(() => {
    if (phase === "voting") {
      votingParticipantsRef.current = participants.filter(
        (participant) => !participant.isLocalUser,
      );
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [phase]);

  // Simulate the rest of the group voting in, at staggered random intervals.
  useEffect(() => {
    if (phase !== "voting" || shortlistMovieIds.length === 0) return;
    const timers = votingParticipantsRef.current.map((participant, index) =>
      setTimeout(
        () => {
          const randomMovieId =
            shortlistMovieIds[
              Math.floor(Math.random() * shortlistMovieIds.length)
            ];
          castVote(participant.id, randomMovieId);
        },
        VOTE_SIMULATION_BASE_DELAY_MS +
          index * VOTE_SIMULATION_STAGGER_MS +
          Math.random() * VOTE_SIMULATION_JITTER_MS,
      ),
    );
    return () => timers.forEach(clearTimeout);
  }, [phase, shortlistMovieIds, castVote]);

  // Resolve the winner once everyone has voted, or the countdown runs out.
  useEffect(() => {
    if (phase !== "voting") return;
    const allVoted =
      participants.length > 0 && participants.every((p) => p.hasVoted);
    const timeIsUp = countdownSeconds <= 0;
    if (!allVoted && !timeIsUp) return;

    const tally = new Map<string, number>();
    Object.values(votes).forEach((movieId) => {
      tally.set(movieId, (tally.get(movieId) ?? 0) + 1);
    });
    const maxVotes = Math.max(0, ...Array.from(tally.values()));
    const topMovieIds = shortlistMovieIds.filter(
      (id) => (tally.get(id) ?? 0) === maxVotes,
    );

    const winnerId =
      topMovieIds.length === 1
        ? topMovieIds[0]
        : topMovieIds
            .map((id) => {
              const movie = shortlistMovies.find((m) => m.id === id);
              const score = movie
                ? computeWatchConfidence(movie, context, favoriteGenreIds).overall
                : 0;
              return { id, score };
            })
            .sort((a, b) => b.score - a.score)[0].id;

    finishVoting(winnerId);
  }, [
    phase,
    votes,
    participants,
    countdownSeconds,
    shortlistMovieIds,
    shortlistMovies,
    context,
    favoriteGenreIds,
    finishVoting,
  ]);

  function handleStart() {
    const recommendations = getRecommendations({
      movies: moviesQuery.data ?? [],
      context,
      subscribedServices,
      favoriteGenreIds,
      limit: 3,
    });
    setShortlist(recommendations.map((r) => r.movie.id));
    startVoting();
  }

  function handleExit() {
    resetSession();
    router.push("/home");
  }

  function handleRequestExit() {
    if (participants.length > 1) {
      setConfirmExitOpen(true);
    } else {
      handleExit();
    }
  }

  async function handleCopyCode() {
    if (typeof navigator !== "undefined" && navigator.clipboard) {
      await navigator.clipboard.writeText(code.replace(/\s/g, ""));
      showToast("Code copied");
    }
  }

  const localParticipant = participants.find((p) => p.isLocalUser);
  const remainingVoters = participants.filter((p) => !p.hasVoted).length;

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-1 flex-col overflow-y-auto px-5 py-5 lg:px-8">
      {phase === "lobby" ? (
        <div className="flex flex-1 flex-col gap-8">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <UsersRound
                className="text-foreground size-5"
                strokeWidth={1.5}
              />
              <h1 className="text-foreground text-lg font-semibold">
                Group Quick Pick
              </h1>
            </div>
            <button
              type="button"
              onClick={handleRequestExit}
              aria-label="Close"
              className="hover:bg-surface-1 flex size-9 items-center justify-center rounded-full"
            >
              <X className="text-text-secondary size-5" aria-hidden="true" />
            </button>
          </div>

          <motion.div
            className="bg-surface-1 border-brand-violet/40 flex flex-col items-center gap-4 rounded-xl border p-6"
            animate={
              reduceMotion
                ? { boxShadow: "var(--shadow-elevation-2)" }
                : {
                    boxShadow: [
                      "var(--shadow-elevation-2)",
                      "var(--shadow-elevation-2), var(--shadow-glow-brand)",
                      "var(--shadow-elevation-2)",
                    ],
                  }
            }
            transition={{ duration: 2, repeat: Infinity, ease: "easeInOut" }}
          >
            <p className="text-text-secondary text-xs font-medium tracking-wide uppercase">
              Share this code
            </p>

            <div className="bg-surface-2 rounded-pill flex p-1">
              <button
                type="button"
                onClick={() => setShowQr(false)}
                className={cn(
                  "rounded-pill px-4 py-1.5 text-sm font-medium transition-colors",
                  !showQr
                    ? "bg-surface-1 text-foreground"
                    : "text-text-secondary",
                )}
              >
                Code
              </button>
              <button
                type="button"
                onClick={() => setShowQr(true)}
                className={cn(
                  "rounded-pill px-4 py-1.5 text-sm font-medium transition-colors",
                  showQr
                    ? "bg-surface-1 text-foreground"
                    : "text-text-secondary",
                )}
              >
                QR
              </button>
            </div>

            {showQr ? (
              <div className="flex flex-col items-center gap-2 py-2">
                <QrCode
                  className="text-foreground size-24"
                  strokeWidth={1}
                  aria-hidden="true"
                />
                <p className="text-text-secondary text-xs">
                  Scan to join session {code}
                </p>
              </div>
            ) : (
              <p className="text-foreground font-mono text-4xl font-medium tracking-[0.15em]">
                {code}
              </p>
            )}

            <button
              type="button"
              onClick={handleCopyCode}
              className="text-brand-violet flex items-center gap-1.5 text-sm font-semibold"
            >
              <Copy className="size-4" aria-hidden="true" />
              Copy code
            </button>
          </motion.div>

          <div className="flex flex-col gap-3">
            <p className="text-text-secondary text-sm font-medium">
              {participants.length} of 3 joined
            </p>
            <div className="flex items-center">
              <AnimatePresence>
                {participants.map((participant, index) => (
                  <motion.div
                    key={participant.id}
                    initial={{ scale: 0, opacity: 0 }}
                    animate={{ scale: 1, opacity: 1 }}
                    transition={{ type: "spring", duration: 0.3, bounce: 0.5 }}
                    style={{ marginLeft: index === 0 ? 0 : -8, zIndex: index }}
                  >
                    <Avatar
                      name={participant.name}
                      color={participant.avatarColor}
                      size={40}
                      className="border-background border-2"
                    />
                  </motion.div>
                ))}
              </AnimatePresence>
              {participants.length < 3 ? (
                <p className="text-text-secondary ml-3 text-sm">
                  Waiting for {3 - participants.length} more…
                </p>
              ) : null}
            </div>
          </div>

          <div className="flex-1" />

          <Button
            className="w-full"
            disabled={participants.length < 2 || !moviesQuery.data}
            onClick={handleStart}
          >
            Start Quick Pick
          </Button>
        </div>
      ) : null}

      {phase === "voting" ? (
        <div className="flex flex-1 flex-col gap-5">
          <CountdownBar secondsLeft={countdownSeconds} totalSeconds={90} />

          <div className="flex flex-col gap-4">
            {shortlistMovies.map((movie) => (
              <ShortlistVoteCard
                key={movie.id}
                movie={movie}
                isMyVote={votes.local === movie.id}
                disabled={Boolean(localParticipant?.hasVoted)}
                dimmed={
                  Boolean(localParticipant?.hasVoted) &&
                  votes.local !== movie.id
                }
                onVote={() => castVote("local", movie.id)}
              />
            ))}
          </div>

          {localParticipant?.hasVoted && remainingVoters > 0 ? (
            <p
              role="status"
              className="text-text-secondary text-center text-sm"
            >
              Waiting for {remainingVoters} more…
            </p>
          ) : null}
        </div>
      ) : null}

      {phase === "results" && winnerMovieId ? (
        <GroupResults
          winnerMovieId={winnerMovieId}
          shortlistMovies={shortlistMovies}
          votes={votes}
          onDone={handleExit}
        />
      ) : null}

      <ConfirmDialog
        open={confirmExitOpen}
        onOpenChange={setConfirmExitOpen}
        title="Leave this Quick Pick?"
        description="The others in this session will lose their spot."
        confirmLabel="Leave"
        destructive
        onConfirm={handleExit}
      />
    </div>
  );
}

interface GroupResultsProps {
  winnerMovieId: string;
  shortlistMovies: MovieSummary[];
  votes: Record<string, string>;
  onDone: () => void;
}

const VOTE_BAR_COLORS = [
  "var(--brand-violet)",
  "var(--signal-green)",
  "var(--signal-amber)",
];

function GroupResults({
  winnerMovieId,
  shortlistMovies,
  votes,
  onDone,
}: GroupResultsProps) {
  const showToast = useToastStore((state) => state.show);
  const markPendingFeedback = useFeedbackStore(
    (state) => state.markPendingFeedback,
  );
  const totalVotes = Object.keys(votes).length;
  const winner = shortlistMovies.find((movie) => movie.id === winnerMovieId);
  const service = winner?.availableOn[0]
    ? getStreamingService(winner.availableOn[0])
    : undefined;

  function handleWatchClick() {
    if (!service || !winner) return;
    showToast(`Opening in ${service.name}…`);
    markPendingFeedback(winner.id);
  }

  return (
    <div className="flex flex-1 flex-col gap-6">
      <div className="flex items-center justify-between">
        <h1 className="text-foreground text-lg font-semibold">
          The group picked
        </h1>
        <button
          type="button"
          onClick={onDone}
          aria-label="Done"
          className="hover:bg-surface-1 flex size-9 items-center justify-center rounded-full"
        >
          <X className="text-text-secondary size-5" aria-hidden="true" />
        </button>
      </div>

      <div className="flex flex-col gap-3">
        {shortlistMovies.map((movie) => {
          const isWinner = movie.id === winnerMovieId;
          return (
            <motion.div
              key={movie.id}
              animate={{
                scale: isWinner ? 1.02 : 1,
                opacity: isWinner ? 1 : 0.4,
              }}
              transition={{ duration: 0.3 }}
              className="relative h-36 overflow-hidden rounded-lg"
            >
              <MoviePoster
                movieId={movie.id}
                title={movie.title}
                posterPath={movie.backdropPath ?? movie.posterPath}
                variant="backdrop"
                className="h-full w-full"
                sizes="480px"
              />
              <div
                className="from-background/95 via-background/20 absolute inset-0 bg-gradient-to-t to-transparent"
                aria-hidden="true"
              />
              <p className="text-foreground absolute right-3 bottom-3 left-3 text-base font-bold">
                {movie.title}
              </p>
            </motion.div>
          );
        })}
      </div>

      <div className="flex flex-col gap-2">
        <div className="rounded-pill flex h-3 w-full overflow-hidden">
          {shortlistMovies.map((movie, index) => {
            const count = Object.values(votes).filter(
              (v) => v === movie.id,
            ).length;
            const percent = totalVotes > 0 ? (count / totalVotes) * 100 : 0;
            if (percent <= 0) return null;
            return (
              <div
                key={movie.id}
                style={{
                  width: `${percent}%`,
                  backgroundColor:
                    VOTE_BAR_COLORS[index % VOTE_BAR_COLORS.length],
                }}
              />
            );
          })}
        </div>
        <p className="text-text-secondary text-xs">
          {totalVotes} {totalVotes === 1 ? "vote" : "votes"} counted
        </p>
      </div>

      <div className="flex-1" />

      <Button className="w-full" onClick={handleWatchClick} disabled={!service}>
        {service ? `Watch on ${service.name}` : "No longer available"}
      </Button>
    </div>
  );
}
