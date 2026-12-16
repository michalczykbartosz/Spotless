// Typy odpowiedzi GET /api/search (Modules/Search: SearchController, SpotOfferDto).

export type SpotType = 'Standard' | 'Disabled' | 'EvCharging' | 'Garage';

export interface SpotOffer {
  spotId: string;
  parkingId: string;
  parkingName: string;
  address: string;
  number: string;
  floor: string | null;
  type: SpotType;
  maxHeightCm: number | null;
  lat: number;
  lng: number;
  distanceM: number;
  walkMinutes: number;
  hourlyRate: number;
  totalPrice: number;
  deposit: number;
  accessInstructions: string | null;
}

export interface SearchResponse {
  from: string;
  to: string;
  radiusM: number;
  results: SpotOffer[];
}

export const SPOT_TYPE_LABELS: Record<SpotType, string> = {
  Standard: 'Zwykłe',
  Disabled: 'Dla osób z niepełnosprawnością',
  EvCharging: 'Z ładowarką EV',
  Garage: 'Zadaszone',
};
