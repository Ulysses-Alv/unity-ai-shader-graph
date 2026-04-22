# Skill Registry

**Generated**: 2026-04-21
**Project**: unity-ai-shader-graph
**Mode**: engram (local persistence only)

## User Skills (Global)

| Skill | Description | Trigger Context |
|-------|-------------|-----------------|
| unity-2d | Unity 6000.3 LTS 2D graphics patterns | 2D sprites, tilemaps, 2D lighting |
| unity-3d-graphics | Unity 6000.3 LTS 3D graphics patterns | URP, shaders, HLSL/ShaderGraph, lighting |
| unity-addressables | Unity 6000.3 LTS Addressables patterns | Runtime asset loading, AssetBundles |
| unity-animation | Unity 6000.3 LTS animation patterns | Animator, Timeline, Playables API |
| unity-audio | Unity 6000.3 LTS audio patterns | AudioSource, AudioMixer, spatial audio |
| unity-build-deploy | Unity 6000.3 LTS build/deployment patterns | Build profiles, IL2CPP, platform deployment |
| unity-cinemachine | Unity 6000.3 LTS camera/Timeline patterns | Cinemachine 3, virtual cameras, Timeline |
| unity-editor | Unity 6000.3 LTS editor extension patterns | EditorWindow, Custom Inspectors, PropertyDrawers |
| unity-input | Unity 6000.3 LTS input patterns | Input System, InputAction, PlayerInput |
| unity-packages | Unity 6000.3 LTS package management | Package Manager, custom packages, scoped registries |
| unity-performance | Unity 6000.3 LTS optimization patterns | Profiler, memory, SRP Batcher, GPU instancing |
| unity-physics | Unity 6000.3 LTS physics patterns | Colliders, joints, raycasts, 2D/3D physics |
| unity-scripting | Unity 6000.3 LTS C# scripting patterns | MonoBehaviour, coroutines, Jobs, Burst |
| unity-uitk-csharp | Unity UI Toolkit C# patterns | Element querying, data binding, VisualElement |
| unity-uss | Unity UI Toolkit USS patterns | Flexbox layout, selectors, transitions |
| unity-uxml | Unity UI Toolkit UXML patterns | Document structure, custom UXML elements |
| unity-vfx | Unity 6000.3 LTS VFX patterns | Particle Systems, VFX Graph, shader effects |
| unity-xr | Unity 6000.3 LTS XR patterns | AR Foundation, VR, XR Interaction Toolkit |
| go-testing | Go testing patterns | Go tests, Bubbletea TUI testing |
| branch-pr | PR creation workflow | Creating pull requests, issue-first enforcement |
| issue-creation | Issue creation workflow | GitHub issues, bug reports, feature requests |
| judgment-day | Parallel adversarial review | Dual blind review, adversarial testing |
| skill-creator | Creates new AI agent skills | Skill creation, agent instructions |
| skill-registry | Creates/updates skill registry | "update skills", "skill registry" |

## Project Conventions

None detected (no AGENTS.md, CLAUDE.md, .cursorrules found).

## Notes

- This registry is mode-independent — it's infrastructure, not an SDD artifact.
- Skills are auto-resolved by the orchestrator based on code context and task type.
- Unity skills should be loaded when working with Unity C# scripts, shaders, or editor extensions.
