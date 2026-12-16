// Dane przykładowe dla miejsc, do których API jeszcze nie ma (Adrian podmienia je na useApi).
// Kalendarz: etap 2 modułu Owners (POST/GET/DELETE /api/spots/{id}/availability). Rozliczenia: później.

export type SlotKind = 'available' | 'booked' | 'blocked';

export interface MockDay {
  day: string;
  slots: { from: string; to: string; kind: SlotKind; label: string }[];
}

export const MOCK_WEEK: MockDay[] = [
  { day: 'Pon', slots: [{ from: '08:00', to: '16:00', kind: 'available', label: 'Dostępne' }] },
  { day: 'Wt', slots: [{ from: '08:00', to: '12:00', kind: 'booked', label: 'EL 12345' }, { from: '12:15', to: '16:00', kind: 'available', label: 'Dostępne' }] },
  { day: 'Śr', slots: [{ from: '00:00', to: '23:59', kind: 'blocked', label: 'Blokada: moje auto' }] },
  { day: 'Czw', slots: [{ from: '08:00', to: '16:00', kind: 'available', label: 'Dostępne' }] },
  { day: 'Pt', slots: [{ from: '09:00', to: '11:00', kind: 'booked', label: 'WE 4K721' }] },
  { day: 'Sob', slots: [] },
  { day: 'Nd', slots: [] },
];

export const MOCK_EARNINGS = {
  month: 'grudzień 2026',
  gross: 412.5,
  reservations: 23,
  depositsHeld: 1,
};
