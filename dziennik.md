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