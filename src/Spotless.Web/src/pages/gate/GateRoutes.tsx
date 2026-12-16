// Podtrasy panelu GateKeeper (Bartosz). Jeden ekran, bez menu. Nowe ekrany dodawaj tutaj, nie w App.tsx.
import { Route, Routes } from 'react-router-dom';
import { NotFoundPage } from '../NotFoundPage';
import { GateKeeperPage } from './GateKeeperPage';

export function GateRoutes() {
  return (
    <Routes>
      <Route index element={<GateKeeperPage />} />
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  );
}
