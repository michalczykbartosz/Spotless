// Dane przykładowe dla miejsc, do których API jeszcze nie ma (Wiktor podmienia je na useApi).

/** Metody płatności z makiety (płatność obsłuży zewnętrzny operator, ADR 008). */
export const MOCK_PAYMENT_METHODS = ['BLIK', 'Karta', 'Apple Pay', 'Google Pay'];

/** Cele do wyboru, dopóki nie ma wyszukiwania adresu (geokodowania). */
export const MOCK_DESTINATIONS = [
  { label: 'Biurowiec Piotrkowska, ul. Piotrkowska 148', lat: 51.7618, lng: 19.4578 },
  { label: 'Manufaktura, ul. Ogrodowa 17', lat: 51.7795, lng: 19.4485 },
  { label: 'Plac Wolności', lat: 51.777, lng: 19.4545 },
];
