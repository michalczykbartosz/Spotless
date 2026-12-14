---
name: test-reguly
description: Pisze testy jednostkowe xUnit dla czystej reguły biznesowej Spotless (klasy *Rules, np. SearchRules, OwnerSpotRules, GateDecisionRules) na podstawie reguł RB-xx i kryteriów akceptacji z analiz. Użyj, gdy użytkownik prosi o testy reguły, sprawdzenie przypadków granicznych albo gdy dodano lub zmieniono logikę w klasie *Rules.
---

# Test jednostkowy reguły biznesowej

Autor skilla: Wiktor (moduł Search). Wzorce: `tests/Spotless.Api.Tests/SearchRulesTests.cs`,
`OwnerSpotRulesTests.cs`, `GateDecisionRulesTests.cs`, `PlateNumberTests.cs`.

## 1. Znajdź regułę i jej źródło
1. Otwórz klasę `Modules/<Moduł>/<Nazwa>Rules.cs`. Testujemy tylko **czyste funkcje** (bez bazy, bez HTTP).
   Jeśli logika siedzi w serwisie z `DbContext`, zaproponuj użytkownikowi wydzielenie jej do `*Rules` – nie
   rób tego bez zgody.
2. Znajdź regułę w `docs/04-wymagania.md` (RB-xx, WF-xx). Przykłady liczbowe z analiz to gotowe przypadki
   testowe – np. RB-03 Adriana: koniec 18:30, check-out 18:38 → 0 zł, 18:45 → 24 zł, 19:35 → 48 zł.
3. Jeśli reguła w kodzie różni się od dokumentacji – **nie poprawiaj kodu na własną rękę**. Zgłoś różnicę
   użytkownikowi i zapisz ją w „Otwarte pytania” w pliku stanu.

## 2. Zaplanuj przypadki (wypisz je użytkownikowi przed pisaniem)
Dla każdej reguły minimum:
- **scenariusz poprawny** (typowe dane),
- **przypadki graniczne** – dokładnie na granicy i tuż za nią (np. 18:40:00 vs 18:40:01, bufor 15 vs 16 min,
  pewność LPR 90 vs 89),
- **wyjątek / błędne dane** (puste, ujemne, poza zakresem, NaN dla współrzędnych),
- dla czasu: zmiana doby, strefa `Europe/Warsaw`, zmiana czasu letni/zimowy, jeśli reguła liczy godziny lokalne.

## 3. Napisz testy
Plik: `tests/Spotless.Api.Tests/<Nazwa>RulesTests.cs` (dopisz do istniejącego, jeśli jest).
Przykład poniżej łączy dwa istniejące testy (z `SearchRulesTests` i `OwnerSpotRulesTests`):
```csharp
using System.Globalization;
using Spotless.Api.Modules.<Moduł>;

namespace Spotless.Api.Tests;

/// <summary>RB-xx (analiza Osoby N): krótki opis reguły i skąd są przykłady.</summary>
public class <Nazwa>RulesTests
{
    private static readonly TimeSpan Warsaw = TimeSpan.FromHours(1); // grudzień – czas zimowy
    private static DateTimeOffset Friday(int hour, int minute = 0) => new(2026, 12, 11, hour, minute, 0, Warsaw);

    [Fact]
    public void Total_price_is_rate_times_hours_plus_service_fee() =>
        Assert.Equal(34.00m, SearchRules.TotalPrice(8m, Friday(17), Friday(21)));

    [Theory]
    [InlineData("50", true)]
    [InlineData("49.99", false)]
    public void Deposit_must_be_between_50_and_200(string deposit, bool expected) =>
        Assert.Equal(expected, OwnerSpotRules.IsValidDeposit(
            decimal.Parse(deposit, CultureInfo.InvariantCulture), new OwnersOptions()));
}
```
Zasady:
- Nazwy testów po angielsku, z podkreślnikami, jak we wszystkich istniejących testach – mówią **co** jest
  sprawdzane (`Next_reservation_starts_after_buffer`). Komentarze `///` po polsku.
- Atrybuty C# nie przyjmują `decimal` – kwoty w `[InlineData]` podawaj jako tekst i zamieniaj przez
  `decimal.Parse(…, CultureInfo.InvariantCulture)` (jak w `OwnerSpotRulesTests`).
- Czas zawsze jawny: `DateTimeOffset` z przesunięciem, budowany pomocniczą metodą (np. `Friday(17)`), nigdy
  `DateTime.Now` – testy mają dawać ten sam wynik każdego dnia.
- Opcje modułu twórz przez `new <Moduł>Options()` (wartości domyślne) albo z jawnie ustawionym polem.
- Jeden test = jedna rzecz. `[Theory]` dla serii danych z tej samej reguły.
- Komentarz `/// <summary>` z numerem reguły, żeby było wiadomo, skąd wziął się przypadek.

## 4. Uruchom
```bash
dotnet test Spotless.sln --filter "FullyQualifiedName~<Nazwa>RulesTests"
dotnet test Spotless.sln
```
Test, który nie przechodzi, oznacza błąd w kodzie **albo** w teście. Sprawdź z dokumentacją, opisz wynik
użytkownikowi i nie zmieniaj logiki produkcyjnej bez jego zgody.

## 5. Zakończ
- Zaktualizuj plik stanu (`docs/agent/stan/<gałąź>.md`): ile testów, jakie reguły, wynik.
- Zaproponuj opis commita, np. `test(search): RB-04 granulacja – przypadki graniczne kwadransów`.
