import type { MoodOption } from "@/types/matchcut";

export const MOODS: MoodOption[] = [
  { id: "comfort", label: "Comfort", emoji: "🛋️", genreIds: [35, 10751] },
  { id: "comedy", label: "Comedy", emoji: "😂", genreIds: [35] },
  { id: "emotional", label: "Emotional", emoji: "😢", genreIds: [18, 10749] },
  { id: "thriller", label: "Thriller", emoji: "🎭", genreIds: [53, 9648] },
  { id: "romance", label: "Romance", emoji: "🌹", genreIds: [10749] },
  {
    id: "mindbender",
    label: "Mind-bender",
    emoji: "🧠",
    genreIds: [878, 9648],
  },
  { id: "epic", label: "Epic", emoji: "🔥", genreIds: [12, 28, 36] },
];

const MOOD_BY_ID = new Map(MOODS.map((mood) => [mood.id, mood]));

export function getMood(id: MoodOption["id"]): MoodOption {
  const mood = MOOD_BY_ID.get(id);
  if (!mood) {
    throw new Error(`Unknown mood id: ${id}`);
  }
  return mood;
}
