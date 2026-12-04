/** Deterministic, moody gradient pairs used to generate poster/backdrop art
 * placeholders while the app runs on mock data (no external image host). */
const GRADIENTS: Array<[string, string]> = [
  ["#312244", "#1a1520"],
  ["#1f2a3d", "#0d1420"],
  ["#2a1f1f", "#150d0d"],
  ["#1f2a24", "#0d1512"],
  ["#2a2410", "#15120a"],
  ["#241f2a", "#120f15"],
  ["#1f2626", "#0d1212"],
  ["#2a1f2a", "#150d15"],
];

function hashString(value: string): number {
  let hash = 0;
  for (let i = 0; i < value.length; i++) {
    hash = (hash * 31 + value.charCodeAt(i)) | 0;
  }
  return Math.abs(hash);
}

export function getPosterTheme(movieId: string): { from: string; to: string } {
  const [from, to] = GRADIENTS[hashString(movieId) % GRADIENTS.length];
  return { from, to };
}

export function getMonogram(title: string): string {
  const words = title.split(" ").filter(Boolean);
  if (words.length === 0) return "?";
  if (words.length === 1) return words[0].slice(0, 2).toUpperCase();
  return (words[0][0] + words[1][0]).toUpperCase();
}
