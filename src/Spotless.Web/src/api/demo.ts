// Stałe z danych demo (POST /api/dev/seed, DevSeedController.cs).
// Seed tworzy ze stałym ID tylko kierowcę i konsultantkę. Firma, parkingi i bramy mają losowe ID,
// więc panele pobierają je z API (np. parkingId z wyników wyszukiwania) albo pytają o nie w polu „ID (dev)”.

export const DRIVER_ID = '11111111-1111-1111-1111-111111111111';     // Ewa – kierowca (seed)
export const CONSULTANT_ID = '22222222-2222-2222-2222-222222222222'; // Magda – konsultantka (seed)
export const LODZ_CENTER = { lat: 51.7618, lng: 19.4578 };           // Biurowiec Piotrkowska (seed)
