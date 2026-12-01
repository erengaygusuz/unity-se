"""Check the technical prerequisite register; optionally resolve an ordered episode list."""
import argparse
from collections import defaultdict
from graphlib import CycleError, TopologicalSorter
import json
from pathlib import Path
import re
import sys

MODULE = r"(?:[A-Z]+[0-9]{2}|CF)"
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
        if len(cells) == 7 and re.fullmatch(MODULE, cells[0]):
            require(cells[0] not in targets, f"Duplicate catalog ID: {cells[0]}")
            targets[cells[0]] = cells[5]
    require(len(targets) == 214, f"Expected 214 technical topics, found {len(targets)}")
    return {"M00": "E", "CF": "E"} | targets | {"X01": "W", "X02": "D", "X03": "D", "X04": "M"}


def inventory(path, catalog):
    positions = {}
    for line in path.read_text(encoding="utf-8").splitlines():
        episode = line.strip()
        if not episode or episode.startswith("#"):
            continue
        require(re.fullmatch(EPISODE, episode), f"Invalid episode ID: {episode}")
        require(episode not in positions, f"Duplicate episode: {episode}")
        positions[episode] = len(positions) + 1
    modules = {module_id(episode) for episode in positions}
    require(modules == set(catalog), f"Catalog/episode mismatch: {sorted(modules ^ set(catalog))}")
    require(len(positions) == 536, f"Expected 536 lessons, found {len(positions)}")
    ordered = list(positions)
    require(ordered[:5] == [f"M00-E{i:02}" for i in range(1, 6)], "Preparation order differs")
    require(ordered[5:25] == [f"CF-E{i:02}" for i in range(1, 21)], "C# fundamentals order differs")
    require(list(dict.fromkeys(map(module_id, ordered))) == list(catalog), "Topic order differs from roadmap")
    rank = {topic: index for index, topic in enumerate(catalog)}
    require(ordered == sorted(ordered, key=lambda ep: (rank[module_id(ep)], ep)), "Lessons must be contiguous and sequential within each topic")
    for topic in catalog:
        actual = [ep for ep in ordered if module_id(ep) == topic]
        require(actual == [f"{topic}-E{i:02}" for i in range(1, len(actual)+1)], f"Lesson numbering differs for {topic}")
    require(all(module_id(ep) in {"X01", "X02", "X03", "X04"} for ep in ordered[-19:]), "Integration project order differs")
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


def check_register(path, catalog):
    """Validate selectors and row shape without inferring missing episode IDs or positions."""
    rows = []
    explicit = set()
    for line in path.read_text(encoding="utf-8").splitlines():
        if not line.startswith("|") or line.startswith(("| Targets", "|---")):
            continue
        fields = [part.strip() for part in line.strip("|").split("|")]
        require(len(fields) == 4, f"Invalid dependency row: {line}")
        targets, inputs, kind, reason = fields
        require(targets and inputs and kind in {"learn", "gate", "if"} and reason,
                f"Invalid dependency row: {line}")
        for token in (targets + " " + inputs).split():
            if re.fullmatch(EPISODE, token):
                require(module_id(token) in catalog, f"Unknown episode module: {token}")
                explicit.add(token)
        rows.append((targets, inputs, kind, reason))
    require(rows, "No dependency rows found")
    for targets, inputs, kind, reason in rows:
        for token in targets.split():
            expand(token, catalog, explicit)
        if inputs != "-":
            resolved = [key for token in inputs.split() for key in expand(token, catalog, explicit)]
            require(len(resolved) == len(set(resolved)), f"Duplicate input selectors: {inputs}")
    return len(rows), len(explicit)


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
    parser.add_argument("episode_list", type=Path, nargs="?", help="Ordered course lesson IDs, one per line")
    parser.add_argument("--episode", help="Show the preparation for one episode")
    parser.add_argument("--json", action="store_true", help="Print records keyed by episode ID")
    parser.add_argument("--roadmap", type=Path, default=ROOT / "Documentation/MasterRoadmap.md")
    parser.add_argument("--register", type=Path, default=ROOT / "Documentation/Episodes/Prerequisites.md")
    args = parser.parse_args()
    catalog = catalog_targets(args.roadmap)
    if args.episode_list is None:
        require(not args.episode and not args.json, "--episode and --json require an ordered episode list")
        rows, explicit = check_register(args.register, catalog)
        print(f"{rows} dependency rows; {explicit} explicit episode IDs; catalog selectors valid.")
        print("Register structure only: full episode order and cycle checks require an ordered episode list.")
        return
    positions = inventory(args.episode_list, catalog)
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
        print(f"{len(positions)} episodes, {len(catalog) - 6} technical topics, all unconditional references checked.")
        for target, source in sorted(set(forward_preparation)):
            print(f"Prepare {source} before {target}; the prerequisite is later in the supplied learning order.")
        print(f"{len(set(forward_preparation))} unconditional later-checkpoint references.")
        print(f"{len(set(future))} conditional later-checkpoint references. Evaluate applicability in the brief.")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError) as error:
        sys.exit(str(error))
