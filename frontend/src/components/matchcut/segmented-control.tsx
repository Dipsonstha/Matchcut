import { cn } from "@/lib/utils";

interface SegmentedControlOption<T extends string> {
  value: T;
  label: string;
}

interface SegmentedControlProps<T extends string> {
  options: SegmentedControlOption<T>[];
  value: T;
  onChange: (value: T) => void;
}

export function SegmentedControl<T extends string>({
  options,
  value,
  onChange,
}: SegmentedControlProps<T>) {
  return (
    <div className="bg-surface-2 rounded-pill flex p-1">
      {options.map((option) => (
        <button
          key={option.value}
          type="button"
          onClick={() => onChange(option.value)}
          aria-pressed={value === option.value}
          className={cn(
            "rounded-pill flex-1 px-4 py-1.5 text-sm font-medium transition-colors",
            value === option.value
              ? "bg-surface-1 text-foreground"
              : "text-text-secondary",
          )}
        >
          {option.label}
        </button>
      ))}
    </div>
  );
}
