// WSPÓLNY plik: tylko trasy najwyższego poziomu. Nowe zakładki i ekrany dodajemy
// w pages/<panel>/<Panel>Routes.tsx, nie tutaj.
import { Route, Routes } from 'react-router-dom';
import { AppLayout } from './layout/AppLayout';
import { HomePage } from './pages/home/HomePage';
import { KierowcaRoutes } from './pages/kierowca/KierowcaRoutes';
import { WlascicielRoutes } from './pages/wlasciciel/WlascicielRoutes';
import { B2bRoutes } from './pages/b2b/B2bRoutes';
import { GateRoutes } from './pages/gate/GateRoutes';
import { WsparcieRoutes } from './pages/wsparcie/WsparcieRoutes';
import { NotFoundPage } from './pages/NotFoundPage';

export default function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route index element={<HomePage />} />
        <Route path="kierowca/*" element={<KierowcaRoutes />} />
        <Route path="wlasciciel/*" element={<WlascicielRoutes />} />
        <Route path="b2b/*" element={<B2bRoutes />} />
        <Route path="gate/*" element={<GateRoutes />} />
        <Route path="wsparcie/*" element={<WsparcieRoutes />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  );
}
