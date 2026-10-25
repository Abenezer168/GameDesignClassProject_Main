# The Data Heist: Cyberpunk 2D Auto-Runner

A 2D side-scrolling auto-runner made in Unity for our Game Design and Development class. You play Kai, a runner crossing the neon rooftops of Sector 7. Collect coins, jump over trash cans, slide under barriers, fight scout drones and guards, and grab the **Data Shard** before you reach the end of the level.

## What's in the game
* **Main menu** with four buttons: **Play**, **Shop**, **Options** and **Exit**.
* **Level 1 "Neon Rooftops":** the player runs automatically from left to right across ten rooftops.
* **Coins:** every coin you touch adds 1 to your coin count. Coins are saved when the run ends and can be spent in the Shop.
* **Double jump:** unlocks after collecting **30 coins** in a run and stays on until the run ends.
* **Enemies:** four scout drones that fly back and forth and shoot, and three guards who protect the Data Shard at the end. Bullets fly at chest height: jump over them or slide under them.
* **Obstacles:** trash cans (jump over them) and barriers (slide under them). Touching one costs 1 health.
* **Data Shard:** the goal of the level. You must collect it before reaching the finish.
* **Shop:** buy an extra health bar for 100 coins. Your next run shows 2 health bars; when that run ends you are back to one bar until you buy another.
* **Options:** a music volume slider.
* **Screens:** Pause, Game Over (Retry / Main Menu) and Level Complete.
* **Health bar** at the top-left, and coins and the Data Shard at the top-right.
* **Sound:** music in the menus and the level, sound effects for every action and click sounds on the buttons (free CC0 sounds from Kenney.nl and OpenGameArt.org).

## How to play
| Action | Key |
|---|---|
| Jump | Space or Up Arrow |
| Double jump | Space or Up Arrow again in the air (after 30 coins) |
| Slide | S or Down Arrow |
| Attack | J or Left Mouse Click |
| Pause | Escape |

You start with one health bar (3 health), or two health bars (6 health) if you bought the extra bar in the Shop. You lose a health point when you touch a trash can, a barrier, a drone, a guard or a bullet, and after a hit you can't be hurt again for a moment. The run ends when your health reaches 0 or you fall between the rooftops.

## Built with
* **Unity 6.3** (version 6000.3.22f1). Please use this exact version.
* **C#** with Unity's 2D physics (`Rigidbody2D`, `BoxCollider2D`, triggers) and the **Input System**
* **UGUI** for the menus and the HUD
* **GitHub** for version control

## Running it
1. Open the project in **Unity 6000.3.22f1**.
2. Open `Assets/DataHeist/Scenes/MainMenu` and press **Play**.

## Where to find things
All 9 scripts are in `Assets/DataHeist/Scripts/`.

| I want to change... | Open this file |
|---|---|
| Running, jumping, double jump (30 coins), sliding, attacking, health, what happens when the player touches something | `PlayerController.cs` |
| Drones and guards (moving and shooting, bullet speed) | `EnemyController.cs` |
| Coins count, Data Shard, camera, health bars and text on screen, pause, game over, level complete | `GameManager.cs` |
| Saved coins, Data Shard, bought health bar, music volume | `SaveManager.cs` |
| Music volume and button click sounds | `SceneAudio.cs` |
| Shop / Options pages | `ShopMenu.cs` / `OptionsMenu.cs` |
| Menu buttons (load a scene, quit) | `ButtonManagerScript.cs` |
| Flip-book animation of coins, drones, guards, bullets | `SimpleAnimation.cs` |
| Where objects are placed in the level | `Assets/DataHeist/Scenes/Level1.unity` (open it in Unity) |
| Pictures and sounds | `Assets/DataHeist/Art/` |

## More
* **How the code works:** `Assets/DataHeist/README_DataHeist.md` explains every script.
* **Project layout and conventions:** `DEVELOPER_GUIDE.md`.
* **Audio credits:** `Assets/DataHeist/Art/Audio/CREDITS.txt` (all sounds and music are CC0).
