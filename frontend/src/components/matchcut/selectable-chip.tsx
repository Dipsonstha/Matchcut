import { cn } from "@/lib/utils";

interface SelectableChipProps {
  label: string;
  emoji?: string;
  selected: boolean;
  onSelect: () => void;
  fullWidth?: boolean;
  role?: "radio" | "checkbox";
  className?: string;
}

/** The shared pill/chip control behind Home's time-budget and mood
 * selectors - a light preference tap, deliberately not styled like a
 * traditional form control. */
export function SelectableChip({
  label,
  emoji,
  selected,
  onSelect,
  fullWidth = false,
  role = "checkbox",
  className,
}: SelectableChipProps) {
  return (
    <button
      type="button"
      role={role}
      aria-checked={selected}
      onClick={onSelect}
      className={cn(
        "rounded-pill flex items-center justify-center gap-1.5 px-4 py-2.5 text-[15px] font-medium whitespace-nowrap transition-transform active:scale-[0.96]",
        fullWidth && "flex-1",
        selected
          ? "bg-brand-violet text-text-on-brand"
          : "border-border-subtle bg-surface-1 text-foreground border",
        className,
      )}
    >
      {emoji ? <span aria-hidden="true">{emoji}</span> : null}
      {label}
    </button>
  );
}
