import type { ReactNode } from 'react';
import './components.css';

interface StatTileProps {
  label: string;
  value: ReactNode;
  /** Krótki dopisek pod liczbą, np. „cel ≥ 90%”. */
  hint?: ReactNode;
  /** Ciemny kafelek (granat), np. na GateKeeperze. */
  dark?: boolean;
}

/** Kafelek KPI: etykieta + duża liczba. */
export function StatTile({ label, value, hint, dark }: StatTileProps) {
  return (
    <div className={`stat-tile ${dark ? 'stat-tile-dark' : ''}`}>
      <div className="stat-label">{label}</div>
      <div className="stat-value">{value}</div>
      {hint && <div className="stat-hint">{hint}</div>}
    </div>
  );
}
