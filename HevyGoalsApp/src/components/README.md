# Components

This folder contains reusable UI components.

## Structure

- **common/** - Generic reusable components (Button, Input, Card, Modal, etc.)
- **layout/** - Layout-specific components (Header, Footer, Sidebar, Navigation, etc.)

## Guidelines

- Keep components small and focused
- Make them reusable and generic
- Accept props for customization
- Use TypeScript for prop types
- Export components using named exports

## Example

```tsx
// components/common/Button.tsx
interface ButtonProps {
  onClick: () => void;
  children: React.ReactNode;
  variant?: 'primary' | 'secondary';
}

export function Button({ onClick, children, variant = 'primary' }: ButtonProps) {
  return (
    <button className={`btn btn-${variant}`} onClick={onClick}>
      {children}
    </button>
  );
}
```
