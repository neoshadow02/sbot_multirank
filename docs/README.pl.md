# 🏆 System Multirank dla Streamer.bot (`sbot_multirank`)

🌐 **Języki:** [🇩🇪 Deutsch](README.de.md) · [🇺🇸 English](README.en.md) · [🇪🇸 Español](README.es.md) · [🇫🇷 Français](README.fr.md) · [🇧🇷 Português (BR)](README.pt-br.md) · [🇹🇷 Türkçe](README.tr.md) · [🇳🇱 Nederlands](README.nl.md) · **🇵🇱 Polski**

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Języki](https://img.shields.io/badge/J%C4%99zyki-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **Wskazówka:** Tę wtyczkę można również zainstalować i aktualizować 1 kliknięciem przez **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)**.

Modułowy **system Multirank i punktów Watchtime** dla **Streamer.bot v1.0.7+** z natywnym **wielojęzycznym interfejsem WPF Dark-Mode**, **nieograniczoną liczbą równoległych systemów rang**, **generatorem `.sb` 1 kliknięciem**, **zapytaniami wielokrotnymi (`!top10` i `!rank`)**, **importem MixItUp** oraz **aktualizatorem GitHub Dual-Channel (`Stable` / `Dev` i Rollback)**.

---

## ✨ Najważniejsze funkcje

- **🖥️ Wielojęzyczny interfejs WPF Dark-Mode (6 zakładek):** Automatycznie wykrywa język systemu Windows (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl`; domyślnie `en`), zapamiętuje wybór i używa angielskiego w trybie `custom` dla interfejsu, podczas gdy czat korzysta z własnych tekstów.
- **🏆 Nieograniczone systemy rang:** Każdy system posiada własne rangi (do 200), punkty użytkowników oraz ranking Top-100. Zawiera 2 gotowe przykłady (**Giveaway** i **Zelda**).
- **📦 Generator `.sb` 1 kliknięciem:** Twórz i eksportuj własne systemy rang jako pakiety `.sb` bezpośrednio z zakładki 2.
- **📋 Zapytania wielokrotne (`!top10` i `!rank`):** Odpytuj do 10 systemów jednocześnie z konfigurowalną przerwą i presetami.
- **💾 Centralny zapis JSON i MixItUp:** Atomowy zapis w `plugins\sbot_multirank\data\settings.json` z rotacją kopii zapasowych (ostatnie 10) i importem MixItUp.
- **🔄 Aktualizator Dual-Channel:** Sprawdzanie co 24h, `!multirankUpdate`, `!multirankGetUpdate`, weryfikacja SHA256SUMS i przywracanie.

---

## 🚀 Szybki start (Import 1 kliknięciem)

1. Skopiuj zawartość [`import.sb`](../import.sb) → **Streamer.bot** → **Import** → **Ctrl+V** → **Import**.
2. Otwórz **`[Multirank] - Core - Main Engine`** → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. Otwórz **`[Multirank] - Settings GUI - Open GUI`** → prawy przycisk **Test Trigger** → skonfiguruj i kliknij **💾 Zapisz**.
4. Uruchom ponownie Streamer.bot i włącz wybrane komendy w zakładce **Commands**.

## 🔄 Aktualizacje

- **[`update.sb`](../update.sb):** Bezpieczna aktualizacja samego rdzenia (*Overwrite Existing*) — zachowuje wszystkie ustawienia i własne teksty.
- **[`import.sb`](../import.sb):** Pełna instalacja (28 akcji, 5 grup, 10 komend).

## 📄 Licencja

Na licencji **Apache-2.0** — szczegóły w [LICENSE](../LICENSE).
