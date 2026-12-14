# 002. Struktura dokumentów PRD i SRS w repozytorium

- **Status:** przyjęta
- **Data:** 2026-12-10
- **Autor:** cały zespół

## Kontekst

Zadanie wymaga ustalenia zawartości PRD i SRS, zapisania ustaleń, uzasadnień i przykładów w repozytorium oraz udokumentowanego wkładu każdej osoby.

## Decyzja

- Dokumentacja w folderze `docs/` w formacie Markdown, obok kodu.
- `prd/` i `srs/` – osobny plik na każdą sekcję dokumentu; każdy plik ma tę samą budowę: **co zawiera → dlaczego w tym dokumencie → przykład ze Spotless → czego tu nie piszemy**.
- `01-prd-vs-srs.md` i `02-podzial-informacji.md` – części wspólne z porównaniem i tabelą podziału.
- `decyzje/` – rejestr decyzji w formacie ADR (Architecture Decision Record), jeden plik na decyzję.
- Sekcje przydzielone według etapów procesu, za które odpowiadamy w projekcie ([001](001-podzial-pracy.md)).

## Rozważane alternatywy

- **Jeden duży plik PRD i jeden SRS** – ciągłe konflikty przy pracy pięciu osób, trudno wskazać wkład każdego.
- **Dokumenty w Wordzie / Google Docs** – brak historii zmian w repozytorium, a ocenia się właśnie historię commitów.
- **Wiki na GitHubie** – osobne repozytorium, nie trafia do archiwum ZIP oddawanego na Delcie.

## Uzasadnienie

Plik na sekcję pozwala pracować równolegle bez konfliktów i jasno pokazuje autora każdej części. Markdown w repozytorium ma pełną historię zmian i jest czytelny bezpośrednio na GitHubie. Format ADR wymusza zapisanie kontekstu i uzasadnienia, a nie tylko samej decyzji.

## Konsekwencje

- Wspólnie opracowane pliki commitujemy z liniami `Co-authored-by:`.
- Nowa decyzja zespołu = nowy plik w `decyzje/` według szablonu `000-szablon.md`.
