#!/usr/bin/env python3
"""Read-only course order and progress consistency check (no Unity verification)."""
from pathlib import Path
from collections import Counter
import re
import sys

ROOT = Path(__file__).resolve().parents[2]
ID = r'[A-Z]+\d{2}'

def fail(msg):
    print('ERROR:', msg)
    return False

def main():
    paths = [ROOT/'Documentation'/name for name in ('MasterRoadmap.md','ModuleStatus.md','DeliveryPlan.md','EngineeringStandards.md','PlatformDemoStandards.md')]
    paths.append(ROOT/'PROJECT_RULES.md')
    missing = [str(p.relative_to(ROOT)) for p in paths if not p.is_file()]
    if missing:
        fail('Missing governing docs: '+', '.join(missing)); return 1
    catalog, status = (p.read_text(encoding='utf-8') for p in paths[:2])
    rows = [line.strip("|").split("|") for line in catalog.splitlines() if line.startswith("|")]
    ids = [row[0].strip() for row in rows if len(row) == 7 and re.fullmatch(ID, row[0].strip())]
    sequence = ids
    ledger = re.findall(r'^\| ('+ID+r') \| ([A-Z_]+) \|', status, re.M)
    ok = True
    if len(ids) != 214 or len(set(ids)) != 214:
        ok = fail('Expected 214 unique technical topic IDs') and ok
    if [i for i,_ in ledger] != ids:
        ok = fail('Progress rows must match the roadmap topic order') and ok
    expected_counts = [5,20,49,37,51,63,88,69,104,31,19]
    expected_sections = []
    start = 1
    for index, count in enumerate(expected_counts, 1):
        expected_sections.append((f'{index:02d}', str(count), str(start), str(start + count - 1)))
        start += count
    pattern = r'^\| (\d{2}) \| \[[^\n]+?\]\([^\n]+?\) \| (\d+) \| (\d+)–(\d+) \| {'PLANNED','IN_PROGRESS','REVIEW','VERIFIED','ACCEPTED','BLOCKED'}
    if any(s not in allowed for _,s in ledger): ok=fail('Unknown ledger state') and ok
    pos={i:n for n,i in enumerate(sequence)}
    # Explicit high-value subset, not a full dependency solver; manually inspect DeliveryPlan.
    edges = [('DS01','S01'),('DS03','G02'),('DS04','G01'),('DS12','G01'),('DS06','G03'),('DS11','G08'),('AD09','DS13'),('AD04','AD03'),('ENG05','P32'),('ENG05','T03'),('CS04','T06'),('CS08','T07'),('CS09','PERF03'),('T03','A01'),('T06','A02'),('T12','A02'),('T04','A03'),('T08','A04'),('T09','A05'),('T15','A07'),('T21','A10'),('GP01','GP02'),('GP01','GP03'),('GP01','GP04'),('QA06','QA07'),('PERF01','CAP01'),('T15','LIVE01'),('LIVE01','LIVE02'),('LIVE02','LIVE03'),('LIVE03','LIVE04'),('LIVE06','LIVE07'),('LIVE04','CAP02'),('T16','T17'),('T17','T18'),('T18','A06'),('T19','A06')]
    for a,b in edges:
        if a not in pos or b not in pos or pos[a]>=pos[b]: ok=fail(f'Prerequisite order: {a} before {b}') and ok
    print('Status counts:', dict(Counter(s for _,s in ledger)))
    print('Structural course check:', 'PASS' if ok else 'FAIL')
    print('Does not prove all prerequisite edges, implementation, compilation, tests or platform compatibility.')
    return 0 if ok else 1

if __name__=='__main__': sys.exit(main())

    for path in [paths[0], ROOT/'README.md']:
        sections = re.findall(pattern, path.read_text(encoding='utf-8'), re.M)
        if sections != expected_sections:
            ok = fail(f'{path.name}: course sections or lesson ranges differ') and ok
    for n, count in enumerate([19,18,25,30,35,29,47,11], 3):
        block = catalog.split(f'<a id="section-{n:02d}"></a>',1)[1].split(f'<a id="section-{n+1:02d}"></a>',1)[0]
        if len(re.findall(r'^\| '+ID+r' \|', block, re.M)) != count:
            ok = fail(f'Section {n:02d}: technical topic count differs') and ok
    allowed = {'PLANNED','IN_PROGRESS','REVIEW','VERIFIED','ACCEPTED','BLOCKED'}
    if any(s not in allowed for _,s in ledger): ok=fail('Unknown ledger state') and ok
    pos={i:n for n,i in enumerate(sequence)}
    # Explicit high-value subset, not a full dependency solver; manually inspect DeliveryPlan.
    edges = [('DS01','S01'),('DS03','G02'),('DS04','G01'),('DS12','G01'),('DS06','G03'),('DS11','G08'),('AD09','DS13'),('AD04','AD03'),('ENG05','P32'),('ENG05','T03'),('CS04','T06'),('CS08','T07'),('CS09','PERF03'),('T03','A01'),('T06','A02'),('T12','A02'),('T04','A03'),('T08','A04'),('T09','A05'),('T15','A07'),('T21','A10'),('GP01','GP02'),('GP01','GP03'),('GP01','GP04'),('QA06','QA07'),('PERF01','CAP01'),('T15','LIVE01'),('LIVE01','LIVE02'),('LIVE02','LIVE03'),('LIVE03','LIVE04'),('LIVE06','LIVE07'),('LIVE04','CAP02'),('T16','T17'),('T17','T18'),('T18','A06'),('T19','A06')]
    for a,b in edges:
        if a not in pos or b not in pos or pos[a]>=pos[b]: ok=fail(f'Prerequisite order: {a} before {b}') and ok
    print('Status counts:', dict(Counter(s for _,s in ledger)))
    print('Structural catalog check:', 'PASS' if ok else 'FAIL')
    print('Does not prove all prerequisite edges, implementation, compilation, tests or platform compatibility.')
    return 0 if ok else 1

if __name__=='__main__': sys.exit(main())
