import type { ReactNode } from 'react';
import { cn } from '../../lib/cn';

export type AuthSplitLayoutProps = {
  hero: ReactNode;
  panel: ReactNode;
  className?: string;
};

export function AuthSplitLayout({ hero, panel, className }: AuthSplitLayoutProps) {
  return (
    <div className={cn('relative min-h-screen', className)}>
      <div className="grid min-h-screen lg:grid-cols-2">
        <div className="relative flex flex-col justify-center px-6 py-12 sm:px-10 lg:px-14 xl:px-20">
          {hero}
        </div>
        <div className="flex items-center justify-center px-4 py-10 sm:px-8 lg:px-12 lg:py-16">
          <div className="w-full max-w-md">{panel}</div>
        </div>
      </div>
    </div>
  );
}
