# PRD 1. Problem, wizja, cele i model biznesowy

## Co zawiera ta sekcja

Opis problemu, który rozwiązujemy, wizję produktu, mierzalne cele biznesowe (SMART) oraz sposób zarabiania. To otwarcie PRD – na tej podstawie zapada decyzja, czy produkt w ogóle budować.

## Dlaczego w PRD

To są informacje dla biznesu i całego zespołu, niezależne od technologii. Jeśli zmieni się problem albo model przychodów, zmienia się produkt – dlatego te treści są „nad” wymaganiami technicznymi i w SRS jedynie się do nich odwołujemy.

## 1.1 Problem

Opisujemy problem z perspektywy użytkownika i biznesu, najlepiej z danymi.

> **Przykład ze Spotless:** W miastach jest za mało miejsc parkingowych, a jednocześnie wiele miejsc stoi pustych: parkingi biurowe po 17:00 i w weekendy, prywatne miejsca w garażach, gdy właściciel jest w pracy lub na wyjeździe. Kierowca traci czas na krążenie, a właściciel nie ma prostego i bezpiecznego sposobu, żeby udostępnić miejsce obcej osobie.

## 1.2 Szansa i wizja

> **Przykład ze Spotless:** Platforma łączy kierowców z wolnymi miejscami prywatnymi (B2C) i firmowymi (B2B). Wizja: *kierowca w 2 minuty rezerwuje miejsce przy celu podróży i wjeżdża bez kontaktu z właścicielem, a właściciel zarabia na miejscu, które i tak stałoby puste.*

## 1.3 Cele biznesowe (SMART)

Każdy cel: konkretny, mierzalny, osiągalny, istotny, określony w czasie.

> **Przykład ze Spotless** – cele etapów procesu (szczegóły w [04-metryki-sukcesu](04-metryki-sukcesu.md)):
> - mediana czasu od otwarcia aplikacji do opłaconej rezerwacji ≤ 2 min,
> - obłożenie weekendowe parkingów firmowych udostępnionych regułą automatyczną ≥ 70% w ciągu pierwszego kwartału,
> - ≥ 99% wjazdów z ważną rezerwacją automatycznie (dni 61–90 pilotażu),
> - ≥ 98% najmów prywatnych zakończonych przed powrotem właściciela,
> - ≥ 90% zgłoszeń „miejsce zajęte” zamkniętych w < 10 min bez konsultanta.

## 1.4 Model przychodów

> **Przykład ze Spotless** (ustalenia ze spotkania 04.11):
>
> | Źródło | Wysokość (robocza) | Kto płaci |
> |---|---|---|
> | opłata serwisowa | ok. 2 zł za rezerwację | kierowca |
> | prowizja od najmu | ok. 10% | właściciel prywatny |
> | prowizja od wynajmu po godzinach | do ustalenia | firma udostępniająca parking |
> | abonament B2B (przydział miejsc pracownikom) | do ustalenia | firma |
>
> Płatności przyjmuje licencjonowany operator (np. Stripe Connect, PayU), który od razu dzieli kwotę między właściciela i platformę – Spotless nie przechowuje cudzych pieniędzy.

## 1.5 Przewaga konkurencyjna

> **Przykład ze Spotless:** przewagą nie jest samo ogłoszenie miejsca, tylko **gwarancje**: kaucja i automatyczna kara za przedłużony postój, zwrot i darmowe miejsce zastępcze, gdy miejsce jest zajęte, wjazd przez szlaban bez przekazywania pilota. Wszystkie wymagają płatności przez system, więc nie da się ich odtworzyć „na gotówkę”.

## Czego tu nie piszemy

Wymagań technicznych, liczb potrzebnych tylko do implementacji (np. próg pewności kamery 90%) ani wyboru technologii.
