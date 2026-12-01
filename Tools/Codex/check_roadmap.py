#!/usr/bin/env python3
"""Check the course outline, ordered topics, progress and selected prerequisites."""
from collections import Counter
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[2]
ID = r'[A-Z]+\d{2}'
COUNTS = [5, 20, 49, 37, 51, 63, 88, 69, 104, 31, 19]


def main():
    errors = []
    docs = ROOT / 'Documentation'
    required = ['MasterRoadmap.md', 'Progress.md', 'DeliveryPlan.md',
                'EngineeringStandards.md', 'PlatformDemoStandards.md']
    for path in [docs / name for name in required] + [ROOT / 'README.md', ROOT / 'PROJECT_RULES.md']:
        if not path.is_file():
            errors.append(f'Missing file: {path.name}')
    if errors:
        print('\n'.join(errors))
        return 1

    roadmap = (docs / 'MasterRoadmap.md').read_text(encoding='utf-8')
    progress = (docs / 'Progress.md').read_text(encoding='utf-8')
    rows = [line.strip('|').split('|') for line in roadmap.splitlines() if line.startswith('|')]
    ids = [row[0].strip() for row in rows if len(row) == 7 and re.fullmatch(ID, row[0].strip())]
    ledger = re.findall(r'^\| (' + ID + r') \| ([A-Z_]+) \|', progress, re.M)
    if len(ids) != 214 or len(set(ids)) != 214:
        errors.append('Expected 214 unique technical topics')
    if [key for key, _ in ledger] != ids:
        errors.append('Technical progress rows differ from roadmap order')
    allowed = {'PLANNED', 'IN_PROGRESS', 'REVIEW', 'VERIFIED', 'ACCEPTED', 'BLOCKED'}
    if any(state not in allowed for _, state in ledger):
        errors.append('Unknown progress state')

    expected = []
    start = 1
    for section, count in enumerate(COUNTS, 1):
        expected.append((f'{section:02d}', str(count), str(start), str(start + count - 1)))
        start += count
    pattern = r'^\| (\d{2}) \| \[[^\n]+?\]\([^\n]+?\) \| (\d+) \| (\d+)–(\d+) \|$'
    for name, content in [('README.md', (ROOT / 'README.md').read_text(encoding='utf-8')),
                          ('MasterRoadmap.md', roadmap)]:
        if re.findall(pattern, content, re.M) != expected:
            errors.append(f'{name}: section counts or lesson ranges differ')

    for section, count in enumerate([19, 18, 25, 30, 35, 29, 47, 11], 3):
        anchor = f'<a id="section-{section:02d}"></a>'
        next_anchor = f'<a id="section-{section + 1:02d}"></a>'
        if anchor not in roadmap or next_anchor not in roadmap:
            errors.append(f'Section {section:02d}: missing anchor')
            continue
        block = roadmap.split(anchor, 1)[1].split(next_anchor, 1)[0]
        if len(re.findall(r'^\| ' + ID + r' \|', block, re.M)) != count:
            errors.append(f'Section {section:02d}: topic count differs')

    pos = {key: index for index, key in enumerate(ids)}
    edges = [('DS01','S01'),('DS03','G02'),('DS04','G01'),('DS12','G01'),('DS06','G03'),('DS11','G08'),('AD09','DS13'),('AD04','AD03'),('ENG05','P32'),('ENG05','T03'),('CS04','T06'),('CS08','T07'),('CS09','PERF03'),('T03','A01'),('T06','A02'),('T12','A02'),('T04','A03'),('T08','A04'),('T09','A05'),('T15','A07'),('T21','A10'),('GP01','GP02'),('GP01','GP03'),('GP01','GP04'),('QA06','QA07'),('PERF01','CAP01'),('T15','LIVE01'),('LIVE01','LIVE02'),('LIVE02','LIVE03'),('LIVE03','LIVE04'),('LIVE06','LIVE07'),('LIVE04','CAP02'),('T16','T17'),('T17','T18'),('T18','A06'),('T19','A06')]
    for before, after in edges:
        if before not in pos or after not in pos or pos[before] >= pos[after]:
            errors.append(f'Prerequisite order: {before} before {after}')
    for error in errors:
        print('ERROR:', error)
    print('Course:', len(COUNTS), 'sections,', sum(COUNTS), 'planned lessons')
    print('Technical topic status:', dict(Counter(state for _, state in ledger)))
    print('Structural course check:', 'FAIL' if errors else 'PASS')
    print('Does not verify individual lesson inventory, Unity compilation, tests or platforms.')
    return int(bool(errors))


if __name__ == '__main__':
    sys.exit(main())
