# LUMEN

LUMEN is a first-person light-and-mirror puzzle game made in Unity. Rotate mirrors to bounce a beam of light into a receiver, flip switches, open the exit door and escape through three levels.

- **Genre:** first-person puzzle
- **Engine:** Unity 6000.6.11f1 (Built-in Render Pipeline)
- **Language:** C#
- **Third-party assets:** none (only Unity's own packages)
- **Download playable game:** https://github.com/indravadankothapally06-ai/LUMEN/releases/tag/v1.0
- **GitHub repository:** https://github.com/indravadankothapally06-ai/LUMEN
- **Explainer video:** https://www.youtube.com/watch?v=8lm4w2ABTdc



---

## Quick start (for the examiner)

1. Install **Unity Hub** and the exact editor version **6000.6.11f1**. In Unity Hub: Installs, Install Editor, Archive, then find 6000.6.11f1.
2. Clone this repository or download it as a ZIP and unzip it:
   ```
   git clone [repository URL]
   ```
3. In Unity Hub choose **Add, Add project from disk** and select the folder that contains `Assets`, `Packages` and `ProjectSettings`.
4. Open the project and wait for the first import. This can take several minutes.
5. In the Project window open `Assets/Scenes/MainMenu` and press the **Play** button.
6. Click **Play** in the menu and solve the three levels.

The branch `main` holds the finished, tested game.

### Making a standalone build (optional)

1. Open **File, Build Profiles**.
2. Make sure the scene list is in this order: `MainMenu` (index 0), `Level_01`, `Level_02`, `Level_03`.
3. Choose Windows and click **Build**, then pick an empty folder.

---

## Controls

| Key | Action |
|---|---|
| W A S D | Move |
| Mouse | Look around |
| Shift | Sprint |
| Space | Jump |
| Q / E | Rotate the mirror you are standing near (15 degree steps) |
| E | Use the switch you are standing near |
| F | Pick up or drop an object tagged `Movable` (optional system, not needed in the three levels) |
| H | Show a hint for the current level |
| I | Show or hide the instructions |
| Esc | Pause menu (mouse sensitivity and volume sliders) |

Click inside the Game view once after pressing Play so the game receives keyboard and mouse input.

---

## How the game works

1. A **light source** fires a beam along its forward direction.
2. The beam reflects off **mirrors**. Stand near a mirror and press Q or E to rotate it.
3. When the beam hits a **receiver**, the receiver lights up. Some levels also need a **switch** (press E near it).
4. When every required input is active, the **exit door** slides open.
5. Walk through the door into the green **exit zone** to complete the level.

After Level 3 the game returns to the main menu.

---

## Levels and solutions

**Level 1: One mirror.** Press Q twice at the mirror. The beam hits the receiver and the door opens.

**Level 2: Two mirrors and a switch.** A divider wall has a gap. Press Q twice at Mirror 1 so the beam passes through the gap, press E five times at Mirror 2 to send it into the receiver, then press E at the red switch in the back-left corner.

**Level 3: Two beams, two receivers and a switch.** Press Q twice at Mirror A, Q three times at Mirror B, then press E at the centre switch. Both receivers must be lit.

---

## Project structure

```
Assets/
  Scenes/
    MainMenu.unity            Start scene
    Levels/                   Level_01, Level_02, Level_03
    Testing/                  Test scene used during development
  Scripts/
    Puzzle/                   Beam, mirrors, receiver, door, switch, plate, level manager
    UI/                       UI manager and main menu controller
    Player/                   Player, interaction, settings and hint managers
    Environment/              Environment helpers
  Editor/                     Editor-only tools (LUMEN menu)
  Prefabs/                    GameUI, Player and puzzle prefabs
  Materials/                  All materials
Packages/                     Unity package manifest
ProjectSettings/              Unity project settings
```

---

## Scripts and where they attach

| Script | Attach to | Purpose |
|---|---|---|
| `LightBeam` | LightSource (empty object) | Casts the beam with raycasts and reflects it off mirrors. Adds a LineRenderer automatically. |
| `MirrorSurface` | Glass cube inside each mirror | Marks a surface as reflective. |
| `MirrorRotator` | Mirror parent object | Q / E rotate the mirror when the player is near. |
| `LightReceiver` | Receiver cube | Lights up when the beam hits it. |
| `SwitchController` | Switch cube | Toggles with E when the player is near. |
| `PressurePlate` | Flat cube with Is Trigger on | Pressed while an object stands on it (available, not used in the three levels). |
| `DoorController` | ExitDoor cube | Opens when all assigned receivers, plates and switches are active. |
| `ExitTrigger` | ExitZone (trigger collider) | Completes the level when the Player enters. |
| `LevelManager` | Empty LevelManager object | Loads the next level, restarts, returns to menu. Set `Next Scene Name`. |
| `UIManager` | UIManager object in GameUI | Pause and victory panels, button actions. |
| `MainMenuController` | MenuController in MainMenu | Play and Quit buttons, unlocks the cursor. |
| `SimplePlayer` | Player (tag `Player`) | Movement, look, sprint, jump, cursor lock. |
| `PlayerInteraction` | Player (optional) | Pick up and drop `Movable` objects with F. |
| `GameplayManager` | GameManagers object in each level | Sensitivity and volume sliders, feedback messages. |
| `GamePolishManager` | GameManagers object in each level | Instructions (I) and hints (H). |

---

## Important note about the LUMEN editor menu

The project has a **LUMEN** menu in the Unity editor (from the scripts in `Assets/Editor`):

- **Build All Levels** generated the three level scenes from code. **Do not run it now**: it rebuilds the scenes from scratch and erases the finished environment art.
- **Polish Levels** applied the dark atmosphere (fog, lighting, glowing beam). It was already applied, so there is no need to run it again.
- **Add Managers To Levels** adds the settings and hint managers to the three levels without touching anything else. It is safe to run.

---

## Troubleshooting

- **First open is slow.** Unity rebuilds its `Library` folder, which is not stored in the repository. Wait for the import to finish.
- **Red `NoSubscription` errors from the AI Assistant.** These come from Unity's own AI features, not the game, and are harmless.
- **Yellow `CS0618` warnings.** Unity says a function is outdated. The game works normally.
- **Wrong Unity version.** Use 6000.6.11f1. Other versions may change scene or package data.
- **Keys do nothing.** Click inside the Game view once. Also check that no other window has focus.

---

## Team

| Member | Contribution |
|---|---|
| Person A/SE24UCSE102 | Environment and visuals: materials, pillars and wall panels, coloured lighting, door frames, glowing accents |
| Person B/SE24UCSE012 | Player and gameplay systems: movement, look, sprint, jump, interaction, settings sliders, instructions and hints |
| Person C/SE24UCSE056 | Puzzle mechanics, menus and level flow: beam and reflection, receiver, door, switch, plate, UI, main menu, level design, editor tools |
| Person D/SE24UCSE253 | Presentation, documentation and repository overview: presentation slides, project documentation, and GitHub README |
| Person E/SE24UCSE044 | Technical documentation and release management: Docs/PACKAGES.md (from Packages/manifest.json), Docs/SCRIPTS.md, build verification in Unity 6000.6.11f1, Windows standalone build, and GitHub Release (v1.0) packaging |

Replace the roles above with names and roll numbers as needed.

## Credits

All objects are Unity primitives and materials created for this project. Packages used: Input System, TextMeshPro and Unity UI (all by Unity Technologies).
