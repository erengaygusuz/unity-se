# Technology Index — Existing Usage

This document tracks existing pattern-module usage. The 23 planned T modules, including VContainer, Reflex, R3, UniRx, MessagePipe and isolated legacy DI profiles, are listed in [Master Roadmap](MasterRoadmap.md). Installation and compatibility rules are in [Engineering Standards](EngineeringStandards.md); a roadmap entry does not mean a package is installed or verified.

The design pattern remains the primary educational subject.

Technologies are added only when they provide meaningful learning value.

## Production Libraries

| Technology | Version | First Pattern | Purpose |
|---|---:|---|---|
| UniTask | 2.5.11 | 07 — Command | Async replay sequencing, frame animation and cancellation |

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

The table should be extended as later pattern modules introduce additional Unity systems or production libraries.
