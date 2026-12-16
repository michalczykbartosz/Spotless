import type { ReactNode } from 'react';
import './components.css';

interface CardProps {
  title?: ReactNode;
  /** Elementy po prawej stronie nagłówka (np. przycisk, etykieta). */
  actions?: ReactNode;
  className?: string;
  children?: ReactNode;
}

/** Biała karta z zaokrągleniem, opcjonalnie z nagłówkiem sekcji. */
export function Card({ title, actions, className, children }: CardProps) {
  return (
    <section className={`card ${className ?? ''}`}>
      {(title || actions) && (
        <header className="card-header">
          {title && <h3 className="card-title">{title}</h3>}
          {actions && <div className="card-actions">{actions}</div>}
        </header>
      )}
      {children}
    </section>
  );
}
