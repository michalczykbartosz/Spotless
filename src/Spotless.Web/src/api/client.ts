// Klient REST API Spotless. Wspólny plik: zmiany tylko małym, uzgodnionym PR-em.

export const API_URL: string = import.meta.env.VITE_API_URL ?? 'http://localhost:5190';

/** Błąd z API. status = 0 oznacza brak połączenia (API nie działa albo zły adres). */
export class ApiError extends Error {
  readonly status: number;

  constructor(status: number, message: string) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

export type QueryValue = string | number | boolean | null | undefined;

export interface RequestOptions {
  /** ID użytkownika wysyłane w nagłówku X-User-Id (tryb Development, do czasu logowania). */
  userId?: string;
  /** Parametry adresu, np. { lat: 51.76, lng: 19.45 }. Puste wartości są pomijane. */
  query?: Record<string, QueryValue>;
  signal?: AbortSignal;
}

export const NETWORK_ERROR_MESSAGE = 'Brak połączenia z API. Czy backend działa?';

function buildUrl(path: string, query?: Record<string, QueryValue>): string {
  const url = new URL(path, API_URL);
  if (query) {
    for (const [key, value] of Object.entries(query)) {
      if (value !== undefined && value !== null && value !== '') url.searchParams.set(key, String(value));
    }
  }
  return url.toString();
}

/** Wyciąga czytelny komunikat z odpowiedzi błędu (różne moduły zwracają różne kształty). */
function extractMessage(body: unknown, status: number): string {
  if (body && typeof body === 'object') {
    const b = body as Record<string, unknown>;
    for (const key of ['message', 'error', 'detail', 'title']) {
      const value = b[key];
      if (typeof value === 'string' && value.trim()) {
        // ProblemDetails dla walidacji ma ogólny tytuł; wtedy lepszy jest pierwszy błąd z `errors`.
        if (key === 'title' && b.errors) break;
        return value;
      }
    }
    // ValidationProblemDetails: { errors: { Pole: ["komunikat", ...] } }
    if (b.errors && typeof b.errors === 'object') {
      for (const messages of Object.values(b.errors as Record<string, unknown>)) {
        if (Array.isArray(messages) && typeof messages[0] === 'string') return messages[0];
      }
    }
    if (typeof b.title === 'string' && b.title.trim()) return b.title;
  }
  if (typeof body === 'string' && body.trim() && body.length < 300) return body;
  return `Błąd ${status}`;
}

async function request<T>(method: string, path: string, body: unknown, options: RequestOptions = {}): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (options.userId) headers['X-User-Id'] = options.userId;

  let response: Response;
  try {
    response = await fetch(buildUrl(path, options.query), {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
      signal: options.signal,
    });
  } catch (e) {
    if (e instanceof DOMException && e.name === 'AbortError') throw e;
    throw new ApiError(0, NETWORK_ERROR_MESSAGE);
  }

  const text = await response.text();
  let parsed: unknown = undefined;
  if (text) {
    try {
      parsed = JSON.parse(text);
    } catch {
      parsed = text;
    }
  }

  if (!response.ok) throw new ApiError(response.status, extractMessage(parsed, response.status));
  return parsed as T;
}

export function apiGet<T>(path: string, options?: RequestOptions): Promise<T> {
  return request<T>('GET', path, undefined, options);
}

export function apiPost<T>(path: string, body?: unknown, options?: RequestOptions): Promise<T> {
  return request<T>('POST', path, body ?? {}, options);
}

export function apiPut<T>(path: string, body: unknown, options?: RequestOptions): Promise<T> {
  return request<T>('PUT', path, body, options);
}

export function apiDelete<T>(path: string, options?: RequestOptions): Promise<T> {
  return request<T>('DELETE', path, undefined, options);
}
