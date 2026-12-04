import type { ReactNode } from "react";
import { ChevronLeft } from "lucide-react";

import { cn } from "@/lib/utils";

interface NavBarProps {
  title?: string;
  onBack?: () => void;
  backLabel?: string;
  trailing?: ReactNode;
  transparent?: boolean;
  className?: string;
}

/**
 * One flexible nav bar covering every variant in the spec (Minimal,
 * Standard, ContextSummary, Transparent-on-scroll) via props/composition
 * rather than separate components.
 */
export function NavBar({
  title,
  onBack,
  backLabel = "Back",
  trailing,
  transparent = false,
  className,
}: NavBarProps) {
  return (
    <header
      className={cn(
        "flex h-14 shrink-0 items-center justify-between px-2",
        !transparent && "bg-background",
        className,
      )}
    >
      <div className="flex min-w-11 items-center justify-start">
        {onBack ? (
          <button
            type="button"
            onClick={onBack}
            aria-label={backLabel}
            className={cn(
              "flex size-11 items-center justify-center rounded-full transition-colors active:scale-95",
              transparent
                ? "bg-black/30 text-white backdrop-blur-sm"
                : "text-foreground hover:bg-surface-1",
            )}
          >
            <ChevronLeft className="size-5" aria-hidden="true" />
          </button>
        ) : null}
      </div>

      {title ? (
        <p
          className={cn(
            "flex-1 truncate px-2 text-center text-[15px] font-semibold",
            transparent ? "text-white" : "text-foreground",
          )}
        >
          {title}
        </p>
      ) : (
        <div className="flex-1" />
      )}

      <div className="flex min-w-11 items-center justify-end gap-2">
        {trailing}
      </div>
    </header>
  );
}
