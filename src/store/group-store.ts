"use client";

import { create } from "zustand";

export type GroupPhase = "lobby" | "voting" | "results";

export interface GroupParticipantSim {
  id: string;
  name: string;
  avatarColor: string;
  isHost: boolean;
  isLocalUser: boolean;
  hasVoted: boolean;
}

interface GroupState {
  code: string;
  phase: GroupPhase;
  participants: GroupParticipantSim[];
  shortlistMovieIds: number[];
  votes: Record<string, number>;
  countdownSeconds: number;
  winnerMovieId: number | null;

  initSession: (code: string, hostName: string) => void;
  addParticipant: (participant: GroupParticipantSim) => void;
  setShortlist: (movieIds: number[]) => void;
  startVoting: () => void;
  castVote: (participantId: string, movieId: number) => void;
  setCountdown: (seconds: number) => void;
  decrementCountdown: () => void;
  finishVoting: (winnerMovieId: number) => void;
  reset: () => void;
}

const INITIAL_COUNTDOWN_SECONDS = 90;

/** Ephemeral, simulated multiplayer session state - never persisted. */
export const useGroupStore = create<GroupState>((set) => ({
  code: "",
  phase: "lobby",
  participants: [],
  shortlistMovieIds: [],
  votes: {},
  countdownSeconds: INITIAL_COUNTDOWN_SECONDS,
  winnerMovieId: null,

  initSession: (code, hostName) =>
    set({
      code,
      phase: "lobby",
      participants: [
        {
          id: "local",
          name: hostName,
          avatarColor: "#7B61FF",
          isHost: true,
          isLocalUser: true,
          hasVoted: false,
        },
      ],
      votes: {},
      winnerMovieId: null,
      countdownSeconds: INITIAL_COUNTDOWN_SECONDS,
    }),

  addParticipant: (participant) =>
    set((state) => ({ participants: [...state.participants, participant] })),

  setShortlist: (movieIds) => set({ shortlistMovieIds: movieIds }),

  startVoting: () => set({ phase: "voting" }),

  castVote: (participantId, movieId) =>
    set((state) => ({
      votes: { ...state.votes, [participantId]: movieId },
      participants: state.participants.map((participant) =>
        participant.id === participantId
          ? { ...participant, hasVoted: true }
          : participant,
      ),
    })),

  setCountdown: (seconds) => set({ countdownSeconds: seconds }),

  decrementCountdown: () =>
    set((state) => ({
      countdownSeconds: Math.max(0, state.countdownSeconds - 1),
    })),

  finishVoting: (winnerMovieId) => set({ phase: "results", winnerMovieId }),

  reset: () =>
    set({
      code: "",
      phase: "lobby",
      participants: [],
      shortlistMovieIds: [],
      votes: {},
      countdownSeconds: INITIAL_COUNTDOWN_SECONDS,
      winnerMovieId: null,
    }),
}));
