// Typy odpowiedzi modułu Access (AccessPointDto, EntryEventDto).

export interface AccessPoint {
  id: string;
  parkingId: string;
  name: string;
  direction: 'Entry' | 'Exit';
  modes: string;
}

export interface EntryEvent {
  id: string;
  readPlate: string | null;
  confidence: number | null;
  source: 'Lpr' | 'App' | 'Manual' | 'Operator' | 'Pin' | null;
  result: 'Opened' | 'Denied';
  denyReason: string | null;
  permissionId: string | null;
  occurredAt: string;
}
