# 🏆 Streamer.bot Multirank System (`sbot_multirank`)

🌐 **Languages:** [🇩🇪 Deutsch](README.de.md) · **🇺🇸 English** · [🇪🇸 Español](README.es.md) · [🇫🇷 Français](README.fr.md) · [🇧🇷 Português (BR)](README.pt-br.md) · [🇹🇷 Türkçe](README.tr.md) · [🇳🇱 Nederlands](README.nl.md) · [🇵🇱 Polski](README.pl.md)

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Languages](https://img.shields.io/badge/Languages-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **Tip:** This plugin can also be installed and kept up to date with 1 click via the **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)**.

Modular **Multirank & Watchtime Points System** for **Streamer.bot v1.0.7+** with a native **multilingual Dark-Mode WPF Settings GUI**, **unlimited parallel rank systems**, **1-click `.sb` generator for custom rank systems**, **multi-system queries (`!top10` & `!rank`)**, **MixItUp import**, and **Dual-Channel GitHub Auto-Updater (`Stable` / `Dev` + Rollback)**.

---

## ✨ Highlights

- **🖥️ Native Dark-Mode Multilingual WPF Settings GUI (6 Tabs):** Automatically detects your Windows display language (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl`; fallback `en`), remembers your saved choice, and uses English as GUI base in `custom` mode while chat messages use your custom templates (Right-click → *Test Trigger* on `[Multirank] - Settings GUI - Open GUI`).
- **🏆 Unlimited Parallel Rank Systems:** Each system has its own ranks (up to 200), user points, and Top-100 leaderboard. Two complete examples (**Giveaway** & **Zelda**) are included.
- **📦 1-Click `.sb` Generator:** Build and export custom rank systems as complete Streamer.bot `.sb` packages directly from GUI Tab 2.
- **📋 Multi-System Queries (`!top10` & `!rank`):** Query up to 10 rank systems at once with configurable delay (`0–5000 ms`) and named presets.
- **💾 Central JSON Persistence & MixItUp Import:** Atomic saves under `plugins\sbot_multirank\data\settings.json` with backup rotation (latest 10), `;`-separated point export/import, and MixItUp import.
- **🔄 Dual-Channel GitHub Auto-Updater:** 24h check, `!multirankUpdate [stable|dev]`, `!multirankGetUpdate [force] [full] [stable|dev]`, SHA256SUMS verification & rollback.

---

## 🚀 Quick Start (1-Click Import)

1. Copy the import string from [`import.sb`](../import.sb) → **Streamer.bot** → **Import** → **Ctrl+V** → **Import**.
2. Open **`[Multirank] - Core - Main Engine`** → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. Open **`[Multirank] - Settings GUI - Open GUI`** → right-click **Test Trigger** → configure & **💾 Save**.
4. Restart Streamer.bot to initialize example rank systems and enable the desired commands under **Commands**.

## 🔄 Updates

- **[`update.sb`](../update.sb):** Safe Core-only update (*Overwrite Existing*) — keeps all settings, rank systems, presets & custom texts.
- **[`import.sb`](../import.sb):** Full initial setup (28 actions, 5 groups, 10 commands).

## 📄 License

Licensed under the **Apache-2.0** license — see [LICENSE](../LICENSE).
