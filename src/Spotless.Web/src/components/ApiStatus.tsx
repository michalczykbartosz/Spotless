import { useEffect } from 'react';
import { useApi } from './useApi';
import './components.css';

const CHECK_EVERY_MS = 15000;

/** Pigułka w górnym pasku: czy API odpowiada na GET /health. */
export function ApiStatus() {
  const { data, error, reload } = useApi<{ status: string }>('/health');

  useEffect(() => {
    const id = setInterval(reload, CHECK_EVERY_MS);
    return () => clearInterval(id);
  }, [reload]);

  const ok = !error && data?.status === 'ok';
  const label = ok ? 'API: połączono' : error ? 'API: brak połączenia' : 'API: sprawdzam…';
  return (
    <span className={`api-status ${ok ? 'api-ok' : error ? 'api-down' : ''}`} title={error?.message}>
      <span className="api-dot" />
      {label}
    </span>
  );
}
