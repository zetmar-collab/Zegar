# Zegar HTC 1.6.0 — nowe motywy i przezroczystość

Wydanie dla Windows 10/11 x64.

## Co nowego

- Trzy motywy zegara: dotychczasowy Klapkowy HTC, nowy Analogowy i nowy Minimalistyczny.
- Niezależne krycie tła i kart w zakresie 0–100% oraz przycisk „Bez tła”. W motywie analogowym krycie kart steruje wypełnieniem tarczy; tekst i wskazówki pozostają niezależne od krycia tła.
- Pełny podgląd rzeczywistego widoku zegara na przykładowym tle. Zmiany motywu, koloru, rozmiaru i widoczności można zobaczyć przed zapisaniem.
- Wygodniejszy układ ustawień: wybór motywu, rozmiar i krycie obok podglądu.
- Przyciąganie do krawędzi podczas przesuwania oraz menu ustawiania widżetu w czterech rogach bieżącego monitora.
- Osobne przełączniki nagłówka, daty i pogody, z dopasowaniem wysokości widżetu.
- Odliczanie aktywnego minutnika lub alarmu na widżecie. Kliknięcie paska otwiera obsługę przypomnienia.
- Profile wyglądu uwzględniają nowe opcje; starsze ustawienia i profile zachowują dotychczasowy wygląd.
- Zachowane interfejsy PL/EN, formaty 12H/24H, pogoda, prognoza i alarmy.

## Pobieranie i aktualizacja

- **Zegar.exe** — samodzielna aplikacja; nie wymaga instalowania .NET.
- **Zegar-1.6.0-win-x64.zip** — samodzielna aplikacja ze skryptem instalacyjnym i dokumentacją.
- **Zegar-1.6.0-win-x64-framework.zip** — mniejszy pakiet, wymagający .NET 10.0.15 Windows Desktop Runtime x64 lub nowszej poprawki 10.0.x.
- **SHA256SUMS.txt** — sumy kontrolne plików wydania.

Zamknij działający zegar przed zastąpieniem EXE. Aby zaktualizować instalację, rozpakuj ZIP i uruchom `scripts/Install.ps1` zgodnie z README. Dotychczasowy wybór autostartu i preferencje są zachowywane.

Motyw wybiera się przez **PPM → Ustawienia → Wygląd → Motyw zegara**. Widoczność elementów i przyciąganie znajdują się w zakładce **Zegar**.

## Weryfikacja

61 testów logiki i 44 izolowane sprawdzenia WPF. Sprawdzono także rendery motywów i podglądu, zgodność starszych profili oraz zapis nowych ustawień. Dodatkowo przeszło 7 testów instalatora i 3 testy zabezpieczeń pakowania: łącznie 115 lokalnych sprawdzeń.

EXE pozostaje niepodpisany certyfikatem wydawcy. Fizyczne przełączanie monitorów o różnym DPI i autostart po ponownym logowaniu wymagają oddzielnego sprawdzenia sprzętowego.
