import type { MoodOption } from "@/types/matchcut";

export const MOODS: MoodOption[] = [
  { id: "comfort", label: "Comfort", emoji: "🛋️", genreSlugs: ["comedy", "family"] },
  { id: "comedy", label: "Comedy", emoji: "😂", genreSlugs: ["comedy"] },
  { id: "emotional", label: "Emotional", emoji: "😢", genreSlugs: ["drama", "romance"] },
  { id: "thriller", label: "Thriller", emoji: "🎭", genreSlugs: ["thriller", "mystery"] },
  { id: "romance", label: "Romance", emoji: "🌹", genreSlugs: ["romance"] },
  {
    id: "mindbender",
    label: "Mind-bender",
    emoji: "🧠",
    genreSlugs: ["science-fiction", "mystery"],
  },
  { id: "epic", label: "Epic", emoji: "🔥", genreSlugs: ["adventure", "action", "history"] },
];

const MOOD_BY_ID = new Map(MOODS.map((mood) => [mood.id, mood]));

export function getMood(id: MoodOption["id"]): MoodOption {
  const mood = MOOD_BY_ID.get(id);
  if (!mood) {
    throw new Error(`Unknown mood id: ${id}`);
  }
  return mood;
}
