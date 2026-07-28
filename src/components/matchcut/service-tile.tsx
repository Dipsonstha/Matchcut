"use client";

import { Check } from "lucide-react";
import { motion } from "framer-motion";

import { cn } from "@/lib/utils";
import type { StreamingService } from "@/types/matchcut";

interface ServiceTileProps {
  service: StreamingService;
  selected: boolean;
  onToggle: () => void;
}

export function ServiceTile({ service, selected, onToggle }: ServiceTileProps) {
  return (
    <motion.button
      type="button"
      role="checkbox"
      aria-checked={selected}
      aria-label={`${service.name}, ${selected ? "selected" : "not selected"}`}
      onClick={onToggle}
      whileTap={{ scale: 0.97 }}
      className={cn(
        "relative flex h-24 w-full flex-col items-center justify-center gap-2 rounded-md transition-colors",
        selected
          ? "border-brand-violet bg-surface-2 border-2"
          : "border-border-subtle bg-surface-1 border",
      )}
    >
      {selected ? (
        <motion.span
          initial={{ scale: 0 }}
          animate={{ scale: 1 }}
          transition={{ type: "spring", duration: 0.25, bounce: 0.5 }}
          className="bg-brand-violet absolute -top-1.5 -right-1.5 flex size-5 items-center justify-center rounded-full"
        >
          <Check className="size-3 text-white" strokeWidth={3} />
        </motion.span>
      ) : null}

      <span
        className="flex size-10 items-center justify-center rounded-full text-base font-bold"
        style={{
          backgroundColor: `color-mix(in oklch, ${service.brandColor} 22%, transparent)`,
          color: service.brandColor,
        }}
        aria-hidden="true"
      >
        {service.monogram}
      </span>
      <span className="text-foreground text-xs font-medium">
        {service.name}
      </span>
    </motion.button>
  );
}
