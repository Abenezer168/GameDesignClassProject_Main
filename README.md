# The Data Heist

The Data Heist is a 2D auto runner game we developed in Unity for our Game Design and Development class.

## About the Game

The Data Heist is an auto runner game made in Unity. The character runs forward on their own, and the player has to jump, slide and punch to get past drones, guards and obstacles.

The game takes place in a futuristic city run by a large company. The player's goal is to collect three Data Shards, one in each level, to shut down the company's computer network. A level is finished by reaching the end with its Data Shard. After all three shards are collected, the network shuts down and the game ends.

## Characters

- **Kai:** available from the start. No special ability.
- **Cipher:** unlocked after Level 1. Ability: System Override, which turns off nearby enemies and lasers for 3 seconds.
- **Titan:** unlocked after Level 2. Ability: Power Strike, a strong punch that breaks obstacles and drones.

## Levels

1. **Neon Rooftops:** the first level on the city rooftops, with coin gates and a water pool.
2. **Halcyon Tower:** glass bridges, lasers and bodyguards, a boss fight and a timed escape.
3. **The Final Shutdown:** electric floors, more bodyguards and the final boss.

Level 2 unlocks after Level 1 is finished, and Level 3 unlocks after Level 2.

## Other Features

- Coins, health coins and a double jump that unlocks after 30 coins
- A Shop where coins can be spent on power-ups for the next run
- Pause menu, Game Over and Level Complete screens
- Options menu with three tabs: Controls (the keys), Audio (music and sound volume) and Display (fullscreen and screen size)
- A short ending after Level 3 with a congratulations screen
- Progress is saved automatically: finished levels, unlocked characters, coins, unused Shop items and settings are kept after closing the game

## Controls

| Key | Action |
|---|---|
| Space or Up Arrow | Jump / Double jump |
| S or Down Arrow | Slide |
| F | Punch |
| W | Special ability (Cipher and Titan) |
| E | Shield (if bought in the Shop) |
| Esc | Pause |

## How to Run the Game

1. Install **Unity 6000.3.22f1** using Unity Hub.
2. Download or clone this repository.
3. In Unity Hub, click **Add** and select the project folder.
4. Open `Assets/DataHeist/Scenes/MainMenu.unity` and press **Play**.

## Project Folders

- `Assets/DataHeist/Scenes` - game scenes
- `Assets/DataHeist/Scripts` - C# scripts
- `Assets/DataHeist/Sprites` - images and sprites
- `Assets/DataHeist/Audio` - music and sound effects
- `Assets/DataHeist/Prefabs` - prefabs

More information about the scripts is in `DEVELOPER_GUIDE.md`.

## Tools Used

- Unity 6
- C#
- Visual Studio Code
- GitHub

## Team Members

- Abenezer Ghiday
- Annex Maharjan

## Credits

- Music from OpenGameArt.org: "Midnight Drive" by congusbongus, "Cyber Runner" and "Boss Fight 2" by ansimuz, "Cyber March" by iamoneabe, and "Die Hard Battle" by centurionofwar
- Background sounds from OpenGameArt.org: "Scifi City - Ambient Loop" by tinyworlds and "Sci-fi ambience SFX" by fun-gi-development
- Sound effects by Kenney (kenney.nl)
- All music and sound effects used in the game are available under CC0. Although attribution is not required, we acknowledge the original creators and sources. The full list is in `Assets/DataHeist/Audio/CREDITS.txt`.
- We used AI to help build some of the game's assets.
