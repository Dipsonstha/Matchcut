import type { StreamingService, StreamingServiceId } from "@/types/matchcut";

export const STREAMING_SERVICES: StreamingService[] = [
  { id: "netflix", name: "Netflix", brandColor: "#E50914", monogram: "N" },
  {
    id: "apple-tv-plus",
    name: "Apple TV+",
    brandColor: "#FFFFFF",
    monogram: "▶",
  },
  { id: "max", name: "Max", brandColor: "#4C6FFF", monogram: "M" },
  { id: "disney-plus", name: "Disney+", brandColor: "#113CCF", monogram: "D+" },
  { id: "hulu", name: "Hulu", brandColor: "#1CE783", monogram: "h" },
  {
    id: "prime-video",
    name: "Prime Video",
    brandColor: "#00A8E1",
    monogram: "P",
  },
  { id: "peacock", name: "Peacock", brandColor: "#12A9A0", monogram: "P" },
  {
    id: "paramount-plus",
    name: "Paramount+",
    brandColor: "#0064FF",
    monogram: "P+",
  },
  { id: "mubi", name: "MUBI", brandColor: "#FFC200", monogram: "M" },
];

const SERVICE_BY_ID = new Map(
  STREAMING_SERVICES.map((service) => [service.id, service]),
);

export function getStreamingService(id: StreamingServiceId): StreamingService {
  const service = SERVICE_BY_ID.get(id);
  if (!service) {
    throw new Error(`Unknown streaming service id: ${id}`);
  }
  return service;
}
