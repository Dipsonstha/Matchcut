import { getStreamingService } from "@/lib/mock/streaming-services";
import { cn } from "@/lib/utils";
import type { StreamingServiceId } from "@/types/matchcut";

interface ServiceTagProps {
  serviceId: StreamingServiceId;
  className?: string;
}

/** Each platform's real brand color at low-opacity fill, per the spec, so
 * tags stay recognizable without turning a list into a logo wall. */
export function ServiceTag({ serviceId, className }: ServiceTagProps) {
  const service = getStreamingService(serviceId);

  return (
    <span
      className={cn(
        "rounded-pill inline-flex items-center px-2.5 py-0.5 text-xs font-semibold",
        className,
      )}
      style={{
        backgroundColor: `color-mix(in oklch, ${service.brandColor} 18%, transparent)`,
        color: service.brandColor,
      }}
    >
      {service.name}
    </span>
  );
}
