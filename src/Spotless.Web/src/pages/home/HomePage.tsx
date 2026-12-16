import { useState, type FormEvent } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ApiError, apiPost } from '../../api/client';
import { ErrorBox } from '../../components/ErrorBox';
import './HomePage.css';

const PERSONAS = [
  {
    tag: 'Kierowca',
    to: '/kierowca',
    slogan: 'Pewne miejsce w 2 minuty',
    text: 'Mapa wolnych miejsc w pobliżu celu, cena łączna od razu i wjazd bez pilota.',
  },
  {
    tag: 'Właściciel prywatny',
    to: '/wlasciciel',
    slogan: 'Zarobek z pustego miejsca',
    text: 'Pełna kontrola nad kalendarzem, bufor między najmami i kaucja chroniąca przed spóźnieniem.',
  },
  {
    tag: 'Firma / B2B',
    to: '/b2b',
    slogan: 'Parking pracuje po godzinach',
    text: 'Raz ustawiasz godziny pracy biura, a wieczorem i w weekendy miejsca wynajmują się same.',
  },
  {
    tag: 'Ochrona',
    to: '/gate',
    slogan: 'Szlaban bez dyżuru',
    text: 'Wjazd po tablicy, PIN-ie albo z aplikacji i pełny dziennik zdarzeń na jednym ekranie.',
  },
  {
    tag: 'Wsparcie',
    to: '/wsparcie',
    slogan: 'Tylko wyjątki',
    text: 'Typowe „miejsce zajęte” rozwiązuje algorytm, konsultant dostaje tylko trudne przypadki.',
  },
];

interface SeedResponse {
  message: string;
}

export function HomePage() {
  const navigate = useNavigate();
  const [seedMessage, setSeedMessage] = useState<string | null>(null);
  const [seedError, setSeedError] = useState<ApiError | null>(null);
  const [seeding, setSeeding] = useState(false);

  const search = (e: FormEvent) => {
    e.preventDefault();
    navigate('/kierowca');
  };

  const loadDemo = async () => {
    setSeeding(true);
    setSeedMessage(null);
    setSeedError(null);
    try {
      const result = await apiPost<SeedResponse>('/api/dev/seed');
      setSeedMessage(result?.message ?? 'Gotowe.');
    } catch (e) {
      setSeedError(e instanceof ApiError ? e : new ApiError(-1, String(e)));
    } finally {
      setSeeding(false);
    }
  };

  return (
    <div className="home">
      <section className="home-hero">
        <div className="container home-hero-inner">
          <div>
            <div className="eyebrow home-hero-eyebrow">Spotless · parkingi na godziny</div>
            <h1 className="home-hero-title">
              Pewne miejsce w 2 minuty.
              <br />
              Zarobek z pustego miejsca bez stresu.
            </h1>
            <p className="home-hero-lead">
              Kierowcy rezerwują wolne miejsca w pobliżu celu, a właściciele i firmy zarabiają na miejscach, które
              i tak stoją puste.
            </p>
          </div>

          <form className="home-search" onSubmit={search}>
            <div className="field">
              <label htmlFor="home-where">Dokąd jedziesz</label>
              <input id="home-where" className="input" placeholder="np. Piotrkowska 148, Łódź" />
            </div>
            <div className="home-search-times">
              <div className="field">
                <label htmlFor="home-from">Od</label>
                <input id="home-from" className="input" type="datetime-local" />
              </div>
              <div className="field">
                <label htmlFor="home-to">Do</label>
                <input id="home-to" className="input" type="datetime-local" />
              </div>
            </div>
            <button type="submit" className="btn btn-primary btn-lg">
              Szukaj miejsc
            </button>
          </form>
        </div>
      </section>

      <section className="container home-section">
        <div className="eyebrow">Jedna platforma, pięć ról</div>
        <h2>Każdy widzi to, czego potrzebuje</h2>
        <div className="home-personas">
          {PERSONAS.map((p) => (
            <article key={p.to} className="home-persona">
              <span className="badge badge-primary">{p.tag}</span>
              <h3>{p.slogan}</h3>
              <p className="muted">{p.text}</p>
              <Link to={p.to} className="btn btn-sm">
                Otwórz panel
              </Link>
            </article>
          ))}
        </div>
      </section>

      <section className="container home-section grid grid-3">
        <div className="home-feature">
          <h3>Dla właścicieli miejsc</h3>
          <p className="muted">
            Udostępniasz miejsce w wybranych godzinach, ustawiasz stawkę, kaucję i bufor. Po powrocie miejsce na
            Ciebie czeka.
          </p>
        </div>
        <div className="home-feature">
          <h3>Dla firm i biurowców</h3>
          <p className="muted">
            Parking firmowy wynajmuje się tylko poza godzinami pracy: wieczorem, w nocy i w weekendy. Rano miejsca
            wracają do firmy.
          </p>
        </div>
        <div className="home-feature">
          <h3>Gwarancja Spotless</h3>
          <p className="muted">
            Miejsce zajęte? System sam zaproponuje miejsce zastępcze w pobliżu, bez dzwonienia na infolinię.
          </p>
        </div>
      </section>

      <section className="container home-section">
        <div className="home-demo">
          <div>
            <div className="eyebrow">Dla prowadzącego / demo</div>
            <h2>Jak uruchomić demo</h2>
            <ol>
              <li>
                Baza i API: <code>docker compose up -d</code>, potem{' '}
                <code>dotnet run --project src/Spotless.Api --launch-profile http</code>.
              </li>
              <li>Wczytaj dane demo przyciskiem obok (parkingi w Łodzi, kierowca Ewa, konsultantka Magda).</li>
              <li>Otwórz panele z górnego paska. Każdy panel pobiera dane ze swojego modułu API.</li>
            </ol>
          </div>
          <div className="home-demo-action">
            <button type="button" className="btn btn-primary btn-lg" onClick={loadDemo} disabled={seeding}>
              {seeding ? 'Wczytuję…' : 'Wczytaj dane demo'}
            </button>
            {seedMessage && <div className="home-demo-ok">{seedMessage}</div>}
            {seedError && <ErrorBox error={seedError} />}
          </div>
        </div>
      </section>
    </div>
  );
}
