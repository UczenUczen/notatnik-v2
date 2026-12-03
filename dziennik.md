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