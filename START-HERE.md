# Unity Software Engineering’e başlarken

İlk günün sonunda iki şeyi bulabilmelisin. Birincisi, ilk C# dersinde ne öğreneceğin. İkincisi, o dersin hangi kısmının gerçekten doğrulandığı. Tüm seriyi bir arada görmek için [kursun ana sayfasını](README.md) aç.

## İzleyici olarak nereden başlayacağım?

1. [M00-E01](Documentation/Episodes/README.md#m00-e01) ile başla. Proje kökünde bir terminal aç. [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) içindeki Editor sürümünü Unity Hub’da kurulu sürümle karşılaştır.
2. [Seviye 1](Documentation/MasterRoadmap.md#learn-level-1) altında CS01’i bul. Katalogda bir envanter eşyasının kopyalanması örneğini, [kabul çizelgesinde](Documentation/ModuleStatus.md) ise aynı kimliğin güncel durumunu görürsün.
3. [Beş hazırlık dersini](FIRST-TASK.md) sırayla takip et. M00-E04 için planlanan çalışma, testleri çalıştırmak ve bir NUnit sonucunda beklenen değerle gözlenen değeri okumak. Değişken, atama, metot ve sınıf kavramlarını ilk kez görüyorsan ilk çekirdek dersten önce CF-E01–CF-E20 arasındaki **C# Programlamaya Giriş** listesini kullan.
4. **CS01-E01** başlarken tahminini yaz. Bir eşyayı temsil eden struct’ı kopyalayıp kopyadaki miktarı değiştirirsen ilk eşyada ne görürsün? CS01-E02’de aynı deneyi bir class ile yapacaksın. CS01-E03’te kopyalanan struct’ın içindeki listeyi değiştirdiğinde ne olacağını inceleyeceksin. [Öğrenme sırası](Documentation/MasterRoadmap.md#learning-path)

Bilgisayarında ripgrep kuruluysa, CS01’in hedefini ve güncel durumunu terminalde yan yana okuyabilirsin. Başka bir çekirdek modülü aramak için kimliği değiştir.

```sh
rg '^\| CS01 \|' Documentation/MasterRoadmap.md Documentation/ModuleStatus.md
```

## Eğitmen olarak ilk kaydı nasıl açacağım?

[M00-E01 çekim dosyalarını](Documentation/Episodes/README.md#m00-e01) bul. Ayrı yayın klasöründeki `anlatim-notlari.txt` ekranda neyi hangi sırayla göstereceğini anlatır. `youtube.txt` başlığı, açıklamayı ve etiketleri, `thumbnail.jpg` ise o videonun kapağını içerir. Kayda başlamadan önce ekranda açtığın Git sürümünü çekim fişindeki sürümle eşleştir. Sonraki dersler için gereken kavram ve kontroller [ön koşul çizelgesinde](Documentation/Episodes/Prerequisites.md) yer alır.

## Repoda bir ders üzerinde nasıl çalışacağım?

[AGENTS.md](AGENTS.md), [proje kuralları](PROJECT_RULES.md) ve [bölüm teslim akışını](Documentation/Codex/EPISODE-WORKFLOW.md) oku. Hazırlık aşamasında her dersin sınırını [FIRST-TASK.md](FIRST-TASK.md) tanımlar. Düzenleme yapmadan önce onay verilen dersin kimliğini ve tek öğrenme hedefini çekim kartıyla eşleştir. Unity kontrolleri için [araç zinciri rehberini](Documentation/Codex/TOOLCHAIN.md) kullan.

Repo kökünde aşağıdaki komutlarla açık dalı, kaynak sürümünü ve müfredatın yapısını kontrol edebilirsin.

```sh
git status --short --branch
git rev-parse HEAD
python3 Tools/Codex/check_roadmap.py
```

Son komut katalogdaki modül kimliklerini, öğrenme sırasını, durum çizelgesini ve seçili ön koşulları kontrol eder. Derleme, Test Runner ve hedef cihaz sonuçlarını ilgili dersin kanıt dosyasında bulursun.
