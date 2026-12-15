# Katalog — zasady projektu

- Aplikacja działa w Avalonia 12 (.NET). Nie używaj usuniętych klas (`SaveFileDialog`, `OpenFileDialog`), przestarzałego `Watermark` (używaj `PlaceholderText`) ani dodatkowych bibliotek spoza szablonu.
- Nazwy klas, metod i zmiennych w kodzie C# pisz po angielsku; etykiety i komunikaty w interfejsie użytkownika pisz po polsku.
- Dane są przechowywane w pliku `dane/pozycje.txt` w kodowaniu UTF-8 bez BOM, w formacie: `Tytuł | Kategoria | Rok | Opis` (jedna pozycja w linii; znaki nowej linii w opisie zamieniaj na spacje).
- Każda operacja odczytu i zapisu pliku musi być zabezpieczona blokiem `try`/`catch` i wyświetlać czytelny komunikat błędu w UI zamiast zamykać aplikację.
- Nie zmieniaj istniejących ekranów ani nie usuwaj działających kontrolek przy dodawaniu nowych widoków.
