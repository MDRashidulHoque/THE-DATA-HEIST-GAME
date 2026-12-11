# The Data Heist Game

The Data Heist Game is a single-player 2D action runner built in Unity. Race across neon rooftops and a lakeside highway, jump over gaps, duck under hazards, and fire at enemies. Collect health and cash along the way, then spend your earnings on characters in the shop.

![The Data Heist title screen artwork showing the neon skyline and main menu](Assets/Art/UI/Neon%20Rooftop%20Data%20Heist.png)

*Title screen artwork from the project.*

## Features

- Four campaign levels with rooftop platforming, a lakeside highway, and a lockdown extraction finale.
- Automatic forward movement, jumping, double jumping, crouching, and ranged attacks.
- Enemy encounters and hazards including drones, turrets, and timed lasers.
- Health pickups, collectible cash, and a character shop with purchasable unlocks in the standalone build. The Unity Editor allows direct selection of shop characters for testing.
- Local storage for wallet balance, character unlocks, and volume settings.

## Controls

| Input | Action |
| --- | --- |
| Mouse | Select menu options and shop characters |
| Space | Jump. Press again in the air to double-jump. |
| S or Down Arrow | Crouch |
| F | Fire |
| Esc | Return to the main menu |

## Run locally

1. Install Git, Unity Hub, and **Unity 6.3 (`6000.3.26f1`)**. The exact editor version is recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
2. Clone the project and add the cloned root folder to Unity Hub.

   ```sh
   git clone https://github.com/MDRashidulHoque/THE-DATA-HEIST-GAME.git
   ```

3. Open the project with the specified editor version and wait for Unity to finish importing assets and resolving packages.
4. Open [MainMenu.unity](Assets/Scenes/MainMenu.unity), enter Play Mode, and select **Play** to choose a level.

To make a standalone build, open **File > Build Profiles** and select a target with its Unity build module installed. Confirm the enabled scenes appear in this order: `MainMenu`, `Game`, `Level2`, `Level3`, `Level4`. Select **Build** and choose an output folder outside the tracked project files.

## Technology and project structure

The game uses C#, Unity 2D physics, Universal Render Pipeline (URP), Unity Input System, Unity UI, TextMesh Pro, and PlayerPrefs. Package dependencies are defined in [Packages/manifest.json](Packages/manifest.json).

| Path | Contents |
| --- | --- |
| [Assets/Scenes](Assets/Scenes) | Main menu and campaign scenes |
| [Assets/Scripts](Assets/Scripts) | Runner movement, health, combat, pickups, and scene navigation |
| [Assets/HeistCampaign](Assets/HeistCampaign) | Campaign progression and level-specific components |
| [Assets/HeistArcade](Assets/HeistArcade) and [Assets/HeistNeonStage](Assets/HeistNeonStage) | Character selection, shop, and character presentation |
| [Assets/Art](Assets/Art) and [Assets/Audio](Assets/Audio) | Game artwork and audio |
| [Packages](Packages) and [ProjectSettings](ProjectSettings) | Unity dependencies and project configuration |

## Developer and portfolio

**MD Rashidul Hoque** developed the project solo, including game design, C# gameplay systems, Unity scene integration, and UI implementation.

- [GitHub repository](https://github.com/MDRashidulHoque/THE-DATA-HEIST-GAME)
- [Game Design Document (GDD)](GDD.md)
- Technical walkthrough video — share link pending

## Third-party credits

- **“Exit the Premises”** by Kevin MacLeod, licensed under Creative Commons Attribution 4.0. [Original track](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1500029) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- **TextMesh Pro and sample resources** by Unity Technologies. Font and sprite attribution notices are included with their respective assets. [TextMesh Pro assets and notices](Assets/TextMesh%20Pro)
