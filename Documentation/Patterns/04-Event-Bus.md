# 04 — Event Bus Pattern

**P04 historical demo.** This page describes the original implementation. The course target is to use independent publishers and listeners for quest and achievement events in a 2.5D desktop RPG. [Pattern catalog](../MasterRoadmap.md#subject-01) · [Module status](../ModuleStatus.md)

## Problem

Large gameplay systems often contain publishers and listeners that should not know each other directly.

For example, an enemy defeat may need to affect:

- Score
- Achievements
- UI
- Audio
- Analytics
- Quests

A player-damaged event may need a completely different set of systems.

If every publisher stores references to every possible listener, dependencies spread across the project and each new reaction requires modifying the publisher.

## Naive Solution

A tightly coupled enemy component might do this:

```text
Enemy.Die()
├── scoreManager.AddScore(10)
├── achievementSystem.RecordKill()
├── hud.ShowKillMessage()
├── audioSystem.PlayKillSound()
└── questSystem.RecordEnemyDefeated()
```

This creates several problems:

- The publisher knows unrelated systems.
- Adding a listener requires editing publisher code.
- Removing a system can break publishers.
- Publishers become hard to reuse.
- Tests require unnecessary dependencies.

## Pattern Solution

The Event Bus introduces a central message dispatcher.

Publishers send strongly typed event data to the bus.

Subscribers register handlers for event types they care about.

The publisher does not know which listeners exist, and listeners do not need references to publishers.

This demo uses a non-static `GameEventBus` owned by an explicit `EventBusHub` MonoBehaviour so the example does not depend on global state or the Singleton pattern.

## Demo

Run:

`Unity Design Patterns > Build Demos > 04 - Event Bus Pattern`

The builder creates:

`Assets/_Project/Demos/Scenes/P04_EventBus/EventBusDemo.unity`

### Controls

- `Space` — Publish `EnemyDefeatedEvent` worth 10 points
- `D` — Publish `PlayerDamagedEvent` with 25 damage
- `R` — Publish `DemoResetEvent`

### Behaviour

`EnemyDefeatedEvent` is received by the score listener and HUD.

The score cube grows without the publisher knowing that a score visual exists.

`PlayerDamagedEvent` is received by the damage listener and HUD.

The damage sphere changes color and scale without the publisher knowing about the renderer.

`DemoResetEvent` resets every interested subscriber through the same bus.

## Structure

```text
EventBusDemoControls
        │
        │ Publish<TEvent>
        ▼
    GameEventBus
     /    |     \
    /     |      \
   ▼      ▼       ▼
Score   Damage    HUD
Listener Listener Listener
```

Core event types:

```text
EnemyDefeatedEvent
PlayerDamagedEvent
DemoResetEvent
```

Unity-facing bridge:

```text
Event Bus Hub
└── EventBusHub
    └── GameEventBus
```

## How It Works

### 1. Subscribers register by event type

`GameEventBus.Subscribe<TEvent>` stores an `Action<TEvent>` under the event's type.

A handler only receives events of the type it registered for.

### 2. Publishers send event data

Publishers call:

```text
bus.Publish(eventData)
```

They do not call score, HUD, damage visuals or other subscribers directly.

### 3. The bus dispatches synchronously

The bus finds the handlers registered for the exact event type and invokes them immediately.

`Publish` returns the number of handlers that received the event.

No subscribers is an expected runtime state and returns `0`.

### 4. Dispatch uses a stable snapshot

Before invoking handlers, the bus copies the current handler list.

This allows a handler to unsubscribe itself during dispatch without corrupting iteration.

The change affects future publications, not the publication already in progress.

### 5. Unity listeners manage lifecycle subscriptions

Unity listeners subscribe after configuration is available and unsubscribe when disabled.

This avoids retaining disabled scene behaviours in the bus.

### 6. Different events remain isolated

An `EnemyDefeatedEvent` does not notify `PlayerDamagedEvent` subscribers.

The central bus carries many event types while each listener remains focused on only the messages it needs.

## Pure C# Logic

`GameEventBus`, `EnemyDefeatedEvent`, `PlayerDamagedEvent`, and `DemoResetEvent` are plain C#.

The core bus does not inherit from `MonoBehaviour` and does not depend on GameObjects, scenes, Unity lifecycle methods, input or rendering.

`EventBusHub` is a small Unity bridge that owns one bus instance for the demo scene.

This keeps the pattern logic fast to test in EditMode while Unity-specific presentation remains in separate MonoBehaviour classes.

## Error Handling

### Null handlers

Subscribing or unsubscribing a null handler violates the API contract and throws `ArgumentNullException`.

### Null reference events

Publishing a null reference event throws `ArgumentNullException`.

### Invalid event data

`EnemyDefeatedEvent` requires positive points.

`PlayerDamagedEvent` requires a positive damage amount.

Invalid values throw `ArgumentOutOfRangeException` at construction time.

### Duplicate subscription

Registering the same handler twice is an expected registration outcome.

`Subscribe` returns `false` and does not add a duplicate.

### Unknown unsubscribe

Removing a handler that is not registered returns `false`.

### No subscribers

Publishing an event with no listeners is valid.

`Publish` returns `0` and does not log an error.

### Unity configuration

Unity listeners and demo controls require an `EventBusHub`.

Missing required references produce contextual `Debug.LogError` messages and disable the affected component.

## Tests

### EditMode

Tests verify:

- Successful subscription
- Null subscription rejection
- Duplicate subscription prevention
- Single subscriber delivery
- Multiple subscriber delivery
- Event-type isolation
- Publishing with no subscribers
- Null reference-event rejection
- Successful unsubscribe
- Unknown unsubscribe
- Null unsubscribe rejection
- Stable dispatch when a handler unsubscribes itself
- Invalid enemy points
- Invalid damage amount
- Clearing all subscriptions

### PlayMode

Tests verify:

- Score listener reacts to `EnemyDefeatedEvent`
- Damage listener reacts to `PlayerDamagedEvent`
- Disabled score listener unsubscribes
- Missing hub logs an error and disables a listener
- Missing hub logs an error and disables demo controls
- Multiple listeners register for their independent event types
- `DemoResetEvent` resets listener state

## Synchronous Dispatch

This Event Bus dispatches events synchronously.

Handlers execute during the `Publish` call.

This is intentionally different from the later Event Queue pattern, which is better when events need buffering, deferred processing or controlled consumption over time.

## Event Bus vs Observer

Observer usually starts from one subject that owns or exposes a list of observers for its own state changes.

Event Bus moves communication through a separate dispatcher that can carry many event types from many publishers to many subscribers.

This increases decoupling between endpoints, but it can also make dependencies less visible.

## When to Use

Event Bus is useful when:

- Many unrelated publishers and subscribers need to communicate.
- Publishers should not know concrete consumers.
- Multiple systems react to the same gameplay event.
- Typed messages provide a useful integration boundary.
- Systems may be added without editing publishers.

Common Unity examples include:

- Score events
- Achievement events
- Quest progression
- Analytics notifications
- Audio triggers
- UI notifications
- Cross-system gameplay messages

## When Not to Use

Avoid Event Bus when:

- A direct method call is clearer.
- One object naturally owns its observers.
- Dependencies need to remain explicit in the Inspector.
- Strict ordering between many handlers is required.
- A large global event graph would become difficult to trace.
- Deferred or queued delivery is the real requirement.

An overused Event Bus can become an invisible dependency network or "event soup."

## Related Patterns

- Observer
- Mediator
- Event Queue
- Singleton
- Command
