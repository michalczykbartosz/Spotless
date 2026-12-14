# ADR-003: Backend na .NET 10

- Status: przyjęta
- Data: 2026-12-13
- Autor: Adrian

## Kontekst
`README.md` podawał raz „ASP.NET Core 10”, raz „ASP.NET Core 8”, a projekty (`*.csproj`) i CI używają
`net10.0`. Agent czytający sprzeczne informacje może generować kod pod złą wersję.

## Decyzja
Obowiązuje **.NET 10** (ASP.NET Core 10, EF Core 10, Npgsql 10). README poprawiony, wersja zapisana
w `AGENTS.md` §3.

## Konsekwencje
- Każdy potrzebuje .NET 10 SDK. CI (`build.yml`) już używa `10.0.x`.
