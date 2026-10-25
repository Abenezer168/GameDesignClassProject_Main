# Developer Guide

How the project is laid out and how to change it.

## Project

"The Data Heist" is a 2D auto-runner for a Game Design class. Unity **6000.3.22f1** (don't upgrade), the Input System package, and UGUI. The game is made of short `MonoBehaviour` scripts that use Unity's own 2D physics.

## Repository layout

Everything the game uses is inside `Assets/DataHeist/`:

```
Assets/DataHeist/
├── Scenes/      MainMenu (first scene), Level1, Shop, Options
├── Scripts/     PlayerController, EnemyController, GameManager, SaveManager, SceneAudio,
│                ShopMenu, OptionsMenu, SimpleAnimation, ButtonManagerScript
├── Art/
│   ├── Characters/  kai (the player), guard (enemy)
│   ├── Enemies/     scout drone, bullet
│   ├── Pickups/     coin (byte), Data Shard
│   ├── Obstacles/   trash can, barrier, finish pad
│   ├── Tiles/       rooftops and building walls
│   ├── Parallax/    sky and city background
│   ├── Fonts/       PressStart2P pixel font
│   └── Audio/       Music, SFX, CREDITS.txt
├── Prefabs/     Bolt (bullet), NoFriction (player physics material)
└── README_DataHeist.md   what every script does
```

The only other files in `Assets/` are `DefaultVolumeProfile.asset` and `UniversalRenderPipelineGlobalSettings.asset`, which Unity's render pipeline needs.

## Scenes and objects

Everything in a level is a normal GameObject you can see in the Hierarchy and edit in the Inspector:

- **Player:** `Rigidbody2D`, `BoxCollider2D` (with the `NoFriction` material) and `PlayerController`. Its `GroundCheck` child sits at the feet.
- **Rooftops:** one object per roof with a `BoxCollider2D` on the **Ground** layer (layer 6).
- **Coins**, **Obstacles** (trash cans and barriers on the **Obstacle** layer, layer 7), **Enemies** (4 scout drones and 3 guards), the **DataShard** and the **FinishLine**.
- **GameManager** (also moves the camera and updates the HUD), **HUD** (canvas with the text, health bars and screens), **Music**, **SceneAudio**, **Main Camera** (the background pictures are its children).

To add a coin, duplicate an existing coin and move it. The same works for trash cans, barriers and enemies. An enemy's `FirePoint` child sets where its bullets start.

## Conventions

- Keep scripts short and easy to explain. Prefer `Start()`, `Update()`, `OnTriggerEnter2D()`, simple fields and `if` statements.
- Pickups, obstacles, enemies and bullets use **trigger** colliders. Only the rooftops are solid.
- Objects are recognised by **tag**: `Coin`, `DataShard`, `Obstacle`, `Enemy`, `Bullet`. `PlayerController.OnTriggerEnter2D()` checks the tag and decides what happens; new coins, obstacles or enemies just need the right tag.
- Damage always goes through `PlayerController.TakeDamage()`, which has the safe time after a hit.
- Saved data always goes through `SaveManager` (PlayerPrefs keys: `TotalCoins`, `ExtraHealthBars`, `DataShard_<level>`, `MusicVolume`).
- Coins from a run are saved once, when the run ends (Game Over or Level Complete).
- A `MonoBehaviour` must live in a `.cs` file with the same name as the class, or the scene loses the reference.

## Testing

Play the game from `MainMenu` in the editor and check the Console for errors. Things worth checking after a change: all four menu buttons, the HUD line, coins, the double jump at 30 coins, sliding under a barrier, attacking a drone, a drone's bullet, the Data Shard, Game Over, Retry, Level Complete and that coins appear in the Shop.
