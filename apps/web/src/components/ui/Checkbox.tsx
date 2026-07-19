import type { InputHTMLAttributes } from 'react';
import { cn } from '../../lib/cn';

export type CheckboxProps = Omit<InputHTMLAttributes<HTMLInputElement>, 'type'> & {
  label: string;
};

export function Checkbox({ label, className, id, ...props }: CheckboxProps) {
  const inputId = id ?? `checkbox-${label.replace(/\s+/g, '-').toLowerCase()}`;

  return (
    <label htmlFor={inputId} className={cn('inline-flex cursor-pointer items-center gap-2.5', className)}>
      <input
        id={inputId}
        type="checkbox"
        className="h-4 w-4 rounded border-border bg-bg-primary text-accent focus:ring-2 focus:ring-accent-light/50 focus:ring-offset-0"
        {...props}
      />
      <span className="text-sm text-text-muted select-none">{label}</span>
    </label>
  );
}
