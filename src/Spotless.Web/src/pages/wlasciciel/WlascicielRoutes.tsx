// Podtrasy panelu właścicielki (Adrian). Nowe zakładki dodawaj tutaj, nie w App.tsx.
import { Route, Routes } from 'react-router-dom';
import { ComingSoon } from '../../components/ComingSoon';
import { PanelNav, type PanelNavItem } from '../../components/PanelNav';
import { NotFoundPage } from '../NotFoundPage';
import { OwnerDashboardPage } from './OwnerDashboardPage';

const NAV: PanelNavItem[] = [
  { to: '', label: 'Kalendarz' },
  { to: 'rezerwacje', label: 'Rezerwacje' },
  { to: 'protokoly', label: 'Protokoły i szkody' },
  { to: 'zarobki', label: 'Zarobki' },
  { to: 'ustawienia', label: 'Ustawienia miejsca' },
];

export function WlascicielRoutes() {
  return (
    <div className="container page panel-layout">
      <PanelNav base="/wlasciciel" items={NAV} />
      <div>
        <Routes>
          <Route index element={<OwnerDashboardPage />} />
          <Route path="rezerwacje" element={<ComingSoon title="Rezerwacje" />} />
          <Route path="protokoly" element={<ComingSoon title="Protokoły i szkody" />} />
          <Route path="zarobki" element={<ComingSoon title="Zarobki" />} />
          <Route path="ustawienia" element={<ComingSoon title="Ustawienia miejsca" />} />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </div>
    </div>
  );
}
