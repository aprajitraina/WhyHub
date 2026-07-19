import type { ReactNode } from 'react';
import { motion, type HTMLMotionProps } from 'framer-motion';
import { cn } from '../../lib/cn';
import { tapScale } from '../../design-system/motion';

export type GlowButtonProps = Omit<HTMLMotionProps<'button'>, 'children'> & {
  loading?: boolean;
  leftIcon?: ReactNode;
  children?: ReactNode;
};

export function GlowButton({
  loading = false,
  leftIcon,
  className,
  children,
  disabled,
  ...props
}: GlowButtonProps) {
  const isDisabled = disabled || loading;

  return (
    <motion.button
      type="submit"
      whileHover={
        isDisabled
          ? undefined
          : {
              scale: 1.01,
              boxShadow: '0 0 48px -6px rgba(59, 130, 246, 0.65)',
            }
      }
      whileTap={isDisabled ? undefined : tapScale}
      className={cn(
        'relative w-full overflow-hidden rounded-[var(--radius-button)] px-4 py-3.5 text-sm font-semibold text-white',
        'bg-gradient-to-r from-accent via-accent-dark to-accent-purple',
        'shadow-[0_12px_32px_-10px_rgba(59,130,246,0.55)] transition-shadow duration-300',
        'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-light/70 focus-visible:ring-offset-2 focus-visible:ring-offset-bg-primary',
        'disabled:cursor-not-allowed disabled:opacity-60 disabled:shadow-none',
        className,
      )}
      disabled={isDisabled}
      aria-busy={loading}
      {...props}
    >
      <span className="pointer-events-none absolute inset-0 bg-gradient-to-r from-white/0 via-white/10 to-white/0 opacity-0 transition-opacity duration-300 group-hover:opacity-100" />
      <span className="relative inline-flex items-center justify-center gap-2">
        {loading ? (
          <>
            <svg className="h-4 w-4 animate-spin" viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="3" />
              <path className="opacity-90" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
            </svg>
            {children}
          </>
        ) : (
          <>
            {leftIcon}
            {children}
          </>
        )}
      </span>
    </motion.button>
  );
}
