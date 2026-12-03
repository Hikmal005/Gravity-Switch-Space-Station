# GAME DESIGN DOCUMENT
# GRAVITY SWITCH: SPACE STATION

**Status:** Development Ready  
**Genre:** 2D Puzzle Platformer  
**Engine:** Unity 6 / compatible LTS  
**Render Pipeline:** Built-in 2D  
**Camera:** Side View  
**Art Style:** Dark Atmospheric Sci-Fi  
**Main Character:** Astronaut  
**Target Platform:** Windows PC  
**Development Target:** 7 days  
**Target Playtime:** 10–15 minutes  
**Planned Levels:** 3  

---

## 1. Game Overview

### 1.1 High Concept

In the year 2189, the NOVA-07 space station suffers a catastrophic failure in its primary gravity system. An astronaut is trapped inside the damaged station and must use a portable Gravity Manipulator to navigate its corridors, avoid hazards, and reach an escape pod.

The player can reverse their personal gravity to walk on floors and ceilings. Each level introduces new ways to use this ability to overcome obstacles.

### 1.2 Game Objective

Reach the escape pod at the end of the station by completing three platform-puzzle levels.

### 1.3 Design Pillars

1. **Gravity is the main mechanic:** Every major puzzle should use gravity manipulation.
2. **Atmospheric exploration:** The station should feel abandoned, damaged, and isolated.
3. **Simple but challenging:** Controls are easy to learn; puzzles require timing and planning.
4. **Short and polished:** Prioritize three complete, tested levels over a larger unfinished game.

### 1.4 Scope

The project is a short, single-player PC game. The seven-day target is a playable MVP, not a large commercial release.

---

## 2. Visual Direction

### 2.1 Art Style

**Dark Atmospheric Sci-Fi**

- Dark industrial spaceship interiors.
- Cyan and blue practical lights.
- Red emergency lights for danger areas.
- Strong astronaut silhouette against dark backgrounds.
- Subtle glow, particles, and parallax for atmosphere.
- Clear visual separation between safe platforms and hazards.

### 2.2 Color Palette

| Use | Color | Hex |
|---|---|---|
| Background | Deep Navy | `#080D18` |
| Environment | Dark Steel | `#202B3A` |
| Primary light | Cyan | `#37D9FF` |
| Secondary light | Blue | `#246BFF` |
| Danger | Red | `#FF3434` |
| Interactive | Green | `#55F2A6` |
| UI / Text | Pale White | `#DCE8F2` |

### 2.3 Asset Direction

| Asset | Description |
|---|---|
| Astronaut | Readable side-view character wearing a space suit and helmet |
| Environment tiles | Modular metal floor, ceiling, wall, and platform pieces |
| Background | Layered space-station interiors and distant machinery |
| Gravity device | Cyan-lit manipulator or indicator |
| Hazards | Red laser barriers and electrical floor sections |
| Exit | Futuristic airlock or escape-pod door |
| VFX | Small sparks, warning lights, gravity-switch pulse |

**Asset rule:** Use consistent proportions, lighting direction, and palette. Use placeholders until the core mechanics are stable.

---

## 3. Core Gameplay

### 3.1 Gravity Switch System

The astronaut can reverse their personal gravity using the Gravity Manipulator.

| State | Behaviour |
|---|---|
| Normal | Player is pulled toward the floor |
| Inverted | Player is pulled toward the ceiling |
| Switching | Gravity direction changes |
| Cooldown | Input is temporarily unavailable after a switch |

**Input:** `Space`

**Starting tuning values:**

- Normal gravity scale: `2.5`
- Inverted gravity scale: `-2.5`
- Switch cooldown: `0.4 seconds`

These values are starting points and should be adjusted through playtesting.

**Rules:**

- Gravity changes only for the player's `Rigidbody2D`; do not change global `Physics2D.gravity`.
- The player must be able to stand on both floor and ceiling surfaces.
- Jump direction must follow the active gravity direction.
- Switching must not push the player through colliders or leave them embedded in geometry.
- Provide clear visual feedback for the current gravity state.

### 3.2 Movement System

| Input | Action |
|---|---|
| `A` / `Left Arrow` | Move left |
| `D` / `Right Arrow` | Move right |
| `W` / `Up Arrow` | Jump |
| `Space` | Switch gravity |
| `R` | Restart level |
| `Esc` | Pause |

**Starting tuning values:**

- Horizontal speed: `5 units/second`
- Jump impulse: `8 units` (tune to the chosen Rigidbody2D setup)
- Gravity scale magnitude: `2.5`
- Switch cooldown: `0.4 seconds`
- Ground probe distance: `0.15–0.25 units`

Use `Rigidbody2D` for physics movement. Keep movement and physics updates consistent with Unity's frame lifecycle.

### 3.3 Surface Detection

Surface detection must work in both gravity directions.

- Detect the surface in the direction opposite the player's up direction.
- Use raycasts or dedicated ground-check points.
- Filter hits using a `Ground` layer mask.
- Avoid treating hazards or triggers as walkable surfaces.
- Test narrow platforms and ceiling edges.

### 3.4 Hazard System

Initial hazards:

1. **Laser Barrier:** Red laser that kills the player on contact.
2. **Electric Floor:** Electrified area that kills the player on contact.
3. **Falling Debris:** Optional moving or falling obstacle; implement only if time allows.

When a hazard is touched:

- Trigger a short death response.
- Respawn at the active checkpoint, or restart at the level spawn if none is active.
- Reset player velocity and gravity state safely.

### 3.5 Checkpoint System

- Each level may contain one checkpoint.
- Activating it stores the respawn position.
- Show a visual or audio activation cue.
- On death, respawn at the stored position.
- Ensure the player returns in a valid gravity state.

### 3.6 Exit System

When the player enters the exit trigger:

- Prevent repeated activation.
- Trigger a short transition.
- Load the next level.
- After Level 3, show the Victory screen.

---

## 4. Level Design

The game contains three compact levels. Each level should teach or test a specific skill.

### Level 01 — Training Module

**Purpose:** Teach movement, jumping, and gravity switching.

Gameplay:
- Start on the floor.
- Introduce a platform that is difficult or impossible to reach with a normal jump.
- Teach the player to switch gravity and walk on the ceiling.
- Let the player switch back to the floor and reach the exit.

Constraints:
- No complex hazards.
- Use clear visual guidance.
- Keep the first puzzle forgiving.

### Level 02 — Reactor Room

**Purpose:** Combine gravity switching with hazards.

Gameplay:
- Laser barriers block the floor route.
- The player uses the ceiling to bypass the danger.
- Add small platforms that require deliberate jumping and gravity changes.
- Place one checkpoint before the hardest section.

Constraints:
- Hazards must be visually readable.
- Do not require pixel-perfect timing.
- Provide enough safe space to understand each obstacle.

### Level 03 — Escape Sector

**Purpose:** Test all core mechanics.

Gameplay:
- Combine floor and ceiling routes.
- Include laser barriers.
- Use more complex platform arrangements.
- Optional moving platform if the schedule permits.
- Finish at the escape pod.

Ending:
- Trigger a Victory screen.
- Communicate that the astronaut has escaped NOVA-07.

---

## 5. User Interface and Game Flow

### 5.1 Screens

1. Main Menu
2. Gameplay HUD
3. Pause Menu
4. Game Over / Respawn feedback
5. Level Complete
6. Victory / Ending

### 5.2 Main Menu

Elements:
- Game title: **GRAVITY SWITCH: SPACE STATION**
- Play button
- Quit button
- Atmospheric space-station background

### 5.3 Gameplay HUD

Display:
- Current sector / level
- Current gravity state: `NORMAL` or `INVERTED`
- Gravity cooldown or readiness indicator (optional)
- Control hints where useful

### 5.4 Pause Menu

Elements:
- Resume
- Restart Level
- Main Menu

### 5.5 UI Style

- Dark translucent panels.
- Cyan highlights for normal interactions.
- Red for danger and failure.
- Minimal futuristic typography.
- Keep UI readable against busy backgrounds.

---

## 6. Technical Design — Unity

### 6.1 Project Configuration

| Component | Configuration |
|---|---|
| Unity version | Unity 6 or compatible LTS |
| Template | 2D Core |
| Render pipeline | Built-in 2D |
| Physics | Physics 2D |
| Input | Choose one input approach and use it consistently |
| Resolution target | 1920 × 1080 |
| Aspect ratio | 16:9 |
| Platform | Windows PC |
| Language | C# |

For a short MVP, avoid unnecessary render-pipeline or package complexity. Use simple sprite lighting and effects first.

### 6.2 Folder Structure

```text
Assets/
├── Art/
│   ├── Characters/
│   │   ├── Astronaut/
│   │   └── Animations/
│   ├── Environment/
│   │   ├── Background/
│   │   ├── Tiles/
│   │   └── Props/
│   ├── Hazards/
│   ├── UI/
│   └── VFX/
├── Audio/
│   ├── Music/
│   └── SFX/
├── Materials/
├── Prefabs/
│   ├── Player/
│   ├── Environment/
│   ├── Hazards/
│   └── UI/
├── Scenes/
│   ├── MainMenu.unity
│   ├── Level01.unity
│   ├── Level02.unity
│   └── Level03.unity
├── Scripts/
│   ├── Player/
│   ├── Gameplay/
│   ├── Environment/
│   └── UI/
└── Settings/
```

### 6.3 System Architecture

Keep systems modular and give each script one clear responsibility.

| Script | Responsibility |
|---|---|
| `PlayerController.cs` | Horizontal movement and jump input |
| `GravityController.cs` | Gravity inversion and cooldown |
| `GroundDetector.cs` | Floor and ceiling surface detection |
| `PlayerAnimation.cs` | Sprite orientation and animation |
| `HazardController.cs` | Hazard contact and death handling |
| `Checkpoint.cs` | Checkpoint activation |
| `GameManager.cs` | Global game state |
| `LevelManager.cs` | Scene transitions and restart |
| `ExitDoor.cs` | Level completion trigger |
| `UIManager.cs` | HUD, pause, game-over, and victory UI |
| `AudioManager.cs` | Music and sound effects |

Avoid placing all gameplay logic in one large player script.

### 6.4 Player Components

Recommended player GameObject components:

- `Transform`
- `SpriteRenderer`
- `Animator`
- `Rigidbody2D`
- `CapsuleCollider2D`
- `PlayerController`
- `GravityController`
- `GroundDetector`
- `PlayerAnimation`

Suggested `Rigidbody2D` settings:

| Property | Value |
|---|---|
| Body Type | Dynamic |
| Gravity Scale | 2.5 |
| Collision Detection | Continuous |
| Interpolate | Interpolate |
| Freeze Rotation Z | Enabled |

Tune collider dimensions to match the astronaut sprite.

### 6.5 Environment and Layers

Recommended layers:

- `Player`
- `Ground`
- `Hazard`
- `Checkpoint`
- `Exit`

Recommended collider setup:

- Floors, ceilings, and walls: `BoxCollider2D` or suitable non-trigger colliders.
- Laser and electric hazards: trigger colliders.
- Checkpoints and exits: trigger colliders.

Use explicit layer masks for ground detection and hazard logic.

### 6.6 Gravity Implementation Requirements

The gravity controller should:

1. Store the current gravity direction.
2. Check input and enforce switch cooldown.
3. Set the player's `Rigidbody2D.gravityScale` to positive or negative magnitude.
4. Update the player's logical up/down direction.
5. Coordinate with ground detection and jump logic.
6. Update visual orientation and HUD.
7. Handle velocity safely when switching.

**Important:** Reversing `gravityScale` alone is not sufficient. Ground detection, jump direction, animation, and collision behaviour must all follow the active gravity direction.

Use a consistent physics approach. Avoid changing Rigidbody2D velocity from unrelated scripts in conflicting update loops.

### 6.7 Scene Hierarchy

Each level should use a consistent hierarchy:

```text
Level01
├── Main Camera
├── Background
│   ├── Background_01
│   ├── Background_02
│   └── ParallaxController
├── Environment
│   ├── Floor
│   ├── Ceiling
│   ├── Walls
│   └── Platforms
├── Player
├── Hazards
├── Checkpoints
├── Exit
├── GameManager
└── Canvas
    ├── HUD
    ├── PauseMenu
    ├── GameOverPanel
    └── VictoryPanel
```

---

## 7. Audio Design

Audio is secondary to the core mechanics but helps establish atmosphere.

Suggested sounds:

| Event | Audio |
|---|---|
| Player movement | Soft suit footsteps |
| Jump | Short mechanical suit movement |
| Gravity switch | Electronic pulse / magnetic shift |
| Hazard contact | Electrical impact |
| Checkpoint | Confirmation beep |
| Exit | Airlock mechanism |
| Background | Low ambient spaceship hum |

Use royalty-free or properly licensed audio. Do not delay the core game to search for perfect sound assets.

---

## 8. Seven-Day Development Roadmap

### Day 1 — Project Setup and Player Foundation

Tasks:
- Create Unity 2D project.
- Create folder structure.
- Create placeholder astronaut.
- Configure Rigidbody2D and collider.
- Implement horizontal movement.
- Implement normal jump.

**Deliverable:** Player can move and jump on a basic test platform.

### Day 2 — Gravity Switch System

Tasks:
- Implement gravity inversion.
- Implement floor and ceiling detection.
- Make jump direction follow gravity.
- Add cooldown.
- Add astronaut visual orientation.
- Test switching near platforms and walls.

**Deliverable:** Player can reliably move between floor and ceiling without collision bugs.

### Day 3 — Level Design

Tasks:
- Build Level 1.
- Build Level 2.
- Build Level 3.
- Create floor, ceiling, wall, and platform prefabs.
- Add exit triggers.

**Deliverable:** All three levels are traversable with placeholder art.

### Day 4 — Hazards and Checkpoints

Tasks:
- Implement laser hazard.
- Implement death handling.
- Implement checkpoint activation.
- Implement respawn.
- Implement level transitions.

**Deliverable:** Hazards, checkpoints, and exits work reliably.

### Day 5 — UI and Game Flow

Tasks:
- Main Menu.
- Gameplay HUD.
- Gravity status indicator.
- Pause Menu.
- Game Over / respawn feedback.
- Level Complete.
- Victory screen.

**Deliverable:** Game can be played from the main menu through to the ending.

### Day 6 — Art, Lighting, and Audio

Tasks:
- Replace placeholder astronaut and environment assets.
- Add background layers and parallax.
- Add restrained lighting and glow.
- Add particles and visual feedback.
- Add music and sound effects.

**Deliverable:** The game communicates the Dark Atmospheric Sci-Fi art direction.

### Day 7 — QA and Final Build

Tasks:
- Test all three levels from start to finish.
- Test gravity switching on every relevant surface.
- Fix collision and respawn bugs.
- Test pause, restart, and scene transitions.
- Test 16:9 resolution.
- Build and test Windows executable.

**Deliverable:** A stable, playable Windows build.

---

## 9. AI-Assisted Development Workflow

Use an AI coding agent such as Cursor, Claude Code, or GitHub Copilot as an implementation assistant.

Recommended workflow:

1. Give the agent this GDD as the source of truth.
2. Ask it to inspect the existing Unity project before editing.
3. Assign one small, testable task at a time.
4. Ask it to list files created or modified.
5. Open the project in Unity and test the result.
6. Share exact Console errors or observed bugs with the agent.
7. Do not start the next system until the current system passes its acceptance test.
8. Keep version-control commits or backups after each working milestone.

### AI Coding Rules

- Do not implement the entire game in one response.
- Do not create duplicate managers or duplicate input systems.
- Do not silently change the design requirements.
- Do not use placeholder code that cannot compile.
- Do not assume scene references or Inspector assignments exist.
- Explain any manual Unity Editor setup.
- Keep scripts modular, readable, and compatible with the selected Unity version.
- Prioritize a stable playable MVP over optional polish.

---

## 10. Definition of Done — Acceptance Checklist

The MVP is complete when all of the following are true:

- [ ] Player can move left and right.
- [ ] Player can jump.
- [ ] Gravity can be inverted using Space.
- [ ] Player can stand on floors and ceilings.
- [ ] Jump direction follows active gravity.
- [ ] Gravity switching does not cause collider penetration or trapping.
- [ ] Laser hazards can kill the player.
- [ ] Checkpoint and respawn work.
- [ ] All three levels can be completed.
- [ ] Main Menu works.
- [ ] Pause Menu works.
- [ ] Victory screen appears after Level 3.
- [ ] Windows build launches and can be played from beginning to end.

---

## 11. Out of Scope for the Seven-Day MVP

Do not implement these unless all required features are finished early:

- Multiplayer.
- Inventory system.
- Weapons and combat.
- Complex enemy AI.
- Procedural level generation.
- Open-world exploration.
- Complex save/load system.
- Cinematic cutscenes.
- Large branching narrative.
- Advanced physics puzzles unrelated to gravity switching.

---

## 12. Recommended First Prototype

Before building the three production levels, create one small test room containing:

1. One astronaut.
2. One floor.
3. One ceiling.
4. Two walls.
5. One platform.
6. Gravity switching.
7. Jumping in both gravity directions.

### Prototype Acceptance Test

The prototype passes only when:

- The astronaut can move on the floor.
- The astronaut can jump away from the floor.
- Pressing Space reverses gravity.
- The astronaut safely attaches to the ceiling.
- The astronaut can move while upside down.
- The astronaut can jump away from the ceiling.
- Switching back returns the astronaut safely to the floor.
- Repeated switching does not cause collider penetration or unexpected physics behaviour.

**Do not proceed to full level production until this prototype passes.**

---

## 13. Master Prompt for AI Coding Agents

You are a senior Unity 2D game developer. Develop a complete, playable game called **Gravity Switch: Space Station** using this document as the source of truth.

### Project requirements

- Unity 6 or compatible LTS version.
- 2D Built-in Render Pipeline.
- Side-view puzzle platformer.
- Dark Atmospheric Sci-Fi visual direction.
- Astronaut protagonist.
- Windows PC target.
- Three short levels.
- Seven-day MVP scope.

### Core requirements

Implement player movement, jumping, personal gravity inversion, floor and ceiling detection, hazards, checkpoints, exits, level transitions, menus, HUD, and victory flow.

Gravity inversion must affect only the player's Rigidbody2D. Jump and surface detection must follow the current gravity direction. Ensure the player cannot become trapped in colliders during gravity changes.

### Implementation order

1. Inspect the project.
2. Set up folders and initial scene if needed.
3. Implement Day 1 only.
4. Report files created and Inspector setup.
5. Provide a test procedure.
6. Wait for the user to verify the result before proceeding to Day 2.

### Quality requirements

- Use modular C# scripts.
- Keep code readable and maintainable.
- Avoid unnecessary dependencies.
- Do not leave compile errors.
- Do not invent missing asset references.
- Explain any manual Unity Editor actions.
- Test each system before adding another.
- Prioritize a complete playable MVP over optional features.

**First task:** Inspect the Unity project and implement only the Day 1 player foundation: horizontal movement, jump, Rigidbody2D setup, and collider setup. Do not implement gravity switching until the player foundation has been tested.

---

**End of GDD**

Document version: 1.0  
Project: Gravity Switch: Space Station  
Purpose: Seven-day AI-assisted Unity development
