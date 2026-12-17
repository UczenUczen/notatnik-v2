# Plan budowy programu Notatnik (`specs/001-notatnik/plan.md`)

Plan opracowany na podstawie dokumentów:
- Instrukcja lekcji 4e / zadania 4.8 („Pełna pętla: notatnik od nowa”)
- [konstytucja.md](../../konstytucja.md)
- [specs/001-notatnik/specs.md](./specs.md)
- [decyzje/0001-format-pliku-notatek.md](../../decyzje/0001-format-pliku-notatek.md)

---

## 1. Założenia architektoniczne i technologiczne

- **Technologia:** aplikacja okienkowa w **Avalonia** (.NET), utworzona poleceniem `dotnet new avalonia.app -o Notatnik`, bez dodawania jakichkolwiek zewnętrznych bibliotek czy pakietów NuGet poza tymi, które dostarcza sam szablon projektu i standardowa biblioteka .NET.
- **Lokalizacja i kodowanie pliku danych:** wszystkie notatki zapisywane są w jednym pliku tekstowym `notatki.md` w kodowaniu UTF-8, umieszczonym w bieżącym katalogu roboczym programu (`Environment.CurrentDirectory`).
- **Format i walidacja pliku `notatki.md`:**
  - każda notatka rozpoczyna się nagłówkiem `## RRRR-MM-DD GG:MM — Tytuł` (czas lokalny komputera w formacie 24-godzinnym, myślnik pauza `—` U+2014), pod którym znajduje się jedno- lub wieloliniowa treść (mogąca zawierać składnię Markdown, w tym `##`, bez limitu liczby znaków);
  - kolejne notatki oddziela dokładnie jedna pusta linia, a najnowsza notatka zawsze znajduje się na samej górze pliku;
  - istniejący plik `notatki.md` mający 0 bajtów lub zawierający wyłącznie białe znaki traktowany jest jako pusta lista notatek (bez błędu);
  - niezgodna struktura pliku (m.in. nierozpoznana zawartość, notatka zawierająca poprawny nagłówek bez treści albo więcej niż jedna pusta linia między notatkami) lub błąd dostępu przy odczycie uruchamiają obsługę błędu K9 i blokują możliwość zapisywania nowych notatek do czasu ponownego uruchomienia programu po naprawieniu pliku `notatki.md`.
- **Bezpieczeństwo danych przy zapisie:** zapis z najnowszą notatką na górze przepisuje cały plik `notatki.md` przez plik tymczasowy w `Environment.CurrentDirectory`, podmieniając plik docelowy dopiero po pełnym zapisie. W przypadku nieudanego zapisu (K7, K8) dotychczasowy plik `notatki.md` pozostaje nienaruszony, a pola tytułu i treści w oknie pozostają wypełnione.
- **Język i weryfikacja:** cały interfejs, komunikaty i potwierdzenia w języku polskim z poprawnymi polskimi znakami. Weryfikacja opiera się na budowaniu (`dotnet build`), uruchamianiu programu (`dotnet run`), sprawdzaniu wszystkich kryteriów K1–K12 oraz dokumentowaniu dowodów w [dziennik.md](../../dziennik.md) — bez tworzenia osobnego projektu testowego i bez zewnętrznych frameworków testowych NuGet.

---

## 2. Sprawdzenie zgodności z konstytucją

| Punkt konstytucji | Zgodność planu |
|---|---|
| **1. Program do zapisywania krótkich notatek na jednym komputerze, dla jednej osoby.** | Tak — aplikacja desktopowa dla jednego użytkownika, bez kont, logowania ani wielostanowiskowej synchronizacji. |
| **2. Notatki są zwykłym plikiem tekstowym, który da się otworzyć i poprawić w każdym edytorze bez tego programu.** | Tak — dane przechowywane są wyłącznie w jawnym pliku tekstowym Markdown `notatki.md` (UTF-8) w `Environment.CurrentDirectory`, czytelnym i edytowalnym w dowolnym edytorze tekstu. |
| **3. Program nigdy nie wysyła niczego poza komputer użytkownika.** | Tak — brak jakiejkolwiek komunikacji sieciowej, usług zewnętrznych, telemetrii czy chmury; operacje ograniczają się wyłącznie do lokalnego pliku `notatki.md` (weryfikowane dodatkowo na etapie końcowego sprawdzenia i przeglądu diffu). |
| **4. Interfejs po polsku, z poprawnymi polskimi znakami.** | Tak — wszystkie elementy UI ze specyfikacji, etykiety, przycisk „Zapisz” i komunikaty błędów/potwierdzeń są po polsku i zapisywane w UTF-8. |
| **5. Bez dodatkowych bibliotek — tylko to, co daje szablon projektu.** | Tak — jedynym projektem kodowym jest `Notatnik` utworzony z `dotnet new avalonia.app -o Notatnik`. Nie ma projektu `Notatnik.Tests` ani żadnych dodatkowych pakietów NuGet (brak bibliotek MVVM, parserów Markdown czy frameworków testowych). |
| **6. Specyfikacja żadnej funkcji nie może zaprzeczyć tym punktom. Zmiana konstytucji to osobna, zapisana decyzja.** | Tak — wszystkie zadania realizują wyłącznie wymagania z [specs/001-notatnik/specs.md](./specs.md). W razie wykrycia luki podczas realizacji najpierw aktualizowana jest specyfikacja (z osobnym commitem), a dopiero potem kod. |

---

## 3. Poza zakresem pierwszej wersji programu

Zgodnie z [specs/001-notatnik/specs.md](./specs.md) (sekcje 3 i 4) oraz [konstytucja.md](../../konstytucja.md) do zakresu programu **nie należą**:
- wyszukiwanie ani filtrowanie notatek,
- renderowanie lub formatowanie podglądu Markdown do postaci bogatego tekstu/HTML (treść z ewentualną składnią Markdown przechowywana i wyświetlana jest jako zwykły tekst),
- podpowiedzi (placeholdery/tooltipy) ani inne elementy UI niewymienione w specyfikacji (np. przycisk odświeżania pliku lub ustawienia),
- obsługa wielu plików notatek, wybór ścieżki zapisu przez użytkownika ani eksport/import do innych formatów,
- funkcje sieciowe (synchronizacja, chmura, kopie zapasowe online, telemetria, sprawdzanie aktualizacji),
- konta użytkowników, logowanie, role lub zabezpieczanie hasłem,
- limity długości tytułu lub treści notatki,
- osobne projekty testowe i jakiekolwiek dodatkowe biblioteki spoza szablonu `dotnet new avalonia.app`.

---

## 4. Planowana struktura plików projektu

Konkretne pliki tworzone lub zmieniane w trakcie prac:
- `.gitignore` — ignorowanie katalogów `bin/` i `obj/`.
- `Notatnik/Notatnik.csproj` — plik projektu utworzony przez `dotnet new avalonia.app -o Notatnik` (bez dodatkowych bibliotek).
- `Notatnik/Program.cs` — punkt wejścia aplikacji Avalonia z szablonu.
- `Notatnik/App.axaml` i `Notatnik/App.axaml.cs` — konfiguracja aplikacji Avalonia z szablonu.
- `Notatnik/MainWindow.axaml` i `Notatnik/MainWindow.axaml.cs` — główne okno aplikacji i obsługa zdarzeń interfejsu.
- `Notatnik/app.manifest` — manifest aplikacji Windows generowany przez szablon `avalonia.app`.
- `Notatnik/Models/Notatka.cs` — model pojedynczej notatki (`Tytul`, `Tresc`, `DataUtworzenia`).
- `Notatnik/Services/FormatNotatek.cs` — serializacja i parsowanie formatu `## RRRR-MM-DD GG:MM — Tytuł` oraz walidacja struktury pliku `notatki.md`.
- `Notatnik/Services/MagazynNotatek.cs` — odczyt i bezpieczny zapis pliku `notatki.md` w `Environment.CurrentDirectory` w kodowaniu UTF-8.
- `dziennik.md` — zapis postępów, dowodów dla kryteriów K1–K9 oraz wniosków z realizacji.

---

## 5. Kolejność prac — 8 zadań (jedno zadanie, jeden commit)

Każde z poniższych 8 zadań odpowiada jednemu commitowi, z własnym warunkiem „Gotowe, gdy” oraz odhaczeniem po sprawdzeniu (docelowo w `specs/001-notatnik/tasks.md`). Przy każdym zadaniu obowiązuje przeczytanie diffu przed zatwierdzeniem oraz zasada: w razie wykrycia błędu w specyfikacji najpierw poprawka i commit w `specs/001-notatnik/specs.md`, dopiero potem kod.

### T01. Szablon i `.gitignore`
- **Zakres prac:**
  - Utworzenie projektu okienkowego poleceniem `dotnet new avalonia.app -o Notatnik`.
  - Utworzenie pliku `.gitignore` obejmującego `bin/` i `obj/`.
  - Weryfikacja w `Notatnik/Notatnik.csproj`, że nie dodano żadnych bibliotek spoza szablonu (pkt 5 konstytucji).
  - Uruchomienie programu poleceniem `dotnet run` w celu sprawdzenia czystego okna startowego.
- **Pliki utworzone lub zmienione:**
  - Utworzone: `.gitignore`, `Notatnik/Notatnik.csproj`, `Notatnik/Program.cs`, `Notatnik/App.axaml`, `Notatnik/App.axaml.cs`, `Notatnik/MainWindow.axaml`, `Notatnik/MainWindow.axaml.cs`, `Notatnik/app.manifest`.
- **Gotowe, gdy:** `dotnet run --project Notatnik` buduje aplikację i wyświetla puste okno, a `git status` nie wykazuje śledzonych katalogów `bin/` i `obj/`.
- **Zamykane kryteria / zasady:** przygotowanie bazy aplikacji zgodnej z pkt 5 konstytucji.
- **Commit:** `T01: szablon`.

---

### T02. Model notatki oraz formatowanie i parsowanie Markdown
- **Zakres prac:**
  - Utworzenie modelu `Notatka` z polami na jednoliniowy tytuł, wieloliniową treść i lokalną datę z godziną utworzenia (bez limitu liczby znaków).
  - Implementacja w `FormatNotatek` serializacji listy notatek do formatu `## RRRR-MM-DD GG:MM — Tytuł` (czas lokalny, format 24-godzinny, myślnik pauza `—` U+2014) z treścią pod nagłówkiem i dokładnie jedną pustą linią pomiędzy kolejnymi notatkami.
  - Implementacja parsera w `FormatNotatek`:
    - rozpoznawanie początku nowej notatki wyłącznie po pełnym nagłówku `## RRRR-MM-DD GG:MM — Tytuł`,
    - zachowywanie zwykłych nagłówków `##` wewnątrz treści jako części tej samej notatki,
    - traktowanie pustego tekstu lub tekstu złożonego wyłącznie z białych znaków jako pustej listy notatek,
    - zgłaszanie błędu niezgodnej struktury dla tekstu niepustego z zawartością przed pierwszym poprawnym nagłówkiem, dla notatki z poprawnym nagłówkiem bez treści oraz dla więcej niż jednej pustej linii między notatkami.
- **Pliki utworzone lub zmienione:**
  - Utworzone: `Notatnik/Models/Notatka.cs`, `Notatnik/Services/FormatNotatek.cs`.
- **Gotowe, gdy:** `dotnet build Notatnik` kończy się 0 błędów; przegląd kodu potwierdza obsługę pełnego zestawu polskich znaków, formatu `## RRRR-MM-DD GG:MM — Tytuł`, dokładnie jednej pustej linii między notatkami, `##` wewnątrz treści oraz wykrywanie pustego tekstu i wszystkich przypadków niezgodnej struktury.
- **Zamykane kryteria:** część **K1**, **K2** i **K3** dotycząca modelu i formatu danych (pełne K3 wymaga późniejszego sprawdzenia interfejsu).
- **Commit:** `T02: model i format notatek`.

---

### T03. Odczyt pliku `notatki.md` oraz obsługa braku pliku i błędów odczytu
- **Zakres prac:**
  - Utworzenie `MagazynNotatek` ustalającego ścieżkę do pliku `notatki.md` w bieżącym katalogu roboczym programu (`Environment.CurrentDirectory`) z kodowaniem UTF-8.
  - Implementacja operacji odczytu przy starcie:
    - brak pliku `notatki.md` zwraca pustą listę notatek bez błędu odczytu;
    - istniejący plik `notatki.md` o rozmiarze 0 bajtów lub zawierający wyłącznie białe znaki zwraca pustą listę notatek bez błędu struktury;
    - poprawny plik zwraca wczytane notatki w kolejności od najnowszej z zachowaniem polskich znaków;
    - błąd odczytu (np. brak uprawnień dostępu) lub błąd niezgodnej struktury z `FormatNotatek` zwracają polski komunikat błędu z poprawnymi polskimi znakami, oznaczają w `MagazynNotatek` stan blokujący zapis nowych notatek do ponownego uruchomienia programu oraz nie modyfikują ani nie usuwają pliku `notatki.md`.
- **Pliki utworzone lub zmienione:**
  - Utworzone: `Notatnik/Services/MagazynNotatek.cs`.
- **Gotowe, gdy:** `dotnet build Notatnik` kończy się 0 błędów, a `MagazynNotatek` odczytuje plik z `Environment.CurrentDirectory` w UTF-8 i zwraca jednoznaczny wynik (lista notatek albo błąd z komunikatem po polsku i flagą blokady zapisu) bez modyfikowania `notatki.md`.
- **Zamykane kryteria:** część **K4** i **K6** dotycząca odczytu danych oraz **K9** w zakresie wykrywania błędów odczytu i niezgodnej struktury (pełne K4 wymaga późniejszego sprawdzenia interfejsu i ponownego uruchomienia programu).
- **Commit:** `T03: odczyt pliku notatek`.

---

### T04. Bezpieczny zapis na górze pliku i ochrona przed błędami I/O
- **Zakres prac:**
  - Rozbudowa `MagazynNotatek` o operację dodania nowej notatki i zapisu pliku `notatki.md` w `Environment.CurrentDirectory` (UTF-8):
    - odmowa zapisu w logice, jeśli `MagazynNotatek` znajduje się w stanie błędu odczytu (K9);
    - dodanie nowej notatki na górze listy (powyżej dotychczasowych notatek, także gdy dwie notatki powstały w tej samej minucie) i przepisanie całego pliku przez `FormatNotatek`;
    - utworzenie pliku `notatki.md` przy pierwszym poprawnym zapisie, jeśli jeszcze nie istnieje;
    - bezpieczny zapis przez plik tymczasowy w `Environment.CurrentDirectory` i podmianę pliku docelowego dopiero po pełnym zapisie na dysk (z usunięciem niekompletnego pliku tymczasowego w razie błędu);
    - przy błędzie zapisu (np. brak uprawnień, tylko do odczytu) lub blokadzie pliku przez inny proces na Windows: zwrot polskiego komunikatu błędu z poprawnymi polskimi znakami przy zachowaniu nienaruszonej zawartości dotychczasowego pliku `notatki.md`.
- **Pliki utworzone lub zmienione:**
  - Zmienione: `Notatnik/Services/MagazynNotatek.cs`.
- **Gotowe, gdy:** `dotnet build Notatnik` kończy się 0 błędów, a logika zapisu przepisuje `notatki.md` przez plik tymczasowy w UTF-8 z najnowszą notatką na górze i gwarantuje brak skrócenia lub utraty danych w przypadku wyjątku I/O lub blokady pliku.
- **Zamykane kryteria:** **K1** (warstwa zapisu), **K2** (kolejność w tej samej minucie i przepisanie pliku), **K6** (utworzenie przy pierwszym zapisie), **K7**, **K8**.
- **Commit:** `T04: bezpieczny zapis pliku`.

---

### T05. Układ głównego okna po polsku i wczytanie listy notatek przy starcie
- **Zakres prac:**
  - Zaprojektowanie układu okna głównego w `MainWindow.axaml` oraz konfiguracja w `App.axaml` — wyłącznie elementy określone w specyfikacji, w całości po polsku z poprawnymi polskimi znakami:
    - jednoliniowe pole tytułu (bez limitu znaków);
    - wieloliniowe pole treści (bez limitu znaków);
    - przycisk „Zapisz”;
    - obszar komunikatów dla użytkownika;
    - lista zapisanych notatek prezentująca każdą notatkę od najnowszej: tytuł, czas utworzenia (`RRRR-MM-DD GG:MM`) oraz pełną treść (w tym wieloliniową i zawierającą `##`).
  - Brak jakichkolwiek elementów spoza specyfikacji (bez podpowiedzi/placeholderów, przycisków edycji, usuwania, wyszukiwania czy odświeżania).
  - Wczytanie notatek przez `MagazynNotatek` przy otwarciu okna w `MainWindow.axaml.cs` i wyświetlenie ich na liście (pusta lista przy braku pliku lub pliku pustym/z samych białych znaków).
- **Pliki utworzone lub zmienione:**
  - Zmienione: `Notatnik/App.axaml`, `Notatnik/MainWindow.axaml`, `Notatnik/MainWindow.axaml.cs`.
- **Gotowe, gdy:** `dotnet run --project Notatnik` otwiera okno z polskimi napisami bez podpowiedzi spoza specyfikacji; bez pliku `notatki.md` oraz przy pliku 0-bajtowym/z samymi białymi znakami startuje z pustą listą bez błędu, a po umieszczeniu poprawnych wpisów w `notatki.md` i restarcie wyświetla je od najnowszej z tytułem, czasem i treścią.
- **Zamykane kryteria:** **K3** (polskie znaki w UI), **K4**, **K6** (czysty start).
- **Commit:** `T05: uklad okna i lista notatek`.

---

### T06. Zapis z formularza, odświeżenie listy i walidacja pustej notatki
- **Zakres prac:**
  - Podpięcie obsługi kliknięcia przycisku „Zapisz” w `MainWindow.axaml.cs`:
    - walidacja: gdy pole tytułu lub pole treści jest puste albo zawiera wyłącznie białe znaki (spacje, tabulatory, puste linie), przycisk „Zapisz” pozostaje dostępny, okno wyświetla dokładnie komunikat `Wpisz tytuł i treść notatki`, nie zapisuje notatki i nie modyfikuje `notatki.md` (K5);
    - przy poprawnych danych: utworzenie notatki z lokalnym czasem komputera, zapis przez `MagazynNotatek` do `notatki.md` w `Environment.CurrentDirectory`, wyczyszczenie pól tytułu i treści, wyświetlenie potwierdzenia po polsku z poprawnymi polskimi znakami oraz natychmiastowe odświeżenie listy notatek w oknie bez restartu programu (K1, K2).
- **Pliki utworzone lub zmienione:**
  - Zmienione: `Notatnik/MainWindow.axaml.cs`.
- **Gotowe, gdy:** w uruchomionej aplikacji (`dotnet run --project Notatnik`) zapisanie nowej notatki tworzy lub aktualizuje `notatki.md` w `Environment.CurrentDirectory`, czyści oba pola, wyświetla polskie potwierdzenie i od razu pokazuje wpis na górze listy; próba zapisu bez tytułu, bez treści lub z samymi białymi znakami pozostawia przycisk „Zapisz” dostępny, pokazuje `Wpisz tytuł i treść notatki` i nie zmienia `notatki.md`.
- **Zamykane kryteria:** **K1**, **K2**, **K5**.
- **Commit:** `T06: zapis i walidacja formularza`.

---

### T07. Obsługa błędów zapisu, zablokowanego pliku i blokady zapisu po błędzie odczytu w UI
- **Zakres prac:**
  - Obsługa stanu błędu odczytu / niezgodnej struktury `notatki.md` przy starcie okna w `MainWindow.axaml.cs`:
    - wyświetlenie komunikatu błędu po polsku z poprawnymi polskimi znakami w obszarze komunikatów;
    - zablokowanie możliwości zapisywania nowych notatek w interfejsie (dezaktywacja przycisku „Zapisz” i zablokowanie operacji zapisu) aż do ponownego uruchomienia programu po naprawieniu pliku `notatki.md` (lub przywróceniu dostępu do odczytu);
    - gwarancja nieusuwania i nienadpisywania istniejącego pliku `notatki.md`.
  - Obsługa błędu zapisu (K7) oraz zablokowanego pliku (K8) podczas próby zapisu w `MainWindow.axaml.cs`:
    - wyświetlenie komunikatu błędu po polsku z poprawnymi polskimi znakami;
    - nienaruszenie dotychczasowej zawartości pliku `notatki.md` ani listy widocznej w oknie;
    - **pozostawienie wypełnionych pól tytułu i treści**, aby użytkownik nie utracił wpisanych danych po nieudanym zapisie.
- **Pliki utworzone lub zmienione:**
  - Zmienione: `Notatnik/MainWindow.axaml.cs`, `Notatnik/MainWindow.axaml`.
- **Gotowe, gdy:** przy błędzie zapisu lub pliku zablokowanym przez inny program na Windows okno wyświetla polski komunikat, `notatki.md` jest nienaruszony, a wpisany tytuł i treść nadal znajdują się w polach; przy błędzie odczytu lub uszkodzonej strukturze (w tym nagłówek bez treści i ponad jedna pusta linia między wpisami) zapis pozostaje zablokowany do ponownego uruchomienia programu po naprawieniu `notatki.md`.
- **Zamykane kryteria:** **K7**, **K8**, **K9**.
- **Commit:** `T07: obsluga bledow i blokady zapisu`.

---

### T08. Końcowe sprawdzenie K1–K9 z dowodami w `dziennik.md` i przegląd w świeżym kontekście
- **Zakres prac:**
  1. **Budowanie i ręczne sprawdzenie K1–K9:** uruchomienie `dotnet build Notatnik` oraz `dotnet run --project Notatnik` (weryfikując plik `notatki.md` w `Environment.CurrentDirectory` oraz w zwykłym edytorze tekstu na Windows) dla wszystkich procedur „Sprawdzenie” z [specs/001-notatnik/specs.md](./specs.md):
     - **K1:** zapis jednoliniowego tytułu i wieloliniowej treści Markdown, potwierdzenie, wyczyszczenie pól, odświeżenie listy, format w `notatki.md`;
     - **K2:** kilka notatek (w tym dwie w tej samej minucie i jedna z `##` w treści), kolejność od najnowszej, jedna pusta linia rozdzielająca, brak rozbicia notatki;
     - **K3:** znaki `ą, ć, ę, ł, ń, ó, ś, ź, ż` i `Ą, Ć, Ę, Ł, Ń, Ó, Ś, Ź, Ż` w tytule, treści, oknie i zwykłym edytorze tekstu;
     - **K4:** zamknięcie i ponowne uruchomienie programu, zachowana kolejność, tytuły, treści i czas utworzenia;
     - **K5:** dostępny przycisk „Zapisz”, próby z pustym lub białym tytułem/treścią, komunikat `Wpisz tytuł i treść notatki`, brak zmian w `notatki.md`;
     - **K6:** start bez pliku `notatki.md` w `Environment.CurrentDirectory`, brak błędu, utworzenie pliku w UTF-8 przy pierwszym zapisie;
     - **K7:** wywołany błąd zapisu przy istniejących notatkach, komunikat po polsku, nienaruszony `notatki.md`, **zachowane pola tytułu i treści**;
     - **K8:** plik `notatki.md` otwarty i zablokowany przez inny program na Windows, komunikat błędu po polsku, nienaruszony `notatki.md`, **zachowane pola tytułu i treści**;
     - **K9:** błąd odczytu (odebrane uprawnienia) oraz testy niezgodnej struktury (nierozpoznana zawartość, nagłówek bez treści, więcej niż jedna pusta linia między notatkami) — polski komunikat, blokada zapisu do restartu po naprawieniu pliku, brak usunięcia/nadpisania pliku; osobno sprawdzenie pliku 0-bajtowego i pliku z samymi białymi znakami jako pustej listy bez błędu;
     - potwierdzenie zgodności z konstytucją (pkt 1–6: czytelność w zwykłym edytorze, brak połączeń sieciowych, brak dodatkowych bibliotek w `Notatnik.csproj`).
  2. **Prowadzenie `dziennik.md`:** dodanie w [dziennik.md](../../dziennik.md) osobnego wpisu dla **każdego kryterium K1–K9** zawierającego konkretny dowód sprawdzenia (wynik polecenia, np. `dotnet build`, `dotnet run`, albo wklejony fragment pliku `notatki.md` — nigdy samo stwierdzenie „działa”). Jeśli którekolwiek kryterium nie przechodzi, zostaje wyraźnie oznaczone wraz ze wskazaniem, co poprawia się najpierw — specyfikację (`specs/001-notatnik/specs.md`) czy kod.
  3. **Zasada kolejności poprawek:** w razie wykrycia luki lub błędu w wymaganiach najpierw poprawiany i commitowany jest plik [specs/001-notatnik/specs.md](./specs.md), a dopiero później odpowiedni plik w `Notatnik/` i ponowna weryfikacja.
  4. **Przegląd końcowy w świeżym kontekście:** osobna weryfikacja w nowej rozmowie (lub przez niezależnego recenzenta) na podstawie wyłącznie [konstytucja.md](../../konstytucja.md), [specs/001-notatnik/specs.md](./specs.md) oraz pełnego `git diff` od commitu zawierającego aktualną specyfikację do bieżącego stanu repozytorium — z zadaniem sprawdzenia spełnienia kryteriów K1–K9 i braku funkcji wykraczających poza specyfikację (zgłaszając luki wpływające na kryteria, nie preferencje stylu).
- **Pliki utworzone lub zmienione:**
  - Zmienione: `dziennik.md` (oraz przy wykrytych niezgodnościach: najpierw `specs/001-notatnik/specs.md`, potem konkretne pliki w `Notatnik/`).
- **Gotowe, gdy:** wszystkie kryteria **K1–K9** mają w `dziennik.md` wpis z konkretnym dowodem i statusem przejścia, a przegląd w świeżym kontekście nie wykazuje luk wpływających na kryteria ani wykroczeń poza specyfikację.
- **Zamykane kryteria:** **K1–K9** oraz weryfikacja końcowa zgodności z konstytucją.
- **Commit:** `T08: sprawdzenie K1-K9 i dziennik`.

---

### T09. Rozbudowa `MagazynNotatek` o bezpieczną aktualizację i usuwanie notatki
- **Zakres prac:**
  - Dodanie w `Notatnik/Services/MagazynNotatek.cs` operacji aktualizacji wybranej notatki (po indeksie w liście, z zachowaniem oryginalnej `DataUtworzenia` i pozycji na liście) oraz usunięcia wybranej notatki (po indeksie w liście).
  - Pełne zachowanie zasad bezpieczeństwa: blokada przy stanie błędu K9, weryfikacja aktualnego `notatki.md` na dysku przed modyfikacją, bezpieczny zapis całego pliku w UTF-8 przez plik tymczasowy (również zapis pustego pliku przy usunięciu ostatniej notatki), zwrot polskich komunikatów błędów przy K7/K8 bez naruszania pliku docelowego.
- **Pliki utworzone lub zmienione:**
  - Zmienione: `Notatnik/Services/MagazynNotatek.cs`.
- **Gotowe, gdy:** `dotnet build Notatnik` kończy się 0 błędów, a `MagazynNotatek` obsługuje aktualizację i usuwanie wskazanej notatki z tą samą ochroną przed utratą danych co `Zapisz`.
- **Zamykane kryteria:** **K10**, **K11**, **K12** (warstwa danych).
- **Commit:** `T09: edycja i usuwanie w magazynie`.

---

### T10. Wybór notatki na liście, tryb edycji, anulowanie i usuwanie w UI
- **Zakres prac:**
  - Zmiana listy w `Notatnik/MainWindow.axaml` na umożliwiającą wybór notatki (`ListBox`) oraz dodanie przycisków `Edytuj`, `Usuń` i `Anuluj` w języku polskim z poprawnymi polskimi znakami (bez placeholderów i wyszukiwania).
  - Obsługa w `Notatnik/MainWindow.axaml.cs`: otwarcia wybranej notatki do edycji, zapisu zmian przez `MagazynNotatek` (z walidacją K5 i zachowaniem pól przy błędach K7/K8), anulowania edycji, usunięcia wybranej notatki (z zakończeniem trybu edycji przy usunięciu aktualnie edytowanej notatki) oraz blokady zapisu/edycji/usuwania w stanie błędu K9.
- **Pliki utworzone lub zmienione:**
  - Zmienione: `Notatnik/MainWindow.axaml`, `Notatnik/MainWindow.axaml.cs`.
- **Gotowe, gdy:** `dotnet build Notatnik` kończy się 0 błędów, a w uruchomionej aplikacji można wybrać notatkę z listy, otworzyć do edycji, zapisać zmiany, anulować edycję oraz usunąć notatkę z odświeżeniem listy i aktualizacją `notatki.md`.
- **Zamykane kryteria:** **K10**, **K11**, **K12**.
- **Commit:** `T10: edycja i usuwanie w interfejsie`.

---

### T11. Weryfikacja końcowa K1–K12 i aktualizacja `dziennik.md`
- **Zakres prac:**
  - Uruchomienie `dotnet build Notatnik` i weryfikacja wszystkich kryteriów **K1–K12** (dotychczasowe funkcje dodawania i ochrony przed błędami oraz nowe funkcje edycji i usuwania) oraz zgodności z `konstytucja.md`.
  - Zapisanie wyników i konkretnych dowodów w [dziennik.md](../../dziennik.md).
- **Pliki utworzone lub zmienione:**
  - Zmienione: `dziennik.md`.
- **Gotowe, gdy:** wszystkie kryteria **K1–K12** przechodzą bez regresji i mają dowody w `dziennik.md`.
- **Zamykane kryteria:** **K1–K12**.
- **Commit:** `T11: weryfikacja K1-K12 i dziennik`.
