# SRS 4. Wymagania jakościowe (pozafunkcjonalne)

## Co zawiera ta sekcja

Opis tego, **jak dobrze** system ma działać: wydajność, dostępność, bezpieczeństwo, ochrona danych, użyteczność, modyfikowalność. Każde wymaganie zapisujemy jako **scenariusz jakościowy** z mierzalną reakcją.

## Dlaczego w SRS

„System ma być szybki i bezpieczny” to życzenie, nie wymaganie – nie da się go przetestować. W PRD wystarczy oczekiwanie biznesowe („bez kolejki na ulicy”). SRS zamienia je w liczbę, pod którą projektuje się architekturę i pisze testy.

## Format scenariusza

**Źródło bodźca → bodziec → artefakt → środowisko → reakcja → miara reakcji.**

## Przykład ze Spotless

| ID | Atrybut | Scenariusz | Miara |
|---|---|---|---|
| Q-01 | Dostępność | Kontroler bramy traci połączenie z serwerem na 2 h w piątek 16:30–18:30; ok. 60 wjazdów z rezerwacją opłaconą przed awarią. | ≥ 98% wjazdów automatycznie, 0 utraconych zdarzeń, synchronizacja ≤ 5 min po powrocie łącza |
| Q-02 | Wydajność | Piątek 16:45–17:15: 120 aut w 30 min, lista 2000 uprawnień. | czas decyzji P95 ≤ 2 s, P99 ≤ 4 s, maks. ≤ 10 s |
| Q-03 | Bezpieczeństwo | Auto bez rezerwacji z tablicą różniącą się 1 znakiem od uprawnionej. | 0 otwarć w 200 próbach |
| Q-04 | Bezpieczeństwo | Użytkownik zna numer cudzej rezerwacji i próbuje ją otworzyć. | serwer sprawdza rolę **i** własność zasobu – odmowa |
| Q-05 | Bezpieczeństwo | 5 błędnych kodów PIN na jednej bramie w 5 min. | kolejna próba odrzucona (HTTP 429) do końca okna |
| Q-06 | Ochrona danych (RODO) | Tablica i lokalizacja to dane osobowe. | lokalizacja zapisywana tylko przy zdjęciu lub zgłoszeniu; zdjęcia i logi przechowywane 30 dni, dłużej tylko przy otwartym sporze; lista tablic na kontrolerze zaszyfrowana |
| Q-07 | Użyteczność | Kierowca z odmową przy bramie ma kilka sekund na reakcję. | powiadomienie z powodem i przyciskiem otwarcia w ≤ 5 s |
| Q-08 | Modyfikowalność | Nowy typ kamery u klienta. | zmiana tylko w adapterze sprzętu, bez zmian w logice decyzji |

Wymagania logowania z ustaleń 19.11: hasła przechowywane jako skrót Argon2, token dostępu ważny 15 min, token odświeżający wymieniany przy każdym użyciu, 2FA dla administratora, konsultanta i zarządcy parkingu B2B, limit nieudanych prób logowania.

## Kompromisy

Atrybuty jakościowe bywają sprzeczne – SRS powinien to nazwać:

> **Przykład ze Spotless:** decyzja o otwarciu zapada lokalnie na kontrolerze (lepsza dostępność i wydajność – Q-01, Q-02), ale anulowanie rezerwacji w trakcie awarii łącza nie dotrze do bramy (słabsze bezpieczeństwo – Q-03). Wymagamy też identycznej tablicy zamiast dopasowania „z tolerancją 1 znaku”: więcej odmów i kliknięć w aplikacji, ale praktycznie zero wpuszczeń obcych.

## Kolejność ważności

Ustalamy, co wygrywa przy konflikcie. Dla szlabanu: dostępność → wydajność → bezpieczeństwo → modyfikowalność → użyteczność. Niedziałający szlaban oznacza ręczną obsługę całego parkingu, więc dostępność jest najważniejsza.
