# BhootScope Architecture Documentation

## Table of Contents
1. [Overview](#overview)
2. [System Architecture](#system-architecture)
3. [Core Systems](#core-systems)
4. [Design Patterns](#design-patterns)
5. [Data Flow](#data-flow)
6. [Performance Considerations](#performance-considerations)
7. [Security Architecture](#security-architecture)

## Overview

BhootScope is built using a modular, component-based architecture that leverages Unity's Entity-Component System while implementing proven design patterns for scalability and maintainability.

### Technology Stack
- **Engine**: Unity 2022.3 LTS
- **Language**: C# 10.0
- **VR Framework**: OpenXR / XR Interaction Toolkit
- **Networking**: Netcode for GameObjects
- **Testing**: NUnit + Unity Test Framework
- **CI/CD**: GitHub Actions
- **Version Control**: Git with LFS

## System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Presentation Layer                        │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐   │
│  │    VR    │  │    UI    │  │  Audio   │  │  Visual  │   │
│  │  Input   │  │  System  │  │  System  │  │  Effects │   │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                     Game Logic Layer                         │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐   │
│  │  Player  │  │  Ghost   │  │Detection │  │   Game   │   │
│  │ System   │  │    AI    │  │ Devices  │  │ Manager  │   │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                      Core Systems Layer                      │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐   │
│  │ Logging  │  │ Security │  │  Object  │  │   Event  │   │
│  │          │  │          │  │  Pooling │  │  System  │   │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                     Infrastructure Layer                     │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐   │
│  │ Network  │  │  File    │  │ Platform │  │Analytics │   │
│  │          │  │   I/O    │  │ Services │  │          │   │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘   │
└─────────────────────────────────────────────────────────────┘
```

## Core Systems

### 1. Player System

**Components:**
- `VRPlayerController`: Handles VR locomotion and rotation
- `HandPresence`: Manages hand visualization and haptics
- `PlayerInventory`: Equipment and item management

**Responsibilities:**
- VR input processing
- Movement and teleportation
- Interaction with environment
- Sanity management

**Key Files:**
- `Assets/Scripts/Player/VRPlayerController.cs`
- `Assets/Scripts/Player/HandPresence.cs`

### 2. Ghost AI System

**Components:**
- `GhostAI`: Main AI controller with state machine
- `GhostType`: Ghost type definitions and behaviors
- `GhostSpawner`: Manages ghost instantiation

**State Machine:**
```
┌─────────┐
│  Idle   │
└────┬────┘
     │
     ▼
┌─────────┐    Player      ┌──────────────┐
│Wandering├───detected────▶│Investigating │
└────┬────┘                └──────┬───────┘
     │                            │
     │  Sanity                    │ Line of
     │  threshold                 │ sight
     │  reached                   │
     ▼                            ▼
┌─────────┐◀───────────────┌──────────┐
│Hunting  │   Lost player  │Manifesting│
└─────────┘                └──────────┘
```

**Key Files:**
- `Assets/Scripts/Ghost/GhostAI.cs`
- `Assets/Scripts/Ghost/GhostType.cs`

### 3. Detection System

**Base Architecture:**
- Abstract `DetectionDevice` base class
- Concrete implementations for each device type

**Device Types:**
- EMF Meter: Electromagnetic field detection
- Thermal Camera: Heat signature visualization
- Spirit Box: Audio communication
- UV Light: Evidence revelation

**Key Files:**
- `Assets/Scripts/Detection/DetectionDevice.cs`
- `Assets/Scripts/Detection/EMFMeter.cs`

### 4. Game Management

**Components:**
- `GameManager`: Global game state and flow
- `LevelManager`: Scene and level loading
- `EventManager`: Pub-sub event system

**Game States:**
```
Main Menu → Loading → Setup → Investigation ⇄ Hunting → Victory/Game Over
                                                  ↓
                                              Paused
```

**Key Files:**
- `Assets/Scripts/Game/GameManager.cs`

### 5. Audio System

**Architecture:**
- Singleton `AudioManager`
- Object pooling for SFX sources
- Spatial audio support

**Categories:**
- Master
- Music
- SFX
- Ambient
- Voice
- UI

**Key Files:**
- `Assets/Scripts/Audio/AudioManager.cs`

## Design Patterns

### Singleton Pattern
Used for managers that need global access:
- `GameManager`
- `AudioManager`
- `Logger`

```csharp
public class GameManager : Singleton<GameManager>
{
    // Accessed via GameManager.Instance
}
```

### Object Pool Pattern
Optimizes frequent instantiation:
- Audio sources
- Particle effects
- Projectiles

```csharp
ObjectPool<AudioSource> pool = new ObjectPool<AudioSource>(
    prefab, initialSize: 10, maxSize: 100
);
var source = pool.Get();
// Use source
pool.Return(source);
```

### State Machine Pattern
Controls ghost AI behavior:

```csharp
enum GhostState { Idle, Wandering, Hunting }

void ChangeState(GhostState newState)
{
    OnExitState(currentState);
    currentState = newState;
    OnEnterState(newState);
}
```

### Observer Pattern
Event system for loose coupling:

```csharp
public event Action<float> OnSanityChanged;

// Subscribe
GameManager.Instance.OnSanityChanged += HandleSanityChange;

// Publish
OnSanityChanged?.Invoke(newSanity);
```

### Factory Pattern
Ghost creation based on type:

```csharp
public static GhostTypeData GetDefaultData(GhostType type)
{
    switch (type)
    {
        case GhostType.Poltergeist:
            return CreatePoltergeistData();
        // ...
    }
}
```

## Data Flow

### Player Movement Flow
```
VR Controller Input
      │
      ▼
HandPresence (reads input)
      │
      ▼
VRPlayerController (processes)
      │
      ▼
CharacterController (moves)
      │
      ▼
Physics System (collision)
```

### Ghost Detection Flow
```
DetectionDevice.PerformScan()
      │
      ▼
Physics.OverlapSphere() (find ghosts in range)
      │
      ▼
Line of sight check (if required)
      │
      ▼
OnGhostDetected() (trigger effects)
      │
      ▼
Update visual/audio feedback
```

### Sanity System Flow
```
Player Action/Ghost Proximity
      │
      ▼
GameManager.ModifySanity()
      │
      ▼
Update player sanity value
      │
      ▼
Fire OnSanityChanged event
      │
      ├──▶ UI updates
      ├──▶ Ghost AI checks threshold
      └──▶ Visual effects adjust
```

## Performance Considerations

### VR Performance Targets
- **Frame Rate**: 90 FPS minimum (Quest 3: 120 FPS)
- **Frame Time**: <11ms (90 FPS) / <8.3ms (120 FPS)
- **Draw Calls**: <100 per eye
- **Triangles**: <200K per frame

### Optimization Techniques

#### 1. Object Pooling
```csharp
// Reuse audio sources instead of creating new ones
_sfxSourcePool = new ObjectPool<AudioSource>(
    prefab, initialSize: 20, maxSize: 50
);
```

#### 2. LOD (Level of Detail)
```csharp
// Ghost models with 3 LOD levels
LOD[] lods = new LOD[3];
lods[0] = new LOD(0.5f, highResRenderers);
lods[1] = new LOD(0.15f, medResRenderers);
lods[2] = new LOD(0.01f, lowResRenderers);
```

#### 3. Occlusion Culling
- Bake occlusion data for static geometry
- Disable rendering of hidden objects

#### 4. Async Operations
```csharp
async Task LoadLevelAsync(string sceneName)
{
    AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
    while (!operation.isDone)
    {
        // Update loading progress
        await Task.Yield();
    }
}
```

#### 5. Component Caching
```csharp
private Rigidbody _rigidbody;

void Awake()
{
    // Cache once instead of GetComponent() every frame
    _rigidbody = GetComponent<Rigidbody>();
}
```

## Security Architecture

### Defense in Depth

#### Layer 1: Input Validation
```csharp
public void SetPlayerName(string name)
{
    if (!SecurityHelper.IsValidUsername(name))
    {
        Logger.LogWarning("Invalid username rejected");
        return;
    }
    // Process valid input
}
```

#### Layer 2: Data Encryption
```csharp
public void SaveGameData(GameData data)
{
    string json = JsonUtility.ToJson(data);
    string encrypted = SecurityHelper.Encrypt(json);
    File.WriteAllText(savePath, encrypted);
}
```

#### Layer 3: Network Security
- TLS 1.3 for all communications
- Message size validation
- Rate limiting
- Anti-cheat measures

#### Layer 4: Code Obfuscation
- Strip debug symbols in release builds
- IL2CPP compilation for additional protection

### Secure Data Storage

```
┌──────────────────────────────────────┐
│      Player Data (Encrypted)         │
├──────────────────────────────────────┤
│  • Settings (encrypted)              │
│  • Save games (encrypted)            │
│  • Player stats (encrypted)          │
└──────────────────────────────────────┘

┌──────────────────────────────────────┐
│    Game Data (Unencrypted)           │
├──────────────────────────────────────┤
│  • Ghost configurations              │
│  • Level data                        │
│  • Asset bundles                     │
└──────────────────────────────────────┘
```

## Testing Architecture

### Test Pyramid
```
         ┌────┐
        /  E2E  \          ← Integration Tests (10%)
       /__Tests_\
      /           \
     /  Component  \       ← Component Tests (30%)
    /____Tests_____\
   /                \
  /   Unit  Tests    \     ← Unit Tests (60%)
 /____________________\
```

### Test Categories

1. **Unit Tests** (`Tests/EditTests/`)
   - Utility functions
   - Data structures
   - Calculations

2. **Component Tests** (`Tests/PlayTests/`)
   - Ghost AI behavior
   - Player controls
   - Detection devices

3. **Integration Tests**
   - Game flow
   - Multi-system interactions

## Deployment Architecture

### Build Pipeline
```
Developer Commit
      │
      ▼
GitHub Actions Trigger
      │
      ├──▶ Run Tests
      │    ├─ Edit Mode Tests
      │    └─ Play Mode Tests
      │
      ├──▶ Code Quality Check
      │    ├─ Linting
      │    └─ Security Scan
      │
      ├──▶ Build All Platforms
      │    ├─ Windows (PCVR)
      │    ├─ Quest (Android)
      │    └─ Linux (SteamVR)
      │
      └──▶ Create Release
           ├─ Package Builds
           ├─ Generate Release Notes
           └─ Upload to Store(s)
```

### Platform-Specific Builds

**Quest (Android)**
- APK/AAB packaging
- Oculus store submission
- Performance profiling

**PCVR (Windows)**
- Executable build
- Steam VR integration
- Graphics settings

**SteamVR (Linux)**
- Native build
- OpenXR support
- Vulkan rendering

## Scalability Considerations

### Horizontal Scaling
- Multiplayer server architecture
- Load balancing for matchmaking
- Regional server distribution

### Vertical Scaling
- Dynamic quality settings
- Adaptive LOD
- Performance-based feature toggling

## Future Architecture Improvements

1. **ECS Migration**: Consider Entity Component System for better performance
2. **Addressables**: Implement addressable assets for memory optimization
3. **Server Authority**: Full server-authoritative multiplayer
4. **Cloud Saves**: Cross-platform save synchronization
5. **Analytics Pipeline**: Real-time telemetry and crash reporting

---

**Document Version**: 1.0
**Last Updated**: 2025-11-16
**Maintainer**: BhootScope Development Team
