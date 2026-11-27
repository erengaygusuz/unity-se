# Unity Software Engineering

Unity ve C# ile yazılım mühendisliğini sıfırdan öğrenmek için hazırlanan Türkçe eğitim serisi. İlk C# dersinde bir envanter eşyasını kopyalayıp miktarını değiştiriyoruz. İki değişkenin ne zaman birbirinden bağımsız davrandığını, ne zaman aynı eşyayı gösterdiğini gözlemliyoruz. İlerleyen seviyelerde aynı çalışma biçimini veri yapılarına, oyun mimarisine ve mobil oyunlara uyguluyoruz.

**İlk durak [M00-E01 · Repo ve yol haritasını okumak](Documentation/Episodes/README.md#m00-e01).** Burada bir dersin planını bulmayı, hangi çalışmanın doğrulandığını okumayı ve projenin istediği Unity sürümünü kendi kurulumunla karşılaştırmayı öğrenirsin.

## Hangi sırayla ilerlemeliyim?

1. **Hazırlık (M00, 5 video).** Repo ve araç envanteriyle başla. Ardından doğru Editor bağlantısını, proje dosyalarını ve ilk NUnit raporunu incele. Beşinci derste ilk C# çalışmasının başlangıç koşullarını çıkar. [Hazırlık derslerinin kapsamı](FIRST-TASK.md)
2. **C# ile ilk kez karşılaşıyorsan** bağımsız **C# Programlamaya Giriş** listesini kullan (CF, 20 video). Değişken, atama, metot ve sınıflarla rahat çalışabildiğinde **CS01-E01** ile ana sıraya gir. [Başlangıç rehberi](START-HERE.md)
3. **Sekiz seviyeyi öğrenme sırasıyla izle.** 214 çekirdek modül, her biri tek hedefli 492 videoya ayrılmıştır. Örneğin CS01 bir modül, CS01-E02 ise o modülün referans paylaşımını ele alan ikinci dersidir. [Sekiz seviyenin yol haritası](Documentation/MasterRoadmap.md#learning-path)
4. **Ek projeler (X01–X04, 19 video).** Ön koşulları sağladığında tarayıcıda bir algoritma laboratuvarı, masaüstünde gizlilik ve yarış oyunları veya Android’de kule savunması üzerinde birkaç konuyu birleştirebilirsin. [Dört projenin hedefleri](Documentation/PlatformDemoStandards.md#showcases)

Yayın planında hazırlık, sekiz seviye ve ek projeler için **516 video, 10 oynatma listesine** ayrılmıştır. Bağımsız C# girişiyle toplam **11 liste ve 536 planlanmış video** ediyor.

## Sekiz seviyede ne yapacağım?

| Seviye | Konu | Planlanan çalışmadan bir örnek |
|---|---|---|
| [1](Documentation/MasterRoadmap.md#learn-level-1) | C# ve Unity temelleri | Eşya kopyalarını karşılaştır, sonucu bir NUnit testinde oku. |
| [2](Documentation/MasterRoadmap.md#learn-level-2) | Veri yapıları ve temel algoritmalar | Hamle geçmişinden son hamleyi geri al, boş yığın durumunu dene. |
| [3](Documentation/MasterRoadmap.md#learn-level-3) | Yazılım ilkeleri ve ilk tasarım desenleri | Can göstergesinin aboneliği bitince bildirim almayı bıraktığını göster. |
| [4](Documentation/MasterRoadmap.md#learn-level-4) | İleri desenler ve Unity kütüphaneleri | Sahne kapanırken asenkron görev yüklemesini iptal et. |
| [5](Documentation/MasterRoadmap.md#learn-level-5) | Oynanış, mimari ve Editor araçları | Eski bir kayıt dosyasını yeni veri biçimine taşı. |
| [6](Documentation/MasterRoadmap.md#learn-level-6) | Mobil üretim, performans ve LiveOps | Match-3 oyununu Android cihazda çalıştır ve ölç. |
| [7](Documentation/MasterRoadmap.md#learn-level-7) | İleri algoritmalar | Engelli bir haritada A* yol maliyetini Dijkstra ile karşılaştır. |
| [8](Documentation/MasterRoadmap.md#learn-level-8) | Veri odaklı Unity ve ileri teknolojiler | Burst ile derlenen hesabın sonucunu ve süresini karşılaştır. |

## Bugün ne hazır?

Çekirdek modül kabulü **0/214**. Çizelgede 201 modül planlanıyor, eski Design Patterns reposundan kalan 13 örnek yeniden değerlendirme bekliyor. Örneğin eski P06 sahnesi farklı ateşleme davranışlarını gösteriyor. Yeni P06 dersinin hedefi ise bir kulenin hedef seçme algoritmasını değiştirmek. Çekirdek modül durumunu ve çalışma sonunda aranan kanıtı bu iki kaynaktan kontrol edebilirsin. [Kabul çizelgesi](Documentation/ModuleStatus.md) · [Konu kataloğu](Documentation/MasterRoadmap.md#catalog)

**İlk videoyu çekeceksen** dersin Türkçe anlatım kartını, başlığını, açıklamasını ve kapağını aynı kayıt klasöründe bulursun. [M00-E01 çekim dosyaları ve doğrulama kapsamı](Documentation/Episodes/README.md#m00-e01)

## Projeyi açmak ve katkı vermek

Unity Hub’da bu repoyu proje olarak aç. Sabitlenen Editor sürümü **6000.3.21f1**. Proje Built-In Render Pipeline, Input System ve UniTask kullanıyor. Sürümleri kontrol etmek için [Editor sürüm dosyasına](ProjectSettings/ProjectVersion.txt), [paket bildirimine](Packages/manifest.json) ve [çözümlenmiş paket sürümlerine](Packages/packages-lock.json) bak.

Ders hazırlayanlar için [teslim planı](Documentation/DeliveryPlan.md) ve [proje kuralları](PROJECT_RULES.md) hangi testlerin çalıştırılacağını, bağımsız incelemenin nasıl yapılacağını ve ne zaman proje sahibinin onayının alınacağını açıklar. Unity araçlarıyla çalışırken [araç zinciri rehberini](Documentation/Codex/TOOLCHAIN.md) kullan. Önceki desen sahnelerini araştırıyorsan [tarihsel dizinden](Documentation/PatternIndex.md) başla.
