import type { ContentDescriptorId, StreamingServiceId } from "@/types/matchcut";

/**
 * Signals a real product would source from its own recommendation backend,
 * never from TMDb: baseline taste affinity, completion rate, content
 * descriptors, and where a title streams. Keyed by the mock catalog's movie
 * id so the repository layer can join them against `catalog.ts`.
 */
export interface MovieSignals {
  /** Baseline taste-match score (0-100) before personalization is applied. */
  baseAffinity: number;
  /** Baseline share of viewers who finish the title (0-100). */
  baseCompletionRate: number;
  contentDescriptors: ContentDescriptorId[];
  availableOn: StreamingServiceId[];
}

export const MOCK_SIGNALS: Record<number, MovieSignals> = {
  101: {
    baseAffinity: 96,
    baseCompletionRate: 95,
    contentDescriptors: [],
    availableOn: ["netflix"],
  },
  102: {
    baseAffinity: 93,
    baseCompletionRate: 92,
    contentDescriptors: ["sexual-content"],
    availableOn: ["hulu"],
  },
  103: {
    baseAffinity: 90,
    baseCompletionRate: 88,
    contentDescriptors: ["substance-use"],
    availableOn: ["max"],
  },
  104: {
    baseAffinity: 88,
    baseCompletionRate: 88,
    contentDescriptors: ["strong-language"],
    availableOn: ["prime-video"],
  },
  105: {
    baseAffinity: 86,
    baseCompletionRate: 86,
    contentDescriptors: ["sexual-content", "strong-language"],
    availableOn: ["hulu"],
  },
  106: {
    baseAffinity: 84,
    baseCompletionRate: 85,
    contentDescriptors: ["strong-language"],
    availableOn: ["prime-video"],
  },
  107: {
    baseAffinity: 78,
    baseCompletionRate: 74,
    contentDescriptors: ["sexual-content"],
    availableOn: ["netflix"],
  },
  108: {
    baseAffinity: 90,
    baseCompletionRate: 80,
    contentDescriptors: ["intense-scenes", "strong-language"],
    availableOn: ["peacock"],
  },
  109: {
    baseAffinity: 76,
    baseCompletionRate: 78,
    contentDescriptors: ["substance-use"],
    availableOn: ["max"],
  },
  110: {
    baseAffinity: 90,
    baseCompletionRate: 86,
    contentDescriptors: ["strong-language", "intense-scenes"],
    availableOn: ["paramount-plus"],
  },
  111: {
    baseAffinity: 88,
    baseCompletionRate: 92,
    contentDescriptors: [],
    availableOn: ["max"],
  },
  112: {
    baseAffinity: 92,
    baseCompletionRate: 94,
    contentDescriptors: ["intense-scenes"],
    availableOn: ["netflix"],
  },
  113: {
    baseAffinity: 80,
    baseCompletionRate: 82,
    contentDescriptors: ["intense-scenes", "flashing-lights"],
    availableOn: ["max"],
  },
  114: {
    baseAffinity: 82,
    baseCompletionRate: 76,
    contentDescriptors: ["strong-language"],
    availableOn: ["mubi"],
  },
  115: {
    baseAffinity: 89,
    baseCompletionRate: 93,
    contentDescriptors: ["strong-language"],
    availableOn: ["netflix"],
  },
  116: {
    baseAffinity: 91,
    baseCompletionRate: 89,
    contentDescriptors: ["intense-scenes"],
    availableOn: ["max"],
  },
  117: {
    baseAffinity: 87,
    baseCompletionRate: 90,
    contentDescriptors: [],
    availableOn: ["disney-plus"],
  },
  118: {
    baseAffinity: 90,
    baseCompletionRate: 95,
    contentDescriptors: [],
    availableOn: ["peacock"],
  },
  119: {
    baseAffinity: 88,
    baseCompletionRate: 93,
    contentDescriptors: [],
    availableOn: ["disney-plus"],
  },
  120: {
    baseAffinity: 83,
    baseCompletionRate: 72,
    contentDescriptors: ["sexual-content"],
    availableOn: ["mubi"],
  },
  121: {
    baseAffinity: 89,
    baseCompletionRate: 91,
    contentDescriptors: ["strong-language", "intense-scenes"],
    availableOn: ["netflix"],
  },
  122: {
    baseAffinity: 93,
    baseCompletionRate: 92,
    contentDescriptors: ["intense-scenes", "strong-language"],
    availableOn: ["hulu"],
  },
  123: {
    baseAffinity: 78,
    baseCompletionRate: 75,
    contentDescriptors: ["intense-scenes", "flashing-lights"],
    availableOn: ["prime-video"],
  },
  124: {
    baseAffinity: 84,
    baseCompletionRate: 83,
    contentDescriptors: ["sexual-content", "strong-language"],
    availableOn: ["apple-tv-plus"],
  },
  125: {
    baseAffinity: 85,
    baseCompletionRate: 88,
    contentDescriptors: [],
    availableOn: ["disney-plus"],
  },
};
