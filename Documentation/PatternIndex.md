# Historical pattern index

The original Unity Design Patterns project grouped 41 patterns into five phases. The first thirteen rows link to the checked-in demo guides. Their descriptions record the original scenes and controls. P14–P41 preserve ideas from the original plan.

For the current series, look up the ID in the catalog to find the scenario, primary target and acceptance evidence. For example, the original P06 demonstrates firing algorithms, while the planned P06 lesson changes how a turret selects a target. Follow the learning sequence for teaching order and the module ledger for review and acceptance decisions. [Module catalog](MasterRoadmap.md#catalog) · [Level 3 learning sequence](MasterRoadmap.md#learn-level-3) · [Module status](ModuleStatus.md)

The original collection covered classical GoF patterns, game programming patterns and practical Unity idioms. P08 Simple Factory centralizes creation, P09 Factory Method delegates creation to a specialized creator, and P10 Abstract Factory supplies families of compatible products.

## Fundamentals

| ID | Pattern | Original demo concept |
|---|---|---|
| P01 | [Component](Patterns/01-Component.md) | Actor split into movement, health and visual components |
| P02 | [Singleton](Patterns/02-Singleton.md) | Global game clock |
| P03 | [Observer](Patterns/03-Observer.md) | Health changes notify independent listeners |
| P04 | [Event Bus](Patterns/04-Event-Bus.md) | Independent systems react to game events |
| P05 | [State](Patterns/05-State.md) | Enemy Idle, Patrol, Chase and Attack states |
| P06 | [Strategy](Patterns/06-Strategy.md) | Runtime-switchable firing algorithms |
| P07 | [Command](Patterns/07-Command.md) | Move commands with Undo and Replay |

## Object creation

| ID | Pattern | Original demo concept |
|---|---|---|
| P08 | [Simple Factory](Patterns/08-Simple-Factory.md) | Primitive enemy creation from one centralized creation API |
| P09 | [Factory Method](Patterns/09-Factory-Method.md) | Specialized primitive spawners |
| P10 | [Abstract Factory](Patterns/10-Abstract-Factory.md) | Consistent families of primitive objects |
| P11 | [Prototype](Patterns/11-Prototype.md) | Clone configured objects |
| P12 | [Builder](Patterns/12-Builder.md) | Construct a robot from primitive parts |
| P13 | [Object Pool](Patterns/13-Object-Pool.md) | Reusable projectile objects |

## Structural patterns

| ID | Pattern | Original demo concept |
|---|---|---|
| P14 | Flyweight | Shared configuration across many objects |
| P15 | Type Object | Data-driven entity types |
| P16 | Decorator | Stackable projectile behaviours |
| P17 | Adapter | Incompatible movement APIs behind one interface |
| P18 | Facade | One battle-start API coordinates multiple systems |
| P19 | Proxy | Controlled access to another object |
| P20 | Bridge | Weapon abstraction separated from firing implementation |
| P21 | Composite | Soldiers and squads share a common operation |

## Behavioral patterns

| ID | Pattern | Original demo concept |
|---|---|---|
| P22 | Chain of Responsibility | Shield, armor and health damage processing |
| P23 | Mediator | UI controls communicate through a mediator |
| P24 | Memento | Save and restore primitive transforms |
| P25 | Iterator | Custom traversal of entity collections |
| P26 | Interpreter | MOVE, TURN and FIRE command language |
| P27 | Visitor | Operations across multiple unit types |
| P28 | Template Method | Shared AI algorithm skeleton |

## Game programming and architecture

| ID | Pattern | Original demo concept |
|---|---|---|
| P29 | Subclass Sandbox | Abilities built from protected base operations |
| P30 | Event Queue | Sequential event processing |
| P31 | Service Locator | Services resolved through a registry |
| P32 | Dependency Injection | Controller receives dependencies externally |
| P33 | MVC | Simple health Model, View and Controller |
| P34 | MVP | Simple health Model, View and Presenter |
| P35 | Dirty Flag | Recalculate expensive data only after changes |
| P36 | Spatial Partition | Brute-force versus grid neighbour search |
| P37 | Data Locality | Object-oriented versus contiguous-data simulation |
| P38 | Update Method | Per-object versus centralized ticking |
| P39 | Game Loop | Custom fixed-step simulation |
| P40 | Double Buffer | Conway's Game of Life |
| P41 | Bytecode | Small virtual machine controlling a robot |
