# Wymagania i reguły biznesowe – wyciąg z analiz indywidualnych

Źródło: analizy indywidualne z zadania 1 (każda osoba – inny etap procesu i inna miara sukcesu) oraz decyzje
zespołu z `docs/decyzje/`. Tu jest **skrót** potrzebny do pracy z kodem; pełne uzasadnienia są w analizach.
Agent: nie dopisuj reguł od siebie. Brak reguły = pytanie do zespołu.

Oznaczenia: RB – reguła biznesowa, WF – wymaganie funkcjonalne, KPI – miara sukcesu, [Z] – założenie
do walidacji. Numery są lokalne dla osoby, dlatego zawsze piszemy je z modułem, np. „Owners RB-03”.

## Podział problemów w zespole

| Osoba | Moduł | Problem (etap procesu) | Miara sukcesu (cel SMART) |
|---|---|---|---|
| 1 – Wiktor | Search | kierowca traci czas na znalezienie i zarezerwowanie miejsca | mediana czasu rezerwacji ≤ 2 min |
| 2 – Adrian | Owners | prywatny właściciel boi się zajętego miejsca po powrocie i szkody | ≥ 98% rezerwacji B2C zakończonych punktualnie, ≤ 1% ze szkodą |
| 3 – Oskar | Companies | parking firmowy stoi pusty **poza godzinami pracy** | obłożenie parkingu firmowego poza godzinami pracy (weekendy) ≥ 70% |
| 4 – Bartosz | Access | kierowca z rezerwacją nie może wjechać bez ochrony | ≥ 99% uprawnionych wjazdów automatycznie |
| 5 – Mateusz | Support | ręczne rozwiązywanie konfliktu „miejsce zajęte” | ≥ 90% zgłoszeń rozwiązanych miejscem zastępczym w < 10 min |

## 1. Search – wyszukiwanie i rezerwacja (Wiktor)

KPI-1 mediana czasu od „start wyszukiwania” do „płatność potwierdzona” ≤ 120 s · KPI-2 konwersja sesji ≥ 40% ·
KPI-3 rezerwacje z błędną dostępnością ≤ 1%.

| ID | Reguła |
|---|---|
| RB-01 | Dostępność: miejsce jest w wynikach tylko, gdy cały przedział mieści się w oknie dostępności i nie nachodzi na rezerwację opłaconą, zablokowaną ani jej bufor. |
| RB-02 | Blokada na czas płatności: po „Rezerwuj” miejsce zablokowane 5 min dla tego kierowcy; przy dwóch próbach wygrywa pierwsza. |
| RB-03 | Bufor ≥ 15 min między końcem rezerwacji a najwcześniejszym wjazdem kolejnego kierowcy; jeśli właściciel (Owners) ma własny bufor – stosujemy jego. |
| RB-04 | Granulacja: pełne kwadranse, min. 30 min, maks. 24 h, najdalej 30 dni naprzód; „na teraz” od najbliższego kwadransa (16:52 → 17:00). |
| RB-05 | Cena łączna w wynikach = cena przy płatności (np. 8 zł/h × 4 h + 2 zł opłaty serwisowej = 34 zł). |
| RB-06 | Bez tablicy rejestracyjnej (2–10 znaków, zapis „WE4K721”) nie da się zapłacić. |
| RB-07 | Anulowanie przed początkiem – pełny zwrot; po początku – bez zwrotu, uprawnienie odwołane. |
| RB-08 | Najwcześniejszy wjazd: późniejsza z godzin – początek minus 15 min albo początek okna dostępności. |

Wymagania: WF-01 wyszukiwanie (mapa, do 20 miejsc w promieniu 1 km), WF-02 silnik dostępności, WF-03
rezerwacja i płatność, WF-04 zdarzenia lejka (KPI), WF-05 filtry, WF-06 anulowanie, WF-07 ponowna rezerwacja.
W kodzie: `Modules/Search/SearchRules.cs` (wartości RB-02, RB-04, RB-05, dojście = odległość × 1,3).

## 2. Owners – prywatny właściciel, kalendarz, kaucja (Adrian)

KPI-1 punktualne zwolnienia ≥ 98% · KPI-2 rezerwacje z potwierdzoną szkodą ≤ 1% · KPI-3 ≥ 70% właścicieli
udostępnia w 3. miesiącu co najmniej tyle godzin co w 1.

Stałe robocze: bufor 15 min (do wyboru 15/30/45), tolerancja 10 min, kaucja 50 zł (właściciel może podnieść
do 200 zł), okno zgłoszenia szkody 24 h od check-outu.

| ID | Reguła |
|---|---|
| RB-01 | Rezerwacja [p, k] tylko gdy: mieści się w oknie dostępności, nie nachodzi na blokadę ani inną rezerwację, po k zostaje pełny bufor, preautoryzacja kaucji się udała, a od potwierdzenia do końca okna zgłoszeń mija ≤ 7 dni. Przykład: blokada od nd 18:00, bufor 15 min → koniec 17:45 OK, 17:50 odrzucony. |
| RB-02 | Kaucja domyślnie 50 zł, maks. 200 zł; bez preautoryzacji brak potwierdzenia. |
| RB-03 | Tolerancja (10 min) zawsze krótsza od bufora. Po tolerancji kara 2 × stawka za każdą rozpoczętą godzinę od końca rezerwacji. Przykład: 12 zł/h, koniec 18:30 → check-out 18:38 = 0 zł, 18:45 = 24 zł, 19:35 = 48 zł; 18:40:00 = 0 zł, 18:40:01 = 24 zł. |
| RB-04 | Kara pobierana najpierw z kaucji. Kaucję (minus kary) zwalnia się 24 h po check-oucie, jeśli nie ma zgłoszenia szkody; przy zgłoszeniu – blokada do decyzji wsparcia. Kara > kaucja → nadwyżka jako należność do wsparcia. |
| RB-05 | Przypomnienia 30 i 10 min przed końcem; przedłużenie tylko, jeśli nowy koniec spełnia RB-01, inaczej informacja „wyjedź najpóźniej o …”. |
| RB-06 | Check-in i check-out: min. 2 zdjęcia (całe miejsce + otoczenie wskazane przez właściciela) z czasem i lokalizacją; system nie rozstrzyga winy – decyduje wsparcie. |

Wymagania MVP: WF-01 kalendarz okien i blokad, WF-02 walidacja rezerwacji z buforem, WF-03 kaucja,
WF-04 automatyczna kara, WF-05 protokół zdjęciowy i zgłoszenie szkody, WF-06 przypomnienia i przedłużenie.
Poza MVP: WF-07 reguły cykliczne, WF-08 raport dla właściciela.
W kodzie: `Modules/Owners/OwnerSpotRules.cs`, `OwnersOptions.cs` (kaucja 50–200 zł, bufory 15/30/45).

## 3. Companies – parking firmowy poza godzinami pracy (Oskar)

**Decyzja zespołu (ADR-006):** firma udostępnia parking **wyłącznie wtedy, gdy nie pracuje** – po godzinach
pracy, w dni wolne i w weekendy. Nie obsługujemy zwalniania miejsc pracowników, urlopów, puli rotacyjnej
ani przydziału miejsc w dni robocze. Analiza indywidualna Oskara opisuje wariant „pula pracownicza” – w
zakresie tym **nie** obowiązuje; obowiązuje zakres poniżej i kod modułu.

Reguły zaimplementowane w `Modules/Companies/OffHoursRuleService.cs` i `CompanyOptions.cs`:

| Reguła (z kodu) | Treść |
|---|---|
| Reguła poza godzinami | Firma ustawia godziny pracy (`WorkDayStart`–`WorkDayEnd`), dni robocze i stawkę; system sam generuje okna dostępności (`AvailabilitySource.CompanyRule`) dla wszystkich aktywnych miejsc firmy albo wskazanych `SpotIds`. |
| Bufory | Bufor przed rozpoczęciem pracy biura (domyślnie 60 min) i po jej zakończeniu (domyślnie 15 min) – kierowca nie może blokować miejsca, gdy przyjeżdżają pracownicy. |
| Weekendy | `AllowFullWeekends = true` → sobota i niedziela dostępne całą dobę, z zachowaniem bufora przed poniedziałkiem. |
| Horyzont | Okna generowane na 30 dni naprzód (`HorizonDays`), w strefie `Europe/Warsaw`. |
| Zmiana reguły | Nowa konfiguracja usuwa przyszłe okna wygenerowane poprzednią regułą, nie ruszając rezerwacji. |
| Walidacja | Koniec pracy musi być po początku; stawka nie może być ujemna; firma musi mieć aktywne miejsca. |

Do uzupełnienia przez Oskara: numery RB/WF i KPI w tej samej formie co u pozostałych osób (zgodne z tym zakresem).

## 4. Access – szlaban, uprawnienia, dziennik wjazdów (Bartosz)

KPI-1 udział automatycznych wjazdów ≥ 99% · KPI-2 p95 czasu decyzji ≤ 2 s · KPI-3 otwarcia nieuprawnione ≤ 0,1%.

| ID | Reguła |
|---|---|
| RB-01 | Okno wjazdu: od 15 min przed początkiem do 15 min przed końcem rezerwacji (17:00–21:00 → 16:45–20:45). |
| RB-02 | Jeden wjazd na raz: kolejny wjazd na to samo uprawnienie dopiero po wyjeździe (status „na parkingu” blokuje). |
| RB-03 | Wyjazd zawsze dozwolony, także po końcu rezerwacji (przekroczenie rozlicza Owners – kaucja). |
| RB-04 | LPR otwiera tylko przy identycznym numerze i pewności ≥ 90% [Z]; inaczej kierowca dostaje przycisk otwarcia w aplikacji. |
| RB-05 | Otwarcie z aplikacji: aktywne uprawnienie, okno wjazdu, telefon ≤ 50 m od punktu dostępu, raz na wjazd. |
| RB-06 | Anulowanie lub wygaśnięcie rezerwacji odwołuje uprawnienie na kontrolerze w ≤ 60 s; nie blokuje wyjazdu. |

Wymagania: WF-01 uprawnienie po opłaceniu (≤ 60 s na kontrolerze), WF-02 decyzja LPR, WF-03 otwarcie
z aplikacji, WF-04 dziennik zdarzeń, WF-05 panel ochrony (poza MVP), WF-06 zmiana tablicy (poza MVP),
WF-07 konfiguracja punktu dostępu. W kodzie: `GateDecision.cs` (`GateDecisionRules`), `AccessOptions.cs`
(próg 90, retencja dziennika 30 dni), dziennik tylko do dopisywania (`EntryEventAppendOnlyInterceptor`).

## 5. Support – „miejsce zajęte”, miejsca zastępcze (Mateusz)

KPI-1 zgłoszenia rozwiązane w < 10 min ≥ 90% · KPI-2 udział rozwiązanych automatycznie · KPI-3 nadużycia.

| ID | Reguła |
|---|---|
| RB-01 | Zgłoszenie od 15 min przed początkiem do końca rezerwacji; telefon ≤ 100 m od miejsca; zdjęcie z aparatu z ostatnich 5 min; GPS gorszy niż 50 m lub brak → do konsultanta. |
| RB-02 | Miejsce zastępcze: wolne przez cały pozostały czas + bufor właściciela, pasuje do pojazdu, ≤ 500 m w linii prostej, bez statusu „zgłoszone”. |
| RB-03 | Najpierw pula ogólna rosnąco po odległości, pula awaryjna tylko gdy ogólna pusta; maks. 3 propozycje. |
| RB-04 | Kierowca nie płaci za miejsce zastępcze, płatność za pierwotne wraca w całości. |
| RB-05 | Automat obsługuje maks. 2 zgłoszenia kierowcy w 30 dniach, kolejne → konsultant. |
| RB-06 | Zgłoszone miejsce dostaje status „zawieszone” i znika z wyszukiwarki; właściciel dostaje powiadomienie. |
| RB-07 | Propozycja zablokowana dla kierowcy 3 min; brak decyzji → konsultant. |

Wymagania: WF-01 przycisk „miejsce zajęte”, WF-02 przyjęcie zgłoszenia, WF-03 algorytm doboru,
WF-04 rezerwacja zastępcza, WF-05 konsola wyjątków, WF-06 dziennik incydentów (KPI), WF-07 kontrola
następcza (poza MVP). Opis endpointów: `src/Spotless.Api/Modules/Support/README.md`.

## Zależności i otwarte konflikty między modułami

| Temat | Kto | Stan |
|---|---|---|
| Okna dostępności (właściciel i reguła firmy) zasilają wyszukiwarkę i dobór miejsc zastępczych | Owners, Companies → Search, Support | wspólna tabela `AvailabilityWindows` (pole `Source`) |
| Bufor: Search RB-03 (15 min) vs bufor właściciela 15/30/45 | Search, Owners | obowiązuje bufor właściciela, jeśli ustawiony |
| Horyzont rezerwacji: 30 dni (Search RB-04) vs ≤ 7 dni do końca okna zgłoszeń (Owners RB-01, ważność preautoryzacji) | Search, Owners | **do ustalenia w grupie** (komentarz w `SearchRules.BookingHorizon`) |
| Kaucja w cenie łącznej czy osobno | Search, Owners | **do ustalenia** |
| Okno wjazdu (Access RB-01) a najwcześniejszy wjazd (Search RB-08) | Search, Access | Search RB-08 korzysta z Access RB-01 |
| Rezerwacja zastępcza musi być uprawnieniem na bramie w ≤ 60 s | Support → Access | wymaganie Access WF-01 |
| Kto płaci za miejsce zastępcze, gdy sprawcą jest klient z przedłużonym postojem (kaucja) | Support, Owners | [Z] do potwierdzenia |
