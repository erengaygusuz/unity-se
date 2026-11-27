# Technology use in the historical pattern examples

Use this index to locate a package or Unity feature in P01–P13. The catalog defines a separate track of 23 T modules, including VContainer, Reflex, R3, UniRx and MessagePipe. Before adding a course dependency, check its target, compatible version, license and profile isolation requirements. [Technology catalog](MasterRoadmap.md#subject-06) · [Engineering standards](EngineeringStandards.md)

## Production Libraries

| Technology | Version in the manifest | Historical example | Purpose |
|---|---:|---|---|
| [UniTask](Technologies/UniTask.md) | 2.5.11 | [P07 — Command](Patterns/07-Command.md) | Async replay sequencing, frame animation and cancellation |

The planned T07 UniTask lesson uses asynchronous mission loading. Its acceptance target includes cancellation on scene unload and observation of exceptions. The module ledger tracks the evidence for T07 separately. [Technology catalog](MasterRoadmap.md#subject-06) · [Module status](ModuleStatus.md)

## Unity Feature Coverage

| Unity Feature | Example Patterns |
|---|---|
| Input System | Component, State, Strategy, Command, Factory Method, Abstract Factory, Prototype, Builder, Object Pool |
| CharacterController | State |
| LineRenderer | State, Command |
| TrailRenderer | State |
| ParticleSystem | State, Command |
| Light | State, Command, Factory Method, Abstract Factory, Prototype, Builder |
| AnimationCurve | State |
| Animator / AnimationClip | Strategy |
| Rigidbody / Physics | Strategy |
| Rigidbody2D / Collider2D | Object Pool |
| 2D trigger callbacks | Object Pool |
| Orthographic Camera | Object Pool |
| Coroutines | Strategy, Builder |
| MaterialPropertyBlock | Command |
| AudioSource / generated AudioClip | Command |
| Camera cinematic movement | Command |
| SerializeReference | Factory Method, Abstract Factory |
| TextMesh | Factory Method, Abstract Factory, Prototype, Builder, Object Pool |
| ScriptableObject | Prototype |
| Gizmos | Prototype |
| Runtime object creation / destruction | Strategy, Simple Factory, Factory Method, Abstract Factory, Prototype, Builder |
| Runtime activation / deactivation reuse | Object Pool |

Add a row when a feature can be traced to a concrete example in source. Use the module's evidence record for tested platforms and runtime results.
