import type { ReactNode } from "react";
import { ChevronRight } from "lucide-react";
import type { LucideIcon } from "lucide-react";

import { Switch } from "@/components/ui/switch";
import { cn } from "@/lib/utils";

export function SettingsGroup({ children }: { children: ReactNode }) {
  return (
    <div className="divide-border-subtle bg-surface-1 divide-y overflow-hidden rounded-lg">
      {children}
    </div>
  );
}

export function SettingsSectionLabel({ children }: { children: ReactNode }) {
  return (
    <p className="text-text-secondary px-1 text-xs font-medium tracking-wide uppercase">
      {children}
    </p>
  );
}

interface SettingsNavRowProps {
  icon: LucideIcon;
  label: string;
  subtitle?: string;
  onClick: () => void;
  trailing?: ReactNode;
}

export function SettingsNavRow({
  icon: Icon,
  label,
  subtitle,
  onClick,
  trailing,
}: SettingsNavRowProps) {
  return (
    <button
      type="button"
      onClick={onClick}
      className="hover:bg-surface-2 flex w-full items-center gap-3 px-4 py-3 text-left transition-colors"
    >
      <Icon
        className="text-text-secondary size-5 shrink-0"
        strokeWidth={1.5}
        aria-hidden="true"
      />
      <div className="min-w-0 flex-1">
        <p className="text-foreground text-[15px]">{label}</p>
        {subtitle ? (
          <p className="text-text-secondary truncate text-xs">{subtitle}</p>
        ) : null}
      </div>
      {trailing}
      <ChevronRight
        className="text-text-secondary size-4 shrink-0"
        aria-hidden="true"
      />
    </button>
  );
}

interface SettingsValueRowProps {
  icon: LucideIcon;
  label: string;
  value: string;
}

export function SettingsValueRow({
  icon: Icon,
  label,
  value,
}: SettingsValueRowProps) {
  return (
    <div className="flex items-center gap-3 px-4 py-3">
      <Icon
        className="text-text-secondary size-5 shrink-0"
        strokeWidth={1.5}
        aria-hidden="true"
      />
      <p className="text-foreground flex-1 text-[15px]">{label}</p>
      <p className="text-text-secondary text-sm">{value}</p>
    </div>
  );
}

interface SettingsToggleRowProps {
  icon: LucideIcon;
  label: string;
  checked: boolean;
  onCheckedChange: (checked: boolean) => void;
  disabled?: boolean;
  disabledCaption?: string;
  trailing?: ReactNode;
}

export function SettingsToggleRow({
  icon: Icon,
  label,
  checked,
  onCheckedChange,
  disabled = false,
  disabledCaption,
  trailing,
}: SettingsToggleRowProps) {
  return (
    <div
      className={cn(
        "flex items-center gap-3 px-4 py-3",
        disabled && "opacity-40",
      )}
    >
      <Icon
        className="text-text-secondary size-5 shrink-0"
        strokeWidth={1.5}
        aria-hidden="true"
      />
      <div className="min-w-0 flex-1">
        <p className="text-foreground text-[15px]">{label}</p>
        {disabled && disabledCaption ? (
          <p className="text-text-secondary text-xs">{disabledCaption}</p>
        ) : null}
      </div>
      {trailing}
      <Switch
        checked={checked}
        onCheckedChange={onCheckedChange}
        disabled={disabled}
        aria-label={label}
      />
    </div>
  );
}
