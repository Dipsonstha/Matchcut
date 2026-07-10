const AVATAR_COLORS = [
  "#7B61FF",
  "#4C6FFF",
  "#12A9A0",
  "#E5A400",
  "#E5484D",
  "#8E4EC6",
];

export function getAvatarColor(seed: string): string {
  let hash = 0;
  for (let i = 0; i < seed.length; i++) {
    hash = (hash * 31 + seed.charCodeAt(i)) >>> 0;
  }
  return AVATAR_COLORS[hash % AVATAR_COLORS.length];
}
