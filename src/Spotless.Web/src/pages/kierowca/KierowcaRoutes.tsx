// Podtrasy panelu kierowcy (Wiktor). Nowe zakładki dodawaj tutaj, nie w App.tsx.
import { Route, Routes } from 'react-router-dom';
import { ComingSoon } from '../../components/ComingSoon';
import { PanelNav, type PanelNavItem } from '../../components/PanelNav';
import { NotFoundPage } from '../NotFoundPage';
import { SearchPage } from './SearchPage';

const NAV: PanelNavItem[] = [
  { to: '', label: 'Szukaj' },
  { to: 'rezerwacje', label: 'Moje rezerwacje' },
  { to: 'wsparcie', label: 'Wsparcie' },
];

export function KierowcaRoutes() {
  return (
    <div className="container page">
      <PanelNav base="/kierowca" items={NAV} variant="tabs" />
      <Routes>
        <Route index element={<SearchPage />} />
        <Route path="rezerwacje" element={<ComingSoon title="Moje rezerwacje" />} />
        <Route path="wsparcie" element={<ComingSoon title="Wsparcie" />} />
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </div>
  );
}
