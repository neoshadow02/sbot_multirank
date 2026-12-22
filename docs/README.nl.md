# 🏆 Streamer.bot Multirank Systeem (`sbot_multirank`)

🌐 **Talen:** [🇩🇪 Deutsch](README.de.md) · [🇺🇸 English](README.en.md) · [🇪🇸 Español](README.es.md) · [🇫🇷 Français](README.fr.md) · [🇧🇷 Português (BR)](README.pt-br.md) · [🇹🇷 Türkçe](README.tr.md) · **🇳🇱 Nederlands** · [🇵🇱 Polski](README.pl.md)

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Talen](https://img.shields.io/badge/Talen-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **Tip:** Deze plugin kan ook met 1 klik worden geïnstalleerd en bijgewerkt via het **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)**.

Modulair **Multirank- & Watchtime-puntensysteem** voor **Streamer.bot v1.0.7+** met een native **meertalige Dark-Mode WPF Settings-GUI**, **onbeperkte parallelle rangsystemen**, **1-klik `.sb`-generator**, **multi-queries (`!top10` & `!rank`)**, **MixItUp-import** en **Dual-Channel GitHub-updater (`Stable` / `Dev` & Rollback)**.

---

## ✨ Hoogtepunten

- **🖥️ Meertalige Dark-Mode WPF Settings-GUI (6 tabbladen):** Detecteert automatisch je Windows-taal (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl`; standaard `en`), onthoudt je keuze en gebruikt Engels als GUI-basis in `custom`-modus terwijl de chat je eigen teksten gebruikt.
- **🏆 Onbeperkte parallelle rangsystemen:** Elk systeem heeft eigen rangen (tot 200), gebruikerspunten en een Top-100-ranglijst. Twee voorbeelden (**Giveaway** & **Zelda**) zijn inbegrepen.
- **📦 1-klik `.sb`-generator:** Maak en exporteer nieuwe rangsystemen als `.sb`-pakketten vanuit Tab 2.
- **📋 Multi-queries (`!top10` & `!rank`):** Vraag tot 10 systemen tegelijk op met instelbare pauze en presets.
- **💾 Centrale JSON-opslag & MixItUp-import:** Atomair opslaan in `plugins\sbot_multirank\data\settings.json` met back-uprotatie (laatste 10) en MixItUp-import.
- **🔄 Dual-Channel GitHub-updater:** 24-uurs controle, `!multirankUpdate`, `!multirankGetUpdate`, SHA256SUMS-verificatie & rollback.

---

## 🚀 Snelstart (1-klik import)

1. Kopieer de string uit [`import.sb`](../import.sb) → **Streamer.bot** → **Import** → **Ctrl+V** → **Import**.
2. Open **`[Multirank] - Core - Main Engine`** → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. Open **`[Multirank] - Settings GUI - Open GUI`** → rechtermuisknop **Test Trigger** → configureer en klik op **💾 Opslaan**.
4. Herstart Streamer.bot en schakel de gewenste commando's in onder **Commands**.

## 🔄 Updates

- **[`update.sb`](../update.sb):** Veilige Core-update (*Overwrite Existing*) — behoudt alle instellingen en eigen teksten.
- **[`import.sb`](../import.sb):** Volledige installatie (28 acties, 5 groepen, 10 commando's).

## 📄 Licentie

Gelicentieerd onder **Apache-2.0** — zie [LICENSE](../LICENSE).
