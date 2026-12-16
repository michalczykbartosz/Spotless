import type { ReactNode } from 'react';
import type { ApiError } from '../api/client';
import './components.css';

/** Podpowiedź dla typowych kodów błędów API. */
function hintFor(status: number): string | null {
  switch (status) {
    case 0:
      return 'Uruchom API: dotnet run --project src/Spotless.Api --launch-profile http (port 5190).';
    case 401:
      return 'Brak nagłówka X-User-Id albo nie ma takiego użytkownika.';
    case 403:
      return 'Ten użytkownik nie ma uprawnień do tego widoku.';
    case 404:
      return 'Nie znaleziono zasobu. Czy wczytano dane demo (POST /api/dev/seed)?';
    default:
      return null;
  }
}

interface ErrorBoxProps {
  error: ApiError;
  onRetry?: () => void;
  children?: ReactNode;
}

/** Czytelny komunikat błędu z API (także brak połączenia, 401, 403, 404). */
export function ErrorBox({ error, onRetry, children }: ErrorBoxProps) {
  const hint = hintFor(error.status);
  return (
    <div className="error-box" role="alert">
      <div className="error-title">
        {error.status > 0 && <span className="badge badge-danger">{error.status}</span>}
        {error.message}
      </div>
      {hint && <div className="error-hint">{hint}</div>}
      {children}
      {onRetry && (
        <button type="button" className="btn btn-sm" onClick={onRetry}>
          Spróbuj ponownie
        </button>
      )}
    </div>
  );
}
