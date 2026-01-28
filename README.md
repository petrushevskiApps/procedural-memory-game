# Treat - Memory Card Game

A Unity-based memory card matching game built with clean architecture principles, dependency injection, and modern design patterns.

## Table of Contents

- [Quick Start Guide](#quick-start-guide)
- [Design Decisions](#design-decisions)
- [Project Structure](#project-structure)
- [Dependencies](#dependencies)
- [Firebase Integration](#firebase-integration)
- [Testing](#testing)
- [Contributing](#contributing)

---

## Quick Start Guide

### Prerequisites

- Unity 2021.3 or higher
- Git for version control
- Firebase account

### Initial Setup

1. **Clone the Repository**
   ```bash
   git clone https://petrushevskiapps@bitbucket.org/petrushevski-apps/treat-assignment.git
   ```

2. **Open in Unity**
   - Launch Unity Hub
   - Click "Open" and select the project folder
   - Unity will import all packages automatically

3. **Play the Game**
   - Open `/Assets/Scenes/MainScene.unity`
   - Click the Play button in the Unity Editor
   - The game is now running!

## Design Decisions

This section outlines the key architectural decisions and design patterns used in the project, emphasizing code quality, maintainability, and scalability.

### 1. Dependency Injection with Zenject

**Decision:** Use Zenject for comprehensive dependency injection across the entire project.

**Rationale:**
- **Decoupling:** Components depend on interfaces rather than concrete implementations, enabling easier testing and future modifications
- **Testability:** Mock dependencies can be injected for unit testing
- **Single Source of Truth:** All bindings are configured in `MainInstaller.cs`, making dependency management centralized and transparent
- **Lifecycle Management:** Zenject handles object creation and disposal, reducing memory leaks

**Implementation:**
- All controllers, services, and managers are bound through `MainInstaller`
- Interfaces are used throughout (`ILevelController`, `IGridController`, `IFirebaseService`, etc.)
- Memory pooling for `CardView` objects to optimize performance

**Example:**
```csharp
Container
    .Bind<ILevelController>()
    .To<LevelController>()
    .AsSingle();
```

### 2. State Pattern for Screen Management

**Decision:** Implement the State Pattern via `GameStateMachine` to manage UI screen transitions.

**Rationale:**
- **Clear Lifecycle:** Each state has explicit `Enter()` and `Exit()` methods
- **Extensibility:** Adding new screens only requires creating a new state class
- **Maintainability:** State-specific logic is isolated in dedicated classes
- **Transition Safety:** The state machine prevents invalid state transitions

**Implementation:**
- `IGameState` interface defines the contract
- `GameStateMachine` orchestrates transitions
- Four concrete states:
  - `FirstScreenState` - Welcome/menu screen
  - `MainGameState` - Active gameplay
  - `LevelCompletedState` - Victory screen
  - `LevelFailedState` - Time-out screen


### 3. Factory Pattern for Card Data Generation

**Decision:** Use the Factory Pattern with `ICardDataFactory` to generate card data.

**Rationale:**
- **Flexibility:** Swap between different card generation strategies (colors, textures, themes)
- **Data-Driven Design:** Artists can create card themes via ScriptableObjects without code changes
- **Extensibility:** New card types can be added without modifying existing code
- **Inspector Configuration:** Theme selection happens at design time through Unity Inspector

**Implementation:**
- `ICardDataFactory` interface with `CreateCardDataSet(int totalSlots)` method
- Two implementations:
  - `ColorCardDataFactory` - Generates random color-based cards
  - `PhotoCardDataFactory` - Uses `CardThemeData` ScriptableObject with textures
- Factory selection in `MainInstaller` based on whether `CardThemeData` is assigned

**Usage:**
```csharp
// In MainInstaller
if (_cardThemeData != null)
{
    Container.Bind<ICardDataFactory>()
        .FromMethod(context => new PhotoCardDataFactory(_cardThemeData))
        .AsSingle();
}
else
{
    Container.Bind<ICardDataFactory>()
        .To<ColorCardDataFactory>()
        .AsSingle();
}
```

### 4. Async Programming with UniTask

**Decision:** Use UniTask instead of Unity Coroutines for asynchronous operations.

**Rationale:**
- **Performance:** Zero allocation async operations
- **Better Syntax:** async/await pattern is cleaner than yield return
- **Cancellation Support:** Built-in cancellation tokens
- **Exception Handling:** Standard try/catch works properly

**Implementation:**
- Card reveal animations
- Grid setup delays
- Firebase operations
- Timer countdown logic


### 5. Interface-Driven Architecture

**Decision:** Every major component has a corresponding interface.

**Rationale:**
- **Testability:** Easy to create mocks and stubs
- **Flexibility:** Implementations can be swapped without affecting dependents
- **Clear Contracts:** Interfaces document the expected behavior
- **SOLID Principles:** Adheres to Dependency Inversion Principle

**Key Interfaces:**
- `ILevelController`, `IGridController`, `IDifficultyController`
- `ICardMatchHandler`, `IMovesTracker`, `IScoreCalculator`
- `IFirebaseService`, `IHighscoreController`
- `IScreensManager`, `IGridView`

### 6. Separation of Concerns

**Decision:** Strict separation between Controllers (logic), Views (UI), and Data.

**Rationale:**
- **Maintainability:** Changes to one layer don't cascade to others
- **Reusability:** UI components can be reused with different logic
- **Testing:** Business logic can be tested independently of UI

**Structure:**
- `/Scripts/Controllers` - Game logic and state management
- `/Scripts/UserInterface` - MonoBehaviour UI components
- `/Scripts/Data` - Data containers and ScriptableObjects
- `/Scripts/Factories` - Object creation logic
- `/Scripts/Utilities` - Reusable helper classes

### 7. ScriptableObjects for Configuration

**Decision:** Use ScriptableObjects for game configuration data.

**Rationale:**
- **Designer-Friendly:** Non-programmers can create and modify game content
- **Memory Efficient:** Single instance shared across scenes
- **Version Control:** Asset-based configuration is easy to track
- **Runtime Independence:** Data persists between play sessions in editor

**Implementation:**
- `CardThemeData` - Stores card textures and theme settings

### 8. Event-Driven Communication

**Decision:** Use C# events for component communication instead of direct method calls.

**Rationale:**
- **Decoupling:** Publishers don't need references to subscribers
- **Flexibility:** Multiple listeners can react to the same event
- **Maintainability:** Easy to add or remove listeners without modifying publishers

**Key Events:**
- `LevelStartedEvent` - Signals level initialization
- `GridReadyEvent` - Indicates grid setup completion
- `TimerExpiredEvent` - Notifies when time runs out
- Various UI button events

### 9. Object Pooling for Performance

**Decision:** Implement memory pooling for frequently instantiated objects.

**Rationale:**
- **Performance:** Eliminates instantiation/destruction overhead
- **Memory:** Reduces garbage collection pressure
- **Scalability:** Critical for mobile platforms with limited resources

**Implementation:**
- `CardView.Pool` managed by Zenject
- Initial pool size: 10 cards
- Dynamically expands if needed
- Cards are reused across difficulty levels

### 10. Single Responsibility Principle

**Decision:** Each class has one clear responsibility.

**Examples:**
- `MovesTracker` - Only tracks move count
- `TimerController` - Only manages countdown timer
- `ScoreCalculator` - Only calculates scores
- `CardMatchHandler` - Only handles match validation logic

**Benefits:**
- Easier to understand and modify
- Reduced coupling between systems
- Simpler unit testing
- Better code reusability

---

## Project Structure

```
/Assets
├── /Art                          # Visual assets
│   ├── /Animations              # Animation clips and controllers
│   ├── /DogSprites              # Dog-themed card sprites
│   ├── /Materials               # Material assets
│   └── /Textures                # Texture assets
├── /Configuration               # Game configuration files
├── /Plugins                     # Third-party plugins
│   ├── /PrimeTween              # Animation tweening library
│   ├── /UniTask                 # Async/await library
│   └── /Zenject                 # Dependency injection framework
├── /Prefabs                     # Reusable GameObject prefabs
├── /Scenes                      # Unity scenes
│   └── MainScene.unity          # Primary game scene
└── /Scripts                     # C# scripts
    ├── /Controllers             # Game logic controllers
    │   ├── /CardMatch          # Card matching logic
    │   └── /Moves              # Move tracking
    ├── /DI                     # Dependency injection setup
    ├── /Data                   # Data structures and ScriptableObjects
    ├── /Factories              # Factory pattern implementations
    ├── /Firebase               # Firebase integration
    ├── /States                 # State pattern for screen management
    ├── /UserInterface          # UI components and views
    └── /Utilities              # Helper and utility classes
```

---

## Dependencies

### Core Packages

| Package | Version | Purpose |
|---------|---------|---------|
| `com.unity.textmeshpro` | 3.0.6 | Enhanced text rendering |
| `Zenject` | - | Dependency injection |
| `UniTask` | - | Async programming |
| `PrimeTween` | - | High-performance animations |
| `ParticleEffectForUGUI` | - | UI particle effects |

### Firebase Packages

| Package | Version | Purpose |
|---------|---------|---------|
| `firebase-app-unity` | 13.6.0 | Core Firebase SDK |
| `firebase-auth-unity` | 13.6.0 | Authentication |
| `firebase-firestore-unity` | 13.6.0 | Cloud database for leaderboards |


## Firebase Integration

### Features

- **Player Authentication:** Anonymous authentication for score tracking
- **Cloud Storage:** Firestore database for persistent data

---

## Game Rules

### Objective
Match all card pairs before the timer expires.

### Gameplay
1. Select a difficulty level
2. Cards briefly reveal at level start
3. Click cards to flip and find matching pairs
4. Matched pairs remain revealed
5. Complete all pairs before time runs out

### Scoring
- Base points ( pairs * pairs * 100 )
- Efficiency ( minimum moves required / total moves )

### Difficulty Levels

| Difficulty | Grid Size | Card Count | Time Limit |
|------------|-----------|------------|------------|
| 1       | 2x2       | 4        | 5s       |
| 2     | 2x2      | 4         | 10s        |
| 3       | 3x3       | 9         | 15s       |
| 4       | 3x3       | 9         | 20s       |
| 5       | 4x4       | 16         | 25s       |

---

## Contributing

### Code Style Guidelines

1. **Naming Conventions:**
   - Interfaces: `IControllerName`
   - Private fields: `_camelCase`
   - Public properties: `PascalCase`
   - Constants: `UPPER_SNAKE_CASE`

2. **File Organization:**
   - One class per file
   - File name matches class name
   - Place in appropriate directory based on responsibility

3. **SOLID Principles:**
   - Follow Single Responsibility Principle
   - Depend on interfaces, not implementations
   - Keep classes open for extension, closed for modification

## Contact and Support

For questions, bug reports, or feature requests, please contact:
- **Developer:** Aleksandar Petrushevski
- **Email:** petrushevskiapps@gmail.com
- **Project Repository:** https://petrushevskiapps@bitbucket.org/petrushevski-apps/treat-assignment.git

---

## Acknowledgments

- **Zenject** by Modest Tree for dependency injection
- **UniTask** by Yoshifumi Kawai for async programming
- **PrimeTween** by Kyryl Kuzyk for animation
- **ParticleEffectForUGUI** by mob-sakai for UI effects
- Unity Technologies for the game engine

---

**Last Updated:** 06.01.2026
**Unity Version:** 2021.3
**Project Version:** 0.0.1
