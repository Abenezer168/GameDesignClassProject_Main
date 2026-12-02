# The Data Heist: Cyberpunk 2D Auto-Runner

A 2D side-scrolling auto-runner made in Unity for our Game Design and Development class. You play Kai, a runner crossing the neon rooftops of Sector 7. Collect coins, jump over trash cans, slide under barriers, dodge scout drones and guards, and grab the **Data Shard** before you reach the end of the level. In Level 2 you break into Halcyon Tower and fight your way past the bodyguards.

## What's in the game
* **Main menu** with five buttons: **Play**, **Level 2** (unlocked after Level 1 is complete), **Shop**, **Options** and **Exit**.
* **Level 1 "Neon Rooftops":** the player runs automatically from left to right across ten rooftops.
* **Coins:** every coin you touch adds 1 to your coin count. Coins are saved when the run ends and can be spent in the Shop.
* **Double jump:** unlocks after collecting **30 coins** in a run and stays on until the run ends.
* **Enemies:** four scout drones that fly back and forth and shoot, and three guards who protect the Data Shard at the end. Bullets fly at chest height: jump over them or slide under them.
* **Obstacles:** trash cans (jump over them) and barriers (slide under them). Touching one costs 1 health.
* **Data Shard:** the goal of the level. You must collect it before reaching the finish.
* **Coin gates (Level 1):** two security gates that need **50** and **100** coins collected in the run. The force field is red while you don't have enough coins and turns green when you do. A warning above the gate shows how many coins it needs and how many you have. Reach a gate without enough coins and it's Game Over.
* **Low health warning:** "LOW HEALTH!" blinks next to the health bar when only 1 health is left.
* **Level 2 "Halcyon Tower":** first a night run across glass rooftops, then Kai runs through the door into the tower. Inside, the hallway has a low ceiling, so you can't jump over the **bodyguards**: they walk up and fight you. Punch them with **F**: land **3 punches** before a bodyguard lands **5** on you, or you are knocked out. The **Head of Security** (6 punches, boss music) drops a **keycard** that opens the **vault door** to the Data Shard. Taking the shard starts the **escape**: 14 seconds to reach the exit while red alarm lights flash. Also in Level 2: a **glass bridge** that breaks under you (jump!), moving **security lasers** (jump when low, slide when at chest height), **ceiling turrets** (slide under their shots) and an **air vent** full of coins (slide in).
* **Shop:** four items, each lasting for your next run only:
  * **Extra Health Bar** (100 coins): a second health bar.
  * **Shield** (100 coins): press **E** to cover Kai in a force field for **5 seconds** that blocks every hit. It then recharges for **15 seconds**. The HUD shows the seconds left, the recharge and when it is ready.
  * **Coin Magnet** (75 coins): coins near Kai fly to him.
  * **Rocket Boots** (60 coins): double jump from the start, without collecting 30 coins first.
* **Options:** music volume and sound effects volume sliders.
* **Screens:** Pause, Game Over (Retry / Main Menu) and Level Complete.
* **Health bar** at the top-left with the active Shop items under it, and coins and the Data Shard at the top-right.
* **Sound:** music for the menus, Level 1, Level 2 and the Head of Security fight; background ambience (wind and city on the roofs, a machine hum inside the tower); footsteps, landings and sound effects for every action, pickup, enemy and button (all free CC0 sounds). Music fades in and out, changes for the boss fight, and sounds muffled while paused.

## How to play
| Action | Key |
|---|---|
| Jump | Space or Up Arrow |
| Double jump | Space or Up Arrow again in the air (after 30 coins) |
| Slide | S or Down Arrow |
| Punch (Level 2 bodyguards) | F |
| Shield (if bought in the Shop) | E |
| Pause | Escape |

You start with one health bar (3 health), or two health bars (6 health) if you bought the extra bar in the Shop. You lose a health point when you touch a trash can, a barrier, a drone, a guard or a bullet, and after a hit you can't be hurt again for a moment. The run ends when your health reaches 0, when you fall between the rooftops, or when a bodyguard punches you 5 times before you beat him.

## Built with
* **Unity 6.3** (version 6000.3.22f1). Please use this exact version.
* **C#** with Unity's 2D physics (`Rigidbody2D`, `BoxCollider2D`, triggers) and the **Input System**
* **UGUI** for the menus and the HUD
* **GitHub** for version control

## Running it
1. Open the project in **Unity 6000.3.22f1**.
2. Open `Assets/DataHeist/Scenes/MainMenu` and press **Play**.

## Where to find things
All 20 scripts are in `Assets/DataHeist/Scripts/`.

| I want to change... | Open this file |
|---|---|
| Running, jumping, double jump (30 coins), sliding, punching, Shop items, health, what happens when the player touches something | `PlayerController.cs` |
| Bodyguards and the Head of Security (Level 2) | `Bodyguard.cs` |
| Moving lasers, the glass bridge, the keycard, the vault door (Level 2) | `LaserBeam.cs`, `GlassFloor.cs`, `Keycard.cs`, `VaultDoor.cs` |
| Sounds, music or ambience that change when the player runs past a spot | `SoundZone.cs` |
| Falling steel blocks / red health coins | `FallingObstacle.cs` / `HealthCoin.cs` |
| Drones, guards, bombers and ceiling turrets (moving and shooting, bullet speed) | `EnemyController.cs` |
| Coins count, Data Shard, camera, health bars and text on screen, sound effects, pause, game over, level complete | `GameManager.cs` |
| Saved coins, Data Shard, Shop items, music and sound volume | `SaveManager.cs` |
| Music volume, button click sound | `SceneAudio.cs` |
| Shop / Options pages | `ShopMenu.cs` / `OptionsMenu.cs` |
| Menu buttons (load a scene, quit) | `ButtonManagerScript.cs` |
| The Shield's force field (E, 5 s on, 15 s recharge) | `PlayerShieldAbility.cs` |
| Coin gates and their warnings (Level 1) | `CoinGate.cs`, `GateWarning.cs` |
| Flip-book animation of coins, drones, guards, bullets | `SimpleAnimation.cs` |
| Where objects are placed in a level | `Assets/DataHeist/Scenes/Level1.unity` or `Level2.unity` (open it in Unity) |
| Pictures and sounds | `Assets/DataHeist/Art/` |

## More
* **How the code works:** `Assets/DataHeist/README_DataHeist.md` explains every script.
* **Project layout and conventions:** `DEVELOPER_GUIDE.md`.
* **Audio credits:** `Assets/DataHeist/Art/Audio/CREDITS.txt` (all music is CC0).
