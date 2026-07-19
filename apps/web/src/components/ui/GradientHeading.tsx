import type { HTMLAttributes } from 'react';
import { cn } from '../../lib/cn';

type HeadingAs = 'h1' | 'h2' | 'h3';

const sizeClasses: Record<HeadingAs, string> = {
  h1: 'text-4xl sm:text-5xl lg:text-[3.25rem] leading-[1.1]',
  h2: 'text-3xl sm:text-4xl leading-tight',
  h3: 'text-2xl sm:text-3xl leading-tight',
};

export type GradientHeadingProps = HTMLAttributes<HTMLHeadingElement> & {
  as?: HeadingAs;
  gradient?: boolean;
};

export function GradientHeading({
  as: Tag = 'h1',
  gradient = true,
  className,
  children,
  ...props
}: GradientHeadingProps) {
  return (
    <Tag
      className={cn(
        'font-display font-bold tracking-tight',
        gradient ? 'ds-gradient-text' : 'text-text-primary',
        sizeClasses[Tag],
        className,
      )}
      {...props}
    >
      {children}
    </Tag>
  );
}
