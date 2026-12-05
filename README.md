# The Data Heist

The Data Heist is a 2D side-scrolling runner we made in Unity for our Game Design and Development class. You play as a courier in Sector 7, a neon cyberpunk city run by a company called Halcyon. Your character runs forward on their own, and it is up to you to jump, slide and punch your way past drones, guards and traps.

![Main menu](Screenshots/main_menu.png)

## Story and Objective

Halcyon's network controls every screen, door and drone in Sector 7. Kai, a courier working with the resistance, finds out that the network can be shut down with a key that was split into three **Data Shards**. Each shard is hidden in one of Halcyon's most guarded places.

Your goal is to get through all three levels, grab the Data Shard in each one and reach the finish line. When all three shards reach the main terminal, the network shuts down and the city is free.

You lose a run if your health runs out, you fall between the rooftops, a bodyguard punches you 5 times, you reach a coin gate without enough coins, the Level 2 escape timer runs out, or you reach the finish without the Data Shard.

## Features

- Three levels that get harder as you go, each with its own music
- Three playable characters, two of them with special abilities
- Coins, health coins and a double jump that unlocks at 30 coins
- A Shop where saved coins buy power-ups for the next run
- Drones, guards, bodyguards and two boss fights
- Level and character unlocks that are saved between sessions
- Pause, Game Over, Level Complete, Options (music and sound volume) and a full ending with credits

![Level 1](Screenshots/level1_rooftops.png)

## Characters

| Character | How to unlock | Ability (W key) |
|---|---|---|
| **Kai** | Available from the start | None. A good pick for learning the levels. |
| **Cipher** | Finish Level 1 | **System Override:** a pulse that switches off nearby drones, guards, turrets and lasers for 3 seconds and pulls in coins. Recharges in 15 seconds. |
| **Titan** | Finish Level 2 | **Power Strike:** a punch that counts as two hits and breaks trash cans, barriers and drones in front. Recharges in 12 seconds. |

![Character select](Screenshots/character_select.png)

## Levels

1. **Neon Rooftops:** the first level teaches the basics on the rooftops at night. It has two coin gates (50 and 100 coins), a water pool and guards protecting the first Data Shard.
2. **Halcyon Tower:** a glass bridge that breaks under you, moving lasers, ceiling turrets and bodyguards inside the tower. Beat the Head of Security to get the keycard, open the vault, then escape in 14 seconds.
3. **The Final Shutdown:** the city is in lockdown. Get through a hallway of bodyguards and a data center with electric floors, then beat the Security Guardian to get the last shard.

![Level 2 escape](Screenshots/level2_escape.png)
![Level 3 boss](Screenshots/level3_guardian.png)

## Shop Items

Each item lasts for your next run only.

| Item | Price | What it does |
|---|---|---|
| Extra Health Bar | 100 coins | A second health bar |
| Shield | 100 coins | Press E for 5 seconds of protection (15 second recharge) |
| Coin Magnet | 75 coins | Nearby coins fly to you |
| Rocket Boots | 60 coins | Double jump from the start |

## Controls

| Key | Action |
|---|---|
| Space or Up Arrow | Jump (press again in the air to double jump) |
| S or Down Arrow | Slide |
| F | Punch |
| W | Special ability (Cipher and Titan) |
| E | Shield (if bought in the Shop) |
| Esc | Pause |

The character runs on their own, so there is no key for moving. The menus work with the mouse, or with the arrow keys and Enter.

## How to Open and Run the Game

1. Install **Unity 6000.3.22f1** with Unity Hub. Please use this exact version.
2. Clone or download this repository.
3. In Unity Hub, click **Add** and select the project folder. The first time it opens, Unity takes a few minutes to import everything.
4. Open `Assets/DataHeist/Scenes/MainMenu.unity` and press **Play**.

To make a build, use **File > Build Profiles**. All seven scenes are already in the build list, with MainMenu first.

## Project Structure

```
Assets/DataHeist/
├── Audio/      music, sound effects, background ambience and CREDITS.txt
├── Fonts/      the Press Start 2P pixel font and its license
├── Prefabs/    bullet, bomb and the player's physics material
├── Scenes/     MainMenu, Level1, Level2, Level3, Ending, Shop, Options
├── Scripts/    all of the game's C# scripts
└── Sprites/    characters, enemies, obstacles, pickups, tiles, backgrounds and UI
Screenshots/    pictures used in this README
```

More details about the scripts and how the scenes are set up are in [DEVELOPER_GUIDE.md](DEVELOPER_GUIDE.md).

## Development Tools

- **Unity 6** (6000.3.22f1) with the Input System package
- **C#** for all game scripts
- **Visual Studio Code** for writing code
- **GitHub** for version control

## Team

- **Abenezer Ghiday**
- **Annex Maharjan**

## Credits and Acknowledgments

All music and sound effects are CC0 (public domain). The full list is in `Assets/DataHeist/Audio/CREDITS.txt`.

- **Music** from [OpenGameArt.org](https://opengameart.org): "Midnight Drive" by congusbongus, "Cyber Runner" and "Boss Fight 2" by ansimuz, "Cyber March" by iamoneabe and "Die Hard Battle" by centurionofwar
- **Ambience** from OpenGameArt.org: "Scifi City - Ambient Loop" by tinyworlds and "Sci-fi ambience SFX" by fun-gi-development
- **Sound effects** by [Kenney](https://kenney.nl): RPG Audio, Impact Sounds, Interface Sounds, UI Audio and Music Jingles packs
- **Font:** Press Start 2P, used under the SIL Open Font License 1.1 (`Assets/DataHeist/Fonts/PressStart2P-OFL.txt`)
- **Art:** some of the art was made with help from AI tools

![Ending](Screenshots/ending.png)
