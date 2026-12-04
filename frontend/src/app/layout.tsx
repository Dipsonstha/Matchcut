import type { Metadata, Viewport } from "next";
import { Inter, JetBrains_Mono } from "next/font/google";

import { AppShell } from "@/components/layout/app-shell";
import { ToastViewport } from "@/components/matchcut/toast-viewport";
import { QueryProvider } from "@/components/providers/query-provider";

import "./globals.css";

const inter = Inter({
  variable: "--font-inter",
  subsets: ["latin"],
  display: "swap",
});

const jetbrainsMono = JetBrains_Mono({
  variable: "--font-jetbrains-mono",
  subsets: ["latin"],
  display: "swap",
});

export const metadata: Metadata = {
  title: "MatchCut — Stop searching. Start watching.",
  description:
    "MatchCut is a decision layer for movie streaming: a fast, calm way to decide what to watch, solo or with a group, across every service you already subscribe to.",
};

export const viewport: Viewport = {
  width: "device-width",
  initialScale: 1,
  viewportFit: "cover",
  themeColor: "#0c0c10",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html
      lang="en"
      className={`${inter.variable} ${jetbrainsMono.variable}`}
      suppressHydrationWarning
    >
      <body className="font-sans antialiased">
        <QueryProvider>
          <AppShell>
            {children}
            <ToastViewport />
          </AppShell>
        </QueryProvider>
      </body>
    </html>
  );
}
