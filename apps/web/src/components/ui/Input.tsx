import {
  forwardRef,
  useState,
  type InputHTMLAttributes,
  type ReactNode,
} from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { cn } from '../../lib/cn';

export type InputProps = Omit<InputHTMLAttributes<HTMLInputElement>, 'size'> & {
  error?: boolean;
  rightElement?: ReactNode;
  onTogglePassword?: () => void;
  showPasswordToggle?: boolean;
};

export const Input = forwardRef<HTMLInputElement, InputProps>(function Input(
  {
    className,
    error,
    rightElement,
    type = 'text',
    showPasswordToggle,
    onTogglePassword,
    ...props
  },
  ref,
) {
  const [revealed, setRevealed] = useState(false);
  const isPassword = type === 'password';
  const resolvedType = isPassword && revealed ? 'text' : type;

  const toggle = () => {
    setRevealed((value) => !value);
    onTogglePassword?.();
  };

  return (
    <div
      className={cn(
        'ds-input-glow flex items-center rounded-[var(--radius-input)] border bg-bg-primary/80 transition-all duration-200',
        error ? 'border-red-400/50' : 'border-border focus-within:border-accent/50',
        className,
      )}
    >
      <input
        ref={ref}
        type={resolvedType}
        className={cn(
          'w-full bg-transparent px-4 py-3 text-sm text-text-primary placeholder:text-text-subtle',
          'outline-none disabled:cursor-not-allowed disabled:opacity-50',
        )}
        {...props}
      />
      {showPasswordToggle && isPassword ? (
        <button
          type="button"
          onClick={toggle}
          className="mr-3 rounded-md p-1 text-text-muted transition-colors hover:text-text-secondary focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-light/50"
          aria-label={revealed ? 'Hide password' : 'Show password'}
        >
          {revealed ? <EyeOffIcon /> : <EyeIcon />}
        </button>
      ) : null}
      {rightElement}
    </div>
  );
});

export function InputError({ message }: { message?: string | null }) {
  return (
    <AnimatePresence mode="wait">
      {message ? (
        <motion.p
          key="error"
          initial={{ opacity: 0, y: -4 }}
          animate={{ opacity: 1, y: 0 }}
          exit={{ opacity: 0, y: -4 }}
          transition={{ duration: 0.2 }}
          className="text-sm text-red-400"
          role="alert"
        >
          {message}
        </motion.p>
      ) : null}
    </AnimatePresence>
  );
}

function EyeIcon() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.75" aria-hidden="true">
      <path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7Z" />
      <circle cx="12" cy="12" r="3" />
    </svg>
  );
}

function EyeOffIcon() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.75" aria-hidden="true">
      <path d="M3 3l18 18M10.5 10.7A3 3 0 0012 15a3 3 0 002.3-1M7.2 7.2C5.4 8.4 4 10 3 12c0 0 3.5 7 9 7 1.7 0 3.2-.5 4.5-1.3M14 9.5A3 3 0 0012 9a3 3 0 00-2.8 2" />
    </svg>
  );
}
