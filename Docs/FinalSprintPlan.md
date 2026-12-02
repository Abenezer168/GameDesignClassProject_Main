# Final Sprint: Audit, Gap Analysis and Plan

Branch: `final-sprint` (made from `abenezer` at `560ae93`). Unity 6000.3.22f1.

## 1. What the project has now (checked in the scenes and scripts)

| Area | Current state | Where |
|---|---|---|
| Scenes in Build Settings | MainMenu, Level1, Level2, Shop, Options. **No Level 3, no ending.** | `ProjectSettings/EditorBuildSettings.asset` |
| Render pipeline | **URP** (Universal Render Pipeline), not Built-in as the GDD says. Kept as it is. | `ProjectSettings/GraphicsSettings.asset` |
| Player | One character (Kai). Run 7.5, jump, slide, double jump at **30 coins**, punch (F), Shield (E). | `Scripts/PlayerController.cs`, `Scripts/PlayerShieldAbility.cs` |
| Level 1 | 11 roof objects from x = -12 to 640 (including the pool roof), drones, guards, a bomber, falling blocks, a pool. Coin gates **50 at x = 140** (about 70 coins before it) and **100 at x = 270** (about 120 before it). Shard at x = 568, finish at x = 580, next level `Level2`. | `Scenes/Level1.unity`, `Scripts/CoinGate.cs`, `Scripts/GateWarning.cs` |
| Level 2 | Glass bridge (turns red, breaks after 0.4 s), 4 moving lasers, 2 ceiling turrets, 3 bodyguards, Head of Security (6 punches, knocks Kai out after 5), keycard opens the vault, shard at x = 400, **14 s escape** with flashing alarm light, finish at x = 470. `nextLevelName` is empty. | `Scenes/Level2.unity`, `Scripts/Bodyguard.cs`, `LaserBeam.cs`, `GlassFloor.cs`, `Keycard.cs`, `VaultDoor.cs`, `GameManager.cs` |
| Saving | PlayerPrefs through `SaveManager`: `TotalCoins`, `DataShard_<scene>`, Shop items, volumes. A level counts as complete when its shard is saved. | `Scripts/SaveManager.cs` |
| Menus | New home page (PLAY GAME, SELECT MISSION, BLACK MARKET, OPTIONS, EXIT). Level 2 is locked until Level 1 is done. | `Scenes/MainMenu.unity`, `Scripts/MainMenu.cs`, `MenuButton.cs`, `ButtonManagerScript.cs` |

## 2. Gaps against the plan

| Plan item | Gap |
|---|---|
| Level 3 "The Final Shutdown" | Doesn't exist yet: no scene, Guardian, electrical floor, shutdown terminal, ending or credits. |
| Mission select with 3 levels | The new menu lists only 2 missions, and Play starts Level 1 directly. |
| Campaign completion | Not saved anywhere. Level 2 has no next level. |
| On-screen notices (shard secured, keycard) | No shared notice text. Only sounds play. |
| Boss readability | The Head of Security has no name or health bar on screen. |
| Enemy attack warnings | Drones, guards and turrets fire without any warning. Lasers move with no warning. |
| Level complete | Shows coins, total and shard, but not the mission name or what comes next. |
| Onboarding text | The plan suggests teaching jump/slide. Hint messages were **removed on purpose** earlier. Teach through layout instead, unless the team wants text back. |
| "Each character", "purple rounded buttons" | Only one character exists. The current menus use the cyan/pink neon style the team picked. |
| Windows build / 60 FPS | Can't be checked from this Mac setup without the Windows build module. Manual steps are given in section 4. |

## 3. Staged plan

1. **Menu and progression:** "BLACK MARKET" becomes "SHOP". PLAY GAME opens a **Missions** page with three cards (pictures, START, difficulty, description, shard progress). Each mission unlocks when the previous one is complete. SELECT MISSION goes away.
2. **Level 3:**
   - **Layout:** a new scene with rooftop approach → tower entrance → security corridor → data center (new electrical floor that sparks before it hurts) → **Central Security Guardian** → shutdown chamber.
   - **Guardian:** a three-step attack cycle (low shot: jump, overhead laser: slide, open core: punch).
   - **Shutdown:** three shard icons join into the key, a progress bar runs, "Network Shutdown Successful" shows, and campaign completion is saved.
   - **Ending:** a skippable scene of captions over the skyline turning to dawn, followed by the credits.
3. **Polish for Levels 1 and 2:**
   - a shared notice line ("DATA SHARD SECURED", "KEYCARD ACQUIRED"),
   - a short warning flash before enemy shots and turrets,
   - a boss name and health bar,
   - vault and keycard feedback,
   - a "MISSION COMPLETE" screen with the next mission.
4. **Testing:** a muted play-mode check of each level, plus a manual run of the whole campaign (in order, pause, retry, gates, boss, vault, escape, shutdown).

## Status

| Stage | State |
|---|---|
| 1. Menu and progression | Done. Missions page with 3 cards; each mission unlocks after the previous one. |
| 2. Level 3 | Done. Scene `Level3` (x 0 to 745), Guardian, electrified floor, checkpoint, shutdown screen, `Ending` scene. Level 2's next level is Level 3. Both new scenes are in Build Settings. |
| 3. Polish for Levels 1 and 2 | Done: notices, red flash before enemy shots, Head of Security name and health bar, keycard/vault messages, "UNLOCKED: next mission" on Level Complete. Lasers already show where they are, so they were left as they were. |
| 4. Testing | Automated checks (muted, in the editor, in play mode) passed, see below. The manual full-campaign run is still to do. |

**Automated checks that passed:**

- **Level 3:**
  - Kai runs from the start.
  - The electrified floor hurts while on.
  - Retry after the checkpoint starts at x 616.
  - The Guardian cycles through all three attacks and its boss bar shows.
  - The shield stops Kai.
  - The laser hits a standing Kai but not a sliding one.
  - Real punches on the open core beat it.
  - The final shard drops.
  - The shutdown screen plays, `GameComplete` is saved, and the Ending scene loads and runs to the credits.
  - No errors from the game.
- **Levels 1 and 2:**
  - The "DATA SHARD SECURED" notice shows.
  - The Head of Security bar shows.
  - The Level Complete screen shows "UNLOCKED: MISSION 02 / 03".
  - No errors.

The tests moved Kai to each spot instead of playing the whole run, so how hard Level 3 feels from start to finish still needs a person to play it.

**Known issues / to decide:**

- The credits list "Abenezer Ghiday" and "Annex". Add the other team members in the `Ending` scene (Canvas → Credits text).
- Level 3 reuses Level 2's tower pictures, enemies and music (escape music for the run, boss music for the Guardian). There is no new art beyond the Guardian, the electrified floor, the terminal and the firework.
- The Data Shard counter in the Level 3 HUD reads "0/1" (one shard per level), like in the other levels.

## 4. Manual checks (not run automatically)

- **Full campaign:** play MainMenu → Missions → Level 1 → Level 2 → Level 3 → ending at 1280x720 and 1920x1080.
- **Windows build:** File → Build Profiles → Windows → Build, then play the build and watch the frame rate (Stats window in the Game view).
