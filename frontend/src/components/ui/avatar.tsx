import type { CSSProperties } from "react";

import { cn } from "@/lib/utils";

interface AvatarProps {
  name: string;
  color?: string;
  size?: number;
  className?: string;
}

export function Avatar({
  name,
  color = "var(--brand-violet)",
  size = 32,
  className,
}: AvatarProps) {
  const initial = name.trim().charAt(0).toUpperCase() || "?";

  return (
    <div
      className={cn(
        "text-text-on-brand flex shrink-0 items-center justify-center rounded-full font-semibold",
        className,
      )}
      style={
        {
          width: size,
          height: size,
          backgroundColor: color,
          fontSize: size * 0.42,
        } satisfies CSSProperties
      }
      aria-hidden="true"
    >
      {initial}
    </div>
  );
}
