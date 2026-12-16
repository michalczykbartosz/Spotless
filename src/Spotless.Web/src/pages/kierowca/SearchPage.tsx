import { lazy, Suspense, useCallback, useMemo, useState, type FormEvent } from 'react';
import { formatDateTime, formatMoney } from '../../api/format';
import { Card } from '../../components/Card';
import { ErrorBox } from '../../components/ErrorBox';
import { Loader } from '../../components/Loader';
import { TodoBox } from '../../components/TodoBox';
import { useApi } from '../../components/useApi';
import { MOCK_DESTINATIONS, MOCK_PAYMENT_METHODS } from './mock';
import { SPOT_TYPE_LABELS, type SearchResponse, type SpotType } from './types';
import './kierowca.css';

// Mapa (MapLibre, ok. 1 MB) ładuje się dopiero na tej stronie, nie w pozostałych panelach.
const SpotsMap = lazy(() => import('./SpotsMap'));

interface SearchParams {
  destination: number;
  from: string; // datetime-local, puste = API wybierze najbliższy kwadrans
  to: string;
  type: SpotType | '';
}

/** datetime-local (czas lokalny przeglądarki) → ISO z offsetem dla API. */
function toIso(local: string): string | undefined {
  return local ? new Date(local).toISOString() : undefined;
}

export function SearchPage() {
  const [form, setForm] = useState<SearchParams>({ destination: 0, from: '', to: '', type: '' });
  const [params, setParams] = useState<SearchParams>(form);
  const [selectedId, setSelectedId] = useState<string | null>(null);

  const target = MOCK_DESTINATIONS[params.destination];
  const search = useApi<SearchResponse>('/api/search', {
    query: { lat: target.lat, lng: target.lng, from: toIso(params.from), to: toIso(params.to), type: params.type },
  });

  const results = useMemo(() => search.data?.results ?? [], [search.data]);
  const selected = results.find((s) => s.spotId === selectedId) ?? null;
  const onSelect = useCallback((id: string) => setSelectedId(id), []);

  const submit = (e: FormEvent) => {
    e.preventDefault();
    setSelectedId(null);
    setParams(form);
  };

  return (
    <div className="stack">
      <header className="page-header">
        <div className="eyebrow">Kierowca · Tomasz</div>
        <h1>Znajdź miejsce</h1>
        <p>Zarezerwuj pewne miejsce w mniej niż 2 minuty: mapa, filtry, cena łączna i nawigacja.</p>
      </header>

      <form className="search-bar" onSubmit={submit}>
        <div className="field search-bar-dest">
          <label htmlFor="s-dest">Cel</label>
          <select
            id="s-dest"
            className="input"
            value={form.destination}
            onChange={(e) => setForm({ ...form, destination: Number(e.target.value) })}
          >
            {MOCK_DESTINATIONS.map((d, i) => (
              <option key={d.label} value={i}>
                {d.label}
              </option>
            ))}
          </select>
        </div>
        <div className="field">
          <label htmlFor="s-from">Od</label>
          <input
            id="s-from"
            className="input"
            type="datetime-local"
            step={900}
            value={form.from}
            onChange={(e) => setForm({ ...form, from: e.target.value })}
          />
        </div>
        <div className="field">
          <label htmlFor="s-to">Do</label>
          <input
            id="s-to"
            className="input"
            type="datetime-local"
            step={900}
            value={form.to}
            onChange={(e) => setForm({ ...form, to: e.target.value })}
          />
        </div>
        <div className="field">
          <label htmlFor="s-type">Typ miejsca</label>
          <select
            id="s-type"
            className="input"
            value={form.type}
            onChange={(e) => setForm({ ...form, type: e.target.value as SpotType | '' })}
          >
            <option value="">Wszystkie</option>
            {Object.entries(SPOT_TYPE_LABELS).map(([value, label]) => (
              <option key={value} value={value}>
                {label}
              </option>
            ))}
          </select>
        </div>
        <button type="submit" className="btn btn-primary">
          Szukaj
        </button>
      </form>

      {search.data && (
        <div className="muted">
          {results.length} wyników w promieniu {search.data.radiusM} m · {formatDateTime(search.data.from)} –{' '}
          {formatDateTime(search.data.to)}
        </div>
      )}

      <div className="search-layout">
        <div className="search-results">
          {search.loading && <Loader text="Szukam miejsc…" />}
          {search.error && <ErrorBox error={search.error} onRetry={search.reload} />}
          {!search.loading && search.data && results.length === 0 && (
            <Card>
              <p className="muted">Brak wolnych miejsc w tym czasie. Czy wczytano dane demo?</p>
            </Card>
          )}
          {results.map((s) => (
            <button
              key={s.spotId}
              type="button"
              className={`result-card ${s.spotId === selectedId ? 'active' : ''}`}
              onClick={() => setSelectedId(s.spotId)}
            >
              <div className="result-top">
                <strong>{s.parkingName}</strong>
                <span className="result-price">{formatMoney(s.totalPrice)}</span>
              </div>
              <div className="muted">{s.address}</div>
              <div className="result-meta">
                <span className="badge">nr {s.number}</span>
                <span className="badge">{SPOT_TYPE_LABELS[s.type]}</span>
                <span>
                  {s.walkMinutes} min pieszo · {s.distanceM} m
                </span>
              </div>
            </button>
          ))}
        </div>

        <Suspense fallback={<div className="spots-map"><Loader text="Ładuję mapę…" /></div>}>
          <SpotsMap center={target} spots={results} selectedId={selectedId} onSelect={onSelect} />
        </Suspense>

        <aside className="search-summary">
          <Card title="Wybrane miejsce">
            {!selected && <p className="muted">Wybierz miejsce z listy albo na mapie.</p>}
            {selected && (
              <div className="stack summary-body">
                <div>
                  <strong>{selected.parkingName}</strong>
                  <div className="muted">
                    {selected.address} · miejsce nr {selected.number}
                    {selected.floor && `, piętro ${selected.floor}`}
                  </div>
                </div>
                {selected.accessInstructions && <p className="summary-info">{selected.accessInstructions}</p>}
                <dl className="summary-prices">
                  <dt>Stawka</dt>
                  <dd>{formatMoney(selected.hourlyRate)} / h</dd>
                  <dt>Kaucja</dt>
                  <dd>{selected.deposit > 0 ? formatMoney(selected.deposit) : 'brak'}</dd>
                  <dt className="summary-total">Razem</dt>
                  <dd className="summary-total">{formatMoney(selected.totalPrice)}</dd>
                </dl>
                <div>
                  <div className="muted summary-label">
                    Płatność <span className="mock-label">dane przykładowe</span>
                  </div>
                  <div className="row summary-methods">
                    {MOCK_PAYMENT_METHODS.map((m) => (
                      <span key={m} className="badge">
                        {m}
                      </span>
                    ))}
                  </div>
                </div>
                <button type="button" className="btn btn-primary btn-lg" disabled title="Rezerwacja – wkrótce">
                  Rezerwuj i zapłać
                </button>
              </div>
            )}
          </Card>
        </aside>
      </div>

      <TodoBox
        items={[
          'Wyszukiwanie adresu celu (zamiast listy z mock.ts).',
          'Filtr wysokości auta (vehicleHeightCm) i promień 2000 m, gdy brak wyników.',
          'Rezerwacja i płatność (endpoint rezerwacji jeszcze nie istnieje).',
          'Zakładka „Moje rezerwacje” z aktywną rezerwacją i otwarciem szlabanu.',
        ]}
      />
    </div>
  );
}
