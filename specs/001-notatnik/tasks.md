# Lista zadań: Notatnik (`specs/001-notatnik/tasks.md`)

Utworzono na podstawie:
- [konstytucja.md](../../konstytucja.md)
- [specs/001-notatnik/specs.md](./specs.md)
- [specs/001-notatnik/plan.md](./plan.md)

**Zasady realizacji:**
- Jedno zadanie = jeden commit (z numerem zadania w opisie).
- Zadanie odhaczamy (`- [x]`) dopiero po wykonaniu i pozytywnym przejściu sprawdzenia z sekcji „Gotowe, gdy”, nie po samym napisaniu kodu.
- Przed zatwierdzeniem każdego zadania przeglądamy diff i sprawdzamy zgodność z konstytucją (zero dodatkowych bibliotek spoza szablonu `dotnet new avalonia.app`, zero połączeń sieciowych, brak funkcji spoza specyfikacji).
- Jeśli w trakcie realizacji wyjdzie luka lub błąd w specyfikacji, najpierw poprawiamy i commitujemy [specs/001-notatnik/specs.md](./specs.md), a dopiero potem zmieniamy kod.

---

- [x] **T01 Szablon i `.gitignore`**
  - **Zakres:** Utworzenie projektu okienkowego poleceniem `dotnet new avalonia.app -o Notatnik`, konfiguracja `.gitignore` dla `bin/` i `obj/`, weryfikacja `Notatnik/Notatnik.csproj` pod kątem braku bibliotek spoza szablonu (pkt 5 konstytucji) oraz uruchomienie pustego okna startowego przez `dotnet run`.
  - **Pliki:** `.gitignore`, `Notatnik/Notatnik.csproj`, `Notatnik/Program.cs`, `Notatnik/App.axaml`, `Notatnik/App.axaml.cs`, `Notatnik/MainWindow.axaml`, `Notatnik/MainWindow.axaml.cs`, `Notatnik/app.manifest`.
  - **Kryteria specyfikacji:** brak bezpośrednio zamykanych kryteriów K1–K9 (przygotowanie bazy aplikacji zgodnej z pkt 5 konstytucji i podłoża pod UTF-8 dla K3).
  - **Gotowe, gdy:** `dotnet run --project Notatnik` buduje aplikację i wyświetla puste okno, `Notatnik/Notatnik.csproj` zawiera wyłącznie zależności z szablonu Avalonia, a `git status` nie wykazuje katalogów `bin/` ani `obj/`.
  - **Commit:** `T01: szablon`.

- [x] **T02 Model notatki oraz formatowanie i parsowanie Markdown**
  - **Zakres:** Utworzenie modelu `Notatka` (jednoliniowy tytuł, wieloliniowa treść, lokalna data i godzina utworzenia, bez limitu liczby znaków) oraz klasy `FormatNotatek` realizującej:
    - serializację notatek do formatu `## RRRR-MM-DD GG:MM — Tytuł` (czas lokalny komputera, format 24-godzinny, myślnik pauza `—` U+2014) z treścią pod nagłówkiem i dokładnie jedną pustą linią pomiędzy kolejnymi notatkami;
    - parsowanie tekstu `notatki.md` rozpoznające początek nowej notatki wyłącznie po pełnym nagłówku `## RRRR-MM-DD GG:MM — Tytuł` i zachowujące zwykłe nagłówki `##` wewnątrz treści jako część tej samej notatki;
    - traktowanie pustego tekstu lub tekstu zawierającego wyłącznie białe znaki jako pustej listy notatek;
    - wykrywanie niezgodnej struktury dla zawartości przed pierwszym poprawnym nagłówkiem, dla notatki z poprawnym nagłówkiem bez treści oraz dla więcej niż jednej pustej linii między notatkami.
  - **Pliki:** `Notatnik/Models/Notatka.cs`, `Notatnik/Services/FormatNotatek.cs`.
  - **Kryteria specyfikacji:** część **K1**, **K2** i **K3** dotycząca modelu i formatu danych (pełne K3 wymaga późniejszego sprawdzenia interfejsu) oraz reguły rozpoznawania struktury dla **K9**.
  - **Gotowe, gdy:** `dotnet build Notatnik` kończy się z 0 błędów, a przegląd kodu potwierdza obsługę pełnego zestawu polskich znaków (`ą, ć, ę, ł, ń, ó, ś, ź, ż` i `Ą, Ć, Ę, Ł, Ń, Ó, Ś, Ź, Ż`), formatu `## RRRR-MM-DD GG:MM — Tytuł`, pojedynczej pustej linii rozdzielającej, `##` w treści oraz wykrywanie pustego tekstu i wszystkich przypadków niezgodnej struktury.
  - **Commit:** `T02: model i format notatek`.

- [x] **T03 Odczyt pliku `notatki.md` oraz obsługa braku pliku i błędów odczytu**
  - **Zakres:** Utworzenie klasy `MagazynNotatek` korzystającej ze ścieżki `notatki.md` w bieżącym katalogu roboczym programu (`Environment.CurrentDirectory`) w kodowaniu UTF-8 oraz implementacja odczytu przy starcie:
    - brak pliku `notatki.md` zwraca pustą listę notatek bez błędu;
    - istniejący plik `notatki.md` mający 0 bajtów lub zawierający wyłącznie białe znaki zwraca pustą listę notatek bez błędu struktury;
    - poprawny plik zwraca listę notatek od najnowszej z zachowaniem polskich znaków;
    - błąd odczytu (np. brak uprawnień dostępu) lub błąd niezgodnej struktury z `FormatNotatek` zwracają komunikat po polsku z poprawnymi polskimi znakami, ustawiają w `MagazynNotatek` stan blokujący zapis nowych notatek do ponownego uruchomienia programu oraz nie modyfikują i nie usuwają pliku `notatki.md`.
  - **Pliki:** `Notatnik/Services/MagazynNotatek.cs`.
  - **Kryteria specyfikacji:** część **K4** i **K6** dotycząca odczytu danych oraz **K9** w zakresie wykrywania błędów odczytu i niezgodnej struktury (pełne K4 wymaga późniejszego sprawdzenia interfejsu i ponownego uruchomienia programu).
  - **Gotowe, gdy:** `dotnet build Notatnik` kończy się z 0 błędów, a `MagazynNotatek` odczytuje `notatki.md` z `Environment.CurrentDirectory` w UTF-8 i zwraca jednoznaczny wynik (listę notatek albo błąd z komunikatem po polsku i flagą blokady zapisu) bez modyfikowania pliku `notatki.md`.
  - **Commit:** `T03: odczyt pliku notatek`.

- [x] **T04 Bezpieczny zapis na górze pliku i ochrona przed błędami I/O**
  - **Zakres:** Rozbudowa `MagazynNotatek` o zapis nowej notatki w UTF-8 do pliku `notatki.md` w `Environment.CurrentDirectory`:
    - odmowa zapisu w logice, jeśli `MagazynNotatek` jest w stanie błędu odczytu (K9);
    - dodanie nowej notatki na górze listy (także gdy dwie notatki zapisano w tej samej minucie) i przepisanie całego pliku przez `FormatNotatek`;
    - utworzenie pliku `notatki.md` przy pierwszym poprawnym zapisie, jeśli jeszcze nie istnieje;
    - bezpieczny zapis przez plik tymczasowy w `Environment.CurrentDirectory` i podmiana pliku docelowego dopiero po pełnym zapisie na dysk (z usunięciem niekompletnego pliku tymczasowego w razie błędu);
    - przy błędzie zapisu (np. brak uprawnień, atrybut tylko do odczytu) lub blokadzie pliku przez inny proces na Windows: zwrot polskiego komunikatu błędu z poprawnymi polskimi znakami i pełne zachowanie dotychczasowej zawartości `notatki.md`.
  - **Pliki:** `Notatnik/Services/MagazynNotatek.cs`.
  - **Kryteria specyfikacji:** **K1** (warstwa zapisu), **K2** (kolejność w tej samej minucie i przepisanie pliku), **K6** (utworzenie przy pierwszym zapisie), **K7**, **K8** (oraz egzekwowanie blokady **K9** w logice zapisu).
  - **Gotowe, gdy:** `dotnet build Notatnik` kończy się z 0 błędów, a zapis w `MagazynNotatek` umieszcza nową notatkę na górze pliku w UTF-8 przez plik tymczasowy, blokuje zapis przy stanie błędu K9 i gwarantuje brak uszkodzenia, skrócenia ani utraty dotychczasowego pliku `notatki.md` przy błędzie I/O lub blokadzie pliku.
  - **Commit:** `T04: bezpieczny zapis pliku`.

- [x] **T05 Układ głównego okna po polsku i wczytanie listy notatek przy starcie**
  - **Zakres:** Zaprojektowanie układu głównego okna w `Notatnik/MainWindow.axaml` i konfiguracji w `Notatnik/App.axaml` wyłącznie z wymaganymi elementami ze specyfikacji, w języku polskim z poprawnymi polskimi znakami (jednoliniowe pole tytułu bez limitu znaków, wieloliniowe pole treści bez limitu znaków, przycisk „Zapisz”, obszar komunikatów dla użytkownika oraz lista zapisanych notatek pokazująca od najnowszej tytuł, czas utworzenia `RRRR-MM-DD GG:MM` i pełną treść wraz z wieloliniowością i `##`; bez elementów spoza specyfikacji, takich jak podpowiedzi/placeholdery, edycja, usuwanie, wyszukiwanie czy odświeżanie) oraz wczytanie notatek przy starcie okna w `Notatnik/MainWindow.axaml.cs`.
  - **Pliki:** `Notatnik/App.axaml`, `Notatnik/MainWindow.axaml`, `Notatnik/MainWindow.axaml.cs`.
  - **Kryteria specyfikacji:** **K3** (polskie znaki w UI), **K4**, **K6** (czysty start bez pliku oraz przy pliku pustym/z samych białych znaków).
  - **Gotowe, gdy:** `dotnet run --project Notatnik` otwiera okno po polsku wyłącznie z elementami określonymi w specyfikacji; bez pliku `notatki.md` oraz przy pliku 0-bajtowym lub z samych białych znaków uruchamia się z pustą listą bez błędu, a po umieszczeniu poprawnych notatek w `notatki.md` i restarcie wyświetla je od najnowszej z tytułem, czasem utworzenia i pełną treścią.
  - **Commit:** `T05: uklad okna i lista notatek`.

- [x] **T06 Zapis z formularza, odświeżenie listy i walidacja pustej notatki**
  - **Zakres:** Obsługa kliknięcia przycisku „Zapisz” w `Notatnik/MainWindow.axaml.cs`:
    - walidacja: gdy pole tytułu lub pole treści jest puste albo zawiera wyłącznie białe znaki (spacje, tabulatory, puste linie), przycisk „Zapisz” pozostaje dostępny, okno wyświetla dokładnie komunikat `Wpisz tytuł i treść notatki`, nie zapisuje notatki i nie zmienia pliku `notatki.md`;
    - dla poprawnych danych: pobranie lokalnego czasu komputera, zapis przez `MagazynNotatek` do `notatki.md` w `Environment.CurrentDirectory`, wyczyszczenie pól tytułu i treści, wyświetlenie potwierdzenia po polsku z poprawnymi polskimi znakami oraz natychmiastowe odświeżenie listy notatek bez restartu programu.
  - **Pliki:** `Notatnik/MainWindow.axaml.cs`.
  - **Kryteria specyfikacji:** **K1**, **K2**, **K5**.
  - **Gotowe, gdy:** w uruchomionej aplikacji (`dotnet run --project Notatnik`) zapisanie nowej notatki zapisuje wpis na górze `notatki.md` w `Environment.CurrentDirectory`, czyści oba pola, wyświetla polskie potwierdzenie i od razu odświeża listę (także przy dwóch notatkach w tej samej minucie oraz z `##` w treści), a próba zapisu bez tytułu, bez treści lub z samymi białymi znakami przy dostępnym przycisku „Zapisz” wyświetla `Wpisz tytuł i treść notatki` i nie modyfikuje `notatki.md`.
  - **Commit:** `T06: zapis i walidacja formularza`.

- [x] **T07 Obsługa błędów zapisu, zablokowanego pliku i blokady zapisu po błędzie odczytu w UI**
  - **Zakres:** Obsługa w `Notatnik/MainWindow.axaml.cs` i `Notatnik/MainWindow.axaml`:
    - stanu błędu odczytu lub niezgodnej struktury `notatki.md` przy starcie: wyświetlenie komunikatu błędu po polsku z poprawnymi polskimi znakami, zablokowanie możliwości zapisywania nowych notatek w interfejsie i logice aż do ponownego uruchomienia programu po naprawieniu pliku `notatki.md` (lub przywróceniu dostępu do odczytu) oraz brak usunięcia i nadpisania pliku `notatki.md`;
    - błędów zapisu i zablokowanego pliku przy próbie zapisu: wyświetlenie komunikatu błędu po polsku z poprawnymi polskimi znakami, nienaruszenie pliku `notatki.md` i dotychczasowej listy oraz **pozostawienie wypełnionych pól tytułu i treści**, aby użytkownik nie utracił wpisanych danych.
  - **Pliki:** `Notatnik/MainWindow.axaml.cs`, `Notatnik/MainWindow.axaml`.
  - **Kryteria specyfikacji:** **K7**, **K8**, **K9**.
  - **Gotowe, gdy:** przy błędzie zapisu lub pliku `notatki.md` zablokowanym przez inny program na Windows okno wyświetla polski komunikat, `notatki.md` pozostaje nienaruszony, a wpisany tytuł i treść nadal znajdują się w polach; przy błędzie odczytu lub niezgodnej strukturze (nierozpoznana zawartość, nagłówek bez treści, więcej niż jedna pusta linia między notatkami) zapis pozostaje zablokowany do ponownego uruchomienia programu po naprawieniu `notatki.md`.
  - **Commit:** `T07: obsluga bledow i blokady zapisu`.

- [x] **T08 Końcowe sprawdzenie K1–K9 z dowodami w `dziennik.md` i przegląd w świeżym kontekście**
  - **Zakres:**
    1. Uruchomienie `dotnet build Notatnik` i `dotnet run --project Notatnik` oraz ręczne wykonanie wszystkich procedur „Sprawdzenie” dla **K1–K9** z [specs/001-notatnik/specs.md](./specs.md) (weryfikując plik `notatki.md` w `Environment.CurrentDirectory` i w zwykłym edytorze tekstu na Windows, zachowanie pól przy K7/K8, wszystkie przypadki K9 wraz z plikiem 0-bajtowym/białymi znakami oraz zgodność z pkt 1–6 konstytucji: brak komunikacji sieciowej i brak dodatkowych bibliotek w `Notatnik.csproj`).
    2. Zapisanie w [dziennik.md](../../dziennik.md) osobnego wpisu dla każdego kryterium **K1–K9** z konkretnym dowodem sprawdzenia (wynik polecenia albo fragment pliku `notatki.md`, nie samo zdanie „działa”), z wyraźnym oznaczeniem ewentualnych niezaliczonych kryteriów i wskazaniem, co poprawia się najpierw — specyfikację czy kod (w razie luki w specyfikacji najpierw poprawka i commit w `specs/001-notatnik/specs.md`, dopiero potem kod).
    3. Przeprowadzenie osobnego przeglądu końcowego w świeżym kontekście na podstawie wyłącznie [konstytucja.md](../../konstytucja.md), [specs/001-notatnik/specs.md](./specs.md) i pełnego `git diff` od commitu zawierającego aktualną specyfikację do bieżącego stanu repozytorium (zgłaszając luki wpływające na kryteria i wyjścia poza zakres specyfikacji, nie preferencje stylu).
  - **Pliki:** `dziennik.md` (oraz przy wykrytych niezgodnościach: najpierw `specs/001-notatnik/specs.md`, następnie odpowiednie pliki w `Notatnik/`).
  - **Kryteria specyfikacji:** **K1**, **K2**, **K3**, **K4**, **K5**, **K6**, **K7**, **K8**, **K9** oraz weryfikacja zgodności z **konstytucją (pkt 1–6)**.
  - **Gotowe, gdy:** `dotnet build Notatnik` zwraca 0 błędów, każde kryterium **K1–K9** ma w `dziennik.md` wpis z konkretnym dowodem i statusem przejścia, a przegląd końcowy w świeżym kontekście na pełnym `git diff` od commitu aktualnej specyfikacji potwierdza spełnienie wszystkich kryteriów i brak zmian poza zakresem specyfikacji.
  - **Commit:** `T08: sprawdzenie K1-K9 i dziennik`.

- [x] **T09 Aktualizacja i usuwanie notatek w `MagazynNotatek`**
  - **Zakres:** Rozbudowa `Notatnik/Services/MagazynNotatek.cs` o metody bezpiecznej aktualizacji wybranej notatki (po indeksie, z zachowaniem oryginalnej daty i godziny utworzenia oraz pozycji na liście) i bezpiecznego usuwania wybranej notatki (po indeksie, z bezpiecznym zapisem pustego pliku po usunięciu ostatniej notatki), z pełnym egzekwowaniem blokady K9 oraz ochroną `notatki.md` przy błędach K7/K8.
  - **Pliki:** `Notatnik/Services/MagazynNotatek.cs`.
  - **Kryteria specyfikacji:** **K10**, **K11**, **K12** (warstwa danych).
  - **Gotowe, gdy:** `dotnet build Notatnik` kończy się 0 błędów, a `MagazynNotatek` aktualizuje i usuwa wybraną notatkę przez plik tymczasowy w UTF-8, chroniąc `notatki.md` przy błędach I/O, blokadzie pliku i blokadzie K9.
  - **Commit:** `T09: edycja i usuwanie w magazynie`.

- [x] **T10 Wybór notatki, tryb edycji, anulowanie i usuwanie w UI**
  - **Zakres:** Rozbudowa `Notatnik/MainWindow.axaml` i `Notatnik/MainWindow.axaml.cs` o wybór notatki na liście (`ListBox`), przyciski „Edytuj”, „Usuń” i „Anuluj”, wczytanie wybranej notatki do pól formularza, zapis zmian z walidacją K5 i zachowaniem pól przy K7/K8, usuwanie wybranej notatki z odświeżeniem listy (oraz wyjściem z trybu edycji przy usunięciu edytowanej notatki) i blokadę przycisków zapisu/edycji/usuwania w stanie błędu K9.
  - **Pliki:** `Notatnik/MainWindow.axaml`, `Notatnik/MainWindow.axaml.cs`.
  - **Kryteria specyfikacji:** **K10**, **K11**, **K12**.
  - **Gotowe, gdy:** `dotnet build Notatnik` kończy się 0 błędów, a uruchomiona aplikacja obsługuje wybór, edycję, anulowanie i usuwanie notatek bez regresji dla K1–K9.
  - **Commit:** `T10: edycja i usuwanie w interfejsie`.

- [x] **T11 Końcowe sprawdzenie K1–K12 i wpis w `dziennik.md`**
  - **Zakres:** Budowanie `Notatnik`, weryfikacja wszystkich kryteriów **K1–K12** w uruchomionej aplikacji (brak regresji K1–K9 oraz pełna weryfikacja K10–K12), potwierdzenie zgodności z `konstytucja.md` (brak dodatkowych bibliotek i sieci) oraz dopisanie dowodów w `dziennik.md`.
  - **Pliki:** `dziennik.md`.
  - **Kryteria specyfikacji:** **K1–K12**.
  - **Gotowe, gdy:** `dotnet build Notatnik` zwraca 0 błędów, wszystkie kryteria K1–K12 są zaliczone i udokumentowane w `dziennik.md`.
  - **Commit:** `T11: weryfikacja K1-K12 i dziennik`.
