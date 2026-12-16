// Dane przykładowe dla miejsc, do których API jeszcze nie ma (Oskar podmienia je na useApi).
// Zakres B2B: TYLKO wynajem poza godzinami pracy (ADR-006). Bez urlopów i Fair-Share (decyzja 005).

/** Oś tygodnia: godziny pracy biura (reszta tygodnia = wynajem). */
export const MOCK_WORK_HOURS = {
  workDays: ['Pon', 'Wt', 'Śr', 'Czw', 'Pt'],
  allDays: ['Pon', 'Wt', 'Śr', 'Czw', 'Pt', 'Sob', 'Nd'],
  start: 8, // godzina
  end: 16,
  morningBuffer: '05:45', // bufor poranny z makiety: od tej godziny miejsca wracają do firmy
};

export const MOCK_KPI = {
  offHoursRevenue: 3840,
  occupancyPercent: 41,
  emergencyPoolSpots: 3,
};

export const MOCK_WHITELIST = [
  { plate: 'EL 4KX21', note: 'Prezes – stałe uprawnienie' },
  { plate: 'WE 77821', note: 'Kurier, pon–pt 7:00–9:00' },
];
