# Developer Guide

How the project is set up and where to change things.

## Project

"The Data Heist" is a 2D runner for a Game Design class, made with Unity **6000.3.22f1** (please don't upgrade), the Input System package and UGUI. The game is made of short `MonoBehaviour` scripts that use Unity's own 2D physics.

## Folders

Everything the game uses is inside `Assets/DataHeist/`:

```
Assets/DataHeist/
├── Audio/       Music, SFX, Ambience and CREDITS.txt
├── Fonts/       PressStart2P pixel font and its license
├── Prefabs/     Bolt (bullet), Bomb, NoFriction (the player's physics material)
├── Scenes/      MainMenu (first scene), Level1, Level2, Level3, Ending, Shop, Options
├── Scripts/     all game scripts (see the table below)
└── Sprites/
    ├── Characters/  Kai, Cipher, Titan and the ability ring
    ├── Enemies/     drones, bullets, Guard, Bodyguard and the Guardian boss
    ├── Obstacles/   trash can, barrier, steel block, gates, lasers, electric floor
    ├── Pickups/     coins, health coins, Data Shard, keycard
    ├── Tiles/       rooftops, building walls, tower hallway
    ├── Decor/       screens, servers, cameras, signs, terminal, fireworks
    ├── Parallax/    sky and city background layers
    └── UI/          mission pictures, cards and arrows for the menus
```

The only other files in `Assets/` are `DefaultVolumeProfile.asset` and `UniversalRenderPipelineGlobalSettings.asset`, which the render pipeline needs. The `Screenshots/` folder in the project root is only used by the README.

## Scripts

| What it does | Script |
|---|---|
| Running, jumping, sliding, swimming, punching, health, Shop items, the W abilities, the character's pictures | `PlayerController.cs` |
| The Shield bought in the Shop (E key) | `PlayerShieldAbility.cs` |
| Coins, Data Shard, camera, HUD, notices, boss bar, checkpoint, sounds, pause, Game Over, Level Complete | `GameManager.cs` |
| Saved coins, Data Shards, Shop items, character, volume | `SaveManager.cs` |
| Drones, guards, bombers and ceiling turrets | `EnemyController.cs` |
| Bodyguards and the Head of Security | `Bodyguard.cs` |
| The Security Guardian boss | `Guardian.cs` |
| Obstacles: falling block, moving laser, glass bridge, electric floor | `FallingObstacle.cs`, `LaserBeam.cs`, `GlassFloor.cs`, `ElectricFloor.cs` |
| Coin gates and their warnings (Level 1) | `CoinGate.cs`, `GateWarning.cs` |
| Health coins, keycard, vault door, checkpoint | `HealthCoin.cs`, `Keycard.cs`, `VaultDoor.cs`, `Checkpoint.cs` |
| Music, ambience and button clicks / sounds that change at a spot | `SceneAudio.cs` / `SoundZone.cs` |
| Home page, mission page, character page, menu button colors | `MainMenu.cs`, `MissionSelect.cs`, `CharacterSelect.cs`, `MenuButton.cs` |
| Shop and Options pages | `ShopMenu.cs`, `OptionsMenu.cs` |
| Loading scenes and quitting from buttons | `ButtonManagerScript.cs` |
| Level 3 shutdown screen / the ending and credits | `ShutdownSequence.cs` / `Ending.cs` |
| Flip-book animation for coins, drones and bullets | `SimpleAnimation.cs` |

## Scenes and Objects

Everything in a level is a normal GameObject you can see in the Hierarchy and edit in the Inspector:

- **Player:** `Rigidbody2D`, `BoxCollider2D` (with the `NoFriction` material) and `PlayerController`. Its `GroundCheck` child sits at the feet, and it has the `looks` list with the pictures of all three characters.
- **Rooftops:** one object per roof with a `BoxCollider2D` on the **Ground** layer. Inside the towers, the `Ceiling` and `FrontWall` are solid too, so the player can't jump over the bodyguards.
- **Coins**, **Obstacles**, **Enemies**, the **DataShard** and the **FinishLine**.
- **SoundZones:** empty objects with `SoundZone`. When the player runs past one, it plays a sound or changes the music or ambience.
- **Level 3** also has **FinalShutdown** (the checkpoint and the terminal), the `CentralSecurityGuardian` under **Enemies**, the `ElectricFloor` strips and the `ShutdownPanel` in the HUD. Its DataShard starts switched off; the Guardian turns it on when beaten.
- **GameManager**, **HUD** (the canvas with text, health bars and screens), **SceneAudio** and **Main Camera** (the background layers are its children).
- **Menu flow:** Main Menu → Missions page → Character page → the level. All three pages are in the `MainMenu` scene.
- **Progression:** a mission unlocks when the Data Shard of the one before it is saved. Each level's GameManager has `nextLevelName` and `nextMissionTitle`. Level 3 ends with the `Ending` scene.

To add a coin, duplicate an existing coin and move it. The same works for obstacles, enemies, bodyguards and sound zones.

## Conventions

- Keep scripts short and easy to explain. Use `Start()`, `Update()`, `OnTriggerEnter2D()`, simple fields and `if` statements.
- Pickups, obstacles, enemies and bullets use **trigger** colliders and a **tag** (`Coin`, `DataShard`, `Obstacle`, `Enemy`, `Bullet`). `PlayerController.OnTriggerEnter2D()` checks the tag. Bodyguards are the exception: they have a solid collider.
- Damage always goes through `PlayerController.TakeDamage()`, which has the safe time after a hit and the Shield.
- Sound effects go through `GameManager.instance.PlaySound(clip)`.
- Saved data always goes through `SaveManager` (PlayerPrefs keys: `TotalCoins`, `DataShard_<level>`, `Item_HealthBar`, `Item_Shield`, `Item_Magnet`, `Item_Boots`, `Character`, `MusicVolume`, `SoundVolume`, `GameComplete`).
- Coins are saved once, when a run ends. Shop items are used up at the same moment.
- A `MonoBehaviour` must be in a `.cs` file with the same name as the class, or the scene loses the reference.
- When moving or renaming assets, do it inside Unity (or move the `.meta` file together with the asset), so scene references are kept.

## Testing

Play the game from `MainMenu` in the editor and watch the Console for errors. Things worth checking after a change: the menu buttons, the Missions and character pages (locked items, Back), coins and the double jump at 30 coins, sliding, punching, the Data Shard, Game Over, Retry, Level Complete and Next Level, each Shop item, both coin gates, the Level 2 bodyguards, Head of Security, vault and escape, the Level 3 electric floor, checkpoint and Guardian, the shutdown screen and the ending, and Cipher's and Titan's abilities.
