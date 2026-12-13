# Podział informacji między PRD i SRS

Zasada, którą przyjęliśmy: **jeśli informacja odpowiada na pytanie „po co?” albo „czy to się opłaca?” – trafia do PRD. Jeśli odpowiada na pytanie „co dokładnie ma zrobić system i jak to sprawdzimy?” – trafia do SRS.**

## Tabela

| Element | Dokument | Uzasadnienie | Przykład ze Spotless |
|---|---|---|---|
| Problem i jego skala | **PRD** | decyduje, czy produkt w ogóle budować | puste parkingi biurowe po 17:00 przy braku miejsc w centrum |
| Wizja produktu | **PRD** | wspólny kierunek dla zespołu i interesariuszy | „rezerwacja w 2 minuty, wjazd bez kontaktu z właścicielem” |
| Cele biznesowe (SMART) | **PRD** | definiują sukces produktu | ≥ 99% wjazdów automatycznie w dniach 61–90 pilotażu |
| Model przychodów | **PRD** | decyzja biznesowa, nie techniczna | 2 zł opłaty serwisowej, ok. 10% prowizji |
| Użytkownicy i persony | **PRD** | dla kogo budujemy i jakie mają potrzeby | Jan, szef ochrony, który nie chce kolejnego panelu |
| Historyjki użytkownika | **PRD** | opisują potrzebę bez narzucania rozwiązania | „chcę otworzyć szlaban z aplikacji, gdy kamera mnie nie rozpozna” |
| Zakres i „poza zakresem” | **PRD** | ustala granice produktu | montaż sprzętu szlabanów – poza zakresem |
| Priorytety MVP | **PRD** | decyzja o kolejności wartości biznesowej | otwarcie z aplikacji w MVP, panel ochrony później |
| Założenia i ryzyka biznesowe | **PRD** | jeśli się nie sprawdzą, zmienia się produkt | firmy zgodzą się udostępniać parking za prowizję |
| Wymagania funkcjonalne | **SRS** | mówią dokładnie, co zbudować | AC-01: uprawnienie na kontrolerze w ≤ 60 s od płatności |
| Reguły biznesowe z liczbami | **SRS** | granice i wyjątki zmieniają zachowanie systemu | okno wjazdu od 15 min przed do 15 min przed końcem |
| Kryteria akceptacji | **SRS** | zamieniają wymaganie w test | odczyt o 16:44 → odmowa, o 16:45 → otwarcie |
| Wymagania jakościowe (mierzalne) | **SRS** | tylko z liczbą da się je sprawdzić | czas decyzji szlabanu P95 ≤ 2 s |
| Interfejsy (API, systemy zewnętrzne) | **SRS** | kontrakt między modułami i z otoczeniem | `GET /api/access-points/{id}/permissions` |
| Model danych | **SRS** | wspólne pojęcia dla wszystkich modułów | encja `AccessPermission`: tablica, okno, status |
| Ograniczenia (prawne, sprzętowe) | **SRS** | wpływają na rozwiązanie | RODO: zdjęcia i logi przechowujemy 30 dni |
| Słownik pojęć | **SRS** (skrót w PRD) | precyzja potrzebna przy implementacji | „uprawnienie wjazdu”, „bufor”, „pula awaryjna” |

## Elementy na granicy – jak je rozdzieliliśmy

| Element | W PRD | W SRS |
|---|---|---|
| **KPI** | cel i jego znaczenie biznesowe: „≥ 99% wjazdów automatycznie” | jak system zbiera dane do pomiaru: dziennik zdarzeń ze źródłem otwarcia, raport udziału |
| **Bezpieczeństwo** | oczekiwanie: „ochrona nie odpowiada za wpuszczenie obcego” | wymaganie: 0 otwarć w 200 próbach z tablicami różniącymi się jednym znakiem |
| **RODO** | ograniczenie biznesowe: przetwarzamy tablice, więc musimy spełnić RODO | konkret: okres przechowywania, szyfrowanie listy tablic, zapis lokalizacji tylko przy zgłoszeniu |
| **Wydajność** | „w piątkowym szczycie nie może być kolejki na ulicę” | 120 aut w 30 min, P95 decyzji ≤ 2 s, P99 ≤ 4 s |

Zasada przy elementach granicznych: w PRD zostaje **intencja**, w SRS **mierzalna forma**. SRS odwołuje się do PRD zamiast powtarzać uzasadnienie.
