import { NavLink } from 'react-router-dom';
import './components.css';

export interface PanelNavItem {
  /** Ścieżka względna wobec panelu: '' = strona główna panelu, np. 'rezerwacje'. */
  to: string;
  label: string;
}

interface PanelNavProps {
  items: PanelNavItem[];
  /** 'side' = menu boczne, 'tabs' = zakładki nad treścią. */
  variant?: 'side' | 'tabs';
  /** Adres panelu, np. '/wlasciciel'. */
  base: string;
}

/** Menu wewnętrzne panelu. Pozycje przekazuje panel z własnego pliku <Panel>Routes.tsx. */
export function PanelNav({ items, variant = 'side', base }: PanelNavProps) {
  return (
    <nav className={`panel-nav panel-nav-${variant}`}>
      {items.map((item) => (
        <NavLink
          key={item.to}
          to={item.to ? `${base}/${item.to}` : base}
          end
          className={({ isActive }) => `panel-nav-link ${isActive ? 'active' : ''}`}
        >
          {item.label}
        </NavLink>
      ))}
    </nav>
  );
}
