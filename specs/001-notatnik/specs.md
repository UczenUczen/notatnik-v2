# Specyfikacja: Notatnik

## 1. Cel

Celem programu jest umożliwienie użytkownikowi tworzenia, zapisywania i odczytywania własnych notatek. Program ma zapewniać prosty dostęp do zapisanych informacji oraz zachowywać je po ponownym uruchomieniu.

## 2. Dla kogo

Program jest przeznaczony dla osób, które chcą szybko zapisywać i przechowywać własne notatki na komputerze, bez konieczności korzystania z Internetu lub zewnętrznych usług.

## 3. Co robi

- Udostępnia program okienkowy wykonany w Avalonia, zawierający pole tytułu, pole treści, przycisk „Zapisz”, przycisk „Anuluj” (aktywny podczas edycji), listę zapisanych notatek z możliwością wyboru wpisu, przyciski „Edytuj” i „Usuń” dla wybranej notatki oraz komunikaty dla użytkownika.
- Zapewnia cały interfejs użytkownika oraz wszystkie komunikaty programu w języku polskim, z poprawnymi polskimi znakami.
- Umożliwia tworzenie notatek zawierających tytuł (mieszczący się w jednej linii) oraz treść (mogącą mieć wiele linii i zawierać składnię Markdown), bez limitu liczby znaków dla tytułu i treści.
- Odrzuca próbę zapisu notatki, gdy pole tytułu lub pole treści jest puste albo zawiera wyłącznie białe znaki — przy takiej próbie przycisk „Zapisz” pozostaje dostępny, program wyświetla po polsku komunikat „Wpisz tytuł i treść notatki”, nie zapisuje notatki i nie zmienia pliku `notatki.md`.
- Zapisuje wszystkie notatki w jednym lokalnym pliku `notatki.md` umieszczonym w bieżącym katalogu roboczym programu (`Environment.CurrentDirectory`), w kodowaniu UTF-8.
- Przechowuje notatki w formacie Markdown ustalonym w decyzji 0001: każda notatka rozpoczyna się nagłówkiem `## RRRR-MM-DD GG:MM — Tytuł` (np. `## 2026-12-10 08:50 — Zakupy`), a pod nagłówkiem znajduje się treść notatki.
- Oddziela kolejne notatki w pliku `notatki.md` dokładnie jedną pustą linią (większa liczba pustych linii między notatkami oznacza niezgodną strukturę pliku); nagłówek `##` wpisany wewnątrz treści notatki nie jest traktowany jako początek kolejnej notatki.
- Zapisuje datę i godzinę utworzenia notatki w formacie `RRRR-MM-DD GG:MM` (godzina w formacie 24-godzinnym), używając czasu lokalnego komputera.
- Umieszcza najnowsze notatki na początku pliku `notatki.md` (w tym przy kilku notatkach zapisanych w tej samej minucie — najnowsza zapisana notatka znajduje się wyżej), co przy każdym zapisie wiąże się z przepisaniem całego pliku z zachowaniem dotychczasowych notatek.
- Po poprawnym zapisie notatki czyści pola tytułu i treści, wyświetla użytkownikowi potwierdzenie w języku polskim oraz od razu odświeża listę notatek bez konieczności ponownego uruchamiania programu.
- Obsługuje polskie znaki przy zapisie i odczycie w tytułach, treściach oraz interfejsie.
- Odczytuje wcześniej zapisane notatki z pliku `notatki.md` po ponownym uruchomieniu programu; jeśli istniejący plik `notatki.md` ma 0 bajtów lub zawiera wyłącznie białe znaki, traktuje go jako pustą listę notatek, a nie błąd struktury.
- Pozwala wybrać zapisaną notatkę z listy, otworzyć ją do edycji w polach tytułu i treści, zapisać wprowadzone zmiany w pliku `notatki.md` (z zachowaniem oryginalnej daty i godziny utworzenia oraz pozycji na liście, przy użyciu bezpiecznego zapisu całego pliku) albo anulować edycję bez zmiany pliku.
- Pozwala usunąć wybraną notatkę z listy i z pliku `notatki.md` (przez bezpieczne przepisanie pliku; po usunięciu ostatniej notatki plik `notatki.md` staje się pusty), a jeśli usuwana notatka była otwarta do edycji, kończy tryb edycji i czyści pola formularza.
- Informuje użytkownika w języku polskim o błędach podczas odczytu i zapisu danych (w tym przy próbie zapisu nowej notatki, zapisu zmian po edycji oraz usuwania notatki) oraz chroni istniejące dane przed utratą, nadpisaniem lub uszkodzeniem; po błędzie odczytu lub wykryciu niezgodnej struktury pliku `notatki.md` (w tym notatki z poprawnym nagłówkiem, ale bez treści, lub więcej niż jednej pustej linii między notatkami) blokuje możliwość zapisywania, edytowania i usuwania notatek do czasu ponownego uruchomienia programu po naprawieniu pliku `notatki.md`.

## 4. Czego nie robi

- Nie wysyła notatek ani innych danych użytkownika poza komputer.
- Nie wymaga połączenia z Internetem i nie nawiązuje żadnych połączeń sieciowych.
- Nie przechowuje notatek w zewnętrznych usługach ani w chmurze.
- Nie wymaga korzystania z konta użytkownika.
- Nie umożliwia wyszukiwania ani filtrowania zapisanych notatek.

## 5. Kryteria akceptacji

### K1. Zapisywanie notatek

Kiedy użytkownik wpisze jednoliniowy tytuł oraz treść (jedno- lub wieloliniową, także ze składnią Markdown) i kliknie przycisk „Zapisz”, to notatka zostaje dodana do pliku `notatki.md` w bieżącym katalogu roboczym programu (Environment.CurrentDirectory) (kodowanie UTF-8) w formacie `## RRRR-MM-DD GG:MM — Tytuł` (czas lokalny komputera w formacie 24-godzinnym) z treścią pod nagłówkiem; pola tytułu i treści zostają wyczyszczone, użytkownik otrzymuje potwierdzenie po polsku, a lista notatek w oknie odświeża się bez restartu programu.

Sprawdzenie: utworzyć notatkę, kliknąć „Zapisz”, sprawdzić potwierdzenie, wyczyszczenie pól, natychmiastowe pojawienie się notatki na liście w oknie oraz zawartość i format wpisu w pliku `notatki.md`.

### K2. Kolejność notatek i oddzielanie wpisów

Kiedy użytkownik zapisze kilka notatek (w tym więcej niż jedną w tej samej minucie lub z nagłówkiem `##` w treści notatki), to przy każdym zapisie cały plik `notatki.md` zostaje przepisany tak, aby najnowsza zapisana notatka znajdowała się na samej górze, a kolejne notatki były oddzielone jedną pustą linią. Początek nowej notatki rozpoznawany jest wyłącznie po pełnym nagłówku w ustalonym formacie `## RRRR-MM-DD GG:MM — Tytuł`, natomiast zwykłe nagłówki Markdown `##` wewnątrz treści nie rozpoczynają nowej notatki i nie rozbijają wpisu.

Sprawdzenie: zapisać kolejno kilka notatek (w tym dwie w tej samej minucie oraz jedną zawierającą zwykły nagłówek `##` w treści) i sprawdzić, że najnowsza notatka jest na górze, notatki rozdziela jedna pusta linia, a `##` wewnątrz treści pozostaje częścią tej samej notatki zarówno w pliku `notatki.md`, jak i na liście w oknie.

### K3. Polskie znaki

Kiedy użytkownik zapisuje notatkę zawierającą polskie znaki w tytule i treści, to po zapisie w UTF-8 i ponownym odczytaniu wszystkie znaki pozostają poprawne, a interfejs i komunikaty programu wyświetlają poprawne polskie znaki.

Sprawdzenie: zapisać notatkę zawierającą znaki `ą, ć, ę, ł, ń, ó, ś, ź, ż` oraz `Ą, Ć, Ę, Ł, Ń, Ó, Ś, Ź, Ż` w tytule i treści, odczytać ją w programie oraz otworzyć plik `notatki.md` w zwykłym edytorze tekstu i sprawdzić poprawność znaków.

### K4. Zachowanie danych

Kiedy użytkownik zamknie i ponownie uruchomi program, to wcześniej zapisane notatki (tytuł, treść oraz data i godzina utworzenia) nadal są dostępne na liście w oknie programu w kolejności od najnowszej.

Sprawdzenie: zapisać notatkę, zamknąć program, uruchomić go ponownie i sprawdzić, czy notatka jest widoczna na liście z poprawnym tytułem, treścią i czasem utworzenia.

### K5. Pusta notatka

Kiedy użytkownik próbuje zapisać notatkę bez tytułu, bez treści lub z polem zawierającym wyłącznie białe znaki (np. spacje, tabulatory, puste linie), to przycisk „Zapisz” pozostaje dostępny, program traktuje takie pole jako niewypełnione, wyświetla po polsku komunikat „Wpisz tytuł i treść notatki”, nie zapisuje notatki i nie zmienia pliku `notatki.md`.

Sprawdzenie: przy dostępnym przycisku „Zapisz” spróbować zapisać notatkę bez tytułu, z samymi spacjami w tytule, bez treści oraz z samymi białymi znakami w treści, a następnie sprawdzić wyświetlenie komunikatu „Wpisz tytuł i treść notatki” oraz to, że plik `notatki.md` pozostał niezmieniony.

### K6. Brak pliku

Kiedy plik `notatki.md` jeszcze nie istnieje w bieżącym katalogu roboczym programu (Environment.CurrentDirectory), to program uruchamia się z pustą listą notatek (bez błędu odczytu) i tworzy plik `notatki.md` w UTF-8 podczas pierwszego poprawnego zapisu.

Sprawdzenie: uruchomić program bez pliku `notatki.md` w bieżącym katalogu roboczym programu (Environment.CurrentDirectory), zapisać pierwszą notatkę i sprawdzić, czy plik został utworzony we właściwym miejscu i zawiera zapisaną notatkę.

### K7. Błąd zapisu

Kiedy podczas zapisywania (w tym podczas przepisywania całego pliku) wystąpi błąd, to program informuje użytkownika o problemie w języku polskim (z poprawnymi polskimi znakami) i chroni wcześniejsze dane — jeśli nowy zapis się nie powiedzie, program nie może uszkodzić, skrócić ani utracić dotychczasowej zawartości pliku `notatki.md`. W przypadku nieudanego zapisu pola tytułu i treści pozostają wypełnione, aby użytkownik nie utracił wpisanych danych.

Sprawdzenie: wywołać sytuację uniemożliwiającą zapis przy istniejących notatkach, spróbować zapisać nową notatkę i sprawdzić komunikat w języku polskim oraz to, że dotychczasowa zawartość pliku `notatki.md` pozostała w pełni nienaruszona.

### K8. Zablokowany plik

Kiedy plik `notatki.md` jest zablokowany (otwarty w innym programie w sposób uniemożliwiający modyfikację) i nie można go zapisać, to program wyświetla komunikat błędu po polsku oraz chroni wcześniejsze dane — niepowodzenie zapisu nie może uszkodzić ani spowodować utraty dotychczasowej zawartości pliku `notatki.md`. W przypadku nieudanego zapisu pola tytułu i treści pozostają wypełnione, aby użytkownik nie utracił wpisanych danych.

Sprawdzenie: na systemie Windows otworzyć plik `notatki.md` w innym programie w sposób uniemożliwiający modyfikację, następnie spróbować zapisać notatkę i sprawdzić komunikat błędu w języku polskim oraz nienaruszoną zawartość pliku `notatki.md`.

### K9. Błąd odczytu

Kiedy plik `notatki.md` istnieje, ale podczas jego odczytu wystąpi błąd albo program wykryje niezgodną z formatem strukturę pliku (np. brak dostępu do odczytu, nierozpoznana zawartość, notatka zawierająca poprawny nagłówek bez treści albo więcej niż jedna pusta linia między notatkami), to program informuje użytkownika o problemie w języku polskim (z poprawnymi polskimi znakami), blokuje możliwość zapisywania nowych notatek do czasu ponownego uruchomienia programu po naprawieniu pliku `notatki.md` oraz nie nadpisuje ani nie usuwa pliku `notatki.md`. Istniejący plik `notatki.md`, który ma 0 bajtów lub zawiera wyłącznie białe znaki, jest traktowany jako pusta lista notatek, a nie błąd struktury.

Sprawdzenie: wywołać błąd odczytu istniejącego pliku `notatki.md` (np. odebrać uprawnienia odczytu albo umieścić w pliku niezgodną strukturę: nierozpoznaną zawartość, notatkę z poprawnym nagłówkiem bez treści lub więcej niż jedną pustą linię między notatkami), uruchomić program lub podjąć próbę operacji i sprawdzić komunikat po polsku, zablokowanie możliwości zapisywania, edytowania i usuwania notatek do czasu ponownego uruchomienia programu po naprawieniu pliku `notatki.md` oraz to, że plik `notatki.md` nie został usunięty ani nadpisany; osobno sprawdzić, że istniejący plik `notatki.md` o rozmiarze 0 bajtów lub zawierający wyłącznie białe znaki uruchamia program z pustą listą notatek bez błędu.

### K10. Wybór i edycja notatki

Kiedy użytkownik wybierze notatkę z listy i otworzy ją do edycji (przyciskiem „Edytuj”), to jej aktualny tytuł i treść zostają wczytane do pól formularza, a użytkownik może je zmienić i zapisać przyciskiem „Zapisz” (lub zrezygnować przyciskiem „Anuluj”). Zapis zmian odrzuca pusty lub złożony wyłącznie z białych znaków tytuł bądź treść z komunikatem `Wpisz tytuł i treść notatki` bez zmiany pliku `notatki.md`, a przy poprawnych danych przepisuje plik `notatki.md` w UTF-8 z zaktualizowanym tytułem i treścią (zachowując oryginalną datę i godzinę utworzenia oraz kolejność wpisu na liście), czyści pola formularza, kończy tryb edycji, wyświetla potwierdzenie po polsku i natychmiast odświeża listę bez restartu programu.

Sprawdzenie: zapisać co najmniej dwie notatki, wybrać jedną z nich, otworzyć do edycji, zmienić tytuł i treść (w tym z polskimi znakami i `##` w treści), spróbować zapisać pustą wartość (sprawdzić walidację K5), następnie zapisać poprawne zmiany i sprawdzić potwierdzenie, wyczyszczenie pól, odświeżenie listy, zachowanie czasu utworzenia i pozycji wpisu oraz zawartość pliku `notatki.md` także po ponownym uruchomieniu programu.

### K11. Usuwanie notatki

Kiedy użytkownik wybierze notatkę z listy i kliknie przycisk „Usuń”, to wybrana notatka zostaje usunięta z listy oraz z pliku `notatki.md` (przez bezpieczne przepisanie pliku w UTF-8 z zachowaniem pozostałych notatek oddzielonych jedną pustą linią; po usunięciu ostatniej notatki plik staje się pusty i nie powoduje błędu przy kolejnym starcie), program wyświetla potwierdzenie po polsku i odświeża listę bez restartu. Jeśli usuwana notatka była aktualnie otwarta do edycji, tryb edycji zostaje zakończony, a pola formularza wyczyszczone.

Sprawdzenie: przy kilku notatkach wybrać notatkę (także będącą w trakcie edycji), kliknąć „Usuń”, sprawdzić zniknięcie wpisu z listy i pliku `notatki.md`, nienaruszenie pozostałych wpisów i jedną pustą linię między nimi, a następnie usunąć pozostałe notatki aż do pustej listy i uruchomić program ponownie, potwierdzając poprawny start z pustą listą.

### K12. Ochrona danych przy błędach edycji i usuwania

Kiedy podczas zapisywania zmian edytowanej notatki lub usuwania notatki wystąpi błąd zapisu albo plik `notatki.md` jest zablokowany przez inny proces na Windows, to program wyświetla komunikat błędu po polsku, nie uszkadza i nie zmienia dotychczasowej zawartości pliku `notatki.md` ani listy w oknie, a przy nieudanym zapisie edycji pozostawia zmodyfikowany tytuł i treść w polach formularza.

Sprawdzenie: ustawić atrybut tylko do odczytu albo otworzyć `notatki.md` w innym programie z blokadą modyfikacji, spróbować zapisać zmiany edytowanej notatki oraz usunąć notatkę i sprawdzić komunikaty po polsku, zachowanie wpisanych danych w formularzu przy edycji oraz nienaruszoną zawartość pliku `notatki.md`.

## 6. Do ustalenia

Brak pozycji.
