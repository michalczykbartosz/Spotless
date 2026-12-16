# Wizja produktu i persony

## Wizja

**Spotless – „Airbnb dla parkingów”.** Dwustronna platforma, która łączy kierowców szukających miejsca
z właścicielami niewykorzystanej przestrzeni parkingowej. Kierowca dostaje gwarancję miejsca, a właściciel
i zarządca bezobsługowo zarabiają na pustych miejscach. System zarządza harmonogramami dostępności,
geolokalizacją, płatnościami i kaucjami oraz generuje uprawnienia wjazdu dla szlabanów.

## Źródła podaży

| Źródło | Kto | Kiedy miejsca są dostępne |
|---|---|---|
| B2B – parkingi firmowe | biurowce, hotele, uczelnie | **tylko poza godzinami pracy firmy**: wieczory, noce, dni wolne, weekendy (decyzja ADR-006) |
| B2C – miejsca prywatne | garaże, miejsca pod blokiem, podjazdy, działki | okna ustawione przez właściciela w kalendarzu, z buforem przed jego powrotem |

## Persony (z analiz indywidualnych)

| Persona | Moduł / osoba | Cel | Ból dziś |
|---|---|---|---|
| **Tomasz**, 32 l., handlowiec – kierowca | Search – Wiktor | zarezerwować pewne miejsce w < 2 min (mapa, filtry, cena łączna, nawigacja) | krążenie 6–8 min po okolicy, niepewność, czy będzie miejsce |
| **Anna**, 45 l., księgowa – prywatna właścicielka garażu | Owners – Adrian | pełna kontrola nad kalendarzem, pewność, że po powrocie miejsce będzie wolne i nieuszkodzone (bufor, kaucja, protokół zdjęciowy) | najem przez OLX: kierowca oddał pilota 2 dni po terminie |
| **Office Manager** firmy z parkingiem | Companies – Oskar | raz ustawić godziny pracy firmy i bezobsługowo wynajmować cały parking po godzinach i w weekendy | parking stoi pusty po 17:00 i w weekendy, a ręczny wynajem się nie opłaca |
| **Jan**, 55 l., szef ochrony biurowca | Access – Bartosz | wpuszczanie uprawnionych kierowców bez udziału człowieka (LPR, PIN, aplikacja), pełny dziennik wjazdów | obcy kierowcy bez pilota czekają przed szlabanem, ręczne otwieranie |
| **Magda**, 26 l., konsultantka wsparcia | Support – Mateusz | dostawać tylko wyjątki; typowe „miejsce zajęte” rozwiązuje algorytm (do 3 miejsc zastępczych ≤ 500 m) | każde zgłoszenie obsługiwane ręcznie przez telefon |
| **Ewa**, 36 l., trenerka – kierowca, który zastaje zajęte miejsce | Support – Mateusz | w kilka minut dostać bezpłatne miejsce zastępcze i zwrot pieniędzy | spóźnienie na szkolenie, brak kontaktu z właścicielem |

Cele SMART i KPI każdej persony: `docs/04-wymagania.md`.

## Interfejsy (makiety z wcześniejszych zadań)

Strona główna, wyszukiwarka kierowcy z mapą, panel gospodarza (kalendarz, kaucja), panel B2B (reguła poza
godzinami pracy), stacja kontroli szlabanów GateKeeper, centrum obsługi incydentów. Front nie jest jeszcze
zaimplementowany – technologia frontu to decyzja otwarta (ADR-007).

## Granice systemu (MVP)

W zakresie: wyszukiwanie i rezerwacja, kalendarz właściciela z buforem i kaucją, reguła B2B poza godzinami
pracy, uprawnienia wjazdu i dziennik zdarzeń, obsługa „miejsce zajęte” z miejscami zastępczymi.

Poza zakresem MVP: dynamiczne ceny, likwidacja szkód ponad kaucję (OC kierowcy), odholowanie pojazdu,
integracja z systemami kadrowymi firm, rozliczenia podatkowe właścicieli, aplikacja mobilna (API jest wspólne
dla web i mobile).
