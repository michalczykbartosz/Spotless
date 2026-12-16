// Dane przykładowe, gdy w bazie nie ma parkingów z bramami (Bartosz podmienia je na useApi).
import type { EntryEvent } from './types';

const minutesAgo = (m: number) => new Date(Date.now() - m * 60_000).toISOString();

export const MOCK_EVENTS: EntryEvent[] = [
  { id: 'm1', readPlate: 'EL12345', confidence: 97, source: 'Lpr', result: 'Opened', denyReason: null, permissionId: 'p1', occurredAt: minutesAgo(2) },
  { id: 'm2', readPlate: 'WE4K721', confidence: 64, source: null, result: 'Denied', denyReason: 'LowConfidence', permissionId: null, occurredAt: minutesAgo(9) },
  { id: 'm3', readPlate: 'LU9921A', confidence: 95, source: null, result: 'Denied', denyReason: 'NoPermission', permissionId: null, occurredAt: minutesAgo(17) },
  { id: 'm4', readPlate: 'EL5512K', confidence: 99, source: 'App', result: 'Opened', denyReason: null, permissionId: 'p2', occurredAt: minutesAgo(31) },
];
