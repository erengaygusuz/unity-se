"""Resolve the technical preparation for each stable video, independently of release order."""
import argparse
from collections import defaultdict
from graphlib import CycleError, TopologicalSorter
import json
from pathlib import Path
import re
import sys

MODULE = r"[A-Z]+[0-9]{2}"
EPISODE = MODULE + r"-E[0-9]{2}"
ROOT = Path(__file__).resolve().parents[2]


def require(condition, message):
    if not condition:
        raise ValueError(message)


def module_id(episode):
    return episode.partition("-")[0]


def catalog_targets(roadmap):
    targets = {}
    for line in roadmap.read_text(encoding="utf-8").splitlines():
        cells = [part.strip() for part in line.strip("|").split("|")]
        if len(cells) == 8 and re.fullmatch(MODULE, cells[0]):
            require(cells[0] not in targets, f"Duplicate catalog ID: {cells[0]}")
            targets[cells[0]] = cells[5]
    require(len(targets) == 214, f"Expected 214 core modules, found {len(targets)}")
    return targets | {"M00": "E", "X01": "W", "X02": "D", "X03": "D", "X04": "M"}


def inventory(root, catalog):
    positions = {}
    for path in sorted(root.glob("*/*/youtube.txt")):
        if not re.match(r"^0[0-9]-", path.parents[1].name):
            continue
        lines = path.read_text(encoding="utf-8").splitlines()
        require(lines.count("DERS KODU") == 1, f"Missing/duplicate ID label in {path}")
        offset = lines.index("DERS KODU") + 1
        require(offset < len(lines), f"Missing ID in {path}")
        episode = lines[offset].strip()
        require(re.fullmatch(EPISODE, episode), f"Invalid episode ID in {path}: {episode}")
        require(episode not in positions, f"Duplicate episode: {episode}")
        positions[episode] = len(positions) + 1
    modules = {module_id(episode) for episode in positions}
    require(modules == set(catalog), f"Catalog/publishing mismatch: {sorted(modules ^ set(catalog))}")
    return positions


def expand(selector, catalog, positions):
    groups = {"@android": "M", "@ios": "I", "@web": "W"}
    if selector in groups:
        return [key for key in catalog if catalog[key] == groups[selector]]
    if selector == "@libraries":
        return [key for key in catalog if re.fullmatch(r"(T|A)\d{2}", key)]
    if selector in catalog or selector in positions:
        return [selector]
    parts = re.fullmatch(r"([A-Z]+)(\d{2})-([A-Z]+)(\d{2})", selector)
    if parts:
        family, start, end_family, end = parts.groups()
        require(family == end_family and start <= end, f"Invalid range: {selector}")
        keys = [f"{family}{number:02}" for number in range(int(start), int(end) + 1)]
        require(all(key in catalog for key in keys), f"Unknown module in {selector}")
        return keys
    raise ValueError(f"Unknown selector or referenced episode: {selector}")


def register(path, catalog, positions):
    lessons = defaultdict(list)
    for ep in positions:
        lessons[module_id(ep)].append(ep)
    output = {ep: [] for ep in positions}
    for line in path.read_text(encoding="utf-8").splitlines():
        if not line.startswith("|") or line.startswith(("| Targets", "|---")):
            continue
        fields = [part.strip() for part in line.strip("|").split("|")]
        require(len(fields) == 4, f"Invalid dependency row: {line}")
        targets, inputs, kind, reason = fields
        require(targets and inputs, f"Empty target or input selector: {line}")
        require(kind in {"learn", "gate", "if"} and reason, f"Invalid dependency kind or reason: {line}")
        input_ids = [] if inputs == "-" else [
            key for token in inputs.split() for key in expand(token, catalog, positions)
        ]
        require(inputs == "-" or len(set(input_ids)) == len(input_ids), f"Duplicate inputs: {line}")
        for target_token in targets.split():
            for target in expand(target_token, catalog, positions):
                for ep in lessons.get(target, [target]):
                    # A course can introduce an Android or NuGet prerequisite while using the same technology.
                    specific = [key for key in input_ids if key != module_id(ep) and key != ep]
                    if len(specific) != len(input_ids) and kind != "if" and not target_token.startswith("@"):
                        raise ValueError(f"Self dependency: {line}")
                    if not specific and input_ids and target_token.startswith("@"):
                        continue
                    output[ep].append({"kind": kind, "inputs": specific, "reason": reason})
    edges = {}
    future = []
    forward_preparation = []
    for ep, rules in output.items():
        require(any(r["kind"] != "if" for r in rules), f"No preparation reviewed for {ep}")
        edges[ep] = set()
        for rule in rules:
            for key in rule["inputs"]:
                source_eps = lessons.get(key, [key])
                if rule["kind"] != "if":
                    edges[ep].update(source_eps)
                    if max(positions[src] for src in source_eps) > positions[ep]:
                        forward_preparation.append((ep, key))
                elif max(positions[src] for src in source_eps) > positions[ep]:
                    future.append((ep, key))
    try:
        tuple(TopologicalSorter(edges).static_order())
    except CycleError as exc:
        raise ValueError(f"Cyclic technical prerequisites: {exc}") from exc
    return output, forward_preparation, future


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("publishing_root", type=Path)
    parser.add_argument("--episode", help="Show the preparation for one episode")
    parser.add_argument("--json", action="store_true", help="Print records keyed by episode ID")
    parser.add_argument("--roadmap", type=Path, default=ROOT / "Documentation/MasterRoadmap.md")
    parser.add_argument("--register", type=Path, default=ROOT / "Documentation/Episodes/Prerequisites.md")
    args = parser.parse_args()
    catalog = catalog_targets(args.roadmap)
    positions = inventory(args.publishing_root, catalog)
    result, forward_preparation, future = register(args.register, catalog, positions)
    if args.episode:
        require(args.episode in result, f"Unknown episode: {args.episode}")
        result = {args.episode: result[args.episode]}
    if args.json:
        print(json.dumps(result, ensure_ascii=False, indent=2))
    elif args.episode:
        print(args.episode)
        for rule in result[args.episode]:
            print(f'{rule["kind"]:5} {", ".join(rule["inputs"]) or "—"}  {rule["reason"]}')
    else:
        print(f"{len(positions)} episodes, {len(catalog) - 5} core modules, all unconditional references checked.")
        for target, source in sorted(set(forward_preparation)):
            print(f"Prepare {source} before {target}; the prerequisite is later in publication order.")
        print(f"{len(set(forward_preparation))} unconditional later-checkpoint references.")
        print(f"{len(set(future))} conditional later-checkpoint references. Evaluate applicability in the brief.")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError) as error:
        sys.exit(str(error))
