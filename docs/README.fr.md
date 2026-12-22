# 🏆 Système Multirank pour Streamer.bot (`sbot_multirank`)

🌐 **Langues :** [🇩🇪 Deutsch](README.de.md) · [🇺🇸 English](README.en.md) · [🇪🇸 Español](README.es.md) · **🇫🇷 Français** · [🇧🇷 Português (BR)](README.pt-br.md) · [🇹🇷 Türkçe](README.tr.md) · [🇳🇱 Nederlands](README.nl.md) · [🇵🇱 Polski](README.pl.md)

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Langues](https://img.shields.io/badge/Langues-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **Astuce :** Ce plugin peut également être installé et mis à jour en 1 clic via le **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)**.

Système modulaire **Multirank & points de Watchtime** pour **Streamer.bot v1.0.7+** avec **interface WPF Dark-Mode multilingue**, **systèmes de rang parallèles illimités**, **générateur `.sb` en 1 clic**, **requêtes multiples (`!top10` & `!rank`)**, **import MixItUp** et **mise à jour GitHub Dual-Channel (`Stable` / `Dev` & Rollback)**.

---

## ✨ Points forts

- **🖥️ Interface WPF Dark-Mode multilingue (6 onglets) :** Détecte automatiquement la langue Windows (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl` ; défaut `en`), mémorise votre choix et utilise l'anglais en mode `custom` pour l'interface tout en utilisant vos textes personnalisés dans le chat.
- **🏆 Systèmes de rang illimités :** Chaque système possède ses propres rangs (jusqu'à 200), points utilisateurs et classement Top-100. Deux exemples complets (**Giveaway** & **Zelda**) sont inclus.
- **📦 Générateur `.sb` en 1 clic :** Créez et exportez vos propres systèmes de rang en paquets `.sb` depuis l'onglet 2.
- **📋 Multi-requêtes (`!top10` & `!rank`) :** Interrogez jusqu'à 10 systèmes simultanément avec délai configurable et presets.
- **💾 Persistance JSON & Import MixItUp :** Sauvegarde atomique dans `plugins\sbot_multirank\data\settings.json` avec rotation de sauvegardes (10 dernières) et import MixItUp.
- **🔄 Mise à jour GitHub Dual-Channel :** Vérification 24h, `!multirankUpdate`, `!multirankGetUpdate`, vérification SHA256SUMS et rollback.

---

## 🚀 Démarrage rapide (Import en 1 clic)

1. Copiez la chaîne depuis [`import.sb`](../import.sb) → **Streamer.bot** → **Import** → **Ctrl+V** → **Import**.
2. Ouvrez **`[Multirank] - Core - Main Engine`** → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. Ouvrez **`[Multirank] - Settings GUI - Open GUI`** → clic droit **Test Trigger** → configurez et cliquez sur **💾 Enregistrer**.
4. Redémarrez Streamer.bot et activez les commandes souhaitées dans **Commands**.

## 🔄 Mises à jour

- **[`update.sb`](../update.sb) :** Mise à jour sûre du cœur uniquement (*Overwrite Existing*) — conserve tous vos paramètres et textes.
- **[`import.sb`](../import.sb) :** Installation complète (28 actions, 5 groupes, 10 commandes).

## 📄 Licence

Sous licence **Apache-2.0** — voir [LICENSE](../LICENSE).
