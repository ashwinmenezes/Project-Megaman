# Project-Megaman AI Coding Instructions

## Project Overview
Unity 6000.0.62f1 project - Mega Man X-style 2D platformer with shooting, wall-jumping, AI enemies, and pathfinding.

## Architecture & Core Systems

### Physics & Movement (`Sebastian` namespace)
- **EntityPhysicsManager**: Core physics component handling gravity, jumping, wall-sliding for both player and enemies
  - Uses raycast-based collision via `Controller2D`
  - Required component on all moving entities
  - Calculate velocity and movement with `CalculateVelocity()` and `HandleWallSliding()`
- **Controller2D**: Custom 2D collision system using raycasts (not Unity's default physics)
  - Handles slopes, platforms, horizontal/vertical collisions
  - Wraps `RaycastController` base class
  - All movement goes through `Move(Vector2 moveAmount, Vector2 input)`
- **PlatformController**: Specialized raycast controller for moving platforms

### Combat System (`Brackeys` namespace)
- **Gun**: Weapon system supporting both player and enemies
  - `ShootLemon()` instantiates bullet prefabs with damage values
  - `ShootLine()` for raycast-based instant hit (currently commented out)
- **Health**: Universal health system for all damageable entities
  - Supports auto-heal with damage wait timers
  - Integrates with HealthBar UI
  - `isPlayer` flag changes behavior (e.g., vignette effects)
- **Bullets**: Separate `PlayerBullet` and `EnemyBullet` components in `Brackeys` namespace

### AI & Pathfinding
- **A* Pathfinding Project** dependency (third-party asset in `Assets/AstarPathfindingProject/`)
  - `EnemyPathfinding` uses `Seeker` component for path calculation
  - Updates path every 0.25s via `InvokeRepeating`
  - Provides `dirToNextWaypoint` for enemy movement
- **AINodeGenerator**: Editor tool to generate AI navigation nodes on level geometry
  - Runs in Edit Mode (`[ExecuteInEditMode]`)
  - Spawns nodes on obstacle edges for pathfinding graph
  - Accessed via custom editor script
- **EnemyController**: State-driven enemy behavior
  - Uses `EntityPhysicsManager` for movement (same as player)
  - Input-based control system with enums (`horizontalInput`, `jumpInput`, `verticalInput`)
  - Pathfinding integration via `EnemyPathfinding` component
  - Enemy behaviors in `Assets/Ash/Scripts/Enemy/Behaviours/` as `StateMachineBehaviour`

### Level Editor System
- **Custom in-editor painting tools**: `MyLevelEditor` and `MyMapEditor`
  - Access via menu: `Ash/My Level Editor` or `Window/Ash/My Map Editor`
  - Paint-mode placement of prefabs from palette
  - Prefab groups: Cells, Obstacles, Enemies
  - Grid-based snapping with configurable cell sizes
- **LevelObject/MapObject**: Editor-only components for level management
  - `[ExecuteInEditMode]` components with sorting layer management
  - Automatically removed from builds via `IProcessSceneWithReport`
  - Located in `Assets/Ash/Scripts/Level/LevelObject/` and `/MapObject/`

## Project Structure

```
Assets/Ash/
├── Scripts/
│   ├── Player/         # PlayerController, CameraFollow, PlayerBullet
│   ├── Enemy/          # EnemyController, EnemyBullet, Behaviours/
│   ├── Character/      # EntityPhysicsManager, Controller2D, Health, RaycastController
│   ├── Shooting/       # Gun (Brackeys namespace)
│   ├── AI/             # EnemyPathfinding, AINodeGenerator, DynamicNode
│   ├── Level/          # LevelObject, MapObject (editor-only)
│   ├── Editor/         # Custom editor tools (MyLevelEditor, MyMapEditor)
│   └── UI/             # HealthBar, Mobile joystick controllers
├── Prefabs/           # Player, enemies, bullets, level pieces
├── Scenes/Main/       # Main game scene
└── Materials/Textures/ShaderGraph/
```

## Critical Conventions

### Namespace Usage
- `Sebastian`: Physics and character movement systems
- `Brackeys`: Combat systems (guns, bullets)
- No namespace: Enemies, AI, UI, and level management

### Input Handling
- **Editor mode**: Unity Input Manager (`Input.GetAxisRaw`, `Input.GetButtonDown`)
- **Mobile build**: `JoystickController.instance` for touch controls
- Check `Application.isEditor` to switch between input systems
- See `PlayerController.Update()` for dual input pattern

### Component Dependencies
- Moving entities MUST have: `EntityPhysicsManager` + `Controller2D`
- Shooting entities need: `Gun` component + bullet prefab reference
- Damageable entities need: `Health` component
- AI enemies need: `EnemyController` + `EntityPhysicsManager` + `EnemyPathfinding` + `Seeker`

### Editor-Only Code
- Wrap editor tools in `#if UNITY_EDITOR` / `#endif`
- Use `[ExecuteInEditMode]` for runtime-in-editor behavior
- Implement `IProcessSceneWithReport` to clean up editor components before build

## Common Workflows

### Adding New Enemy Type
1. Create prefab with `EnemyController`, `EntityPhysicsManager`, `Controller2D`, `Health`
2. Add `EnemyPathfinding` + A* Pathfinding `Seeker` component
3. Create `StateMachineBehaviour` scripts in `Enemy/Behaviours/` for states
4. Add enemy to level editor palette (`MyLevelEditor` paths array)

### Creating Level Geometry
1. Open `Ash/My Level Editor` window
2. Select prefab type (Cells/Obstacles/Enemies)
3. Enable paint mode, click in scene to place
4. Run `AINodeGenerator.GenerateNodes()` to create pathfinding nodes
5. `LevelObject` components auto-removed in builds

### Modifying Movement Physics
- Edit `EntityPhysicsManager`: jump height, wall slide speed, acceleration
- Edit `Controller2D`: collision behavior, slope handling, raycast settings
- Both systems use Time.deltaTime for frame-independent movement

## Testing & Debugging
- `_DEBUG` flags in many components (`Health`, `Controller2D`, etc.) for visual debugging
- ColorCollision in `Scripts/_DEBUG/` for collision visualization
- DemoLevelTester for quick scene testing
- Mobile controls auto-enable in builds, disable in editor

## External Dependencies
- **A* Pathfinding Project**: Enemy navigation (required)
- **Universal Render Pipeline (URP)**: Post-processing (vignette for damage effects)
- **TextMesh Pro**: UI text rendering

## Key Files to Reference
- `PlayerController.cs`: Input handling pattern, vignette effects
- `EntityPhysicsManager.cs`: Physics calculation template
- `EnemyController.cs`: AI state machine integration
- `MyLevelEditor.cs`: Editor tool pattern with SceneView GUI
- `AINodeGenerator.cs`: Procedural editor content generation
