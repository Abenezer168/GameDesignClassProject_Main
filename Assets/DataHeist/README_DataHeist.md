# The Data Heist: How the Code Works

This guide explains the 17 scripts in `Assets/DataHeist/Scripts/` in plain language.

## The big picture

* The **player** has a `Rigidbody2D`, so Unity's physics engine handles gravity and landing on the rooftops.
* Coins, the Data Shard, trash cans, barriers, enemies and bullets have **trigger colliders** and a **tag** (`Coin`, `DataShard`, `Obstacle`, `Enemy`, `Bullet`). When the player touches one, Unity calls `OnTriggerEnter2D()` in `PlayerController`, which checks the tag and decides what happens.
* **Bodyguards** (Level 2) are different: they have a **solid** collider, so the player can't run through them and has to punch them.
* The **GameManager** runs the level (coins, Data Shard, camera, screen, sounds, game over), and **SaveManager** stores progress between runs with `PlayerPrefs`.

## PlayerController.cs (everything the player does)
* **Running:** `FixedUpdate()` sets the sideways speed to `moveSpeed` at every physics step, so the player always runs to the right.
* **Jumping:** Space or Up Arrow calls `Jump()`. On the ground (or less than 0.1 s after running off an edge) it jumps with `jumpForce`. In the air it double jumps with `doubleJumpForce`, but only if `canDoubleJump` is true: after collecting `coinsForDoubleJump` (30) coins in the run, or from the start with the Rocket Boots.
* **Sliding:** S or Down Arrow makes the hit box shorter for `slideTime`, so the player fits under barriers and bullets. `CanStandUp()` checks there is room before standing up again.
* **Swimming:** in the pool (the "Water" layer) the player is slower and a jump becomes a swim stroke.
* **Punching:** F calls `Punch()`. It looks for colliders in a small circle in front of Kai (`Physics2D.OverlapCircleAll`) and calls `TakeHit()` on every `Bodyguard` it finds.
* **Shop items:** `Start()` asks SaveManager what was bought. `hasShield` lets E switch on the force field (see PlayerShieldAbility); while `shieldActive` is true, `TakeDamage()` and `HitByBodyguard()` block every hit. `hasMagnet` makes `PullCoins()` move every coin within `magnetRange` towards Kai. `hasBoots` turns on the double jump.
* **Touching things:** `OnTriggerEnter2D()`: a `Coin` or the `DataShard` is collected, a `Bullet` is removed and hurts, an `Enemy` or `Obstacle` hurts.
* **Health:** one health bar holds `maxHealth` (3). `healthBars` is 2 if the extra bar was bought in the Shop. `TakeDamage()` (public, so bodyguards can call it) removes 1 health and starts `safeTime` (1.25 s) during which the player can't be hurt again. At 0 health, or after falling between the roofs, the run ends.
* **Sounds:** jump, double jump, slide, punch, hurt, shield and landing sounds play through `GameManager.instance.PlaySound()`. In `Animate()`, a random sound from `footstepSounds` plays each time a foot touches the roof (run pictures 0 and 4).
* **Animation:** `Animate()` shows the run, jump, fall, slide or punch pictures, 12 per second. After a bodyguard's punch, Kai flashes red.

## Bodyguard.cs (Level 2 fights)
* A bodyguard stands in the hallway with a solid hit box that reaches the ceiling, so Kai can't run past or jump over him.
* **He fights:** when Kai is within `noticeRange` he walks towards him, and when Kai is within `reach` he punches every `punchInterval` seconds by calling `player.HitByBodyguard()` (Kai flashes red).
* **The rule:** Kai must punch him 3 times (`health`) before he punches Kai 5 times (`hitsToKnockOut`). He counts his own punches in `hitsOnKai`; on the 5th, `GameOver("The bodyguard knocked you out!")`. His punches don't use the health bar, and the Shield blocks one of them.
* `TakeHit()` is called by Kai's punch: 1 health off, a red flash, a small push back and a sound. At 0 health he gives `coinReward` coins and is removed, so the way is clear.
* The **Head of Security** is the same script on a bigger bodyguard: 6 `health` and slightly faster punches.

## EnemyController.cs (drones, guards and bombers)
* `enemyType` picks the kind: a **ScoutDrone** floats left/right and up/down, a **Guard** stands still, a **Bomber** hovers and drops bombs.
* While the player is 6 to 13 units in front (0 to 12 for the bomber), it fires every `shootInterval` seconds: it creates `bulletPrefab` at `firePoint`, sends it left (bombs go down) and removes it later. Each shot plays `shootSound` (the bomber has none, because it drops a bomb twice a second).

## Level 2 extras: LaserBeam, GlassFloor, Keycard and VaultDoor
* **LaserBeam.cs:** a red laser bar that moves smoothly up and down (`Mathf.Sin` and `Mathf.Lerp` between `lowest` and `highest`). It is tagged `Obstacle`: jump over it when it is low, slide under it at chest height, run under it when it is high.
* **GlassFloor.cs:** a glass panel over a gap on the first roof. `OnCollisionEnter2D()` notices Kai landing on it: it turns red, cracks, and `breakDelay` (0.4 s) later it is destroyed, so jump off it (or over it).
* **Keycard.cs:** the Head of Security drops it (the Bodyguard's `dropOnDefeat`). Touching it sets `GameManager.instance.hasKeycard`.
* **VaultDoor.cs:** a solid door in front of the Data Shard. Once Kai has the keycard it shows the open picture, turns its collider off and plays a sound.
* **Ceiling turrets** use `EnemyController` with the new `Turret` type: they shoot straight down, and the shots stop just above the floor, so slide under them.
* **Air vent:** a low solid block (`AirVent`) with coins inside. Kai must slide in; `CanStandUp()` keeps him sliding until he is out.
* **Escape:** in Level 2 the GameManager's `escapeTime` is 14. Taking the Data Shard starts the timer (shown as `ESCAPE: 14`), flashes the red `alarmLight` over the screen and changes to the escape music. At 0 it's "Security caught you!".

## FallingObstacle.cs and HealthCoin.cs
* **FallingObstacle:** a steel block that drops onto the roof when the player gets close.
* **HealthCoin:** a red coin that gives back 2 health (never more than 3) and plays a heal sound.

## PlayerShieldAbility.cs (the Shield)
* Only works if the Shield was bought (`player.hasShield`). **E** shows the `shield` bubble over Kai for `shieldTime` (5 s) and sets `player.shieldActive`, so every hit is blocked.
* When the time is up the bubble disappears and `cooldownTime` (15 s) must pass before E works again. `LateUpdate()` keeps the bubble on Kai and makes it blink in the last 1.5 seconds.
* `shieldTimerText` on the HUD shows `SHIELD ON 4s`, `SHIELD RECHARGING 12s` or `SHIELD READY [E]`.

## CoinGate.cs and GateWarning.cs (Level 1 gates)
* **CoinGate:** a force field that needs `requiredCoins` (50 and 100) from this run. Every frame it tints its `glowParts` red (not enough coins) or green (enough). When Kai touches it: enough coins opens it (unlock sound, the field fades out), otherwise `GameOver("Not enough coins for the gate!")`.
* **GateWarning:** an invisible trigger area before each gate. While Kai is inside it, `warningText` shows `SECURITY GATE AHEAD: 50 COINS NEEDED (YOU HAVE 43)`; it hides again when he leaves. Both gates live under `CoinGates` in Level 1.

## SoundZone.cs (sound that changes at a spot)
An empty object in the level. When the player runs past its x position it does its job once: play a `sound` (the alarm when Kai enters the tower), change the music (`newMusic`: the boss music at the Head of Security) and/or change the ambience (`newAmbience`: the hum inside the tower). They live under the `SoundZones` object in Level 2.

## GameManager.cs (runs the level)
* `coinCount`, `hasDataShard` and `isGameOver` describe the current run. `AddCoin()` and `CollectDataShard()` are called by the player and play their sounds. At 30 coins it plays the unlock sound (double jump is ready).
* Every frame it writes `Coins: 25     Data Shard: 0/1`, sizes the health bars, lists the active Shop items under them, blinks `lowHealthText` when only 1 health is left, and in `LateUpdate()` moves the camera a little ahead of the player.
* **Escape** pauses and resumes. At the `finishLine` the level is complete if the Data Shard was collected, otherwise it's game over.
* `GameOver()` and `LevelComplete()` save the run's coins once, use up everything bought in the Shop, play their sound and show their screen. `RetryLevel()`, `LoadNextLevel()` and `LoadMainMenu()` are called by the buttons.
* `PlaySound(clip)` plays a sound effect once, each time at a slightly different pitch (`Random.Range(0.95f, 1.05f)`) so repeated sounds never sound copy-pasted. Any script can use it.
* Pausing muffles the music and the end of a run fades it out, both through `SceneAudio`.

## SaveManager.cs (saving)
A `static` class with small functions around `PlayerPrefs`: `GetTotalCoins / AddCoins / SpendCoins`, `HasDataShard / SaveDataShard`, `HasItem / GiveItem / UseUpItems` for the Shop items (`HealthBar`, `Shield`, `Magnet`, `Boots`), and the music and sound volumes.

## Menus and sound
* **ButtonManagerScript.cs** (written by our team): `LoadGameScene("SceneName")` loads a scene and `QuitGame()` exits. Every menu button uses it. On the Main Menu, the LEVEL 2 button can only be pressed once Level 1 is complete.
* **ShopMenu.cs:** four items, each lasting one run. Each Buy button calls its own function (`BuyHealthBar()`, `BuyShield()`, ...), and they all use `BuyItem()`.
* **OptionsMenu.cs:** two sliders that save the music volume and the sound effects volume.
* **SceneAudio.cs:** one in every scene (reach it with `SceneAudio.instance`). The music fades in over `fadeTime` seconds, `FadeOutMusic()` fades it out, `ChangeMusic(clip)` fades out and starts new music, and `Muffle(true)` adds a low-pass filter (only low sounds get through) while paused. It also plays the `ambience` loop and adds a click sound to every button.
* **SimpleAnimation.cs:** flips through pictures for coins, drones, guards, bullets, the Data Shard and the screens, cameras and alarm lights in the tower.

## Level 2: Halcyon Tower
* **Part 1, the rooftops (x 0 to 229):** glass and neon roofs at night, with gaps, trash cans, barriers, a falling steel block, drones, a bomber and a guard.
* **Part 1 also has** a glass bridge (x 27 to 31) that breaks under Kai.
* **Part 2, inside the tower (x 229 to 512):** Kai runs through the door into a hallway with a low ceiling (a solid `Ceiling` object on the Ground layer, so he can't jump over the bodyguards). Moving lasers, ceiling turrets and three bodyguards are on the way, then an air vent full of coins and the Head of Security. He drops the keycard that opens the vault door (x 394) to the Data Shard (x 400). Then the escape: 14 seconds to reach the exit (x 470) past more lasers, a barrier, a falling block and a turret.

## Numbers you can change in the Inspector

| Object | Field | Default | Effect |
|---|---|---|---|
| Player | `moveSpeed` | 7.5 | Running speed |
| Player | `jumpForce` | 15.5 | Height of a normal jump |
| Player | `doubleJumpForce` | 14 | Height of the double jump |
| Player | `coinsForDoubleJump` | 30 | Coins needed to unlock the double jump |
| Player | `maxHealth` | 3 | Health in one health bar |
| Player | `safeTime` | 1.25 | Seconds of safety after a hit |
| Player | `punchRange` | 0.8 | Size of the punch |
| Player | `magnetRange` | 4 | How close coins must be for the Coin Magnet |
| Bodyguard | `health` | 3 (6 for the Head of Security) | Kai's punches needed to beat him |
| Bodyguard | `hitsToKnockOut` | 5 | His punches that knock Kai out |
| Bodyguard | `punchInterval` | 0.8 (0.7 for the Head of Security) | Seconds between his punches |
| Bodyguard | `noticeRange` / `walkSpeed` | 5 / 2.5 | When he starts walking to Kai, and how fast |
| Bodyguard | `coinReward` | 5 (15 for the Head of Security) | Coins for beating him |
| Scout drone / Guard | `shootInterval` | 2.5 / 2 | Seconds between shots |
| ShopMenu | `healthBarPrice`, `shieldPrice`, `magnetPrice`, `bootsPrice` | 100, 100, 75, 60 | Shop prices |
| ShieldManager | `shieldTime` / `cooldownTime` | 5 / 15 | Seconds the Shield is on / recharging |
| CoinGate | `requiredCoins` | 50 and 100 | Coins needed to pass each gate |

## Sound

All sounds are free CC0 files from **Kenney.nl** (sound effects) and **OpenGameArt.org** (music and ambience). They live in `Art/Audio/SFX`, `Art/Audio/Ambience` and `Art/Audio/Music`; `Art/Audio/CREDITS.txt` lists which file came from where. Each sound is dragged into a field in the Inspector (for example `jumpSound` on the Player), and an empty field simply plays nothing.
