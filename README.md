# The Data Heist: Cyberpunk 2D Auto-Runner

A 2D side-scrolling auto-runner made in Unity for our Game Design and Development class. You play Kai, a runner crossing the neon rooftops of Sector 7. Collect coins, jump over trash cans, slide under barriers, dodge scout drones and guards, and grab the **Data Shard** before you reach the end of the level. In Level 2 you break into Halcyon Tower and fight your way past the bodyguards. In Level 3 you take the last shard from the Central Security Guardian and shut the network down.

## What's in the game
* **Main menu:** a neon title screen with **Play Game**, **Shop**, **Options** and **Exit**, and your saved coins. Use the mouse or the Up/Down arrows and Enter.
* **Missions page:** Play Game opens it. The three missions are cards (01 Neon Rooftops, 02 Halcyon Tower, 03 The Final Shutdown) with a picture, difficulty and description. Pick one with the arrows (or A/D, or by clicking the side cards) and press **Start** (Enter). A mission is **locked** until you finish the one before it. Escape or the back button returns to the menu.
* **Character page:** Start opens it. Pick **Kai**, **Cipher** or **Titan** (arrows, A/D or click a card; the chosen one runs on its card) and press **Play Game** to go straight into the mission. Back returns to the Missions page. The game remembers your character: Retry keeps it, and Next Level opens this page for the next mission.
* **Characters:** all three run, jump, slide and punch the same way and get the double jump at 30 coins, so each can finish every level.
  * **Kai** (free): the original runner.
  * **Cipher, the hacker** (unlocks after Mission 01): **System Override** (W). A 3-second cyan pulse switches off nearby drones, gunners, turrets and lasers (they can't shoot or hurt) and pulls in coins. Recharges in 15 seconds.
  * **Titan, the enforcer** (unlocks after Mission 02): **Power Strike** (W). A punch that counts twice (bodyguards, the Guardian's open core) with an orange shockwave that knocks out drones and gunners and breaks trash cans and barriers. Recharges in 12 seconds.
* **Level 1 "Neon Rooftops":** the player runs automatically from left to right across ten rooftops.
* **Coins:** every coin you touch adds 1 to your coin count. Coins are saved when the run ends and can be spent in the Shop.
* **Double jump:** unlocks after collecting **30 coins** in a run and stays on until the run ends.
* **Enemies:** four scout drones that fly back and forth and shoot, and three guards who protect the Data Shard at the end. Bullets fly at chest height: jump over them or slide under them.
* **Obstacles:** trash cans (jump over them) and barriers (slide under them). Touching one costs 1 health.
* **Data Shard:** the goal of the level. You must collect it before reaching the finish.
* **Coin gates (Level 1):** two security gates that need **50** and **100** coins collected in the run. The force field is red while you don't have enough coins and turns green when you do. A warning above the gate shows how many coins it needs and how many you have. Reach a gate without enough coins and it's Game Over.
* **Low health warning:** "LOW HEALTH!" blinks next to the health bar when only 1 health is left.
* **Messages:** short messages in the middle of the screen for big moments (DOUBLE JUMP UNLOCKED, DATA SHARD SECURED, KEYCARD ACQUIRED, VAULT UNLOCKED, CHECKPOINT). Drones, guards and turrets flash red just before they shoot. Bosses show their name and a health bar at the bottom. The Level Complete screen names the mission you just unlocked.
* **Level 2 "Halcyon Tower":** first a night run across glass rooftops, then Kai runs through the door into the tower. Inside, the hallway has a low ceiling, so you can't jump over the **bodyguards**: they walk up and fight you. Punch them with **F**: land **3 punches** before a bodyguard lands **5** on you, or you are knocked out. The **Head of Security** (6 punches, boss music) drops a **keycard** that opens the **vault door** to the Data Shard. Taking the shard starts the **escape**: 14 seconds to reach the exit while red alarm lights flash. Also in Level 2: a **glass bridge** that breaks under you (jump!), moving **security lasers** (jump when low, slide when at chest height), **ceiling turrets** (slide under their shots) and an **air vent** full of coins (slide in).
* **Level 3 "The Final Shutdown":** the whole city is in lockdown (red sky). Kai crosses five rooftops, runs into the tower's entrance (cameras, lasers, a gunner), down a security corridor (bodyguards, falling metal, a turret) and into the **data center**, where strips of **electrified floor** spark as a warning and then turn on (jump over them). A **checkpoint** before the boss means Retry starts there.
* **The Central Security Guardian** (final boss) stands behind an energy shield and repeats three attacks, each shown before it happens: its low cannon flashes orange, then fires along the floor (**jump**); a dashed line shows where its laser will be, then the laser fires (**slide**); then the shield drops and its cyan core opens (run in and **punch** it with F, up to 3 hits). The shield comes back and pushes Kai away. After 9 hits it drops the final Data Shard.
* **Shutdown and ending:** at the terminal the three shards join into the shutdown key, a progress bar uploads it and the network shuts down (the game saves that the campaign is complete). The ending shows the city at dawn with captions, fireworks and the credits. Press Escape, Enter, Space or click to skip it.
* **Shop:** four items, each lasting for your next run only:
  * **Extra Health Bar** (100 coins): a second health bar.
  * **Shield** (100 coins): press **E** to cover Kai in a force field for **5 seconds** that blocks every hit. It then recharges for **15 seconds**. The HUD shows the seconds left, the recharge and when it is ready.
  * **Coin Magnet** (75 coins): coins near Kai fly to him.
  * **Rocket Boots** (60 coins): double jump from the start, without collecting 30 coins first.
* **Options:** music volume and sound effects volume sliders.
* **Screens:** Pause, Game Over (Retry / Main Menu) and Level Complete.
* **Health bar** at the top-left with the active Shop items under it, and coins and the Data Shard at the top-right. The mission you are playing (for example MISSION 01 / NEON ROOFTOPS) is shown at the top in the middle.
* **Sound:** music for the menus, Level 1, Level 2, Level 3 and the boss fights; background ambience (wind and city on the roofs, a machine hum inside the tower); footsteps, landings and sound effects for every action, pickup, enemy and button (all free CC0 sounds). Music fades in and out, changes for the boss fight, and sounds muffled while paused.

## How to play
| Action | Key |
|---|---|
| Jump | Space or Up Arrow |
| Double jump | Space or Up Arrow again in the air (after 30 coins) |
| Slide | S or Down Arrow |
| Punch (bodyguards, the Guardian's open core) | F |
| Shield (if bought in the Shop) | E |
| Character ability (Cipher, Titan) | W |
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
All 28 scripts are in `Assets/DataHeist/Scripts/`.

| I want to change... | Open this file |
|---|---|
| Running, jumping, double jump (30 coins), sliding, punching, Shop items, health, what happens when the player touches something, the character's pictures and the W abilities | `PlayerController.cs` |
| The character page (cards, locking, Play Game) | `CharacterSelect.cs` |
| Bodyguards and the Head of Security (Level 2) | `Bodyguard.cs` |
| Moving lasers, the glass bridge, the keycard, the vault door (Level 2) | `LaserBeam.cs`, `GlassFloor.cs`, `Keycard.cs`, `VaultDoor.cs` |
| Sounds, music or ambience that change when the player runs past a spot | `SoundZone.cs` |
| Falling steel blocks / red health coins | `FallingObstacle.cs` / `HealthCoin.cs` |
| Drones, guards, bombers and ceiling turrets (moving and shooting, bullet speed) | `EnemyController.cs` |
| Coins count, Data Shard, camera, health bars and text on screen, messages, boss bar, checkpoint, sound effects, pause, game over, level complete | `GameManager.cs` |
| Saved coins, Data Shard, Shop items, music and sound volume | `SaveManager.cs` |
| Music volume, button click sound | `SceneAudio.cs` |
| Shop / Options pages | `ShopMenu.cs` / `OptionsMenu.cs` |
| Menu buttons (load a scene, quit) | `ButtonManagerScript.cs` |
| The home page and its buttons lighting up | `MainMenu.cs`, `MenuButton.cs` |
| The Missions page (cards, locking, Start) | `MissionSelect.cs` |
| The Guardian boss, electrified floor, checkpoint (Level 3) | `Guardian.cs`, `ElectricFloor.cs`, `Checkpoint.cs` |
| The network shutdown screen / the ending and credits | `ShutdownSequence.cs` / `Ending.cs` |
| The Shield's force field (E, 5 s on, 15 s recharge) | `PlayerShieldAbility.cs` |
| Coin gates and their warnings (Level 1) | `CoinGate.cs`, `GateWarning.cs` |
| Flip-book animation of coins, drones, guards, bullets | `SimpleAnimation.cs` |
| Where objects are placed in a level | `Assets/DataHeist/Scenes/Level1.unity`, `Level2.unity` or `Level3.unity` (open it in Unity) |
| Pictures and sounds | `Assets/DataHeist/Art/` |

## More
* **How the code works:** `Assets/DataHeist/README_DataHeist.md` explains every script.
* **Project layout and conventions:** `DEVELOPER_GUIDE.md`.
* **Audio credits:** `Assets/DataHeist/Art/Audio/CREDITS.txt` (all music is CC0).
