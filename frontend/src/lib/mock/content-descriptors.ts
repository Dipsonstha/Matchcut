import type { ContentDescriptor, ContentDescriptorId } from "@/types/matchcut";

export const CONTENT_DESCRIPTORS: ContentDescriptor[] = [
  { id: "intense-scenes", label: "Intense scenes" },
  { id: "strong-language", label: "Strong language" },
  { id: "sexual-content", label: "Sexual content" },
  { id: "substance-use", label: "Substance use" },
  { id: "flashing-lights", label: "Flashing lights" },
];

const DESCRIPTOR_BY_ID = new Map(
  CONTENT_DESCRIPTORS.map((descriptor) => [descriptor.id, descriptor]),
);

export function resolveContentDescriptors(
  ids: ContentDescriptorId[],
): ContentDescriptor[] {
  return ids
    .map((id) => DESCRIPTOR_BY_ID.get(id))
    .filter((d): d is ContentDescriptor => d !== undefined);
}
