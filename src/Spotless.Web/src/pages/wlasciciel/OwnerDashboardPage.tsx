import { formatMoney } from '../../api/format';
import { Card } from '../../components/Card';
import { DevIdField } from '../../components/DevIdField';
import { ErrorBox } from '../../components/ErrorBox';
import { Loader } from '../../components/Loader';
import { StatTile } from '../../components/StatTile';
import { TodoBox } from '../../components/TodoBox';
import { useApi } from '../../components/useApi';
import { useStoredState } from '../../components/useStoredState';
import { MOCK_EARNINGS, MOCK_WEEK } from './mock';
import './wlasciciel.css';

/** GET /api/owners/me/spots (Modules/Owners: OwnerSpotResponse) */
interface OwnerSpot {
  id: string;
  parkingId: string;
  parkingName: string;
  address: string;
  longitude: number;
  latitude: number;
  number: string;
  floor: string | null;
  type: string;
  status: 'Active' | 'Suspended' | 'Inactive';
  hourlyRate: number;
  deposit: number;
  bufferMinutes: number;
  accessInstructions: string | null;
  maxHeightCm: number | null;
}

const STATUS_LABELS: Record<OwnerSpot['status'], string> = {
  Active: 'Aktywne',
  Suspended: 'Zawieszone',
  Inactive: 'Nieaktywne',
};

export function OwnerDashboardPage() {
  // Seed nie tworzy użytkownika z rolą PrivateOwner, więc ID podajemy ręcznie (do czasu logowania).
  const [ownerId, setOwnerId] = useStoredState('spotless.dev.ownerId');
  const spots = useApi<OwnerSpot[]>(ownerId ? '/api/owners/me/spots' : null, { userId: ownerId });

  return (
    <div className="stack">
      <header className="page-header">
        <div className="eyebrow">Właścicielka · Anna</div>
        <h1>Panel gospodarza</h1>
        <p>
          Pełna kontrola nad kalendarzem i pewność, że po powrocie miejsce będzie wolne i nieuszkodzone (bufor, kaucja,
          protokół zdjęciowy).
        </p>
      </header>

      <DevIdField
        label="ID właściciela"
        value={ownerId}
        onLoad={setOwnerId}
        hint="Użytkownik z rolą PrivateOwner. Dane demo go nie tworzą – dodaj go w bazie i wklej tu jego ID."
      />

      <Card title="Moje miejsca">
        {!ownerId && <p className="muted">Podaj ID właściciela, żeby wczytać miejsca.</p>}
        {spots.loading && <Loader />}
        {spots.error && <ErrorBox error={spots.error} onRetry={spots.reload} />}
        {spots.data && spots.data.length === 0 && <p className="muted">Nie masz jeszcze miejsc.</p>}
        {spots.data && spots.data.length > 0 && (
          <div className="owner-spots">
            {spots.data.map((s) => (
              <article key={s.id} className="owner-spot">
                <div className="owner-spot-head">
                  <strong>
                    {s.parkingName} · nr {s.number}
                  </strong>
                  <span className={`badge ${s.status === 'Active' ? 'badge-success' : 'badge-warning'}`}>
                    {STATUS_LABELS[s.status]}
                  </span>
                </div>
                <div className="muted">
                  {s.address}
                  {s.floor && `, piętro ${s.floor}`}
                </div>
                <dl className="owner-spot-facts">
                  <div>
                    <dt>Stawka</dt>
                    <dd>{formatMoney(s.hourlyRate)} / h</dd>
                  </div>
                  <div>
                    <dt>Kaucja</dt>
                    <dd>{formatMoney(s.deposit)}</dd>
                  </div>
                  <div>
                    <dt>Bufor</dt>
                    <dd>{s.bufferMinutes} min</dd>
                  </div>
                </dl>
              </article>
            ))}
          </div>
        )}
      </Card>

      <div className="owner-grid">
        <Card title={<>Kalendarz tygodnia <span className="mock-label">dane przykładowe</span></>}>
          <div className="owner-week">
            {MOCK_WEEK.map((d) => (
              <div key={d.day} className="owner-day">
                <div className="owner-day-name">{d.day}</div>
                {d.slots.length === 0 && <div className="owner-slot owner-slot-empty">—</div>}
                {d.slots.map((slot) => (
                  <div key={slot.from} className={`owner-slot owner-slot-${slot.kind}`}>
                    <div className="owner-slot-time">
                      {slot.from}–{slot.to}
                    </div>
                    {slot.label}
                  </div>
                ))}
              </div>
            ))}
          </div>
        </Card>

        <div className="stack">
          <StatTile label={`Zarobki · ${MOCK_EARNINGS.month}`} value={formatMoney(MOCK_EARNINGS.gross)} hint="dane przykładowe" />
          <StatTile label="Rezerwacje w miesiącu" value={MOCK_EARNINGS.reservations} hint="dane przykładowe" />
        </div>
      </div>

      <TodoBox
        items={[
          'Tygodniowy kalendarz dostępności na API (etap 2: /api/spots/{id}/availability).',
          'Formularz dodawania i edycji miejsca: POST /api/spots, PUT /api/spots/{id}.',
          'Rozliczenia i zarobki (na razie mock.ts).',
          'Protokół zdjęciowy przy check-out i zgłoszenie szkody.',
        ]}
      />
    </div>
  );
}
