# 🏆 Streamer.bot Multirank System (`sbot_multirank`)

🌐 **Sprachen:** **🇩🇪 Deutsch** · [🇺🇸 English](README.en.md) · [🇪🇸 Español](README.es.md) · [🇫🇷 Français](README.fr.md) · [🇧🇷 Português (BR)](README.pt-br.md) · [🇹🇷 Türkçe](README.tr.md) · [🇳🇱 Nederlands](README.nl.md) · [🇵🇱 Polski](README.pl.md)

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Sprachen](https://img.shields.io/badge/Sprachen-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **Tipp:** Dieses Plugin lässt sich auch per 1-Klick über das **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)** installieren und aktuell halten.

Modulares **Multirank- & Watchtime-Punktesystem** für **Streamer.bot v1.0.7+** mit nativer **mehrsprachiger WPF Dark-Mode Settings-GUI**, **unbegrenzt vielen parallelen Rangsystemen**, **1-Klick `.sb`-Generator für eigene Rangsysteme**, **Multi-System-Abfragen (`!top10` & `!rank`)**, **MixItUp-Import** und **Dual-Channel GitHub-Updater (`Stable` / `Dev` & Rollback)**.

---

## ✨ Highlights

- **🖥️ Native mehrsprachige WPF Dark-Mode Settings-GUI (6 Tabs):** Startet automatisch in deiner Windows-Anzeigesprache (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl`; Fallback `en`), speichert deine Auswahl und nutzt im `custom`-Modus Englisch als GUI-Basis während Chat-Nachrichten deine eigenen Texte verwenden (Rechtsklick → *Test Trigger* auf `[Multirank] - Settings GUI - Open GUI`).
- **🏆 Unbegrenzt viele unabhängige Rangsysteme:** Jedes System besitzt eigene Ränge (bis zu 200), eigene User-Punkte und ein eigenes Top-100-Leaderboard. Zwei fertige Beispiele (**Giveaway** & **Zelda**) sind enthalten.
- **📦 1-Klick `.sb`-Generator:** Erstelle eigene Rangsysteme direkt in GUI-Tab 2 und exportiere sie als komplettes Streamer.bot `.sb`-Paket.
- **📋 Multi-System-Abfragen (`!top10` & `!rank`):** Frage bis zu 10 Rangsysteme gleichzeitig mit konfigurierbarer Pause (`0–5000 ms`) und benannten Presets ab.
- **💾 Zentrale JSON-Persistenz & MixItUp-Import:** Atomares Speichern unter `plugins\sbot_multirank\data\settings.json` inkl. Backup-Rotation (letzte 10), `;`-separiertem Export/Import und MixItUp-Import.
- **🔄 Dual-Channel GitHub Auto-Updater:** 24h-Prüfung, `!multirankUpdate [stable|dev]`, `!multirankGetUpdate [force] [full] [stable|dev]`, SHA256SUMS-Prüfung & Rollback.

---

## 🚀 Schnellstart (1-Klick-Import)

1. Import-String aus [`import.sb`](../import.sb) kopieren → **Streamer.bot** → **Import** → **Strg+V** → **Import**.
2. **`[Multirank] - Core - Main Engine`** öffnen → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. **`[Multirank] - Settings GUI - Open GUI`** öffnen → Rechtsklick **Test Trigger** → konfigurieren & **💾 Speichern**.
4. Streamer.bot neu starten, um die Beispielsysteme zu initialisieren, und die gewünschten Commands unter **Commands** aktivieren.

## 🔄 Updates

- **[`update.sb`](../update.sb):** Sicheres Core-Update (*Overwrite Existing*) — alle Einstellungen, Rangsysteme, Presets & Custom-Texte bleiben erhalten.
- **[`import.sb`](../import.sb):** Vollständiges Setup (28 Actions, 5 Gruppen, 10 Commands).

## 📄 Lizenz

Lizenziert unter der **Apache-2.0**-Lizenz — Details siehe [LICENSE](../LICENSE).
