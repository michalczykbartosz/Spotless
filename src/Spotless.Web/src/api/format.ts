// Formatowanie danych z API. Daty z API to ISO z offsetem; pokazujemy je w strefie Europe/Warsaw.

const TIME_ZONE = 'Europe/Warsaw';

const dateTimeFormat = new Intl.DateTimeFormat('pl-PL', {
  timeZone: TIME_ZONE,
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
});

const timeFormat = new Intl.DateTimeFormat('pl-PL', {
  timeZone: TIME_ZONE,
  hour: '2-digit',
  minute: '2-digit',
  second: '2-digit',
});

const moneyFormat = new Intl.NumberFormat('pl-PL', { style: 'currency', currency: 'PLN' });

/** np. „16.12.2026, 17:45” */
export function formatDateTime(iso: string): string {
  return dateTimeFormat.format(new Date(iso));
}

/** np. „17:45:12” */
export function formatTime(iso: string): string {
  return timeFormat.format(new Date(iso));
}

/** np. „12,00 zł” */
export function formatMoney(value: number): string {
  return moneyFormat.format(value);
}
