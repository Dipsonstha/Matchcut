import * as React from "react";
import { cva, type VariantProps } from "class-variance-authority";
import { Slot } from "radix-ui";

import { cn } from "@/lib/utils";

const buttonVariants = cva(
  "group/button inline-flex shrink-0 items-center justify-center gap-2 whitespace-nowrap text-[15px] font-semibold outline-none transition-transform select-none active:scale-[0.98] disabled:pointer-events-none focus-visible:ring-3 focus-visible:ring-brand-violet/50 [&_svg]:pointer-events-none [&_svg]:shrink-0",
  {
    variants: {
      variant: {
        primary:
          "rounded-pill bg-brand-violet text-text-on-brand hover:brightness-110 disabled:bg-surface-2 disabled:text-text-disabled disabled:active:scale-100",
        outline:
          "rounded-pill border border-border-subtle bg-transparent text-foreground hover:bg-surface-2 disabled:opacity-40",
        secondaryIcon:
          "rounded-full bg-surface-1 text-foreground hover:bg-surface-2 disabled:opacity-40",
        destructiveText:
          "rounded-md bg-transparent font-normal text-signal-red hover:bg-signal-red/10",
        textLink:
          "rounded-sm bg-transparent font-normal text-text-secondary hover:underline disabled:opacity-40",
      },
      size: {
        default: "h-[52px] px-6",
        lg: "h-14 px-6 text-base",
        icon: "size-11",
        sm: "h-9 px-4 text-sm",
      },
    },
    defaultVariants: {
      variant: "primary",
      size: "default",
    },
  },
);

function Button({
  className,
  variant,
  size,
  asChild = false,
  ...props
}: React.ComponentProps<"button"> &
  VariantProps<typeof buttonVariants> & {
    asChild?: boolean;
  }) {
  const Comp = asChild ? Slot.Root : "button";

  return (
    <Comp
      data-slot="button"
      data-variant={variant}
      data-size={size}
      className={cn(buttonVariants({ variant, size, className }))}
      {...props}
    />
  );
}

export { Button, buttonVariants };
