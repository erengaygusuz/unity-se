# Recording and publishing an episode

The stable episode code identifies one teaching objective. The publishing folder and local video number identify the recording. Use the [catalog](../MasterRoadmap.md) for module scope, [delivery plan](../DeliveryPlan.md) for required dependencies and [ledger](../ModuleStatus.md) for actual acceptance. The optional CF track teaches entry-level C# independently of the eight levels.

## M00-E01

**Repo ve yol haritasını okumak** yaklaşık 12 dakikalık ilk çekimdir. Ekranda CS01’i önce yol haritasında, sonra kabul çizelgesinde bul. Ardından repoda yazan Editor sürümü ile bilgisayarındaki kurulumu karşılaştır. Bu dersin kanıtı Git sürümü ve araç envanteridir. Canlı Editor bağlantısı E02’nin, derleme ve Unity testleri E04’ün kapsamındadır. [Beş hazırlık dersinin hedefleri](../../FIRST-TASK.md)

| Ne açacağım? | Nerede bulacağım? |
|---|---|
| Türkçe çekim kartı | Yayın klasörünün altında `00-hazirlik/001-m00-e01-nereden-basliyoruz/anlatim-notlari.txt` |
| Başlık, açıklama, etiketler ve bu videonun kapağı | Çekim kartıyla aynı klasörde `youtube.txt` ve `thumbnail.jpg` |
| Dersin kapsamı ve Türkçe anlatım metni | Yerel repoda `Documentation/Episodes/M00/` altında `M00-E01-brief.md` ve `M00-E01-video-tr.md` |
| Gözlenen sonuçlar ve bağımsız inceleme | Yerel repoda `Documentation/Evidence/M00/M00-E01/` altında `Inventory.md` ve `Handoff.md` |

E01 teslim kaydı proje sahibinin incelemesini bekliyor (`READY_FOR_OWNER_REVIEW`). Envanter hazırlanırken kullanılan belgeler [21a22c6 kaynak sürümünde](https://github.com/erengaygusuz/unity-se/tree/21a22c6119a701d7fe2acf960ea0589b41bf69c8). Yerel teslim dosyaları ve belgelerin sonraki düzenlemeleri bu sürümden sonra hazırlandı. Çekimde başka bir sürüm kullanırsan değişen adımları o sürümde tekrar doğrula ve gösterdiğin commit’i çekim fişine işle.

C#’a yeni başlayanlar için yayın klasöründe ayrı bir liste var. `ek-csharp-programlamaya-giris/001-cf-e01-ilk-ornek-ve-console/` ile başla. CF-E20’den sonra CS01-E01’e dön.

## Before recording

- Open the episode's publishing folder. Read its Turkish presenter notes. For the ten numbered playlists, look up the episode in the [prerequisite guide](Prerequisites.md). For the optional CF track, the “Teknik ön koşullar” line in each lesson’s notes lists the beginner lessons it uses. Check the actual evidence for each technical dependency. Reading the previous video is navigation between recordings.
- For the authorized episode create `Documentation/Episodes/<module>/<episode>-brief.md` from the [brief template](../Codex/Templates/EPISODE.md). Record one objective, required concepts or accepted checkpoints, and the target from the catalog. CF episodes use the folder `CF/`. M00 setup episodes may demonstrate a document or tool.
- Follow the [workflow](../Codex/EPISODE-WORKFLOW.md) and [handoff template](../Codex/Templates/HANDOFF.md). Keep actual verification at `Documentation/Evidence/<module>/<episode>/` or link a durable artifact with the same episode code. Include the exact commands, test counts, environment, actual result and limits. A planned or missing check stays visible.

## Link the video to the code

1. Identify the exact **code commit that was tested and filmed**. Record the full SHA, exact Editor version (and package version where relevant), changed source paths and the demo scene or equivalent. For an Editor-only or document lesson describe the actual demonstration. A developer can review a dirty tree, but a public checkout link needs a reachable commit.
2. In `<episode>-video-tr.md`, link to `https://github.com/erengaygusuz/unity-se/tree/<full-code-SHA>`. Link individual files using `blob/<full-code-SHA>/<path>`. Before public release, open the exact checkout link while signed out. While the repository is private, retain the internal checkpoint and mark viewer access pending. If the owner chooses a separate public course repository, link its verified equivalent snapshot and record the mapping to the tested internal commit. Approval to commit, push, or change visibility remains with the owner.
3. Copy the verified checkout link into the episode's YouTube description. Keep the evidence record and viewer notes in a later documentation change if necessary: a commit cannot contain a reference to its own final SHA. The code SHA remains fixed when video metadata changes.
4. After publication, add the actual YouTube URL and publication date to the video notes. Until then mark it pending. Avoid guessed watch links and test results. Update the individual metadata and the aggregate publication text together.
5. Recheck the code-to-video mapping after any correction. Dates, tested source, platform evidence and owner acceptance are independent fields. Record future fixes against their own commit without moving the recorded checkpoint.

## Publication review

The publication validator uses Python 3 and Pillow for a full JPEG decode. Run these from the repository root, passing the path of the offline publication package.

```sh
python3 Tools/Codex/check_roadmap.py
python3 Tools/Codex/check_episode_prerequisites.py /path/to/unity-se-publication
python3 Tools/Codex/check_publication.py /path/to/unity-se-publication
```

Each numbered playlist has its own recording index. The optional C# track has independent CF codes and returns beginners to CS01-E01. The [pattern scope review](PatternRecordingScope.md) specifies the single objective retained for the five compact pattern lessons and when to request a follow-up.
