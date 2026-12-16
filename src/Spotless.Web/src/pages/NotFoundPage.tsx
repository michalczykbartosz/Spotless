import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <div className="container page">
      <div className="page-header">
        <div className="eyebrow">Błąd 404</div>
        <h1>Nie ma takiej strony</h1>
        <p>Sprawdź adres albo wróć na stronę główną.</p>
      </div>
      <Link to="/" className="btn btn-primary">
        Strona główna
      </Link>
    </div>
  );
}
