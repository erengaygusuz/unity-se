#!/usr/bin/env python3
"""Read-only revision-3 catalog/sequence/status consistency check (no Unity verification)."""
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
    rows = re.findall(r'^\| ('+ID+r') \| (.+)$', catalog, re.M)
    ids = [i for i,_ in rows]
    if '## Learning sequence' not in catalog:
        fail('Learning sequence heading not found'); return 1
    sequence = re.findall(r'^\d+\. ('+ID+r')\s+—', catalog.split('## Learning sequence',1)[1], re.M)
    ledger = re.findall(r'^\| ('+ID+r') \| ([A-Z_]+) \|', status, re.M)
    ok = True
    for label, values in [('Catalog',ids),('Sequence',sequence),('Ledger',[i for i,_ in ledger])]:
        dup = [i for i,n in Counter(values).items() if n>1]
        if len(values)!=214 or dup:
            ok = fail(f'{label}: expected 214 unique IDs, got {len(values)}; duplicates={dup}') and ok
        if set(values)!=set(ids):
            ok = fail(f'{label}: missing={sorted(set(ids)-set(values))}, extra={sorted(set(values)-set(ids))}') and ok
    allowed = {'PLANNED','IN_PROGRESS','REVIEW','VERIFIED','ACCEPTED','BLOCKED','REAUDIT'}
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
