import { Link, NavLink, Outlet } from 'react-router-dom';
import { ApiStatus } from '../components/ApiStatus';
import './AppLayout.css';

const PANELS = [
  { to: '/kierowca', label: 'Kierowca' },
  { to: '/wlasciciel', label: 'Właściciel' },
  { to: '/b2b', label: 'Firma B2B' },
  { to: '/gate', label: 'GateKeeper' },
  { to: '/wsparcie', label: 'Wsparcie' },
];

/** Górny pasek (logo, 5 paneli, status API) i miejsce na treść strony. */
export function AppLayout() {
  return (
    <div className="app">
      <header className="app-header">
        <div className="container app-header-inner">
          <Link to="/" className="app-logo">
            <span className="app-logo-mark">S</span>
            Spotless
          </Link>
          <nav className="app-nav">
            {PANELS.map((p) => (
              <NavLink key={p.to} to={p.to} className={({ isActive }) => `app-nav-link ${isActive ? 'active' : ''}`}>
                {p.label}
              </NavLink>
            ))}
          </nav>
          <ApiStatus />
        </div>
      </header>
      <main className="app-main">
        <Outlet />
      </main>
    </div>
  );
}
