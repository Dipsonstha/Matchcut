import type { ReactNode } from "react";

import { PostWatchFeedbackSheet } from "@/components/matchcut/post-watch-feedback-sheet";
import { TabBar } from "@/components/matchcut/tab-bar";

export default function TabsLayout({ children }: { children: ReactNode }) {
  return (
    <>
      <div className="flex-1 overflow-y-auto">{children}</div>
      <TabBar />
      <PostWatchFeedbackSheet />
    </>
  );
}
