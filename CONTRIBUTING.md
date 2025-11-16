# Contributing to BhootScope

Thank you for your interest in contributing to BhootScope! This document provides guidelines and instructions for contributing to the project.

## Code of Conduct

By participating in this project, you agree to abide by our [Code of Conduct](CODE_OF_CONDUCT.md). Please read it before contributing.

## How Can I Contribute?

### Reporting Bugs

Before creating bug reports, please check existing issues to avoid duplicates. When creating a bug report, include:

- **Clear title and description**
- **Steps to reproduce** the issue
- **Expected behavior** vs actual behavior
- **Screenshots or videos** if applicable
- **System information**:
  - Unity version
  - VR headset model
  - Operating system
  - GPU and driver version
- **Log files** from `Logs/` directory

**Template:**
```markdown
## Bug Description
[Clear description of the bug]

## Steps to Reproduce
1. Launch the application
2. Navigate to...
3. Interact with...
4. Observe the error

## Expected Behavior
[What should happen]

## Actual Behavior
[What actually happens]

## Environment
- Unity: 2022.3.15f1
- VR Headset: Meta Quest 3
- OS: Windows 11
- GPU: RTX 3070

## Additional Context
[Screenshots, logs, etc.]
```

### Suggesting Features

Feature suggestions are welcome! Please:

1. **Check existing feature requests** to avoid duplicates
2. **Provide a clear use case** for the feature
3. **Describe the proposed solution**
4. **Consider alternatives** you've thought about
5. **Be open to discussion** about implementation

### Pull Requests

#### Before You Start

1. **Check existing PRs** to avoid duplicate work
2. **Open an issue first** for major changes
3. **Discuss implementation** approach with maintainers
4. **Fork the repository** and create a feature branch

#### Development Process

1. **Clone your fork**:
   ```bash
   git clone https://github.com/YOUR_USERNAME/BhootScope-Ghost-detection-VR-App.git
   cd BhootScope-Ghost-detection-VR-App
   git remote add upstream https://github.com/Kh3rwa1/BhootScope-Ghost-detection-VR-App.git
   ```

2. **Create a feature branch**:
   ```bash
   git checkout -b feature/your-feature-name
   # Or for bug fixes
   git checkout -b fix/bug-description
   ```

3. **Make your changes**:
   - Follow code style guidelines (see below)
   - Write/update tests
   - Update documentation
   - Keep commits focused and atomic

4. **Test your changes**:
   ```bash
   # Run all tests
   ./Scripts/run_tests.sh

   # Test in VR headset
   # Build and test on target platform
   ```

5. **Commit your changes**:
   ```bash
   # Use conventional commits
   git commit -m "feat: add thermal vision enhancement"
   git commit -m "fix: resolve ghost AI pathfinding issue"
   git commit -m "docs: update API documentation"
   ```

6. **Push to your fork**:
   ```bash
   git push origin feature/your-feature-name
   ```

7. **Open a Pull Request**:
   - Use a clear, descriptive title
   - Reference related issues
   - Describe changes in detail
   - Include screenshots/videos for visual changes
   - List breaking changes if any

#### PR Checklist

Before submitting, ensure:

- [ ] Code follows project style guidelines
- [ ] All tests pass locally
- [ ] New tests cover your changes
- [ ] Documentation is updated
- [ ] No merge conflicts with main branch
- [ ] Commit messages follow conventional commits
- [ ] Code has been self-reviewed
- [ ] Comments added for complex logic
- [ ] No debug code or console logs remain

## Code Style Guidelines

### C# Conventions

Follow [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions):

```csharp
// Good: PascalCase for public members
public class GhostController : MonoBehaviour
{
    // Good: PascalCase for properties
    public float Speed { get; set; }

    // Good: camelCase for private fields with underscore prefix
    private float _detectionRange = 10f;

    // Good: Descriptive method names
    public void InitializeGhostBehavior()
    {
        // Implementation
    }

    // Good: Clear parameter names
    public void SetGhostState(GhostState newState, float transitionDuration)
    {
        // Implementation
    }
}
```

### Naming Conventions

| Type | Convention | Example |
|------|------------|---------|
| Classes | PascalCase | `GhostController` |
| Interfaces | PascalCase with I prefix | `IGhostDetectable` |
| Methods | PascalCase | `DetectGhost()` |
| Properties | PascalCase | `DetectionRange` |
| Public Fields | PascalCase | `MaxSpeed` |
| Private Fields | camelCase with _ | `_currentState` |
| Constants | UPPER_SNAKE_CASE | `MAX_GHOSTS` |
| Parameters | camelCase | `detectionRange` |
| Local Variables | camelCase | `ghostCount` |

### Documentation

Document public APIs with XML comments:

```csharp
/// <summary>
/// Detects ghosts within the specified range using raycasting.
/// </summary>
/// <param name="detectionRange">The maximum distance to detect ghosts.</param>
/// <param name="layers">Layer mask for detection filtering.</param>
/// <returns>Array of detected ghost instances.</returns>
/// <exception cref="ArgumentException">Thrown when detectionRange is negative.</exception>
public Ghost[] DetectGhostsInRange(float detectionRange, LayerMask layers)
{
    if (detectionRange < 0)
        throw new ArgumentException("Detection range cannot be negative", nameof(detectionRange));

    // Implementation
}
```

### Error Handling

Always handle errors gracefully:

```csharp
// Good: Comprehensive error handling
public bool TryLoadGhostData(string ghostId, out GhostData data)
{
    data = null;

    try
    {
        if (string.IsNullOrEmpty(ghostId))
        {
            LogWarning($"Invalid ghost ID: {ghostId}");
            return false;
        }

        data = LoadFromDatabase(ghostId);
        return data != null;
    }
    catch (Exception ex)
    {
        LogError($"Failed to load ghost data for {ghostId}: {ex.Message}");
        return false;
    }
}
```

### Performance Best Practices

```csharp
// Good: Cache component references
private Rigidbody _rigidbody;

private void Awake()
{
    _rigidbody = GetComponent<Rigidbody>();
}

// Good: Use object pooling
private ObjectPool<ParticleSystem> _particlePool;

public void SpawnEffect()
{
    var particles = _particlePool.Get();
    // Use particles
}

// Good: Avoid Update when possible
private void OnTriggerEnter(Collider other)
{
    // React to specific events instead of polling
}
```

### VR-Specific Guidelines

```csharp
// Good: Always consider VR comfort
public class PlayerMovement : MonoBehaviour
{
    [Tooltip("Movement speed in m/s")]
    [Range(1f, 5f)]
    public float movementSpeed = 2f;

    [Tooltip("Enable snap turning for comfort")]
    public bool useSnapTurn = true;

    [Tooltip("Snap turn angle in degrees")]
    public float snapTurnAngle = 45f;
}
```

## Testing Guidelines

### Unit Tests

- Test each component in isolation
- Aim for 90%+ code coverage
- Use descriptive test names
- Follow AAA pattern (Arrange, Act, Assert)

```csharp
[Test]
public void GhostAI_WhenPlayerInRange_ShouldEnterHuntingState()
{
    // Arrange
    var ghost = CreateGhostWithAI();
    var player = CreatePlayerAtDistance(5f);

    // Act
    ghost.UpdateAI();

    // Assert
    Assert.AreEqual(GhostState.Hunting, ghost.CurrentState);
}
```

### Integration Tests

Test interactions between systems:

```csharp
[UnityTest]
public IEnumerator DetectionSystem_WithMultipleDevices_CorrectlyIdentifiesGhost()
{
    // Arrange
    var emfMeter = SpawnEMFMeter();
    var thermalCamera = SpawnThermalCamera();
    var ghost = SpawnGhost(GhostType.Poltergeist);

    // Act
    yield return new WaitForSeconds(2f);

    // Assert
    Assert.IsTrue(emfMeter.HasDetection);
    Assert.IsTrue(thermalCamera.HasDetection);
}
```

## Documentation Standards

### Code Comments

```csharp
// Good: Explain WHY, not WHAT
// We cache the transform to avoid GetComponent calls in Update
private Transform _cachedTransform;

// Good: Explain complex algorithms
// Using A* pathfinding with custom heuristic for ghost behavior.
// The heuristic prioritizes hiding spots over direct paths.
var path = CalculatePath(start, end, hidingSpotHeuristic);
```

### README Updates

When adding features, update:
- Feature list
- Usage examples
- Configuration options
- Dependencies if added

## Commit Message Guidelines

Follow [Conventional Commits](https://www.conventionalcommits.org/):

### Format
```
<type>(<scope>): <subject>

<body>

<footer>
```

### Types
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes (formatting)
- `refactor`: Code refactoring
- `perf`: Performance improvements
- `test`: Adding/updating tests
- `chore`: Maintenance tasks
- `ci`: CI/CD changes

### Examples
```
feat(ghost-ai): add line-of-sight detection

Implement raycasting-based line-of-sight system for ghost AI.
Ghosts now require visual confirmation before hunting.

Closes #123
```

```
fix(vr-controller): resolve hand tracking offset issue

Fixed hand model offset that occurred when switching between
seated and standing modes.

Fixes #456
```

## Review Process

### What We Look For

1. **Code Quality**
   - Follows style guidelines
   - Well-structured and maintainable
   - Appropriate abstractions

2. **Testing**
   - Adequate test coverage
   - Tests are meaningful and clear
   - Edge cases are covered

3. **Performance**
   - No performance regressions
   - VR frame rate maintained (90+ FPS)
   - Memory usage is reasonable

4. **Documentation**
   - Public APIs are documented
   - Complex logic is explained
   - README is updated if needed

### Review Timeline

- **Initial review**: Within 48 hours
- **Follow-up reviews**: Within 24 hours
- **Final approval**: When all feedback addressed

### Addressing Feedback

- Respond to all review comments
- Push changes in new commits (don't force push)
- Mark conversations as resolved when addressed
- Request re-review when ready

## Development Environment Setup

### Required Tools

1. **Unity Hub** (latest)
2. **Unity 2022.3 LTS**
3. **Visual Studio 2022** or **JetBrains Rider**
4. **Git** with Git LFS
5. **Node.js 18+**

### Recommended Extensions

**Visual Studio**
- ReSharper (code quality)
- Unity Tools for Visual Studio

**VS Code**
- C# (OmniSharp)
- Unity Code Snippets
- Unity Tools

### VR Testing Setup

- Physical VR headset recommended
- Meta Quest Developer Mode enabled
- SteamVR installed (for PC VR)
- USB debugging enabled

## Getting Help

- **Discord**: Join our [development channel](https://discord.gg/bhootscope-dev)
- **GitHub Discussions**: Ask questions in [Discussions](https://github.com/Kh3rwa1/BhootScope-Ghost-detection-VR-App/discussions)
- **Documentation**: Check our [docs](https://docs.bhootscope.com)
- **Email**: dev@bhootscope.com

## Recognition

Contributors will be:
- Listed in README credits
- Mentioned in release notes
- Given contributor role on Discord
- Eligible for swag (for significant contributions)

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Thank you for contributing to BhootScope! 👻
