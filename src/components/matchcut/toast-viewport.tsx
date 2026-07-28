"use client";

import { AnimatePresence, motion } from "framer-motion";

import { useToastStore } from "@/store/toast-store";

export function ToastViewport() {
  const message = useToastStore((state) => state.message);

  return (
    <div className="pointer-events-none absolute inset-x-0 bottom-24 z-50 flex justify-center px-5">
      <AnimatePresence>
        {message ? (
          <motion.div
            initial={{ opacity: 0, y: 8 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: 8 }}
            transition={{ duration: 0.2 }}
            role="status"
            aria-live="assertive"
            className="bg-surface-2 text-foreground shadow-elevation-2 rounded-pill px-4 py-2.5 text-sm font-medium"
          >
            {message}
          </motion.div>
        ) : null}
      </AnimatePresence>
    </div>
  );
}
