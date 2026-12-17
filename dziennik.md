## Zadanie 4.4 – Pliki specyfikacji i poziomy SDD

### 1. Cztery podstawowe pliki

- `konstytucja.md` – zawiera najważniejsze zasady projektu, których należy przestrzegać.
- `spec.md` – opisuje, co program ma robić i jakie warunki musi spełniać.
- `plan.md` – opisuje, jak zbudować program, jakie pliki będą potrzebne i w jakiej kolejności pracować.
- `tasks.md` – zawiera listę mniejszych zadań do wykonania wraz z warunkami ich ukończenia.

### 2. Nazwy plików w dwóch narzędziach

W narzędziu Spec Kit pliki nazywają się `constitution.md`, `spec.md`, `plan.md` i `tasks.md`.

W narzędziu Kiro odpowiadają im pliki `product.md`, `tech.md` i `structure.md` (zasady projektu), `requirements.md` (specyfikacja), `design.md` (plan) oraz `tasks.md` (zadania).

### 3. Trzy poziomy SDD według Böckelera

- **Spec-first** – najpierw przygotowuje się specyfikację, a dopiero później na jej podstawie pracuje nad programem.
- **Spec-anchored** – specyfikacja pozostaje w projekcie i pomaga podczas jego dalszego rozwijania oraz utrzymywania.
- **Spec-as-source** – specyfikacja jest głównym źródłem projektu. Człowiek zmienia specyfikację, a kod jest na jej podstawie generowany.

### 4. Poziom zastosowany w projekcie Notatnik

Mój projekt Notatnik znajduje się na poziomie **Spec-first**, ponieważ najpierw przygotowałem specyfikację opisującą działanie programu, a dopiero później przechodzę do jego tworzenia.

## Zadanie 4.5 – Porównanie specyfikacji z szablonem Spec Kit

Porównałem swoją specyfikację Notatnika z oficjalnym szablonem Spec Kit.

**1. Historyjki użytkownika i priorytety**

W szablonie Spec Kit znajdują się historyjki użytkownika z przypisanymi priorytetami oraz opisem niezależnego testowania. W mojej specyfikacji nie ma takiego podziału, ponieważ zastosowałem kryteria akceptacji K1–K8.

Decyzja: Nie dodaję tej sekcji, ponieważ obecne kryteria wystarczają do sprawdzenia działania niewielkiego programu Notatnik.

**2. Mierzalne kryteria sukcesu**

Szablon Spec Kit zawiera osobną sekcję określającą mierzalne rezultaty działania programu. W mojej specyfikacji nie ma takiej osobnej sekcji.

Decyzja: Warto ją dodać, ponieważ pozwoli dokładniej określić, po czym można poznać, że program spełnia swój główny cel. Przykładem jest możliwość zapisania notatki i odczytania jej po ponownym uruchomieniu programu.

## Zadanie 4.6 – Porównanie planu z Antigravity

Poprosiłem Antigravity o przygotowanie planu budowy Notatnika na podstawie konstytucji i specyfikacji.

Wygenerowany plan zawiera wszystkie trzy wymagane części: sprawdzenie zgodności z konstytucją, listę potrzebnych plików oraz kolejność prac powiązaną z kryteriami akceptacji.

Antigravity dodał kilka elementów, których nie było w planie z poprzedniej lekcji, między innymi testy automatyczne, bezpieczny zapis przez plik tymczasowy oraz natychmiastowe odświeżanie listy notatek.

Pominął natomiast osobną sekcję „Poza planem” oraz wyraźny etap podglądu treści notatki po kliknięciu na liście.

Zauważyłem również, że agent częściowo wszedł na teren specyfikacji. Zaproponował zamknięcie sekcji „Do ustalenia” i ustalenie dokładnego formatu nagłówka Markdown. Są to kwestie, które powinny zostać rozstrzygnięte w specyfikacji, a nie samodzielnie dopowiedziane w planie.

Plan jest zgodny z głównymi zasadami konstytucji. Agent wskazał jednak, że przed rozpoczęciem budowy trzeba wybrać szablon projektu.

Wniosek: Antigravity przygotował bardziej szczegółowy plan niż ten z poprzedniej lekcji, ale niektóre dodatkowe propozycje wykraczają poza zakres samego planowania.

## Zadanie 4.7

Żeby mój projekt Notatnik osiągnął poziom spec-anchored, a nie pozostał na poziomie spec-first, specyfikacja `specs/001-notatnik/specs.md` musiałaby być stale przechowywana w repozytorium i aktualizowana przy każdej zmianie programu, tak aby opisywała nie tylko początkowe założenia, ale również aktualne funkcje i zachowanie aplikacji oraz służyła jako punkt odniesienia podczas jej dalszego rozwijania.


## Zadanie 4.8 (T08) – Końcowa weryfikacja K1–K9, przegląd i refleksja

### Budowanie projektu i zgodność z konstytucją

- `dotnet build Notatnik` (uruchomione po finalnym stanie kodu z T07): `Kompilacja powiodła się. Ostrzeżenia: 0, Liczba błędów: 0` (`Notatnik -> C:\Users\Patrycja\cursor\notatnik-v2\Notatnik\bin\Debug\net10.0\Notatnik.dll`).
- Zgodność z `konstytucja.md` (pkt 1–6): `Notatnik/Notatnik.csproj` zawiera wyłącznie pakiety z szablonu `avalonia.app` (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent2`, `Avalonia.Fonts.Inter`, `AvaloniaUI.DiagnosticsSupport`), brak projektu testowego i brak jakichkolwiek wywołań sieciowych w plikach `Notatnik/`.

### Weryfikacja kryteriów akceptacji K1–K9

#### K1. Zapisywanie notatek — **ZALICZONE**
- **Dowód:** W uruchomionej aplikacji `Notatnik.exe` wpisano jednoliniowy tytuł `Notatka ą ć ę ł ń ó ś ź ż Ą Ć Ę Ł Ń Ó Ś Ź Ż` i wieloliniową treść z nagłówkiem `## Podnagłówek Markdown`, po czym kliknięto przycisk „Zapisz”. Aplikacja wyświetliła komunikat `Zapisano notatkę.`, wyczyściła oba pola (`PoleTytulu=''`, `PoleTresci=''`), natychmiast dodała wpis do listy `ListaNotatek` i zapisała w katalogu roboczym (`Environment.CurrentDirectory`) plik `notatki.md` w UTF-8 (bez BOM) z nagłówkiem `## 2026-12-17 09:07 — Notatka ą ć ę ł ń ó ś ź ż Ą Ć Ę Ł Ń Ó Ś Ź Ż`.

#### K2. Kolejność notatek i oddzielanie wpisów — **ZALICZONE**
- **Dowód:** Zapisano kolejno dwie notatki w tej samej minucie (`2026-12-17 09:07`), z których pierwsza zawierała w treści `## Podnagłówek Markdown`. W oknie oraz w pliku `notatki.md` nowsza notatka znalazła się na górze, obie oddzielone dokładnie jedną pustą linią, a `## Podnagłówek Markdown` pozostał częścią treści tej samej notatki:
  ```markdown
  ## 2026-12-17 09:07 — Druga notatka w tej samej minucie
  Treść drugiej notatki

  ## 2026-12-17 09:07 — Notatka ą ć ę ł ń ó ś ź ż Ą Ć Ę Ł Ń Ó Ś Ź Ż
  Pierwsza linia ą ć ę ł ń ó ś ź ż
  ## Podnagłówek Markdown
  Druga linia Ą Ć Ę Ł Ń Ó Ś Ź Ż
  ```

#### K3. Polskie znaki — **ZALICZONE**
- **Dowód:** Zapisano i odczytano notatkę zawierającą pełny zestaw małych i wielkich polskich znaków (`ą ć ę ł ń ó ś ź ż Ą Ć Ę Ł Ń Ó Ś Ź Ż`) zarówno w tytule, jak i w treści. Odczyt pliku `notatki.md` w UTF-8 oraz inspekcja UI Automation listy `ListaNotatek` potwierdziły bezbłędne zachowanie wszystkich znaków, a etykiety i komunikaty w oknie (`Tytuł`, `Treść`, `Zapisz`, `Zapisane notatki`, `Zapisano notatkę.`, `Wpisz tytuł i treść notatki`) wyświetlają poprawne polskie znaki.

#### K4. Zachowanie danych — **ZALICZONE**
- **Dowód:** Po zamknięciu i ponownym uruchomieniu `Notatnik.exe` w tym samym katalogu roboczym lista `ListaNotatek` automatycznie wyświetliła obie wcześniej zapisane notatki w kolejności od najnowszej (`Druga notatka w tej samej minucie` / `2026-12-17 09:07` / `Treść drugiej notatki`, a poniżej `Notatka ą ć ę ł ń ó ś ź ż Ą Ć Ę Ł Ń Ó Ś Ź Ż` / `2026-12-17 09:07` / pełna treść wieloliniowa z `## Podnagłówek Markdown`).

#### K5. Pusta notatka — **ZALICZONE**
- **Dowód:** Przy istniejącym pliku `notatki.md` wykonano 4 próby kliknięcia przycisku „Zapisz”: pusty tytuł (`''`), same spacje w tytule (`'   '`), pusta treść (`''`) oraz same białe znaki w treści (`"  \t\r\n  "`). We wszystkich 4 przypadkach przycisk „Zapisz” pozostał aktywny (`Enabled=True`), pojawił się dokładny komunikat `Wpisz tytuł i treść notatki`, a porównanie zawartości `notatki.md` przed i po próbach zwróciło `PlikNiezmieniony=True`.

#### K6. Brak pliku — **ZALICZONE**
- **Dowód:** Uruchomiono `Notatnik.exe` w pustym katalogu bez pliku `notatki.md` (`PlikIstniejePrzed=False`). Aplikacja uruchomiła się bez błędu z pustą listą (`LiczbaElementowListy=0`, `PrzyciskEnabled=True`), a po zapisaniu pierwszej notatki utworzyła `notatki.md` w tym katalogu roboczym w kodowaniu UTF-8 (`PlikIstniejePo=True`).

#### K7. Błąd zapisu — **ZALICZONE**
- **Dowód:** Na istniejącym pliku `notatki.md` ustawiono atrybut tylko do odczytu (`IsReadOnly = $true`), wpisano `Szkic K7` oraz `Treść K7` i kliknięto „Zapisz”. Program wyświetlił komunikat `Brak uprawnień do zapisu pliku notatki.md. Dotychczasowe notatki pozostały nienaruszone.`, pozostawił oba pola wypełnione (`Tytul='Szkic K7'`, `Tresc='Treść K7'`), a zawartość `notatki.md` pozostała nienaruszona (`PlikNienaruszony=True`).

#### K8. Zablokowany plik — **ZALICZONE**
- **Dowód:** W osobnym uchwycie procesu Windows otwarto `notatki.md` z blokadą modyfikacji (`FileShare.Read`), wpisano `Szkic K8` oraz `Treść K8` i kliknięto „Zapisz”. Program wyświetlił polski komunikat błędu (`Brak uprawnień do zapisu pliku notatki.md. Dotychczasowe notatki pozostały nienaruszone.`), pozostawił wypełnione pola (`Tytul='Szkic K8'`, `Tresc='Treść K8'`) i nie naruszył zawartości pliku (`PlikNienaruszony=True`).

#### K9. Błąd odczytu — **ZALICZONE**
- **Dowód:** Zweryfikowano wszystkie scenariusze na `Notatnik.exe`:
  - odebranie uprawnień odczytu (`icacls notatki.md /deny *<SID>:R`): `Enabled=False`, komunikat `Brak uprawnień do odczytu pliku notatki.md. Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.`;
  - blokada wyłączna przy starcie (`FileShare.None`): `Enabled=False`, komunikat `Nie udało się odczytać pliku notatki.md. Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.`;
  - nierozpoznana zawartość (`Losowy tekst`): `Enabled=False`, `Nienaruszony=True`, komunikat `Niezgodna struktura pliku: wykryto zawartość przed pierwszym poprawnym nagłówkiem notatki. Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.`;
  - nagłówek bez treści (`## 2026-12-17 09:05 — Bez treści`): `Enabled=False`, `Nienaruszony=True`, komunikat `Niezgodna struktura pliku: notatka o poprawnym nagłówku nie zawiera treści. Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.`;
  - więcej niż jedna pusta linia między notatkami: `Enabled=False`, `Nienaruszony=True`, komunikat `Niezgodna struktura pliku: między notatkami znajduje się więcej niż jedna pusta linia. Zapis nowych notatek został zablokowany do ponownego uruchomienia programu.`;
  - plik 0 bajtów oraz plik z samymi białymi znakami: w obu przypadkach aplikacja uruchomiła się bez błędu z pustą listą (`LiczbaElementow=0`, `Enabled=True`).

### Refleksja

W trakcie realizacji i końcowego przeglądu w świeżym kontekście (`94bce91..HEAD`) zauważono trzy miejsca, w których specyfikacja okazała się niepełna lub niejednoznaczna. Po pierwsze, w `specs/001-notatnik/specs.md` opisano zasadę dokładnie jednej pustej linii między notatkami i odrzucanie nagłówka bez treści, lecz nie doprecyzowano, jak traktować puste linie na końcu treści wpisanej w formularzu ani pojedynczą pustą linię na początku lub końcu pliku — zauważono to podczas projektowania parsera i serializatora w T02 oraz w przeglądzie końcowym. Po drugie, poza dokładnym komunikatem w K5 specyfikacja nie rozróżniała precyzyjnie zachowania przycisku „Zapisz” dla blokady trwałej po błędzie odczytu (K9 — dezaktywacja do restartu) i błędu zapisu (K7/K8 — możliwość ponowienia próby po usunięciu przeszkody), a także nie przesądzała treści komunikatu przy blokadzie pliku w Windows (gdzie `File.Move` nadpisujący plik otwarty z `FileShare.Read` zgłasza `UnauthorizedAccessException` zamiast `IOException`). Po trzecie, w T01 okazało się, że szablon `avalonia.app` domyślnie generował projekt dla `net11.0`, podczas gdy środowisko dysponowało SDK `10.0.401`, a w przeglądzie końcowym K9 wskazano ryzyko maskowania braku dostępu przez `File.Exists` przy pełnej odmowie odczytu atrybutów pliku; następnym razem warto w specyfikacji i założeniach technicznych od razu określić docelową wersję SDK, zasady przycinania białych znaków na krańcach treści oraz dokładne zachowanie interfejsu dla każdego typu błędu.
