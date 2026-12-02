# Developer Guide

How the project is laid out and how to change it.

## Project

"The Data Heist" is a 2D auto-runner for a Game Design class. Unity **6000.3.22f1** (don't upgrade), the Input System package, and UGUI. The game is made of short `MonoBehaviour` scripts that use Unity's own 2D physics.

## Repository layout

Everything the game uses is inside `Assets/DataHeist/`:

```
Assets/DataHeist/
├── Scenes/      MainMenu (first scene), Level1, Level2, Level3, Ending, Shop, Options
├── Scripts/     PlayerController, Bodyguard, EnemyController, FallingObstacle, HealthCoin,
│                SoundZone, LaserBeam, GlassFloor, Keycard, VaultDoor, GameManager, SaveManager, SceneAudio, ShopMenu, OptionsMenu,
│                SimpleAnimation, ButtonManagerScript, PlayerShieldAbility, CoinGate, GateWarning, MainMenu, MenuButton,
│                MissionSelect, CharacterSelect, Guardian, ElectricFloor, Checkpoint, ShutdownSequence, Ending
├── Art/
│   ├── Characters/  kai (the player), guard (enemy), bodyguard (Level 2)
│   ├── Enemies/     scout drone, bullet
│   ├── Pickups/     coin (byte), Data Shard
│   ├── Obstacles/   trash can, barrier, finish pad
│   ├── Tiles/       rooftops, building walls, glass tower and tower hallway
│   ├── Decor/       screens, server racks, cameras, signs and alarm lights inside the tower
│   ├── Parallax/    sky and city background
│   ├── Fonts/       PressStart2P pixel font
│   └── Audio/       Music, SFX, Ambience, CREDITS.txt
├── Prefabs/     Bolt (bullet), NoFriction (player physics material)
└── README_DataHeist.md   what every script does
```

The only other files in `Assets/` are `DefaultVolumeProfile.asset` and `UniversalRenderPipelineGlobalSettings.asset`, which Unity's render pipeline needs.

## Scenes and objects

Everything in a level is a normal GameObject you can see in the Hierarchy and edit in the Inspector:

- **Player:** `Rigidbody2D`, `BoxCollider2D` (with the `NoFriction` material) and `PlayerController`. Its `GroundCheck` child sits at the feet.
- **Rooftops:** one object per roof with a `BoxCollider2D` on the **Ground** layer (layer 6).
- **Coins**, **Obstacles** (trash cans and barriers on the **Obstacle** layer, layer 7), **Enemies** (drones and guards; in Level 2 also the bodyguards), the **DataShard** and the **FinishLine**.
- **SoundZones** (Level 2): empty objects with `SoundZone`; when the player runs past one it plays a sound, or changes the music or the ambience.
- **Level 2 only:** **Building** (the tower's pictures: back wall, upper floors, doors, screens, servers, cameras, alarm lights). The tower's `Ceiling` and `FrontWall` are under **Rooftops** with solid colliders on the Ground layer, so Kai can't jump over the bodyguards.
- **Level 3** has the same objects as Level 2, plus **FinalShutdown** (the checkpoint beacon and the terminal), the `CentralSecurityGuardian` under **Enemies** (its Shield, OverheadLaser, LaserPreview and LowCannon are children), `ElectricFloor` strips under **Obstacles**, and the `ShutdownPanel` in the HUD. The DataShard starts switched off: the Guardian turns it on when it is beaten.
- **Menu flow:** Main Menu → Missions page → Character page → the level (no loading screen). All three pages are in the `MainMenu` scene (`HomePage`, `MissionsPage`, `CharactersPage`).
- **Characters:** the Player in each level has the `looks` list (Kai, Cipher, Titan pictures), an `AbilityEffect` child (the ring) and an `AbilityText` line in the HUD. To add a character, add its pictures to `looks` in every level and a card to `CharactersPage`, and its unlock rule to `SaveManager.IsCharacterUnlocked`.
- **Progression:** a mission unlocks when the Data Shard of the mission before is saved. Each level's GameManager has `nextLevelName` (Level1 -> Level2 -> Level3) and `nextMissionTitle`. Level 3 ends with the `Ending` scene.
- **GameManager** (also moves the camera and updates the HUD), **HUD** (canvas with the text, health bars and screens), **Music**, **SceneAudio**, **Main Camera** (the background pictures are its children).

To add a coin, duplicate an existing coin and move it. The same works for trash cans, barriers, enemies, bodyguards and sound zones. An enemy's `FirePoint` child sets where its bullets start.

## Conventions

- Keep scripts short and easy to explain. Prefer `Start()`, `Update()`, `OnTriggerEnter2D()`, simple fields and `if` statements.
- Pickups, obstacles, enemies and bullets use **trigger** colliders. Only the rooftops are solid.
- Objects are recognised by **tag**: `Coin`, `DataShard`, `Obstacle`, `Enemy`, `Bullet`. `PlayerController.OnTriggerEnter2D()` checks the tag and decides what happens; new coins, obstacles or enemies just need the right tag. Bodyguards are the exception: a solid collider and the `Bodyguard` script, found by Kai's punch.
- Damage always goes through `PlayerController.TakeDamage()`, which has the safe time after a hit and the Shield.
- Sound effects go through `GameManager.instance.PlaySound(clip)`; the clip is a field filled in the Inspector. Button clicks come from `SceneAudio`, the Shop's buy sound from `ShopMenu`.
- Saved data always goes through `SaveManager` (PlayerPrefs keys: `TotalCoins`, `DataShard_<level>`, `Item_HealthBar`, `Item_Shield`, `Item_Magnet`, `Item_Boots`, `MusicVolume`, `SoundVolume`, `GameComplete`, `Character`).
- Coins from a run are saved once, when the run ends (Game Over or Level Complete). Shop items are used up at the same moment.
- A `MonoBehaviour` must live in a `.cs` file with the same name as the class, or the scene loses the reference.

## Testing

Play the game from `MainMenu` in the editor and check the Console for errors. Things worth checking after a change: all menu buttons, the HUD line, coins, the double jump at 30 coins, sliding under a barrier, touching a drone, a drone's bullet, the Data Shard, Game Over, Retry, Level Complete, Next Level, that coins appear in the Shop, each Shop item, the Shield (E), both coin gates with and without enough coins, the low health warning, in Level 2 punching a bodyguard (F) and beating the Head of Security, the Missions page (locked missions, Start, back), and in Level 3 the electrified floor, the checkpoint (die after it and Retry), each Guardian attack (jump the low shot, slide under the laser, punch the open core), the shutdown screen and the ending (also skipping it), the character page (locked characters, Back, Play Game), Cipher's pulse near a laser and a turret, Titan's Power Strike on a barrier and a bodyguard, Retry keeping the character, and Next Level opening the character page.
