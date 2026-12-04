import type { ReactNode } from "react";

interface AppShellProps {
  children: ReactNode;
}

/**
 * Full-bleed on mobile viewports (matches the original mobile frame 1:1).
 * From md upward this is a real web layout, not a phone mockup stretched to
 * fit: full viewport width, capped at a comfortable reading/content max-width
 * so it doesn't sprawl edge-to-edge on ultra-wide monitors. Mounted once in
 * the root layout so it never remounts between route changes.
 */
export function AppShell({ children }: AppShellProps) {
  return (
    <div className="app-shell-backdrop min-h-dvh w-full">
      <div className="bg-background mx-auto flex min-h-dvh w-full max-w-[1600px] flex-col">
        {children}
      </div>
    </div>
  );
}
