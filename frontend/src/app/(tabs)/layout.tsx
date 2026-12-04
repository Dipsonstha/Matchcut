import type { ReactNode } from "react";

import { PostWatchFeedbackSheet } from "@/components/matchcut/post-watch-feedback-sheet";
import { SideNav } from "@/components/matchcut/side-nav";
import { TabBar } from "@/components/matchcut/tab-bar";

export default function TabsLayout({ children }: { children: ReactNode }) {
  return (
    <div className="flex min-h-dvh flex-1 flex-col md:flex-row">
      <SideNav />
      <div className="flex flex-1 flex-col overflow-hidden">
        <div className="flex-1 overflow-y-auto">{children}</div>
        <TabBar />
      </div>
      <PostWatchFeedbackSheet />
    </div>
  );
}
