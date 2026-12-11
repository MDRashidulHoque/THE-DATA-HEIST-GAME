# The Data Heist Game

## Game Design Document

| | |
| --- | --- |
| Developer | MD Rashidul Hoque |
| Genre | Single-player 2D action runner |
| Platform | Desktop with keyboard and mouse |
| Engine | Unity 6.3 (`6000.3.26f1`) |
| Scope | Four campaign levels, a main menu, and a character shop |

## Concept and player goal

The player is a runner fighting through a neon-lit city. The route crosses rooftops and a lakeside highway before reaching the extraction zone. Reach each level’s finish while managing health, avoiding hazards, and deciding when to attack. Cash collected during runs can unlock characters for future attempts.

The runner moves forward automatically, so the player’s attention stays on timing. Rooftop gaps reward well-timed jumps and double jumps. Low threats call for crouching, and enemies in the runner’s path create opportunities to fire while moving.

## Core gameplay loop

1. Choose a level from **Play** in the main menu or select a character in the shop.
2. Read the route ahead and use jumps, crouches, and ranged attacks to get past threats.
3. Collect health when hurt and cash when the route allows it. Use power cells where available to boost attacks.
4. Reach the finish to progress. If health runs out, retry the current level.
5. Return to the shop to spend saved cash on character unlocks and start another run.

## Controls

| Input | Action |
| --- | --- |
| Space | Jump. Press again while airborne to double-jump. |
| S or Down Arrow | Crouch |
| F | Fire |
| Esc | Return to the main menu |
| Mouse | Navigate menus and select shop characters |

## Campaign

| Stage | Unity scene | Design and gameplay |
| --- | --- | --- |
| Level 1 | [Game](Assets/Scenes/Game.unity) | The opening rooftop run introduces automatic movement, gap timing, pickups, and ranged combat. |
| Level 2 | [Level2](Assets/Scenes/Level2.unity) | The second rooftop route combines platforming with more frequent threats, including scanners, sentries, and turrets. The player has to read the next landing while reacting to enemies. |
| Level 3 | [Level3](Assets/Scenes/Level3.unity) | Midnight Lake Highway changes the setting to a lakeside road. Barriers, enemies, and supply pickups lead into the extraction zone. |
| Level 4 | [Level4](Assets/Scenes/Level4.unity) | Lockdown Extraction adds gaps in the roadway, staggered checkpoint barriers, and low timed lasers. Jump the gaps and duck under the beams before reaching the final extraction point. |

## Health, combat, and rewards

- **Health.** Enemy contact and hazards can damage the runner. A short recovery window limits repeated hits. Health pickups restore lost health up to the maximum. Reaching zero health restarts the current level.
- **Combat.** Ranged attacks can defeat enemies. Environmental obstacles such as highway barriers require movement. Power cells temporarily increase firing capability where available.
- **Economy.** Cash pickups add to the local wallet. The standalone game uses that balance for paid character unlocks. The Unity Editor allows direct selection of paid characters for testing.
- **Persistence.** Wallet balance, character unlocks, and volume preferences are stored locally.

## Art, audio, and interface

Rainy city artwork, neon accents, and a nighttime highway carry the visual theme from the main menu into the campaign. During runs, the HUD shows health and money so the player can check them without leaving the level. The main menu provides access to Play, Shop, Options, and Quit. The Options menu adjusts volume. See the [README](README.md#third-party-credits) for asset acknowledgments.

## Playtest checklist

- Launch from the main menu and complete all four levels in sequence.
- Check jump, double jump, crouch, fire, and Escape during gameplay.
- Confirm that damage updates the HUD, healing respects the health cap, and zero health restarts the current level.
- Collect cash and verify that the wallet persists after returning to the menu and relaunching.
- In a standalone build, verify that an affordable character can be purchased and remains unlocked after relaunch.
- Check that audio volume changes persist and that the campaign’s final finish screen works.
