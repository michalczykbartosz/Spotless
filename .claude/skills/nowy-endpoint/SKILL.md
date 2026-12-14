---
name: nowy-endpoint
description: Dodaje nowy endpoint REST w module Spotless (kontroler, DTO, serwis, rejestracja, test) zgodnie z konwencją projektu. Użyj, gdy użytkownik prosi o nowy endpoint, nową akcję API, nowy adres /api/... albo o udostępnienie funkcji modułu przez HTTP.
---

# Nowy endpoint REST w module Spotless

Autor skilla: Bartosz (moduł Access). Wzorce do naśladowania: `Modules/Owners/OwnerSpotsController.cs`,
`Modules/Access/AccessPointsController.cs`, `Modules/Support/IncidentsController.cs`.

## 0. Ustal przed pisaniem kodu
Zapytaj użytkownika, jeśli nie wynika to z polecenia albo z `docs/04-wymagania.md`:
- który moduł (folder `Modules/<Nazwa>/`) i który wymóg (WF-xx / RB-xx) realizuje endpoint,
- metoda HTTP i adres (`/api/...`, rzeczowniki w liczbie mnogiej, id jako `{id:guid}`),
- kto może go wywołać (rola) i co zwraca przy błędzie.
Nie wymyślaj reguł biznesowych. Pracuj tylko w module osoby, na której gałęzi jesteś.

## 1. DTO – `<Obszar>Dtos.cs` w module
- `public record ...Request(...)` i `public record ...Response(...)`.
- Nazwy właściwości po angielsku, komentarz `///` po polsku z przykładem wartości.
- Walidacja prostych pól atrybutami (`[Range]`, `[Required]`) albo w klasie `*Rules` (krok 3).

## 2. Serwis – `<Obszar>Service.cs`
- Klasa z primary constructor: `public sealed class XService(SpotlessDbContext db, IOptions<XOptions> options)`.
- Metody `async Task<...> NazwaAsync(..., CancellationToken ct)`; zapytania EF z `ct`.
- Błędy biznesowe przez wyjątek modułu z kodem HTTP (np. `OwnersException(404, "Nie znaleziono miejsca.")`,
  `SupportException`). Komunikaty po polsku, zrozumiałe dla użytkownika.
- Liczby biznesowe (limity, bufory) tylko z `<Moduł>Options`, nie wpisane na sztywno.
- Bieżący użytkownik: wstrzyknij `CurrentUser` (`Modules/Support/CurrentUser.cs`), nie czytaj nagłówka sam.

## 3. Czysta logika – `<Obszar>Rules.cs` (jeśli są reguły)
Warunki i obliczenia bez bazy danych przenieś do statycznej klasy `*Rules` – wtedy da się je przetestować
(skill `test-reguly`).

## 4. Kontroler – `<Obszar>Controller.cs`
```csharp
/// <summary>Osoba N (Imię): krótko, czego dotyczy kontroler.</summary>
[ApiController]
[Route("api/...")]
public sealed class XController(XService service) : ControllerBase
{
    /// <summary>WF-xx: co robi endpoint (po polsku – widać to w Swaggerze).</summary>
    [HttpPost]
    [ProducesResponseType<XResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<IActionResult> Create([FromBody] XRequest request,
        [FromHeader(Name = "X-User-Id")] Guid? devUserId, CancellationToken ct) => ...
}
```
- Kontroler jest cienki: wywołuje serwis, łapie wyjątki modułu i zamienia je na `ValidationProblem` / `StatusCode`
  (wzór: metoda `Handle` w `OwnerSpotsController`).
- Parametr `X-User-Id` dodajemy tylko po to, żeby pole było widoczne w Swaggerze w trybie Development.

## 5. Rejestracja
- Nowy serwis dopisz w `<Moduł>Module.cs` (`services.AddScoped<XService>();`).
- Nowe opcje: `services.Configure<XOptions>(configuration.GetSection(XOptions.SectionName));`.
- `Program.cs` zmieniasz tylko, jeśli moduł nie jest jeszcze zarejestrowany – i najpierw pytasz użytkownika.
- Zmiana modelu danych? Użyj skilla `migracja-ef`.

## 6. Test i sprawdzenie
1. Test jednostkowy reguł z kroku 3 w `tests/Spotless.Api.Tests/` (skill `test-reguly`).
2. `dotnet build Spotless.sln` i `dotnet test Spotless.sln` – bez błędów i nowych ostrzeżeń.
3. Ręczny test wywołania: skill `test-swagger` albo `curl` na uruchomionym API.

## 7. Zakończ
- Dopisz endpoint do tabeli w `docs/03-architektura.md` (sekcja „Endpointy”), jeśli to Twój moduł.
- Zaktualizuj plik stanu `docs/agent/stan/<gałąź>.md`.
- Zaproponuj opis commita, np. `feat(access): POST /api/access-points/{id}/test – test połączenia (WF-07)`.
