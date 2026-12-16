import { useCallback, useEffect, useState } from 'react';
import { ApiError, apiGet, type QueryValue } from '../api/client';

export interface UseApiOptions {
  userId?: string;
  query?: Record<string, QueryValue>;
}

export interface UseApiResult<T> {
  data: T | null;
  error: ApiError | null;
  loading: boolean;
  /** Pobiera dane jeszcze raz (np. po zmianie albo co kilka sekund). Stare dane zostają do czasu odpowiedzi. */
  reload: () => void;
}

interface Settled<T> {
  /** Zapytanie (adres + opcje), którego dotyczy wynik. */
  key: string;
  /** Zapytanie + numer przeładowania – po nim poznajemy, że wynik jest aktualny. */
  requestId: string;
  data: T | null;
  error: ApiError | null;
}

/**
 * GET z API z obsługą ładowania i błędów. Gdy `path` jest null, nic nie pobiera
 * (np. dopóki użytkownik nie poda ID).
 *
 *   const { data, error, loading } = useApi<Kpi>('/api/support/kpi', { userId: CONSULTANT_ID });
 */
export function useApi<T>(path: string | null, options: UseApiOptions = {}): UseApiResult<T> {
  const [version, setVersion] = useState(0);
  const [settled, setSettled] = useState<Settled<T> | null>(null);

  // Klucz zamiast obiektu: obiekt `options` jest nowy przy każdym renderze.
  const key = JSON.stringify([path, options.userId ?? null, options.query ?? null]);
  const requestId = path === null ? null : `${key}#${version}`;

  useEffect(() => {
    if (requestId === null) return;
    const [currentPath, userId, query] = JSON.parse(key) as [string, string | null, Record<string, QueryValue> | null];

    const controller = new AbortController();
    apiGet<T>(currentPath, { userId: userId ?? undefined, query: query ?? undefined, signal: controller.signal })
      .then((data) => setSettled({ key, requestId, data, error: null }))
      .catch((e: unknown) => {
        if (controller.signal.aborted) return;
        const error = e instanceof ApiError ? e : new ApiError(-1, String(e));
        setSettled({ key, requestId, data: null, error });
      });

    return () => controller.abort();
  }, [key, requestId]);

  const reload = useCallback(() => setVersion((v) => v + 1), []);

  // Wynik innego zapytania (np. po zmianie ID) nie jest pokazywany.
  const current = settled && path !== null && settled.key === key ? settled : null;
  return {
    data: current?.data ?? null,
    error: current?.error ?? null,
    loading: requestId !== null && settled?.requestId !== requestId,
    reload,
  };
}
