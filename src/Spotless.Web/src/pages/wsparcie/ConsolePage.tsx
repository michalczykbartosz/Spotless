import { CONSULTANT_ID } from '../../api/demo';
import { formatDateTime } from '../../api/format';
import { Card } from '../../components/Card';
import { ErrorBox } from '../../components/ErrorBox';
import { Loader } from '../../components/Loader';
import { StatTile } from '../../components/StatTile';
import { TodoBox } from '../../components/TodoBox';
import { useApi } from '../../components/useApi';
import { MOCK_DAMAGE_REPORTS } from './mock';
import './wsparcie.css';

/** GET /api/support/kpi (SupportController.Kpi) */
interface SupportKpi {
  days: number;
  incidents: number;
  kpi1_r10_percent: number;
  kpi2_automatic_percent: number;
  kpi3_unjustified_percent: number;
}

/** GET /api/support/incidents/open (SupportController.Open) */
interface OpenIncident {
  incidentId: string;
  createdAt: string;
  escalationReason: string | null;
  reservationId: string;
  driver: string | null;
  parking: string | null;
  spotNumber: string | null;
  photo: string | null;
}

const KPI_DAYS = 30;

export function ConsolePage() {
  const kpi = useApi<SupportKpi>('/api/support/kpi', { userId: CONSULTANT_ID, query: { days: KPI_DAYS } });
  const open = useApi<OpenIncident[]>('/api/support/incidents/open', { userId: CONSULTANT_ID });

  return (
    <div className="stack">
      <header className="page-header">
        <div className="eyebrow">Wsparcie · Magda, konsultantka</div>
        <h1>Konsola wyjątków</h1>
        <p>Dostajesz tylko wyjątki. Typowe „miejsce zajęte” rozwiązuje algorytm (do 3 miejsc zastępczych ≤ 500 m).</p>
      </header>

      {kpi.loading && !kpi.data && <Loader />}
      {kpi.error && <ErrorBox error={kpi.error} onRetry={kpi.reload} />}
      {kpi.data && (
        <div className="grid grid-4">
          <StatTile label={`Zgłoszenia (${kpi.data.days} dni)`} value={kpi.data.incidents} />
          <StatTile label="Rozwiązane < 10 min" value={`${kpi.data.kpi1_r10_percent}%`} hint="cel ≥ 90%" />
          <StatTile label="Rozwiązane automatycznie" value={`${kpi.data.kpi2_automatic_percent}%`} hint="cel ≥ 85%" />
          <StatTile label="Nadużycia" value={`${kpi.data.kpi3_unjustified_percent}%`} hint="cel ≤ 2%" />
        </div>
      )}

      <Card
        title="Otwarte zgłoszenia (eskalowane)"
        actions={
          <button type="button" className="btn btn-sm" onClick={open.reload}>
            Odśwież
          </button>
        }
      >
        {open.loading && !open.data && <Loader />}
        {open.error && <ErrorBox error={open.error} onRetry={open.reload} />}
        {open.data && open.data.length === 0 && <p className="muted">Brak otwartych zgłoszeń.</p>}
        {open.data && open.data.length > 0 && (
          <table className="table">
            <thead>
              <tr>
                <th>Zgłoszono</th>
                <th>Powód eskalacji</th>
                <th>Kierowca</th>
                <th>Parking / miejsce</th>
                <th>Zdjęcie</th>
              </tr>
            </thead>
            <tbody>
              {open.data.map((i) => (
                <tr key={i.incidentId}>
                  <td>{formatDateTime(i.createdAt)}</td>
                  <td>
                    <span className="badge badge-warning">{i.escalationReason ?? '—'}</span>
                  </td>
                  <td>{i.driver ?? '—'}</td>
                  <td>
                    {i.parking ?? '—'} {i.spotNumber && <span className="muted">/ nr {i.spotNumber}</span>}
                  </td>
                  <td>{i.photo ? 'jest' : '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </Card>

      <Card title={<>Szkody od właścicieli <span className="mock-label">dane przykładowe</span></>}>
        <table className="table">
          <thead>
            <tr>
              <th>Nr</th>
              <th>Właściciel</th>
              <th>Miejsce</th>
              <th>Zgłoszono</th>
              <th>Status</th>
            </tr>
          </thead>
          <tbody>
            {MOCK_DAMAGE_REPORTS.map((d) => (
              <tr key={d.id}>
                <td className="mono">{d.id}</td>
                <td>{d.owner}</td>
                <td>{d.spot}</td>
                <td>{formatDateTime(d.reportedAt)}</td>
                <td>
                  <span className="badge">{d.status}</span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </Card>

      <TodoBox
        items={[
          'Szczegóły zgłoszenia po kliknięciu wiersza (zdjęcie, rezerwacja, historia).',
          'Propozycje miejsc zastępczych: GET /api/incidents/{id}/proposals.',
          'Przydział ręczny miejsca przez konsultantkę.',
          'Zgłoszenia szkód od właścicieli (zakładka „Szkody od właścicieli”).',
        ]}
      />
    </div>
  );
}
