import { cn } from '../../lib/cn';

export type DividerProps = {
  label?: string;
  className?: string;
};

export function Divider({ label, className }: DividerProps) {
  if (!label) {
    return <hr className={cn('border-0 border-t border-border', className)} />;
  }

  return (
    <div className={cn('relative flex items-center py-1', className)}>
      <div className="grow border-t border-border" />
      <span className="mx-3 shrink-0 text-xs font-medium uppercase tracking-wider text-text-subtle">{label}</span>
      <div className="grow border-t border-border" />
    </div>
  );
}
