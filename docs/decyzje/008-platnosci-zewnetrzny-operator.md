# 008. Płatności przez zewnętrznego licencjonowanego operatora

- **Status:** przyjęta
- **Data:** 2026-11-04
- **Autor:** Adrian Kida

## Kontekst

Kierowca płaci za rezerwację, a pieniądze trafiają do właściciela prywatnego lub firmy. Przy miejscach prywatnych potrzebna jest kaucja, z której automatycznie pobiera się karę za przedłużony postój. Firmy B2B rozliczają się przelewem na fakturę.

## Decyzja

Płatności przyjmuje licencjonowany operator (np. Stripe Connect lub PayU), który od razu dzieli kwotę między właściciela i platformę. Spotless **nie przechowuje cudzych pieniędzy ani danych kart** – tylko token od operatora. Każda operacja na pieniądzach (opłata, blokada kaucji, kara, zwrot, wypłata) to osobny wiersz w rejestrze `Payment`.

## Rozważane alternatywy

- **Własne konto platformy i ręczne wypłaty** – wymagałoby licencji instytucji płatniczej i dużej odpowiedzialności prawnej.
- **Płatność gotówką na miejscu** – uniemożliwia kaucję, automatyczną karę, zwrot i miejsce zastępcze, czyli główne gwarancje produktu.

## Uzasadnienie

Operator bierze na siebie zgodność z przepisami i bezpieczeństwo kart (silne uwierzytelnienie robi bank), a obsługuje BLIK, Apple Pay i Google Pay. Rejestr operacji ułatwia raport przychodów właściciela.

## Konsekwencje

- Powiadomienia od operatora przyjmujemy tylko z poprawnym podpisem.
- Klucz idempotencji chroni przed podwójnym pobraniem.
- Kaucja wymaga płatności kartą (preautoryzacja) – przy BLIK-u trzeba będzie to rozwiązać osobno.
