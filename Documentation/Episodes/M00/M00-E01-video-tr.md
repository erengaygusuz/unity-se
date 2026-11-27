# M00-E01 — Unity Software Engineering’e nereden başlıyoruz? Repo ve yol haritasını okumak

**Hedef.** Dersin hangi kaynak sürümünü kullandığını belirle, ilk modülün durumunu bul ve istenen Unity sürümünü kendi bilgisayarındaki kurulumla karşılaştır.

**Çekim hazırlığı.** Repo kökünde bir terminal aç. Yanına README, yol haritası, kabul çizelgesi ve [araç envanterini](../../Evidence/M00/M00-E01/Inventory.md) al. Bu çekim için yaklaşık 12 dakika ayır.

## Çekim akışı

1. **Açılış · 1 dakika.** README’de hazırlık dersini ve sekiz seviyeyi göster. “Bir envanter eşyasını kopyaladığımızda ne olacağını ilk C# dersinde inceleyeceğiz. Bugün o dersin hedefini ve kullanacağımız Editor sürümünü nereden okuyabileceğimizi bulalım.”
2. **Kaynak sürümü · 2 dakika.** Terminalde `git remote get-url origin` ve `git rev-parse HEAD` çalıştır. Çıktıdaki tam SHA’yı çekim fişindeki sürümle karşılaştır. Aynı commit’te README’yi aç. “Sekiz seviyenin yol haritası” bağlantısından seviye tablosuna git, 1’i seç ve ilk sıradaki CS01’i göster.
3. **İlk dersi bul · 3 dakika.** MasterRoadmap’te CS01’in envanter örneğini ve Web hedefini göster. ModuleStatus’ta aynı kimliğin karşısındaki durumu oku. `python3 Tools/Codex/check_roadmap.py` çıktısını aç. “Katalog ne öğreneceğimizi, kabul çizelgesi hangi çalışmayı doğruladığımızı gösteriyor.” AGENTS.md’deki bölüm teslim becerisini, FIRST-TASK.md’deki E01 hedefini ve resmi eklentinin using-unity dizinini göster.
4. **Kurulu aracı doğrula · 4 dakika.** ProjectVersion.txt içinde `6000.3.21f1` satırını işaretle. Kullanıcı terminalinde `unity install-path --get --format json` ve `unity editors --installed --format json` çalıştır. İstenen sürüme karşılık gelen Editor yolunu bul ve o çalıştırılabilir dosyayı `-version` ile doğrula. Aynı kurulumda AndroidPlayer ile WebGLSupport dizinlerini göster. Android SDK, NDK veya OpenJDK kanıtlarından birini yakınlaştır.
5. **Kapanış · 2 dakika.** “Unity CLI boş bir Editor listesi döndürürse önce hangi yolu kontrol edersin?” Yanıt için bekle. CLI’ın taradığı klasörü Unity Hub’da seçili kurulum klasörüyle karşılaştır. Bir sonraki derste açık Editor’ın doğru projeye bağlı olup olmadığını denetleyeceğimizi söyle.

## Çekim fişi

- Doğrulanan çekim kaynağı [`6716151ad021adc9f4b900222492fbb8f0344ea9`](https://github.com/erengaygusuz/unity-se/tree/6716151ad021adc9f4b900222492fbb8f0344ea9). Bu sürümde 214 çekirdek modül planlandı ve kabul edilen modül sayısı 0.
- Kaynak sürümü ve gerçek kontroller için [ders envanterini](../../Evidence/M00/M00-E01/Inventory.md) aç. Çekim günü terminaldeki SHA’yı bu kayıtla eşleştir. Çekim fişini güncel repoda açık tut. Ana dal ilerlediyse kaynak SHA’da ayrı bir çalışma kopyası aç ve bölümdeki komutları o kopyanın terminalinde çalıştır. Tek bir belgeyi okumak için ana daldan `git show <tam-SHA>:README.md` kullanabilirsin.
- Envanter günü ve kayıt günü farklıysa ekranda gözlediğin sürümleri ve tarihi yaz. Açık Editor bağlantısı E02’nin, derleme ve test sonuçları E04’ün kapsamında.
- Kayıt tarihi, yayın bağlantısı ve izleyicinin kaynak sürümüne erişimi yayın öncesinde doğrulanacak.

## YouTube yayın taslağı

**Başlık** — Unity Software Engineering’e nereden başlıyoruz? Repo ve yol haritasını okumak

**Açıklama** — Kursun ilk C# dersini yol haritasında bulacak, durumunu kabul çizelgesinden okuyacağız. Ardından projenin istediği Unity sürümünü bilgisayarımızdaki Editor ve platform araçlarıyla karşılaştıracağız.

**Dersin kaynak sürümü** — [GitHub’daki sabit kaynak](https://github.com/erengaygusuz/unity-se/tree/6716151ad021adc9f4b900222492fbb8f0344ea9). Kaynak repo özel. Herkese açık izleyici erişimini yayın öncesinde kontrol et.

**Etiketler** — Unity eğitim projesi yol haritası, Unity Türkçe, Unity proje kurulumu, yol haritası, Git dalı

**Kapak yazısı** — Nereden başlıyoruz?
