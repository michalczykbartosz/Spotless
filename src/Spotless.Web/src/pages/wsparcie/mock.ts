// Dane przykładowe dla miejsc, do których API jeszcze nie ma (Mateusz podmienia je na useApi).

export interface MockDamageReport {
  id: string;
  owner: string;
  spot: string;
  reportedAt: string;
  status: 'Nowe' | 'W analizie' | 'Zamknięte';
}

export const MOCK_DAMAGE_REPORTS: MockDamageReport[] = [
  { id: 'D-104', owner: 'Anna K.', spot: 'Garaż, Rejtana 12 / 17', reportedAt: '2026-12-15T18:20:00+01:00', status: 'Nowe' },
  { id: 'D-101', owner: 'Marek P.', spot: 'Podjazd, Narutowicza 8', reportedAt: '2026-12-14T09:05:00+01:00', status: 'W analizie' },
];
