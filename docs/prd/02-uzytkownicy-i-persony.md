# PRD 2. Użytkownicy i persony

## Co zawiera ta sekcja

- **Grupy użytkowników** – kto korzysta z produktu i w jakiej roli.
- **Interesariusze** – kto nie korzysta bezpośrednio, ale ma wpływ lub ponosi skutki.
- **Persony** – fikcyjne, ale realistyczne postacie reprezentujące najważniejsze grupy: cele, frustracje, kontekst.

## Dlaczego w PRD

Persony mówią, **dla kogo** i **po co** budujemy produkt – to podstawa do ustalania priorytetów i oceny pomysłów („czy Jan by z tego skorzystał?”). Nie opisują zachowania systemu, więc nie należą do SRS. W SRS z grup użytkowników robią się **aktorzy i role z uprawnieniami** – precyzyjna, techniczna wersja tej samej informacji.

## 2.1 Grupy użytkowników

> **Przykład ze Spotless:**
>
> | Grupa | Potrzeba | Jak zarabia lub zyskuje |
> |---|---|---|
> | Kierowca | szybko znaleźć i zarezerwować miejsce blisko celu | oszczędza czas, płaci za faktyczny postój |
> | Właściciel prywatny | udostępnić miejsce, gdy go nie używa, bez ryzyka | zarabia na pustym miejscu |
> | Zarządca parkingu firmowego (B2B) | udostępnić parking po godzinach bez ręcznej obsługi | przychód z prowizji, lepsze wykorzystanie parkingu |
> | Ochrona obiektu | wpuszczać tylko uprawnionych, bez domofonu | mniej pracy przy bramie |
> | Konsultant platformy | rozwiązywać tylko prawdziwe wyjątki | mniej ręcznych zgłoszeń |

Interesariusze: operator płatności, producenci kamer i szlabanów (instalatorzy), mieszkańcy osiedli z prywatnymi miejscami, prowadzący projekt.

## 2.2 Persony

> **Przykład ze Spotless:**
>
> **Tomasz, 32 lata, handlowiec – kierowca**
> Codziennie jeździ na spotkania w centrum, często autem zastępczym. Chce zarezerwować miejsce w minutę, zanim dojedzie, i wjechać od razu, bo zwykle jest spóźniony. Frustruje go krążenie po okolicy i parkometry, które nie przyjmują BLIK-a.
>
> **Anna, 38 lat, właścicielka miejsca w garażu podziemnym**
> Od poniedziałku do piątku jest w pracy poza miastem, miejsce stoi puste 10 godzin dziennie. Chce na nim zarabiać, ale boi się, że po powrocie miejsce będzie zajęte albo kierowca przedłuży postój. Akceptuje obcych tylko z kaucją i jasnymi zasadami.
>
> **Jan, 55 lat, szef ochrony biurowca**
> Od kiedy firma udostępnia parking po godzinach, sporą część zmiany spędza przy domofonie. Chce, żeby szlaban sam wpuszczał uprawnionych, a on mógł pilnować budynku. Nie chce kolejnego panelu do obsługi i chce wiedzieć, dlaczego kamera kogoś nie wpuściła.

## Jak persony wpływają na produkt

> **Przykład ze Spotless:**
> - Anna → **kaucja** (50–200 zł) i **bufor** przed jej powrotem (15, 30 lub 45 min); kara za przedłużony postój pobierana automatycznie.
> - Tomasz → wyszukiwanie z czasem dojścia, cena łączna od razu, otwarcie szlabanu z aplikacji, gdy kamera nie rozpozna auta zastępczego.
> - Jan → szlaban otwierany automatycznie, a przy odmowie kierowca dostaje powód i przycisk – Jan zajmuje się tylko wyjątkami.

## Czego tu nie piszemy

Uprawnień ról w systemie (np. „ochrona może otworzyć szlaban ręcznie z podaniem powodu”) – to wymaganie, które trafia do SRS.
