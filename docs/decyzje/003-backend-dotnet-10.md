# 003. Backend w ASP.NET Core na .NET 10

- **Status:** przyjęta (zastępuje pierwotny wybór .NET 8)
- **Data:** 2026-12-07
- **Autor:** Bartosz Michalczyk

## Kontekst

Na spotkaniu 02.12 trzeba było wybrać narzędzia. Aplikacja ma działać na telefonie i na komputerze (część użytkowników, w tym prowadzący, chce wcześniej zaplanować parking na komputerze), a opis projektu zakłada jedno REST API dla wersji webowej i przyszłej mobilnej.

## Decyzja

Backend: **C# / ASP.NET Core Web API na .NET 10**, Entity Framework Core, dokumentacja API w Swaggerze. Front: aplikacja webowa mobile-first korzystająca z tego API.

## Rozważane alternatywy

- **.NET 8** – pierwszy wybór; wsparcie kończy się w listopadzie 2026, a część zespołu miała zainstalowane tylko .NET 10 (narzędzie migracji się nie uruchamiało).
- **Node.js / Express** – szybki start, ale słabsze typowanie i mniejsze doświadczenie zespołu.
- **Java / Spring Boot** – dojrzałe, ale cięższe w konfiguracji na projekt semestralny.

## Uzasadnienie

.NET 10 to aktualna wersja z długim wsparciem (LTS), zespół zna C#, a EF Core ma oficjalne wsparcie dla PostgreSQL i PostGIS. Jedno API obsłuży web i późniejszą aplikację mobilną.

## Konsekwencje

- Każdy potrzebuje .NET 10 SDK; GitHub Actions buduje projekt i uruchamia testy na .NET 10.
- Strukturę bazy zmieniamy wyłącznie przez migracje EF Core (zasady w [006](006-galezie-i-commity.md)).
