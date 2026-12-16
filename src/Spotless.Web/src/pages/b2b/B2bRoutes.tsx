// Podtrasy panelu B2B (Oskar). Nowe zakładki dodawaj tutaj, nie w App.tsx.
// Bez importu urlopów i Fair-Share (ADR-005, ADR-006).
import { Route, Routes } from 'react-router-dom';
import { ComingSoon } from '../../components/ComingSoon';
import { PanelNav, type PanelNavItem } from '../../components/PanelNav';
import { NotFoundPage } from '../NotFoundPage';
import { B2bDashboardPage } from './B2bDashboardPage';

const NAV: PanelNavItem[] = [
  { to: '', label: 'Pulpit' },
  { to: 'wynajem', label: 'Wynajem poza godzinami' },
  { to: 'whitelista', label: 'Whitelista dla ochrony' },
  { to: 'raporty', label: 'Raporty' },
];

export function B2bRoutes() {
  return (
    <div className="container page panel-layout">
      <PanelNav base="/b2b" items={NAV} />
      <div>
        <Routes>
          <Route index element={<B2bDashboardPage />} />
          <Route path="wynajem" element={<ComingSoon title="Wynajem poza godzinami" />} />
          <Route path="whitelista" element={<ComingSoon title="Whitelista dla ochrony" />} />
          <Route path="raporty" element={<ComingSoon title="Raporty" />} />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </div>
    </div>
  );
}
