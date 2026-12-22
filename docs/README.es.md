# 🏆 Sistema Multirank para Streamer.bot (`sbot_multirank`)

🌐 **Idiomas:** [🇩🇪 Deutsch](README.de.md) · [🇺🇸 English](README.en.md) · **🇪🇸 Español** · [🇫🇷 Français](README.fr.md) · [🇧🇷 Português (BR)](README.pt-br.md) · [🇹🇷 Türkçe](README.tr.md) · [🇳🇱 Nederlands](README.nl.md) · [🇵🇱 Polski](README.pl.md)

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Idiomas](https://img.shields.io/badge/Idiomas-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **Consejo:** Este plugin también se puede instalar y actualizar con 1 clic desde **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)**.

Sistema modular **Multirank y puntos de Watchtime** para **Streamer.bot v1.0.7+** con **interfaz WPF Dark-Mode multilingüe**, **sistemas de rango paralelos ilimitados**, **generador `.sb` en 1 clic**, **consultas múltiples (`!top10` y `!rank`)**, **importación MixItUp** y **actualizador GitHub Dual-Channel (`Stable` / `Dev` y Rollback)**.

---

## ✨ Características principales

- **🖥️ Interfaz WPF Dark-Mode multilingüe (6 pestañas):** Detecta automáticamente el idioma de Windows (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl`; respaldo `en`), guarda tu elección y usa inglés como base en modo `custom` mientras el chat usa tus textos personalizados.
- **🏆 Sistemas de rango ilimitados:** Cada sistema tiene sus propios rangos (hasta 200), puntos por usuario y tabla Top-100. Incluye 2 ejemplos completos (**Giveaway** y **Zelda**).
- **📦 Generador `.sb` en 1 clic:** Crea y exporta nuevos sistemas de rango como paquetes `.sb` directamente desde la pestaña 2.
- **📋 Consultas múltiples (`!top10` y `!rank`):** Consulta hasta 10 sistemas a la vez con pausa configurable y presets.
- **💾 Persistencia JSON y MixItUp:** Guardado atómico en `plugins\sbot_multirank\data\settings.json` con copias de seguridad automáticas (últimas 10) e importación MixItUp.
- **🔄 Actualizador Dual-Channel:** Comprobación cada 24h, `!multirankUpdate`, `!multirankGetUpdate`, verificación SHA256SUMS y rollback.

---

## 🚀 Inicio rápido (Importación en 1 clic)

1. Copia el texto de [`import.sb`](../import.sb) → **Streamer.bot** → **Import** → **Ctrl+V** → **Import**.
2. Abre **`[Multirank] - Core - Main Engine`** → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. Abre **`[Multirank] - Settings GUI - Open GUI`** → clic derecho **Test Trigger** → configura y pulsa **💾 Guardar**.
4. Reinicia Streamer.bot para inicializar los ejemplos y activa los comandos deseados en **Commands**.

## 🔄 Actualizaciones

- **[`update.sb`](../update.sb):** Actualización segura solo del núcleo (*Overwrite Existing*) — conserva tus ajustes y textos personalizados.
- **[`import.sb`](../import.sb):** Instalación completa (28 acciones, 5 grupos, 10 comandos).

## 📄 Licencia

Bajo licencia **Apache-2.0** — consulta [LICENSE](../LICENSE).
