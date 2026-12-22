# 🏆 Sistema Multirank para Streamer.bot (`sbot_multirank`)

🌐 **Idiomas:** [🇩🇪 Deutsch](README.de.md) · [🇺🇸 English](README.en.md) · [🇪🇸 Español](README.es.md) · [🇫🇷 Français](README.fr.md) · **🇧🇷 Português (BR)** · [🇹🇷 Türkçe](README.tr.md) · [🇳🇱 Nederlands](README.nl.md) · [🇵🇱 Polski](README.pl.md)

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Idiomas](https://img.shields.io/badge/Idiomas-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **Dica:** Este plugin também pode ser instalado e atualizado com 1 clique pelo **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)**.

Sistema modular **Multirank e Pontos de Watchtime** para **Streamer.bot v1.0.7+** com **interface WPF Dark-Mode multilíngue**, **sistemas de rank paralelos ilimitados**, **gerador `.sb` em 1 clique**, **multi-consultas (`!top10` e `!rank`)**, **importação MixItUp** e **atualizador GitHub Dual-Channel (`Stable` / `Dev` e Rollback)**.

---

## ✨ Destaques

- **🖥️ Interface WPF Dark-Mode multilíngue (6 abas):** Detecta automaticamente o idioma do Windows (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl`; padrão `en`), lembra sua escolha e usa inglês na GUI no modo `custom` enquanto o chat usa seus textos personalizados.
- **🏆 Sistemas de rank ilimitados:** Cada sistema possui seus próprios ranks (até 200), pontos e ranking Top-100. Inclui 2 exemplos completos (**Giveaway** e **Zelda**).
- **📦 Gerador `.sb` em 1 clique:** Crie e exporte novos sistemas de rank como pacotes `.sb` diretamente pela aba 2.
- **📋 Multi-consultas (`!top10` e `!rank`):** Consulte até 10 sistemas de uma vez com atraso configurável e presets.
- **💾 Persistência JSON e MixItUp:** Salvamento atômico em `plugins\sbot_multirank\data\settings.json` com rotação de backups (últimos 10) e importação MixItUp.
- **🔄 Atualizador Dual-Channel:** Verificação 24h, `!multirankUpdate`, `!multirankGetUpdate`, verificação SHA256SUMS e rollback.

---

## 🚀 Início rápido (Importação em 1 clique)

1. Copie o conteúdo de [`import.sb`](../import.sb) → **Streamer.bot** → **Import** → **Ctrl+V** → **Import**.
2. Abra **`[Multirank] - Core - Main Engine`** → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. Abra **`[Multirank] - Settings GUI - Open GUI`** → clique direito **Test Trigger** → configure e clique em **💾 Salvar**.
4. Reinicie o Streamer.bot e ative os comandos desejados em **Commands**.

## 🔄 Atualizações

- **[`update.sb`](../update.sb):** Atualização segura apenas do núcleo (*Overwrite Existing*) — mantém todas as configurações e textos.
- **[`import.sb`](../import.sb):** Instalação completa (28 ações, 5 grupos, 10 comandos).

## 📄 Licença

Licenciado sob a licença **Apache-2.0** — veja [LICENSE](../LICENSE).
