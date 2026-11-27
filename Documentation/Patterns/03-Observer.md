# 03 — Observer Pattern

**P03 historical demo.** This page describes the original implementation. The course target is to connect a health HUD in a 2D Android action demo and show that callbacks stop after the listener unsubscribes. [Pattern catalog](../MasterRoadmap.md#subject-01) · [Module status](../ModuleStatus.md)

## Problem

A subject often changes state while several unrelated systems need to react.

For example, when health changes:

- A renderer may change color.
- A health bar may resize.
- A HUD may display a new value.
- Audio or VFX may react.
- A game-over system may react when health reaches zero.

If the health class directly knows and calls every one of these systems, it becomes tightly coupled to presentation and gameplay details.

## Naive Solution

A tightly coupled health component might do this:

```text
TakeDamage()
├── Update health
├── Set renderer color
├── Resize health bar
├── Update HUD
├── Play sound
└── Check game over
```

This creates several problems:

- The subject knows too much about its consumers.
- Adding a new reaction requires modifying the subject.
- Removing UI can require changing health code.
- Reuse becomes harder.
- Tests for health rules become coupled to unrelated systems.

## Pattern Solution

The Observer pattern separates the subject from the objects that react to it.

The subject knows only the observer contract:

`IHealthObserver`

Observers subscribe to the subject.

When health changes, the subject sends a `HealthSnapshot` to every registered observer.

The subject does not know whether an observer represents color, UI, sound, analytics or another system.

## Demo

Run:

`Unity Design Patterns > Build Demos > 03 - Observer Pattern`

The builder creates:

`Assets/_Project/Demos/Scenes/P03_Observer/ObserverDemo.unity`

### Controls

- `Space` — Take 20 damage
- `H` — Heal 10
- `R` — Reset health to maximum

### Behaviour

The scene contains one health subject and three observers:

1. `HealthColorObserver`
2. `HealthBarObserver`
3. `ObserverDemoHud`

Pressing `Space` changes health.

The subject sends one notification and all three observers update independently.

## Structure

```text
ObservableHealth
├── Current
├── Maximum
├── Subscribe
├── Unsubscribe
└── NotifyObservers

          │ notifications
          ↓

IHealthObserver
├── HealthColorObserver
├── HealthBarObserver
└── ObserverDemoHud
```

Unity-facing structure:

```text
Health Subject
├── ObservableHealthComponent
└── HealthColorObserver

Health Bar Observer
└── HealthBarObserver

HUD Observer
└── ObserverDemoHud

Demo Controls
└── ObserverDemoControls
```

## How It Works

### 1. The subject owns state

`ObservableHealth` owns the health value and registration list.

It does not know about Unity renderers, GUI or scene objects.

### 2. Observers implement one contract

Observers implement:

`IHealthObserver.OnHealthChanged(HealthSnapshot snapshot)`

The subject can therefore notify every observer through the same abstraction.

### 3. Observers subscribe

`HealthObserverBehaviour` subscribes during `Start`.

The Unity wrapper immediately sends the current snapshot to a newly registered observer so its initial visual state is correct.

### 4. State changes trigger notification

When damage, healing or reset actually changes health:

1. The health value is updated.
2. A `HealthSnapshot` is created.
3. Every registered observer receives the snapshot.

Zero-value operations or operations that produce no state change do not generate unnecessary notifications.

### 5. Observers react independently

`HealthColorObserver` changes renderer color.

`HealthBarObserver` changes the width of the health bar.

`ObserverDemoHud` stores the latest snapshot and displays it.

None of these behaviours need to be added to `ObservableHealth`.

### 6. Observers unsubscribe

`HealthObserverBehaviour.OnDisable` unregisters the observer.

This prevents disabled or destroyed Unity listeners from remaining in the subject's subscription list.

## Pure C# Logic

The core Observer implementation is kept independent from Unity.

`ObservableHealth` owns the health state and the observer collection. It does not inherit from `MonoBehaviour` and does not depend on scene objects, GameObjects, or Unity lifecycle methods.

`IHealthObserver` defines the notification contract, while `HealthSnapshot` carries the state sent to subscribers.

This separation allows the core Observer behaviour to be tested with fast EditMode tests without creating a Unity scene.

`ObservableHealthComponent` acts as the Unity-facing bridge. Unity-specific observers such as `HealthColorObserver`, `HealthBarObserver`, and `ObserverDemoHud` subscribe to that component while the underlying health and notification logic remains plain C#.

## Error Handling

### ObservableHealth

Rejects:

- Maximum health less than or equal to zero
- Negative damage
- Negative healing
- Null observers

These are API contract violations and throw appropriate exceptions.

### Duplicate subscription

Subscribing the same observer twice is treated as an expected registration outcome.

`Subscribe` returns `false` and does not add a duplicate.

### Unknown unsubscribe

Unsubscribing an observer that is not registered returns `false`.

This is not exceptional.

### Unity configuration

An observer without an `ObservableHealthComponent` subject logs a contextual configuration error and disables itself.

An `ObservableHealthComponent` with invalid maximum health logs an error and disables itself.

## Tests

### EditMode

Tests verify:

- Valid construction
- Invalid maximum health
- Subscribe
- Null subscription
- Duplicate subscription
- Single observer notification
- Multiple observer notification
- Unsubscribe lifecycle
- Unknown unsubscribe
- Null unsubscribe
- Zero damage without notification
- Negative damage
- Overkill damage
- Healing
- Healing clamp
- Negative healing
- Reset notification

### PlayMode

Tests verify:

- Color observer reacts to damage
- Health bar observer reacts to damage
- Disabled observer unsubscribes
- Observer without subject logs an error and disables itself
- Invalid health configuration logs an error and disables itself
- Multiple observers subscribe to the same subject

## Synchronous Notification

This example uses synchronous notifications.

Observers run immediately during the subject's notification loop.

This keeps the Observer pattern explicit and easy to understand.

For systems that need deferred delivery, buffering or decoupling across time, the later Event Queue pattern is a better fit.

## When to Use

Observer is useful when:

- One object changes state.
- Multiple independent systems need to react.
- The subject should not know concrete listener types.
- Listeners may be added or removed without modifying the subject.

Common Unity examples include:

- Health changes
- Score changes
- Inventory changes
- UI updates
- Achievement notifications
- Gameplay state notifications

## When Not to Use

Avoid Observer when:

- There is only one direct dependency and an explicit method call is clearer.
- Event order must be extremely obvious and tightly controlled.
- A large event graph would make execution flow difficult to trace.
- The problem actually requires queued or asynchronous delivery.

Excessive event usage can make dependencies invisible and debugging difficult.

## Related Patterns

- Event Bus
- Mediator
- Event Queue
- Component
- State
