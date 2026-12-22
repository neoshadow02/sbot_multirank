# 🏆 Streamer.bot Multirank Sistemi (`sbot_multirank`)

🌐 **Diller:** [🇩🇪 Deutsch](README.de.md) · [🇺🇸 English](README.en.md) · [🇪🇸 Español](README.es.md) · [🇫🇷 Français](README.fr.md) · [🇧🇷 Português (BR)](README.pt-br.md) · **🇹🇷 Türkçe** · [🇳🇱 Nederlands](README.nl.md) · [🇵🇱 Polski](README.pl.md)

![Streamer.bot](https://img.shields.io/badge/Streamer.bot-v1.0.7%2B-blueviolet)
![C#](https://img.shields.io/badge/C%23-7.3%20%2F%20.NET%204.8-blue)
![Diller](https://img.shields.io/badge/Diller-8%20%2B%20custom-brightgreen)
![License](https://img.shields.io/badge/License-Apache--2.0-lightgrey)

> 🧩 **İpucu:** Bu eklenti **[Streamer.bot Plugin Center](https://github.com/neoshadow02/sbot_plugin_center)** üzerinden tek tıkla kurulabilir ve güncel tutulabilir.

**Streamer.bot v1.0.7+** için yerel **çok dilli Dark-Mode WPF Ayarlar arayüzü**, **sınırsız paralel rütbe sistemi**, **tek tık `.sb` oluşturucu**, **çoklu sorgular (`!top10` & `!rank`)**, **MixItUp içe aktarma** ve **Çift Kanallı GitHub Güncelleyici (`Stable` / `Dev` & Rollback)** içeren modüler **Multirank & İzleme Süresi Puan Sistemi**.

---

## ✨ Öne Çıkanlar

- **🖥️ Çok Dilli Dark-Mode WPF Arayüzü (6 Sekme):** Windows görüntüleme dilinizi otomatik algılar (`de`, `en`, `es`, `fr`, `pt-br`, `tr`, `nl`, `pl`; varsayılan `en`), seçiminizi kaydeder ve `custom` modunda arayüz İngilizce kalırken sohbet özel metinlerinizi kullanır.
- **🏆 Sınırsız Paralel Rütbe Sistemi:** Her sistemin kendi rütbeleri (200'e kadar), puanları ve Top-100 sıralaması vardır. İki örnek (**Giveaway** ve **Zelda**) hazırdır.
- **📦 Tek Tık `.sb` Oluşturucu:** Sekme 2 üzerinden yeni rütbe sistemleri oluşturup `.sb` paketi olarak dışa aktarın.
- **📋 Çoklu Sorgular (`!top10` & `!rank`):** Yapılandırılabilir gecikme ve ön ayarlarla aynı anda 10 sisteme kadar sorgulama yapın.
- **💾 Merkezi JSON Kalıcılığı ve MixItUp:** `plugins\sbot_multirank\data\settings.json` altında atomik kayıt, yedekleme rotasyonu (son 10) ve MixItUp içe aktarma.
- **🔄 Çift Kanallı GitHub Güncelleyici:** 24 saatlik otomatik kontrol, `!multirankUpdate`, `!multirankGetUpdate`, SHA256SUMS doğrulaması ve geri alma.

---

## 🚀 Hızlı Başlangıç (Tek Tıkla İçe Aktarma)

1. [`import.sb`](../import.sb) içeriğini kopyalayın → **Streamer.bot** → **Import** → **Ctrl+V** → **Import**.
2. **`[Multirank] - Core - Main Engine`** açın → **Execute C# Code** → **References** → **Find Refs** → **Save and Compile**.
3. **`[Multirank] - Settings GUI - Open GUI`** açın → sağ tık **Test Trigger** → ayarlayın ve **💾 Kaydet**'e tıklayın.
4. Streamer.bot'u yeniden başlatın ve **Commands** sekmesinden istediğiniz komutları etkinleştirin.

## 🔄 Güncellemeler

- **[`update.sb`](../update.sb):** Güvenli çekirdek güncellemesi (*Overwrite Existing*) — tüm ayarlar ve özel metinler korunur.
- **[`import.sb`](../import.sb):** Tam kurulum (28 eylem, 5 grup, 10 komut).

## 📄 Lisans

**Apache-2.0** lisansı altındadır — ayrıntılar için [LICENSE](../LICENSE).
