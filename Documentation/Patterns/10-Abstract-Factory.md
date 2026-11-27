# 10 — Abstract Factory

**P10 historical demo.** This page describes the original implementation. The course target is to create compatible faction units in a 2.5D desktop RTS and prevent mixed-family parts. [Pattern catalog](../MasterRoadmap.md#subject-02) · [Module status](../ModuleStatus.md)

## Problem

A system may need to create multiple related product types that must belong to the same family.

For example, a combat-kit assembler may create:

- A unit
- A weapon
- An ability

Each role can exist in multiple themes:

- Fantasy
- Sci-Fi

The problem is not just creating one object.

The problem is keeping a whole set of related objects compatible.

A fantasy kit should not accidentally combine:

```text
Knight + Rail Rifle + Healing Circle
```

A sci-fi kit should not accidentally combine:

```text
Medic + Longbow + Barrier Field
```

The product family must vary together.

## Naive Solution

A caller might manually choose each product:

```text
if Fantasy
    create fantasy unit
    create fantasy weapon
    create fantasy ability
else if SciFi
    create sci-fi unit
    create sci-fi weapon
    create sci-fi ability
```

This scatters family-selection logic across the caller.

It also makes mixed-family mistakes easy when the caller chooses each product independently.

## Pattern Solution

Abstract Factory provides an interface for creating families of related products.

This module uses:

```text
ICombatKitFactory
├── CreateUnit(role)
├── CreateWeapon(role)
└── CreateAbility(role)
```

Concrete factories implement the family:

```text
FantasyCombatKitFactory
├── FantasyUnitProduct
├── FantasyWeaponProduct
└── FantasyAbilityProduct

SciFiCombatKitFactory
├── SciFiUnitProduct
├── SciFiWeaponProduct
└── SciFiAbilityProduct
```

The caller chooses a factory family once.

After that, the factory creates compatible products from that family.

## Demo

Run:

`Unity Design Patterns > Build Demos > 10 - Abstract Factory`

The builder creates:

`Assets/_Project/Demos/Scenes/P10_AbstractFactory/AbstractFactoryDemo.unity`

### Controls

- `1` — Assemble Frontline kit in both factories
- `2` — Assemble Ranged kit in both factories
- `3` — Assemble Support kit in both factories
- `C` — Clear active kits

### Behaviour

The scene contains two family stations:

- Fantasy Workshop
- Sci-Fi Lab

Pressing a role key asks both stations to assemble a kit for the same role.

Each station uses its own `ICombatKitFactory`.

The Fantasy Workshop creates fantasy units, fantasy weapons and fantasy abilities.

The Sci-Fi Lab creates sci-fi units, sci-fi weapons and sci-fi abilities.

Each assembled kit appears as three related objects:

```text
Unit + Weapon + Ability
```

A station cannot assemble another kit while its current kit is active.

This busy state is expected runtime behaviour and returns `false` without logging an error.

## Structure

Abstract product interfaces:

```text
IUnitProduct
IWeaponProduct
IAbilityProduct
```

Abstract factory interface:

```text
ICombatKitFactory
├── CreateUnit(role)
├── CreateWeapon(role)
└── CreateAbility(role)
```

Concrete factories:

```text
FantasyCombatKitFactory
└── creates Fantasy family products

SciFiCombatKitFactory
└── creates Sci-Fi family products
```

Assembler:

```text
CombatKitAssembler
└── asks one factory for Unit + Weapon + Ability
```

Compatibility boundary:

```text
CombatKitReceipt
└── rejects mixed theme or mixed role kits
```

Unity presentation:

```text
AbstractFactoryFamilyStation
├── [SerializeReference] ICombatKitFactory
├── assembly point
├── unit/weapon/ability materials
├── station light
└── active kit presenter

AbstractFactoryDemoControls
└── asks both family stations to assemble the selected role

AbstractFactoryKitPresenter
└── visualizes and expires the assembled family
```

## How It Works

### 1. The caller chooses a family factory

The caller does not independently choose concrete unit, weapon and ability classes.

It receives or stores one `ICombatKitFactory`.

### 2. The abstract factory creates related products

The shared interface exposes multiple creation operations:

```text
CreateUnit(role)
CreateWeapon(role)
CreateAbility(role)
```

Those operations are intentionally grouped together.

The grouping communicates that the products belong to one compatible family.

### 3. Concrete factories preserve family consistency

`FantasyCombatKitFactory` only creates fantasy products.

`SciFiCombatKitFactory` only creates sci-fi products.

The role can vary, but the family stays consistent.

### 4. The assembler depends on the abstract factory

`CombatKitAssembler` receives an `ICombatKitFactory`.

It does not need to know whether the factory is fantasy or sci-fi.

It asks the factory for the required product categories and receives a compatible kit.

### 5. The receipt validates compatibility

`CombatKitReceipt` checks that all products share:

- The same theme
- The same role

This is a defensive boundary for the demo.

`CombatKitAssembler` also verifies that the compatible product family matches
the concrete factory's declared theme.

A broken factory that mixes product families or mislabels its family fails fast.

### 6. Unity presentation remains separate

The pure C# factory products do not instantiate GameObjects.

`AbstractFactoryFamilyStation` turns a valid receipt into three primitive visuals.

This keeps the Abstract Factory logic testable without Unity scenes.

## Pure C# Logic

These types have no Unity dependency:

- `CombatKitTheme`
- `CombatKitRole`
- `UnitVisualStyle`
- `WeaponVisualStyle`
- `AbilityVisualStyle`
- `IUnitProduct`
- `IWeaponProduct`
- `IAbilityProduct`
- `ICombatKitFactory`
- `FantasyUnitProduct`
- `FantasyWeaponProduct`
- `FantasyAbilityProduct`
- `SciFiUnitProduct`
- `SciFiWeaponProduct`
- `SciFiAbilityProduct`
- `FantasyCombatKitFactory`
- `SciFiCombatKitFactory`
- `CombatKitReceipt`
- `CombatKitAssembler`

The factory-family compatibility is therefore tested in EditMode.

## Unity Feature Coverage

The demo uses:

- Runtime primitive creation and destruction
- `[SerializeReference]` for polymorphic factory storage
- Point `Light` feedback per family station
- `TextMesh` in-world labels and explanation
- Transform rotation and expiry presentation
- Input System
- IMGUI status HUD
- Built-in materials and primitives

No new package is required.

The Unity scene demonstrates the pattern visually, but the Abstract Factory relationship remains pure C#.

## Error Handling

### Product constructors

Product constructors reject unsupported `CombatKitRole` values.

### CombatKitAssembler

Rejects:

- Null factory
- Unsupported role
- Non-positive sequence
- Products that do not match the factory's declared theme

### CombatKitReceipt

Rejects:

- Non-positive sequence
- Empty factory name
- Null unit, weapon or ability
- Mixed product themes
- Mixed product roles

### AbstractFactoryKitPresenter

Rejects:

- Null receipt
- Non-positive or non-finite lifetime

### AbstractFactoryFamilyStation

Requires:

- A concrete `ICombatKitFactory`
- An assembly point
- A positive finite kit lifetime

Invalid configuration logs a contextual error and disables the station.

A busy station is expected runtime behaviour and returns `false`.

Materials and lights are optional presentation dependencies.

## Tests

### EditMode

Tests verify:

- Fantasy factory creates fantasy unit, weapon and ability products
- Sci-Fi factory creates sci-fi unit, weapon and ability products
- Fantasy assembler returns compatible fantasy kits for every role
- Sci-Fi assembler returns compatible sci-fi kits for every role
- Null factory rejection
- Invalid role rejection
- Invalid sequence rejection
- Mixed-theme receipt rejection
- Mixed-role receipt rejection
- Null-product receipt rejection
- Factory-declared theme mismatch rejection

### PlayMode

Tests verify:

- Fantasy station assembles a three-part visual kit
- Different factories assemble different product families
- Busy station returns `false`
- Kit lifetime completes and station becomes ready
- Missing factory logs an error and disables the station
- Missing assembly point logs an error and disables the station
- The saved demo scene loads with two configured family stations, controls and HUD
- The saved demo scene assembles both compatible product families without unexpected logs

## Abstract Factory vs Factory Method

### Factory Method — Module 09

Factory Method varies one product creation operation through subclass override:

```text
Creator.CreateEnemy()
```

It answers:

```text
Which concrete product does this creator create?
```

### Abstract Factory — Module 10

Abstract Factory groups multiple related creation operations behind one factory interface:

```text
Factory.CreateUnit()
Factory.CreateWeapon()
Factory.CreateAbility()
```

It answers:

```text
Which compatible product family should this system create?
```

## Abstract Factory vs Simple Factory

### Simple Factory — Module 08

Simple Factory centralizes product selection in one creation method:

```text
EnemyFactory.Create(type)
```

It is usually focused on one product category.

### Abstract Factory — Module 10

Abstract Factory creates multiple product categories that must vary together.

The caller chooses a family factory, then asks for several related products.

## When to Use

Abstract Factory is useful when:

- A system must create families of related objects.
- Products from different families should not be mixed.
- The caller should depend on abstract product interfaces.
- Family selection should happen once.
- Multiple concrete factories can provide different compatible product sets.

Common Unity examples include:

- Fantasy vs sci-fi unit sets
- UI themes with matching buttons, panels and icons
- Platform-specific input prompt families
- Biome-specific enemy, loot and environment props
- Weapon skin families with matching projectile and hit effects

## When Not to Use

Avoid Abstract Factory when:

- There is only one product type.
- Products do not need to vary together.
- A simple constructor or Simple Factory is clearer.
- Runtime data definitions are a better fit than many concrete classes.
- The factory interface becomes too broad and forces unused creation methods.

For one product whose creation varies by subclass, Factory Method is a better fit.

For one centralized category-to-product mapping, Simple Factory is often simpler.

## Related Patterns

- Simple Factory
- Factory Method
- Prototype
- Builder
- Object Pool
- Strategy
- Dependency Injection
- Theme/skin systems
