# Weryfikacja — Zegar HTC

## Aktualizacja 1.6.0 — 30.11.2026

- Release i oba warianty EXE 1.6.0: kompilacja poprawna.
- 61 testów logiki, 44 izolowane sprawdzenia WPF, 7 testów instalatora i 3 testy zabezpieczeń pakowania: 115 lokalnych sprawdzeń.
- Regresje: niezależne krycie tła, kart i cyfr, zero krycia tła, pełny podgląd, ukrywanie elementów i dopasowanie wysokości, pasek minutnika, AM/PM przy ukrytej dacie, nowe profile i migracja starszych ustawień.
- Przyciąganie sprawdzono testami geometrii, w tym na monitorze o ujemnych współrzędnych; fizyczne przeciąganie między monitorami o różnym DPI wymaga oddzielnego sprawdzenia sprzętowego.
- Rendery WPF obejmują wszystkie trzy motywy, ustawienia i zegar bez tła z aktywnym minutnikiem.
- Zachowano dotychczasową politykę autostartu i zapisu ustawień.


## Aktualizacja 1.5.1 — 12.11.2026

- Release: 0 błędów, 0 ostrzeżeń.
- 57 testów logiki, 34 testy WPF, 7 testów instalatora i 3 testy pakowania: 101 lokalnych sprawdzeń. Dodatkowo 3 testy rzeczywistego API.
- Regresje UI: host zawartości zakładek dostępny dla automatyzacji WPF, tłumaczenie kategorii PL/EN, brak dziedziczenia pogrubienia nagłówka przez formularz, zapis dostępny w małym oknie.
- Kontrola rzeczywistych okien i renderów WPF: szczegóły w [UI-REVIEW.md](docs/UI-REVIEW.md).
- Zmiana dotyczy wyglądu. Nie aktualizowano zainstalowanej aplikacji ani preferencji użytkownika; pozostaje brak certyfikatu wydawcy.

## Aktualizacja 1.5.0 — 12.11.2026

- Kompilacja Release: 0 błędów, 0 ostrzeżeń. Projekty aplikacji i testów używają .NET 10.
- 57 testów logiki, 30 testów WPF, 7 testów polityki instalatora i 3 testy zabezpieczeń pakowania: 97 sprawdzeń lokalnych. Dodatkowe 3 testy rzeczywistego Open-Meteo: łącznie 100.
- Regresje: geokodowanie z pustą nazwą i błędnymi współrzędnymi, cache bez strefy, jednokrotna przezroczystość ikony, geometria nowsza niż kopia edytora, AM/PM w trybie kompaktowym.
- Nowe funkcje: konwersje jednostek, trwałość ulubionych i profili, izolacja anulowanego edytora, prognoza godzinowa i niespójne tablice, minutnik 24-godzinny, drzemka, alarm na następny dzień i nieistniejąca godzina przy zmianie czasu.
- Produkcyjny zapis asynchroniczny: zmiany położenia i minutnika podczas zapisu zachowują się razem z preferencjami; blokada pliku wycofuje autostart. Testy używają prawdziwego kontekstu WPF Dispatcher.
- Opóźniona odpowiedź poprzedniej lokalizacji nie zastępuje nowszej. Testy sprawdzają również pomyślne zakończenie obu zadań, a nie tylko końcowy model.
- Raport diagnostyczny pomija miasto, a log nie zapisuje treści wyjątków. Testy logują w katalogach tymczasowych, bez zanieczyszczania logu użytkownika.
- W rzeczywistych oknach izolowanego `--visual` sprawdzono otwarcie ustawień przez Ctrl+,, zapis trybu kompaktowego, zakładkę godzinową, uruchomienie minutnika, drzemkę pięciominutową oraz panel diagnostyczny przez Ctrl+D. Okna testowe zostały zamknięte.
- Obie wersje EXE zbudowane skryptem wydania zawierają metadane 1.5.0; build samodzielny używa .NET 10.0.15. Wariant framework wymaga tej lub nowszej poprawki 10.0.x.
- Zabezpieczenia pakowania odrzucają niespójną wersję, starszy EXE i brak podpisu przy `-RequireSignature` przed utworzeniem katalogu dystrybucji.
- Nie znaleziono dostępnego zaufanego certyfikatu Code Signing. Certyfikaty samopodpisane nie zostały użyte; wydanie pozostaje niepodpisane.

Nie wykonywano aktualizacji zainstalowanej aplikacji, zmian rejestru użytkownika ani publikacji w GitHub. Fizyczne zmiany monitorów/DPI, uśpienie komputera, dźwięk alarmu po rzeczywistym wznowieniu oraz autostart po kolejnym logowaniu wymagają osobnego testu sprzętowego.

## Aktualizacja 1.4.0 — 30.10.2026

- Kompilacja Release: 0 błędów i 0 ostrzeżeń. Samodzielny EXE i wariant wymagający .NET budują się poprawnie.
- 35 testów logiki, 17 izolowanych testów WPF i 7 testów polityki instalatora: 59/59. Dodatkowe 3 testy rzeczywistego Open-Meteo: łącznie 62/62.
- Test WPF z rzeczywistym DispatcherTimer potwierdza brak odsuwania odświeżania przez aktualizację statusu. Sprawdzono offline, zmianę wyglądu bez utraty danych, ponowienie po błędzie oraz osobną przezroczystość tekstu.
- Test z zablokowanym plikiem konfiguracji potwierdza wycofanie zmiany autostartu; błąd zapisu pozostawia edytor otwarty. Testy używają katalogów tymczasowych i zastępczego autostartu, bez zmian rejestru użytkownika.
- Sprawdzono kopię ustawień, cache między uruchomieniami, dane uszkodzone oraz niezgodną miejscowość, parsowanie prognozy, ikony nocne i nieznane kody.
- Geometria okna: monitor z ujemnymi współrzędnymi, odłączony monitor, zbyt duże okno, brak listy monitorów. Kanał drugiej instancji obsługuje wielokrotne przywołanie.
- W działającym interfejsie sprawdzono prognozę Gliwic z danymi Open-Meteo, godziny wschodu/zachodu, modalne ustawienia, podgląd kontrastu i numer wersji.
- Dodano własny plik ICO z rozmiarami 16, 20, 24, 32, 48, 64, 128 i 256 px oraz źródłowy skrypt rysujący ikonę.
- W zainstalowanym EXE potwierdzono ikonę na pasku tytułu ustawień. Drugie uruchomienie zakończyło dodatkowy proces i pozostawiło jedną instancję. Po sprawdzeniu przywrócono zwykły tryb widżetu i zachowano preferencje użytkownika.
- Przygotowano podpisywanie SHA-256 z weryfikacją certyfikatu i znacznika czasu. EXE pozostaje niepodpisany — brak certyfikatu wydawcy.

Nie przeprowadzano fizycznego odłączania monitorów, zmiany sprzętowej skali DPI ani wylogowania Windows. Te scenariusze są częściowo pokryte testami logiki; wymagają dodatkowego sprawdzenia na odpowiednim sprzęcie. Publiczne API jest testowane oddzielnie od CI, aby dostępność sieci nie blokowała testów regresji.

## Aktualizacja 1.3.0 — 26.10.2026

- Kompilacja i publikacja samodzielnego EXE powiodły się; 21/21 testów lokalnych przechodzi.
- Nowe testy obejmują północ, południe i ostatnią minutę dnia w 12H, format 24H, daty PL/EN, tłumaczenia oraz migrację i zapis preferencji języka i formatu.
- W zainstalowanej aplikacji przełączono ustawienia na English i 12H. Potwierdzono przetłumaczone etykiety, angielski podgląd 03:34 PM oraz zapis `Language: en`, `Use24HourClock: false`.
- Działający widżet pokazał angielską datę, CLOCK / WEATHER, Overcast, Feels like, CELSIUS oraz AM obok daty; czas danych pogodowych miał oznaczenie AM.
- Po sprawdzeniu przywrócono PL i 24H, zachowując pozostałe preferencje użytkownika.

## Aktualizacja 1.2.0

- Kompilacja i publikacja samodzielnego EXE powiodły się; przechodzi 12/12 dotychczasowych testów lokalnych.
- W zainstalowanej aplikacji sprawdzono listę czcionek, wybór Arial, paletę koloru czcionki, biały kolor i podgląd.
- Po zapisaniu potwierdzono `FontColor: #FFFFFF` i `FontFamily: Arial` w ustawieniach, biały tekst widżetu oraz automatycznie przyciemnione karty cyfr.
- Ustawienia otwierają się modalnie, a widżet w tle jest przyciemniany. Escape zamyka okno; zapisane preferencje nie zmieniły się po anulowaniu.
- Dodano skrót Ctrl+, do otwierania ustawień. Okno można powiększać i przewijać.
- Po sprawdzeniu przywrócono domyślną czcionkę i automatyczny kolor. Zachowano bieżące ustawienia użytkownika: Gliwice, niebieskie tło, skalę, przezroczystość, blokadę i położenie. Zaktualizowana aplikacja jest uruchomiona w zwykłym trybie.

## Aktualizacja 1.1.0

- Kompilacja i publikacja po dodaniu wyboru koloru zakończone powodzeniem; 12/12 dotychczasowych testów lokalnych przechodzi.
- W zainstalowanej aplikacji otwarto systemową paletę, wybrano jasny zielony kolor, zatwierdzono i zapisano ustawienia. Tło zmieniło kolor, napisy stały się ciemne, a `BackgroundColor` zapisano w lokalnym JSON.
- Po sprawdzeniu przywrócono poprzedni kolor domyślny i uruchomiono zaktualizowany widżet w zwykłym trybie.

## Wersja 1.0.0

- `dotnet build Zegar.csproj -c Release`: 0 błędów, 0 ostrzeżeń.
- `scripts/Build.ps1`: utworzono samodzielny `publish/Zegar.exe` dla Windows x64.
- Zestaw testowy: 12/12 testów lokalnych, 2/2 integracji z publicznym API Open-Meteo.
- Te same 14 testów przeszło również jako samodzielna aplikacja EXE.
- W działającym oknie Windows potwierdzono wyświetlanie czasu 24 h, polskiej daty i pogody, otwieranie menu PPM, wyszukiwanie miejscowości i zapis współrzędnych.
- Włączenie blokady jest zapamiętywane; próba przeciągnięcia zablokowanego okna nie zmieniła położenia.
- Przełącznik zawsze na wierzchu zapisuje preferencję; po teście przywrócono wartość wyłączoną.
- W zainstalowanym EXE wystąpił przejściowy błąd HTTPS; użycie „Odśwież widżet” przywróciło temperaturę i opis pogody. Zegar działał podczas błędu.
- Skontrolowano poprawiony widok ustawień, w tym dolne opisy i zaznaczony autostart.
- Instalator utworzył skróty na Pulpicie i w menu Start oraz wpis autostartu wskazujący `%LOCALAPPDATA%\Programs\ZegarHTC\Zegar.exe`.
- Uruchomienie `--restart` zastąpiło proces zainstalowanej aplikacji nowym procesem. Końcowo widżet działa w zwykłym trybie, bez przycisku na pasku zadań.

Nie wykonywano wylogowania/restartu Windows. Start podczas następnego logowania oraz zachowanie przy innych skalach DPI i odłączaniu monitorów pozostają do sprawdzenia w tych warunkach.
