# Pattern Index — Historical Baseline

This document preserves the original pattern checklist and demo concepts. For revision-3 acceptance, prerequisites, platform and demo redesign use [Module Status](ModuleStatus.md) and [Master Roadmap](MasterRoadmap.md). P01–P13 historical checkmarks require REAUDIT; existing modules may be rebuilt. P14–P41 are not accepted. This historical index is not the current completion ledger.

A pattern is marked complete only after it satisfies the Definition of Done in `PROJECT_RULES.md`.

The roadmap intentionally mixes classical GoF patterns, game-programming patterns, architectural patterns, and practical Unity/game-development idioms. In particular, `08 — Simple Factory` is included as a useful creational idiom and is intentionally separate from the GoF `Factory Method` and `Abstract Factory` patterns.

## Phase 1 — Fundamentals

- [x] 01 — Component
- [x] 02 — Singleton
- [x] 03 — Observer
- [x] 04 — Event Bus
- [x] 05 — State
- [x] 06 — Strategy
- [x] 07 — Command

## Phase 2 — Object Creation

- [x] 08 — Simple Factory
- [x] 09 — Factory Method
- [x] 10 — Abstract Factory
- [x] 11 — Prototype
- [x] 12 — Builder
- [x] 13 — Object Pool

## Phase 3 — Structural Patterns

- [ ] 14 — Flyweight
- [ ] 15 — Type Object
- [ ] 16 — Decorator
- [ ] 17 — Adapter
- [ ] 18 — Facade
- [ ] 19 — Proxy
- [ ] 20 — Bridge
- [ ] 21 — Composite

## Phase 4 — Behavioral Patterns

- [ ] 22 — Chain of Responsibility
- [ ] 23 — Mediator
- [ ] 24 — Memento
- [ ] 25 — Iterator
- [ ] 26 — Interpreter
- [ ] 27 — Visitor
- [ ] 28 — Template Method

## Phase 5 — Game Programming and Architecture

- [ ] 29 — Subclass Sandbox
- [ ] 30 — Event Queue
- [ ] 31 — Service Locator
- [ ] 32 — Dependency Injection
- [ ] 33 — MVC
- [ ] 34 — MVP
- [ ] 35 — Dirty Flag
- [ ] 36 — Spatial Partition
- [ ] 37 — Data Locality
- [ ] 38 — Update Method
- [ ] 39 — Game Loop
- [ ] 40 — Double Buffer
- [ ] 41 — Bytecode

## Planned Demo Summary

| # | Pattern | Primary Demo |
|---|---|---|
| 01 | Component | Actor split into movement, health and visual components |
| 02 | Singleton | Global game clock |
| 03 | Observer | Health changes notify independent listeners |
| 04 | Event Bus | Independent systems react to game events |
| 05 | State | Enemy Idle, Patrol, Chase and Attack states |
| 06 | Strategy | Runtime-switchable firing algorithms |
| 07 | Command | Move commands with Undo and Replay |
| 08 | Simple Factory | Primitive enemy creation from one centralized creation API |
| 09 | Factory Method | Specialized primitive spawners |
| 10 | Abstract Factory | Consistent families of primitive objects |
| 11 | Prototype | Clone configured objects |
| 12 | Builder | Construct a robot from primitive parts |
| 13 | Object Pool | Reusable projectile objects |
| 14 | Flyweight | Shared configuration across many objects |
| 15 | Type Object | Data-driven entity types |
| 16 | Decorator | Stackable projectile behaviours |
| 17 | Adapter | Incompatible movement APIs behind one interface |
| 18 | Facade | One battle-start API coordinates multiple systems |
| 19 | Proxy | Controlled access to another object |
| 20 | Bridge | Weapon abstraction separated from firing implementation |
| 21 | Composite | Soldiers and squads share a common operation |
| 22 | Chain of Responsibility | Shield, armor and health damage processing |
| 23 | Mediator | UI controls communicate through a mediator |
| 24 | Memento | Save and restore primitive transforms |
| 25 | Iterator | Custom traversal of entity collections |
| 26 | Interpreter | MOVE, TURN and FIRE command language |
| 27 | Visitor | Operations across multiple unit types |
| 28 | Template Method | Shared AI algorithm skeleton |
| 29 | Subclass Sandbox | Abilities built from protected base operations |
| 30 | Event Queue | Sequential event processing |
| 31 | Service Locator | Services resolved through a registry |
| 32 | Dependency Injection | Controller receives dependencies externally |
| 33 | MVC | Simple health Model, View and Controller |
| 34 | MVP | Simple health Model, View and Presenter |
| 35 | Dirty Flag | Recalculate expensive data only after changes |
| 36 | Spatial Partition | Brute-force versus grid neighbour search |
| 37 | Data Locality | Object-oriented versus contiguous-data simulation |
| 38 | Update Method | Per-object versus centralized ticking |
| 39 | Game Loop | Custom fixed-step simulation |
| 40 | Double Buffer | Conway's Game of Life |
| 41 | Bytecode | Small virtual machine controlling a robot |

## Module Completion Checklist

Each pattern must satisfy:

- [ ] Pattern implementation
- [ ] Built-in Unity visual demo
- [ ] Problem explanation
- [ ] Naive approach where useful
- [ ] Pattern-based solution
- [ ] Input and configuration validation
- [ ] Appropriate error handling
- [ ] EditMode tests
- [ ] PlayMode tests when applicable
- [ ] All tests green
- [ ] No unexpected Console errors
- [ ] No unexpected Console warnings
- [ ] Documentation complete
- [ ] Demo controls documented
- [ ] Review complete
- [ ] Commit and push performed by repository owner
