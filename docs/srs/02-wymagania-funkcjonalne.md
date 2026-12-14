# SRS 2. Wymagania funkcjonalne

## Co zawiera ta sekcja

Opis tego, **co system ma robić**: konkretne funkcje, ich wejścia, wyjścia i warunki. Każde wymaganie musi być:

- **jednoznaczne** – jedna interpretacja,
- **weryfikowalne** – da się napisać do niego test,
- **śledzalne** – wskazuje, z którego celu lub historyjki w PRD wynika.

## Dlaczego w SRS, a nie w PRD

PRD mówi, *jaki problem* rozwiązujemy i *po co* (np. „kierowca wjeżdża bez domofonu”). Programista i tester nie zbudują ani nie sprawdzą tego bez szczegółów: skąd system bierze dane, w jakim czasie ma zareagować, co robi przy błędzie. Te szczegóły to wymagania funkcjonalne – miejsce na nie jest w SRS.

## Format wymagania

| Pole | Opis |
|---|---|
| **ID** | prefiks modułu + numer, np. `AC-02` |
| **Opis** | „System musi …” – jedno zachowanie |
| **Aktor** | kto lub co inicjuje |
| **Priorytet** | MVP / później |
| **Źródło** | historyjka lub cel z PRD |
| **Kryterium** | warunek, po którym poznamy, że działa |

Prefiksy modułów: `SR` – wyszukiwanie i rezerwacja, `OW` – właściciel prywatny, `B2B` – parkingi firmowe, `AC` – wjazd przez szlaban, `SUP` – zgłoszenia „miejsce zajęte”.

## Przykład ze Spotless – moduł szlabanu (`AC`)

| ID | Wymaganie | Aktor | Priorytet | Źródło (PRD) |
|---|---|---|---|---|
| AC-01 | Po opłaceniu rezerwacji system musi utworzyć uprawnienie wjazdu (tablica, parking, okno wjazdu) i udostępnić je kontrolerowi bramy w ≤ 60 s. Anulowanie rezerwacji musi odwołać uprawnienie w ≤ 60 s. | moduł rezerwacji | MVP | US „wjazd bez domofonu” |
| AC-02 | Kontroler musi porównać odczyt kamery LPR z listą uprawnień i wysłać „otwórz”, gdy spełnione są reguły RB-AC-01, 02 i 04. Decyzja musi zapadać bez połączenia z chmurą. | kamera, kontroler | MVP | cel: ≥ 99% wjazdów automatycznie |
| AC-03 | Przy odmowie LPR kierowca musi dostać w aplikacji przycisk „Otwórz szlaban” (reguła RB-AC-05). | kierowca | MVP | US „otwarcie, gdy kamera mnie nie rozpozna” |
| AC-04 | System musi zapisywać każde otwarcie i odmowę (źródło, czas, powód) w dzienniku tylko do dopisywania i liczyć udział wjazdów automatycznych. | system | MVP | KPI-1 z PRD |
| AC-05 | System musi wygenerować jednorazowy 6-cyfrowy PIN do wjazdu i zablokować bramę po 5 błędnych PIN-ach w ciągu 5 min. | kierowca | MVP | kanał zapasowy |
| AC-06 | Ochrona musi widzieć dzisiejsze uprawnienia i odmowy z powodem oraz móc otworzyć szlaban ręcznie z podaniem powodu. | ochrona | później | persona: szef ochrony |
| AC-07 | Kierowca musi móc zmienić tablicę w trwającej rezerwacji (maks. 2 razy, nie gdy pojazd jest na parkingu). | kierowca | później | auto zastępcze |

> **Przykład ze Spotless – jak to wygląda w kodzie:** AC-02 to czysta funkcja `GateDecisionRules.Decide` (bez bazy danych, więc da się ją uruchomić także na kontrolerze przy bramie), a AC-04 to endpoint `POST /api/access-points/{id}/events` i dziennik `EntryEvent`, którego wpisów nie da się edytować ani usunąć.

## Przykłady z pozostałych modułów

| ID | Wymaganie | Źródło |
|---|---|---|
| SR-01 | System musi zwrócić wolne miejsca w promieniu domyślnie 1 km od celu, posortowane po odległości, maks. 20 wyników, z czasem dojścia pieszo (odległość × 1,3). | US kierowcy, notatka 19.11 |
| SR-02 | Rezerwacja musi blokować miejsce na 5 min na czas płatności; po tym czasie nieopłacona blokada wygasa. | notatka 04.11 |
| OW-01 | Właściciel musi móc dodać miejsce ze stawką, kaucją (50–200 zł) i buforem (15, 30 lub 45 min); system odrzuca wartości spoza zakresu z komunikatem przy polu. | notatka 19.11 |
| B2B-01 | Zarządca firmy musi móc ustawić regułę „udostępniaj poza godzinami pracy”, a system musi sam wygenerować okna dostępności na kolejne dni. | cel: obłożenie weekendowe ≥ 70% |
| SUP-01 | Zgłoszenie „miejsce zajęte” musi zawierać zdjęcie z aparatu i lokalizację; system musi zaproponować do 3 wolnych miejsc w promieniu 500 m. | cel: ≥ 90% zgłoszeń w < 10 min |

## Czego tu nie piszemy

- Uzasadnień biznesowych („bo kierowcy się spóźniają”) – to jest w PRD.
- Wymagań typu „system ma być szybki” – mierzalne wymagania jakościowe są w [04-wymagania-jakosciowe](04-wymagania-jakosciowe.md).
- Szczegółów implementacji (nazwy klas, biblioteki) – poza przykładami ilustracyjnymi.
