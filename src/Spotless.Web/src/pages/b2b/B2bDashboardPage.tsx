import { formatDateTime, formatMoney } from '../../api/format';
import { Card } from '../../components/Card';
import { DevIdField } from '../../components/DevIdField';
import { ErrorBox } from '../../components/ErrorBox';
import { Loader } from '../../components/Loader';
import { StatTile } from '../../components/StatTile';
import { TodoBox } from '../../components/TodoBox';
import { useApi } from '../../components/useApi';
import { useStoredState } from '../../components/useStoredState';
import { MOCK_KPI, MOCK_WHITELIST, MOCK_WORK_HOURS } from './mock';
import './b2b.css';

/** GET /api/companies/{companyId}/off-hours-rule (Modules/Companies: ActiveWindowsSummaryResponse) */
interface RuleSummary {
  companyId: string;
  totalActiveSpots: number;
  totalFutureWindows: number;
  currentRecurrenceRule: string | null;
  currentHourlyRate: number;
  upcomingWindowsPreview: { spotId: string; spotNumber: string; from: string; to: string }[];
}

export function B2bDashboardPage() {
  // Firma demo ma losowe ID (seed), więc podajemy je ręcznie (do czasu logowania).
  const [companyId, setCompanyId] = useStoredState('spotless.dev.companyId');
  const rule = useApi<RuleSummary>(companyId ? `/api/companies/${companyId}/off-hours-rule` : null);
  const hasRule = !!rule.data && rule.data.totalFutureWindows > 0;

  return (
    <div className="stack">
      <header className="page-header">
        <div className="eyebrow">Office Manager · Piotr</div>
        <h1>Parking firmowy poza godzinami</h1>
        <p>Raz ustaw godziny pracy firmy i bezobsługowo wynajmuj cały parking po godzinach i w weekendy.</p>
      </header>

      <DevIdField
        label="ID firmy"
        value={companyId}
        onLoad={setCompanyId}
        hint="Firma demo „[DEMO] Biurowiec Piotrkowska” ma losowe ID – odczytaj je z tabeli companies."
      />

      <Card
        title="Reguła poza godzinami pracy"
        actions={
          <button
            type="button"
            className="btn btn-sm btn-primary"
            onClick={() => alert('Formularz reguły (POST off-hours-rule) – wkrótce.')}
          >
            Ustaw regułę
          </button>
        }
      >
        {!companyId && <p className="muted">Podaj ID firmy, żeby wczytać regułę.</p>}
        {rule.loading && <Loader />}
        {rule.error && <ErrorBox error={rule.error} onRetry={rule.reload} />}
        {rule.data && !hasRule && <p className="muted">Firma nie ma jeszcze reguły poza godzinami.</p>}
        {rule.data && hasRule && (
          <div className="stack">
            <div className="grid grid-3">
              <StatTile label="Aktywne miejsca" value={rule.data.totalActiveSpots} />
              <StatTile label="Przyszłe okna wynajmu" value={rule.data.totalFutureWindows} />
              <StatTile label="Stawka" value={`${formatMoney(rule.data.currentHourlyRate)} / h`} />
            </div>
            {rule.data.currentRecurrenceRule && (
              <div className="muted">
                Reguła: <span className="mono">{rule.data.currentRecurrenceRule}</span>
              </div>
            )}
            <table className="table">
              <thead>
                <tr>
                  <th>Miejsce</th>
                  <th>Od</th>
                  <th>Do</th>
                </tr>
              </thead>
              <tbody>
                {rule.data.upcomingWindowsPreview.map((w) => (
                  <tr key={`${w.spotId}-${w.from}`}>
                    <td>nr {w.spotNumber}</td>
                    <td>{formatDateTime(w.from)}</td>
                    <td>{formatDateTime(w.to)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>

      <div className="grid grid-3">
        <StatTile label="Przychód poza godzinami (mies.)" value={formatMoney(MOCK_KPI.offHoursRevenue)} hint="dane przykładowe" />
        <StatTile label="Obłożenie po godzinach" value={`${MOCK_KPI.occupancyPercent}%`} hint="dane przykładowe" />
        <StatTile label="Pula awaryjna" value={`${MOCK_KPI.emergencyPoolSpots} miejsca`} hint="dane przykładowe" />
      </div>

      <Card title={<>Oś tygodnia (168 h) <span className="mock-label">dane przykładowe</span></>}>
        <div className="b2b-week">
          {MOCK_WORK_HOURS.allDays.map((day) => {
            const work = MOCK_WORK_HOURS.workDays.includes(day);
            const left = (MOCK_WORK_HOURS.start / 24) * 100;
            const width = ((MOCK_WORK_HOURS.end - MOCK_WORK_HOURS.start) / 24) * 100;
            return (
              <div key={day} className="b2b-week-row">
                <span className="b2b-week-day">{day}</span>
                <div className="b2b-week-bar">
                  {work && <div className="b2b-week-work" style={{ left: `${left}%`, width: `${width}%` }} />}
                </div>
              </div>
            );
          })}
        </div>
        <div className="row b2b-legend">
          <span className="badge badge-primary">wynajem</span>
          <span className="badge">praca biura</span>
          <span className="muted">Bufor poranny: miejsca wracają do firmy od {MOCK_WORK_HOURS.morningBuffer}.</span>
        </div>
      </Card>

      <Card title={<>Whitelista dla ochrony <span className="mock-label">dane przykładowe</span></>}>
        <table className="table">
          <tbody>
            {MOCK_WHITELIST.map((w) => (
              <tr key={w.plate}>
                <td>
                  <span className="plate">{w.plate}</span>
                </td>
                <td className="muted">{w.note}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </Card>

      <TodoBox
        items={[
          'Formularz reguły: godziny pracy, dni, weekendy, stawka, bufory (POST off-hours-rule).',
          'Oś tygodnia 168 h liczona z reguły zamiast z mock.ts.',
          'Bufor poranny 05:45 i pula awaryjna z ustawień firmy.',
          'Whitelista tablic dla ochrony i KPI wynajmu poza godzinami.',
        ]}
      />
    </div>
  );
}
