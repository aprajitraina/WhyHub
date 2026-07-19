import type { ReactNode } from 'react';
import { cn } from '../../lib/cn';
import { Input, InputError } from './Input';

export type FormFieldProps = {
  id: string;
  label: string;
  type?: string;
  value: string;
  onChange: (value: string) => void;
  autoComplete?: string;
  error?: string | null;
  hint?: string;
  showPasswordToggle?: boolean;
  required?: boolean;
};

export function FormField({
  id,
  label,
  type = 'text',
  value,
  onChange,
  autoComplete,
  error,
  hint,
  showPasswordToggle,
  required,
}: FormFieldProps) {
  return (
    <div className="space-y-2">
      <label htmlFor={id} className="block text-sm font-medium text-text-secondary">
        {label}
        {required ? <span className="text-accent-light"> *</span> : null}
      </label>
      <Input
        id={id}
        type={type}
        value={value}
        autoComplete={autoComplete}
        required={required}
        error={Boolean(error)}
        showPasswordToggle={showPasswordToggle}
        onChange={(event) => onChange(event.target.value)}
        aria-invalid={Boolean(error)}
        aria-describedby={error ? `${id}-error` : hint ? `${id}-hint` : undefined}
      />
      {hint && !error ? (
        <p id={`${id}-hint`} className="text-xs text-text-subtle">
          {hint}
        </p>
      ) : null}
      <div id={`${id}-error`}>
        <InputError message={error} />
      </div>
    </div>
  );
}

export function FormMessage({ children, variant = 'error' }: { children: ReactNode; variant?: 'error' | 'success' }) {
  return (
    <p
      className={cn(
        'text-sm',
        variant === 'error' ? 'text-red-400' : 'text-emerald-400',
      )}
      role={variant === 'error' ? 'alert' : 'status'}
    >
      {children}
    </p>
  );
}
