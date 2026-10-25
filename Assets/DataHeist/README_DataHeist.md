# The Data Heist: How the Code Works

This guide explains the 9 scripts in `Assets/DataHeist/Scripts/` in plain language.

## The big picture

* The **player** has a `Rigidbody2D`, so Unity's physics engine handles gravity and landing on the rooftops.
* Coins, the Data Shard, trash cans, barriers, enemies and bullets have **trigger colliders** and a **tag** (`Coin`, `DataShard`, `Obstacle`, `Enemy`, `Bullet`). When the player touches one, Unity calls `OnTriggerEnter2D()` in `PlayerController`, which checks the tag and decides what happens.
* The **GameManager** runs the level (coins, Data Shard, camera, screen, game over), and **SaveManager** stores progress between runs with `PlayerPrefs`.

## PlayerController.cs (everything the player does)
* **Running:** `FixedUpdate()` sets the sideways speed to `moveSpeed` at every physics step, so the player always runs to the right.
* **Jumping:** Space or Up Arrow calls `Jump()`. On the ground (or less than 0.1 s after running off an edge) it jumps with `jumpForce`. In the air it double jumps with `doubleJumpForce`, but only if `canDoubleJump` is true, which happens once `coinsForDoubleJump` (30) coins are collected in the run. The double jump comes back on landing.
* **Sliding:** S or Down Arrow makes the hit box shorter for `slideTime`, so the player fits under barriers and bullets. `CanStandUp()` checks there is room before standing up again.
* **Attacking:** J or left-click starts an attack for `attackTime`. While it lasts, `HitEnemies()` destroys anything tagged `Enemy` in a box in front of the player.
* **Touching things:** `OnTriggerEnter2D()`: a `Coin` or the `DataShard` is collected, a `Bullet` is removed and hurts, an `Enemy` or `Obstacle` hurts.
* **Health:** one health bar holds `maxHealth` (3). `healthBars` is 2 if the extra bar was bought in the Shop. `TakeDamage()` removes 1 health and starts `safeTime` (1.25 s) during which the player can't be hurt again. At 0 health, or after falling between the roofs, the run ends.
* **Animation:** `Animate()` shows the run, jump, fall, slide or attack pictures, 12 per second.

## EnemyController.cs (drones and guards)
* `enemyType` picks the kind: a **ScoutDrone** flies left and right and bobs, a **Guard** stands still.
* While the player is 6 to 15 units in front, the enemy fires a bullet every `shootInterval` seconds: it creates `bulletPrefab` at `firePoint` (chest height), sends it flying to the left and removes it after 4 seconds.

## GameManager.cs (runs the level)
* `coinCount`, `hasDataShard` and `isGameOver` describe the current run. `AddCoin()` and `CollectDataShard()` are called by the player.
* Every frame it writes `Coins: 25     Data Shard: 0/1`, sizes the two health bars (the second one only shows if it was bought, and empties first), and in `LateUpdate()` moves the camera a little ahead of the player.
* **Escape** pauses and resumes. At the `finishLine` the level is complete if the Data Shard was collected, otherwise it's game over.
* `GameOver()` and `LevelComplete()` save the run's coins once, use up the bought health bar, and show their screen. `RetryLevel()`, `LoadNextLevel()` and `LoadMainMenu()` are called by the buttons.
* `PlaySound()` plays a sound effect.

## SaveManager.cs (saving)
A `static` class with small functions around `PlayerPrefs`: `GetTotalCoins / AddCoins / SpendCoins`, `HasDataShard / SaveDataShard`, `GetExtraHealthBars / AddExtraHealthBar / RemoveExtraHealthBar`, and the music volume.

## Menus and sound
* **ButtonManagerScript.cs** (written by our team): `LoadGameScene("SceneName")` loads a scene and `QuitGame()` exits. Every menu button uses it.
* **ShopMenu.cs:** sells one extra health bar for 100 coins. It lasts for one run.
* **OptionsMenu.cs:** one slider that saves the music volume.
* **SceneAudio.cs:** one in every scene. Sets the music to the saved volume and adds a click sound to every button.
* **SimpleAnimation.cs:** flips through pictures for coins, drones, guards, bullets and the Data Shard.

## Numbers you can change in the Inspector

| Object | Field | Default | Effect |
|---|---|---|---|
| Player | `moveSpeed` | 7.5 | Running speed |
| Player | `jumpForce` | 15.5 | Height of a normal jump |
| Player | `doubleJumpForce` | 14 | Height of the double jump |
| Player | `coinsForDoubleJump` | 30 | Coins needed to unlock the double jump |
| Player | `maxHealth` | 3 | Health in one health bar |
| Player | `safeTime` | 1.25 | Seconds of safety after a hit |
| Player | `attackRange` | 1.8 | How far the attack reaches |
| Scout drone / Guard | `shootInterval` | 2.5 / 2 | Seconds between shots |
| ShopMenu | `healthBarPrice` | 100 | Price of the extra health bar |

## Sound

All sounds are free CC0 files downloaded from **Kenney.nl** (sound effects) and **OpenGameArt.org** (music). They live in `Art/Audio/SFX` and `Art/Audio/Music`; `Art/Audio/CREDITS.txt` lists which file came from where.
