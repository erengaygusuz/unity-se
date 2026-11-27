"""Validate the offline Turkish publication package. Requires Python 3 and Pillow."""
import argparse
from collections import Counter
from dataclasses import dataclass
import hashlib
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET

from PIL import Image

from check_episode_prerequisites import ROOT, catalog_targets, inventory, register

CORE_COUNTS = (5, 49, 37, 51, 63, 88, 69, 104, 31, 19)
SUPPLEMENT = "ek-csharp-programlamaya-giris"
FIELDS = ("YOUTUBE BAŞLIĞI", "AÇIKLAMA", "ETİKETLER", "KAPAK YAZISI", "LİSTEDEKİ SIRA", "DERS KODU")


def check(ok, message):
    if not ok:
        raise ValueError(message)


@dataclass
class Episode:
    folder: Path
    code: str
    number: str
    title: str
    hook: str
    notes: str


def read_episode(folder, number, supplement, aggregate):
    check(folder.name.isascii() and folder.name.startswith(number + "-"), f"Invalid folder: {folder}")
    data = (folder / "youtube.txt").read_text()
    lines = data.splitlines()
    fields = {}
    for label in FIELDS:
        check(lines.count(label) == 1, f"{folder}: {label}")
        index = lines.index(label) + 1
        check(index < len(lines) and lines[index].strip(), f"{folder}: missing {label}")
        fields[label] = lines[index]
    code = fields["DERS KODU"]
    rule = r"CF-E\d{2}" if supplement else r"[A-Z]+\d{2}-E\d{2}"
    check(re.fullmatch(rule, code) and folder.name.split("-", 1)[1].startswith(code.lower() + "-"), f"{folder}: {code}")
    if supplement:
        check(code == f"CF-E{int(number):02}", f"{code}: supplement sequence")
    check(number == fields["LİSTEDEKİ SIRA"], f"{code}: local number")
    title = fields["YOUTUBE BAŞLIĞI"]
    check(len(title) <= 100 and not ({"<", ">"} & set(title)), f"{code}: invalid title")
    key = f"{folder.parent.name}/{folder.name}\n\n{data.rstrip()}\n"
    check(aggregate.count(key) == 1, f"{code}: aggregate mismatch")
    notes = (folder / "anlatim-notlari.txt").read_text()
    check(notes.partition("\n")[0] == f"{code}  ·  {title}", f"{code}: note title")
    check("ÇEKİM FİŞİ" in notes and "Teknik ön koşul" in notes, f"{code}: record or prerequisites missing")
    check(1 <= len(fields["ETİKETLER"]) <= 500, f"{code}: tag length")
    return Episode(folder, code, number, title, fields["KAPAK YAZISI"], notes)


def cover(path):
    with Image.open(path) as im:
        check(im.format == "JPEG" and im.size == (3840, 2160), f"{path}: invalid cover")
        im.load()
    return hashlib.sha256(path.read_bytes()).digest()


def check_route(items, supplement):
    codes = {item.code for item in items}
    for i, item in enumerate(items):
        if supplement:
            prereq = re.search(r"^Teknik ön koşullar: (.+)$", item.notes, re.M)
            check(prereq, f"{item.code}: missing preparation line")
            if i == 0:
                check(prereq[1].startswith("Programlama deneyimi gerekmiyor."), f"{item.code}: entry point")
            else:
                check(re.fullmatch(r"CF-E\d{2}(?:, CF-E\d{2})*", prereq[1]), f"{item.code}: invalid prerequisite code")
                dependencies = prereq[1].split(", ")
                check(len(dependencies) == len(set(dependencies)), f"{item.code}: duplicate prerequisites")
                check(all(p in codes and int(p[4:]) <= i for p in dependencies), f"{item.code}: prerequisite order")
        else:
            check(f"Kayıt sırası {i+1:03d}/516" in item.notes, f"{item.code}: global number")
        for j, label in ((i-1, "Bir önceki kayıt"), (i+1, "Sıradaki kayıt")):
            lines = [s for s in item.notes.splitlines() if s.startswith(label + ": ")]
            expected = [] if j < 0 or j >= len(items) else [f"{label}: {items[j].code} — {items[j].title}"]
            check(lines == expected, f"{item.code}: {label}")


def check_preparation(numbered, root):
    targets = catalog_targets(ROOT / "Documentation/MasterRoadmap.md")
    positions = inventory(root, targets)
    records, _, _ = register(ROOT / "Documentation/Episodes/Prerequisites.md", targets, positions)
    for episode in numbered:
        content = episode.notes.split("\nTeknik ön koşullar\n", 1)
        check(len(content) == 2, f"{episode.code}: preparation heading")
        block = content[1].split("\n\n", 1)[0].splitlines()
        for kind, label in (("learn", "Ön bilgi"), ("gate", "Bağımlı uygulamaya başlamadan doğrulanacak modüller")):
            keys = list(dict.fromkeys(key for rule in records[episode.code] if rule["kind"] == kind for key in rule["inputs"]))
            expected = [f"{label}: " + ", ".join(keys) + "."] if keys else []
            found = [line for line in block if line.startswith(label + ":")]
            check(expected == found, f"{episode.code}: stale {kind} prerequisites")
        conditional = [rule for rule in records[episode.code] if rule["kind"] == "if"]
        lines = [line for line in block if line.startswith("Koşula bağlı:")]
        check(len(conditional) == len(lines), f"{episode.code}: conditional checklist")
        for rule, line in zip(conditional, lines):
            _, marker, ids = line.partition(" İlgili dersler: ")
            keys = ids.removesuffix(".").split(", ") if marker else []
            check(keys == rule["inputs"], f"{episode.code}: conditional prerequisite IDs")


def verify(root, titles_file):
    playlists = sorted(p for p in root.iterdir() if p.is_dir())
    check(len(playlists) == 11 and playlists[-1].name == SUPPLEMENT, "Playlist inventory")
    aggregate = (root / "tum-videolar-youtube.txt").read_text()
    guide = (root / "kayit-rehberi.txt").read_text()
    all_items, numbered, extra, seen_covers = [], [], [], set()
    for i, playlist in enumerate(playlists):
        supplement = playlist.name == SUPPLEMENT
        if not supplement:
            check(playlist.name.startswith(f"{i:02}-"), f"{playlist}: playlist order")
        check(f"{playlist.name}/kayit-sirasi.txt" in guide, f"{playlist}: missing guide entry")
        check((playlist / "oynatma-listesi.txt").read_text().strip(), f"{playlist}: empty description")
        svg = ET.parse(playlist / "sablon.svg")
        ids = {node.get("id") for node in svg.iter()}
        check({"baslik", "numara", "kod"} <= ids, f"{playlist}: cover template")
        folders = sorted(p for p in playlist.iterdir() if p.is_dir())
        check(len(folders) == (20 if supplement else CORE_COUNTS[i]), f"{playlist}: lesson count")
        index = (playlist / "kayit-sirasi.txt").read_text()
        check(index.count("/anlatim-notlari.txt") == len(folders), f"{playlist}: recording index length")
        index_cursor = 0
        images = [playlist / "oynatma-listesi-kapagi.jpg"]
        for n, folder in enumerate(folders, 1):
            item = read_episode(folder, f"{n:03d}", supplement, aggregate)
            ordinal = f"CF {n:03d}" if supplement else f"{len(numbered)+1:03d}/516"
            line = f"{ordinal}  ·  Liste {item.number}  ·  {item.code}  ·  {item.title}"
            entry = f"{line}\n   {folder.name}/anlatim-notlari.txt"
            offset = index.find(entry, index_cursor)
            check(offset >= 0, f"{item.code}: missing or out-of-order recording index entry")
            index_cursor = offset + len(entry)
            (extra if supplement else numbered).append(item)
            all_items.append(item)
            images.append(folder / "thumbnail.jpg")
        for image in images:
            fingerprint = cover(image)
            check(fingerprint not in seen_covers, f"{image}: duplicate cover")
            seen_covers.add(fingerprint)
    check(aggregate.splitlines().count("YOUTUBE BAŞLIĞI") == len(all_items), "Stale aggregate entries")
    for key in ("code", "title", "hook"):
        duplicates = [s for s, count in Counter(getattr(e, key) for e in all_items).items() if count > 1]
        check(not duplicates, f"Duplicate {key}: {duplicates}")
    aggregate_paths = re.findall(r"^([a-z0-9-]+/[a-z0-9-]+)\n\nYOUTUBE BAŞLIĞI$", aggregate, re.M)
    expected_paths = [str(e.folder.relative_to(root)) for e in all_items]
    check(aggregate_paths == expected_paths, "Aggregate order or episode paths differ")
    check(aggregate.splitlines()[1:4] == [
        "Ana seri: 10 oynatma listesi • 516 video",
        "İsteğe bağlı C# Programlamaya Giriş: 1 oynatma listesi • 20 video",
        "Genel toplam: 11 oynatma listesi • 536 video",
    ], "Aggregate totals")
    check_preparation(numbered, root)
    check_route(numbered, False)
    check_route(extra, True)
    if titles_file:
        rows = re.findall(r"^([A-Z]+\d*-E\d{2})  (.+)$", titles_file.read_text(), re.M)
        check(rows == [(e.code, e.title) for e in all_items], "Separate title catalog differs")
    print(f"{len(numbered)} numbered + {len(extra)} optional episodes, {len(playlists)} playlists, "
          f"{len(seen_covers)} distinct decoded 4K covers. Titles, metadata, recording order and navigation verified.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("publication", type=Path)
    parser.add_argument("--titles", type=Path, help="Compare the separate title handout if supplied")
    args = parser.parse_args()
    try:
        verify(args.publication, args.titles)
    except (ValueError, OSError, ET.ParseError) as error:
        sys.exit(f"ERROR: {error}")
