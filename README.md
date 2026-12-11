# The Data Heist

The Data Heist is a 2D side-scrolling runner game we developed using Unity and C# for our Game Design and Development class.

## About the Game

The game takes place in Sector 7, a city controlled by a technology company called Halcyon. A group called the Resistance is working to free the city.

The player must complete three levels and collect three Data Shards to shut down Halcyon's control network. The character runs automatically while the player jumps, slides, fights enemies, and collects coins.

## Characters

- **Kai:** Available from the start with basic movement and fighting abilities.
- **Cipher:** Unlocked after Level 1. Uses System Override to temporarily disable nearby enemies and lasers.
- **Titan:** Unlocked after Level 2. Uses Power Strike to deliver a stronger punch and break obstacles.

Once unlocked, characters remain available even after closing the game.

## Game Levels

- **Level 1 – Neon Rooftops:** Rooftop obstacles, drones, security gates, and a water pool.
- **Level 2 – Halcyon Tower:** Glass bridges, lasers, bodyguards, a boss fight, and a timed escape.
- **Level 3 – The Final Shutdown:** Electric floors, more difficult enemies, and the final boss.

Each level becomes more challenging as the player progresses.

## Game Features

- Three playable characters.
- Double jump unlocked after collecting 30 coins during a run.
- Different enemies, obstacles, and boss fights.
- Shop items purchased using saved coins.
- A checkpoint before the final boss.
- Audio and display settings.
- Automatic saving of levels, characters, coins, unused Shop items, and settings.

## Shop

| Item | Price | Description |
|---|---|---|
| Extra Health Bar | 100 coins | Adds extra health. |
| Shield | 100 coins | Protects the player for 5 seconds. |
| Coin Magnet | 75 coins | Attracts nearby coins. |
| Rocket Boots | 60 coins | Allows double jumping from the start. |

Each purchased item lasts for one run.

## Controls

| Key | Action |
|---|---|
| Space or Up Arrow | Jump / Double Jump (when unlocked) |
| S or Down Arrow | Slide |
| F | Punch |
| W | Special ability |
| E | Shield (if purchased) |
| Esc | Pause |

## How to Run the Game

1. Install Unity **6000.3.22f1** using Unity Hub.
2. Download or clone this repository.
3. Add the project folder in Unity Hub.
4. Open `Assets/DataHeist/Scenes/MainMenu.unity`.
5. Press Play.

## Project Structure

```text
Assets/DataHeist/
    Audio/        Music and sound effects
    Prefabs/      Reusable game objects
    Scenes/       Levels and menus
    Scripts/      C# scripts (Player, Enemies, Gameplay, UI, Systems)
    Sprites/      Game images
Docs/             Game Design Document
Packages/         Unity packages
ProjectSettings/  Unity project settings
```

## Game Design Document

Read the full [Game Design Document](Docs/The_Data_Heist_Game_Design_Document.pdf).

## Tools Used

- Unity 6
- C#
- Visual Studio Code
- GitHub

## Team Contributions

### Abenezer Ghiday

- Game design, story, and level development.
- Characters, special abilities, and level progression.
- Enemies, obstacles, and boss fights.
- Menus, settings, and game ending.
- Visual design and audio integration.
- Project integration and documentation.

### Annex Maharjan

- Shield ability and countdown display.
- Security gates and warning messages.
- Low-health warning.
- Shield purchasing and saved coin integration.
- Initial player movement and jumping.

## Asset Credits

- **Music:** Tracks from [OpenGameArt.org](https://opengameart.org/) by congusbongus, ansimuz, iamoneabe, and centurionofwar.
- **Background Sounds:** Assets from OpenGameArt.org by tinyworlds and fun-gi-development.
- **Sound Effects:** Audio packs from [Kenney.nl](https://kenney.nl/).
- **License:** The music and sound effects are available under CC0 (Creative Commons Zero), which allows us to use them for free.
- **AI Assistance:** We used AI tools to help create some of the game's assets.
