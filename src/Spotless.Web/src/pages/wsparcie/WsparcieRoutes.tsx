// Podtrasy konsoli wsparcia (Mateusz). Nowe zakładki dodawaj tutaj, nie w App.tsx.
import { Route, Routes } from 'react-router-dom';
import { ComingSoon } from '../../components/ComingSoon';
import { PanelNav, type PanelNavItem } from '../../components/PanelNav';
import { NotFoundPage } from '../NotFoundPage';
import { ConsolePage } from './ConsolePage';

const NAV: PanelNavItem[] = [
  { to: '', label: 'Wyjątki' },
  { to: 'szkody', label: 'Szkody od właścicieli' },
  { to: 'kontrola', label: 'Kontrola następcza' },
  { to: 'dziennik', label: 'Dziennik i raport' },
];

export function WsparcieRoutes() {
  return (
    <div className="container page">
      <PanelNav base="/wsparcie" items={NAV} variant="tabs" />
      <Routes>
        <Route index element={<ConsolePage />} />
        <Route path="szkody" element={<ComingSoon title="Szkody od właścicieli" />} />
        <Route path="kontrola" element={<ComingSoon title="Kontrola następcza" />} />
        <Route path="dziennik" element={<ComingSoon title="Dziennik i raport" />} />
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </div>
  );
}
