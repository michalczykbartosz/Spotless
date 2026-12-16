import { useEffect, useMemo, useState, type FormEvent } from 'react';
import { ApiError, apiPost } from '../../api/client';
import { LODZ_CENTER } from '../../api/demo';
import { formatTime } from '../../api/format';
import { ErrorBox } from '../../components/ErrorBox';
import { Loader } from '../../components/Loader';
import { StatTile } from '../../components/StatTile';
import { TodoBox } from '../../components/TodoBox';
import { useApi } from '../../components/useApi';
import { MOCK_EVENTS } from './mock';
import type { AccessPoint, EntryEvent } from './types';
import './gate.css';

const REFRESH_MS = 5000;

/** Tylko pola potrzebne do listy parkingów (GET /api/search zwraca parkingId każdego miejsca). */
interface SearchForParkings {
  results: { parkingId: string; parkingName: string }[];
}

function statusOf(e: EntryEvent, direction: AccessPoint['direction'] | undefined) {
  if (e.result === 'Denied') return { label: 'ODMOWA', className: 'gate-status-denied' };
  if (direction === 'Exit') return { label: 'WYJAZD', className: 'gate-status-exit' };
  return { label: 'WPUSZCZONY', className: 'gate-status-ok' };
}

export function GateKeeperPage() {
  // Seed nie ma stałych ID parkingów ani bram – bierzemy parkingi z wyszukiwarki wokół Łodzi.
  const search = useApi<SearchForParkings>('/api/search', {
    query: { lat: LODZ_CENTER.lat, lng: LODZ_CENTER.lng, radiusM: 2000 },
  });
  const parkings = useMemo(() => {
    const unique = new Map<string, string>();
    for (const r of search.data?.results ?? []) unique.set(r.parkingId, r.parkingName);
    return [...unique].map(([id, name]) => ({ id, name }));
  }, [search.data]);

  const [parkingId, setParkingId] = useState('');
  const [pointId, setPointId] = useState('');
  const activeParking = parkingId || parkings[0]?.id || '';

  const points = useApi<AccessPoint[]>(activeParking ? `/api/parkings/${activeParking}/access-points` : null);
  const activePointId = (points.data?.some((p) => p.id === pointId) ? pointId : points.data?.[0]?.id) ?? '';
  const activePoint = points.data?.find((p) => p.id === activePointId);

  const events = useApi<EntryEvent[]>(activePointId ? `/api/access-points/${activePointId}/events` : null);
  const { reload: reloadEvents } = events;

  // dziennik odświeżany co 5 s (bez SignalR)
  useEffect(() => {
    if (!activePointId) return;
    const id = setInterval(reloadEvents, REFRESH_MS);
    return () => clearInterval(id);
  }, [activePointId, reloadEvents]);

  const noData = !!search.data && parkings.length === 0;
  const noPoints = !!points.data && points.data.length === 0;
  const useMock = noData || noPoints;
  const list = useMock ? MOCK_EVENTS : (events.data ?? []);
  const opened = list.filter((e) => e.result === 'Opened').length;
  const denied = list.length - opened;

  return (
    <div className="gate-page">
      <div className="container page">
        <header className="page-header gate-header">
          <div>
            <div className="eyebrow">Szef ochrony · Jan</div>
            <h1>GateKeeper</h1>
            <p>Wpuszczanie uprawnionych kierowców bez udziału człowieka (LPR, PIN, aplikacja) i pełny dziennik wjazdów.</p>
          </div>
          <div className="gate-selectors">
            <div className="field">
              <label htmlFor="g-parking">Parking</label>
              <select
                id="g-parking"
                className="input"
                value={activeParking}
                onChange={(e) => {
                  setParkingId(e.target.value);
                  setPointId('');
                }}
                disabled={parkings.length === 0}
              >
                {parkings.length === 0 && <option value="">—</option>}
                {parkings.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.name}
                  </option>
                ))}
              </select>
            </div>
            <div className="field">
              <label htmlFor="g-point">Brama</label>
              <select
                id="g-point"
                className="input"
                value={activePointId}
                onChange={(e) => setPointId(e.target.value)}
                disabled={!points.data?.length}
              >
                {!points.data?.length && <option value="">—</option>}
                {points.data?.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.name} ({p.direction === 'Entry' ? 'wjazd' : 'wyjazd'})
                  </option>
                ))}
              </select>
            </div>
          </div>
        </header>

        {search.error && <ErrorBox error={search.error} onRetry={search.reload} />}
        {points.error && <ErrorBox error={points.error} onRetry={points.reload} />}

        <div className="grid grid-3 gate-kpis">
          <StatTile dark label="Zdarzenia (24 h)" value={list.length} />
          <StatTile dark label="Wpuszczono" value={opened} />
          <StatTile dark label="Odmowy" value={denied} />
        </div>

        <div className="gate-layout">
          <section className="gate-card">
            <div className="gate-card-head">
              <h3>
                Dziennik bramy
                {useMock && <span className="mock-label">dane przykładowe</span>}
              </h3>
              {!useMock && <span className="gate-live">na żywo · co 5 s</span>}
            </div>
            {useMock && (
              <p className="gate-muted">
                {noData ? 'Brak parkingów w bazie. Wczytaj dane demo na stronie głównej.' : 'Ten parking nie ma bram.'}
              </p>
            )}
            {!useMock && events.loading && !events.data && <Loader />}
            {!useMock && events.error && <ErrorBox error={events.error} onRetry={events.reload} />}
            {!useMock && events.data && events.data.length === 0 && (
              <p className="gate-muted">Brak zdarzeń z ostatnich 24 h.</p>
            )}
            {list.length > 0 && (
              <table className="gate-table">
                <thead>
                  <tr>
                    <th>Czas</th>
                    <th>Tablica</th>
                    <th>Pewność</th>
                    <th>Źródło</th>
                    <th>Status</th>
                    <th>Powód</th>
                  </tr>
                </thead>
                <tbody>
                  {list.map((e) => {
                    const status = statusOf(e, activePoint?.direction);
                    return (
                      <tr key={e.id}>
                        <td className="mono">{formatTime(e.occurredAt)}</td>
                        <td>
                          <span className="gate-plate">{e.readPlate ?? '—'}</span>
                        </td>
                        <td>{e.confidence != null ? `${e.confidence}%` : '—'}</td>
                        <td>{e.source ?? '—'}</td>
                        <td>
                          <span className={`gate-status ${status.className}`}>{status.label}</span>
                        </td>
                        <td className="gate-muted">{e.denyReason ?? ''}</td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            )}
          </section>

          <aside className="stack">
            <section className="gate-card gate-camera">
              <h3>Kamera LPR</h3>
              <div className="gate-camera-view">podgląd kamery – wkrótce</div>
            </section>
            {activePointId && !useMock && <SimulateRead pointId={activePointId} onDone={reloadEvents} />}
          </aside>
        </div>

        <div className="gate-todo">
          <TodoBox
            items={[
              'Podgląd kamery LPR (na razie zaślepka).',
              'Ręczne otwarcie szlabanu z wymaganym powodem.',
              'KPI wjazdów z raportu: GET /api/parkings/{id}/access-report.',
              'Alerty (np. niska pewność odczytu) na górze ekranu.',
            ]}
          />
        </div>
      </div>
    </div>
  );
}

/** Tryb dev: zgłasza odczyt tablicy jak kontroler bramy (POST …/events), żeby było widać odświeżanie dziennika. */
function SimulateRead({ pointId, onDone }: { pointId: string; onDone: () => void }) {
  const [plate, setPlate] = useState('EL12345');
  const [result, setResult] = useState<string | null>(null);
  const [error, setError] = useState<ApiError | null>(null);

  const submit = async (e: FormEvent) => {
    e.preventDefault();
    setResult(null);
    setError(null);
    try {
      const decision = await apiPost<{ open: boolean; message: string | null }>(`/api/access-points/${pointId}/events`, {
        plate,
        confidence: 95,
      });
      setResult(decision.open ? 'Szlaban otwarty.' : (decision.message ?? 'Odmowa.'));
      onDone();
    } catch (err) {
      setError(err instanceof ApiError ? err : new ApiError(-1, String(err)));
    }
  };

  return (
    <form className="gate-card" onSubmit={submit}>
      <h3>
        Symuluj odczyt <span className="badge">dev</span>
      </h3>
      <div className="row">
        <input className="input mono gate-input" value={plate} onChange={(e) => setPlate(e.target.value)} />
        <button type="submit" className="btn btn-primary" disabled={!plate.trim()}>
          Wyślij
        </button>
      </div>
      {result && <p className="gate-muted gate-sim-result">{result}</p>}
      {error && <ErrorBox error={error} />}
    </form>
  );
}
