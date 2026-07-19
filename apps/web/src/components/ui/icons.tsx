import type { SVGProps } from 'react';

export function WhyHubLogo({ className, ...props }: SVGProps<SVGSVGElement>) {
  return (
    <svg className={className} viewBox="0 0 32 32" fill="none" aria-hidden="true" {...props}>
      <rect width="32" height="32" rx="10" fill="url(#logo-gradient)" />
      <path
        d="M9 22V10h3.2l2.8 5.4L17.8 10H21v12h-2.8v-6.8L15.2 22h-1.4l-2.8-6.8V22H9z"
        fill="white"
      />
      <defs>
        <linearGradient id="logo-gradient" x1="4" y1="4" x2="28" y2="28" gradientUnits="userSpaceOnUse">
          <stop stopColor="#3B82F6" />
          <stop offset="1" stopColor="#8B5CF6" />
        </linearGradient>
      </defs>
    </svg>
  );
}

export function ShieldCheckIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.75" {...props}>
      <path d="M12 3l8 3v6c0 5-3.5 8.5-8 9-4.5-.5-8-4-8-9V6l8-3z" />
      <path d="M9.5 12l1.8 1.8L15 10" />
    </svg>
  );
}

export function UsersIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.75" {...props}>
      <circle cx="9" cy="8" r="3" />
      <path d="M3 20c0-3.3 2.7-6 6-6" />
      <circle cx="17" cy="9" r="2.5" />
      <path d="M14.5 20c.3-2.8 2.4-5 5.5-5" />
    </svg>
  );
}

export function FolderLockIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.75" {...props}>
      <path d="M4 8h5l2 2h9v10H4V8z" />
      <rect x="9" y="13" width="6" height="5" rx="1" />
      <path d="M11 13v-1a1 1 0 012 0v1" />
    </svg>
  );
}

export function LinkChainIcon(props: SVGProps<SVGSVGElement>) {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.75" {...props}>
      <path d="M10 13a3 3 0 004.2 0l2.8-2.8a3 3 0 00-4.2-4.2l-1 1" />
      <path d="M14 11a3 3 0 00-4.2 0L7 13.8a3 3 0 004.2 4.2l1-1" />
    </svg>
  );
}
