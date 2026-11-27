# M00-E01 — Unity Software Engineering’e nereden başlıyoruz? Repo ve yol haritasını okumak

**Öğrenme hedefi.** Belirli bir Git sürümünde ders planını, kabul durumunu ve bilgisayardaki Unity kurulumunu doğru kaynaklardan okuyabilmek.

İlk kayıt. Gerekenler özel repoya okuma erişimi, proje kökünde terminal ve envanter notları. Bu derste belge ve kurulu araçlar gösterilir. Kayıt başlangıcı [incelenen Git sürümüdür](https://github.com/erengaygusuz/unity-se/tree/21a22c6119a701d7fe2acf960ea0589b41bf69c8). Önerilen süre 12 dakika.

## Çekim akışı

### 1. Açılış · 1 dakika

“Bu repoda 214 modül var. Bugün bunlardan kaçının kabul edildiğini ve bilgisayarımızda hangi Unity sürümünün gerçekten kurulu olduğunu iki farklı yerden okuyacağız.” Terminali ve MasterRoadmap.md dosyasını yan yana göster. İzleyiciden ilk tahminini al.

### 2. Hangi sürüme bakıyoruz? · 2 dakika

Repo kökünde git remote get-url origin ve git rev-parse HEAD main origin/main çalıştır. GitHub’da PR #1’in Merged durumunu ve 21a22c6 ile başlayan merge commit’ini göster. “Dersin ileride de açılabilecek adresi bu commit.” Bir kayıt gününde main ilerlemişse kanıt dosyasındaki tam SHA’yı kullan.

### 3. Planlanan dersin durumunu bul · 3 dakika

MasterRoadmap.md içinde CS01’i bul. İzleyiciye 2D envanter örneğini, Web hedefini ve beklenen davranışı okut. Ardından ModuleStatus.md içinde aynı kodun PLANNED satırını göster. Terminalde python3 Tools/Codex/check_roadmap.py çalıştır. 201 PLANNED ve 13 REAUDIT satırını oku. “Bu kontrol üç listedeki kimlikleri karşılaştırıyor. Kabul edilmiş modül sayımız sıfır.” PROJECT_RULES.md ile DeliveryPlan.md, EngineeringStandards.md ve PlatformDemoStandards.md dosyalarının rollerini birer cümleyle belirt. AGENTS.md içinden .agents/skills/use-episode-delivery/SKILL.md dosyasını aç. FIRST-TASK.md içinde E01 satırını, ardından resmi Unity eklentisindeki using-unity dizinini göster. “Bunlardan ilki işi nasıl teslim edeceğimi, ikincisi bugünkü sınırımı, üçüncüsü de hangi Unity aracını kullanacağımı gösteriyor.”

### 4. Kurulu Editor ve modülleri göster · 4 dakika

ProjectSettings/ProjectVersion.txt dosyasında 6000.3.21f1 satırını aç. Kullanıcı terminalinde unity install-path --get --format json ve unity editors --installed --format json ile doğru kurulum klasörünü göster. İzole oturum boş liste vermişti; iki sorguda kullanılan yolları karşılaştır. Seçilen Editor/Unity dosyasını -version ile çalıştır. Sonra aynı kurulumun AndroidPlayer ve WebGLSupport dizinlerini göster. Android’de SDK 34/35/36 ve build-tools 36.0.0 satırını seç. İstersen gömülü Java ve adb version çıktılarından birini kadraja al. Kayıttan önce belgeye bakarak hangi yolun bu kuruluma ait olduğunu kontrol et.

### 5. İzleyiciye bırak ve kapat · 2 dakika

“CLI boş liste verdiğinde, Editor’ın kurulu olup olmadığını anlamak için ilk hangi iki bilgiyi karşılaştırırsın?” Cevap için bekle. CLI’ın taradığı yol ile Hub’ın kurulum yolunu yan yana koy. “Editor sürümünü ve araç dosyalarını gördük. Bir sonraki derste açık Editor’ın gerçekten bu projeye bağlı olup olmadığını kontrol edeceğiz.”

## Çekim fişi

- Kaynak SHA: `21a22c6119a701d7fe2acf960ea0589b41bf69c8`. Repo private; izleyici erişimi yayın öncesinde kontrol edilecek.
- Gerçek repo sonucu: PR #1 birleştirildi. Altı yönetim belgesi kaynak commit’inde izleniyor; 214 modül yol haritası ve durum çizelgesiyle eşleşti. Ana 516 derste koşulsuz ileri bağımlılık sayısı 0. 248 koşullu ileri başvuru, ilgili platform/paket/ölçüm iddiası uygulanırsa değerlendirilir.
- Ortam gözlemi: Resmi Unity Codex Plugin 0.1.10-beta etkin. Unity CLI 1.0.0-beta.5; sabitlenen Editor 6000.3.21f1. Android NDK 27.2.12479018, OpenJDK 17.0.18+8, ADB 1.0.41. Android ve Web Build Support dosyaları bulundu. Linux makinede xcodebuild bulunmadı. Uzak Mac ve fiziksel cihaz durumu açık.
- Çalıştırılan komutlar, araç yolları ve kanıt: [M00-E01 envanteri](../../Evidence/M00/M00-E01/Inventory.md).
- Kalan kontroller: Canlı Editor/CLI/MCP bağlantısı ve fiziksel Android cihaz kontrolü E02’ye; derleme, EditMode ve PlayMode koşuları E04’e ait. Bu kayıtta demo sahnesi, oyun kodu değişikliği veya Unity test sonucu yok. Yayın bağlantısı ve gerçek çekim tarihi bekleniyor.

## YouTube yayın taslağı

**Başlık** — Unity Software Engineering’e nereden başlıyoruz? Repo ve yol haritasını okumak

**Açıklama** — Eğitim reposunda ilk bakacağımız yer Git dalı ve yol haritası. Bir modülün planlandığını, neye bağlı olduğunu ve hangi kaynaktan doğrulanabileceğini birlikte okuyacağız.

**Etiketler** — Unity eğitim projesi yol haritası, Unity Türkçe, Unity proje kurulumu, yol haritası, Git dalı

**Kapak yazısı** — Nereden başlıyoruz?
