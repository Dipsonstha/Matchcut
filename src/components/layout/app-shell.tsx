import type { ReactNode } from "react";

interface AppShellProps {
  children: ReactNode;
}

/**
 * Full-bleed on mobile viewports (matches the Figma frame 1:1); on larger
 * viewports the app becomes a centered, bordered column instead of stretching
 * edge-to-edge or rendering a literal phone-bezel mockup. Mounted once in the
 * root layout so it never remounts between route changes.
 */
export function AppShell({ children }: AppShellProps) {
  return (
    <div className="app-shell-backdrop min-h-dvh w-full">
      <div className="mx-auto flex min-h-dvh w-full max-w-[480px] justify-center sm:py-8">
        <div className="bg-background sm:border-border-subtle sm:shadow-elevation-2 relative flex min-h-dvh w-full flex-col overflow-hidden sm:min-h-[calc(100dvh-4rem)] sm:rounded-[2rem] sm:border">
          {children}
        </div>
      </div>
    </div>
  );
}
