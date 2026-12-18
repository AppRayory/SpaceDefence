# Space Defence

A single-level 3D mobile shooter. Chains of robots roll out of a tunnel and move along a winding route towards the reactor. The level has eleven waves, one more than there are upgrade cards: the first has 7 robots, and every next wave adds 2 more. Robots also get tougher and 10% faster with every wave, so the last one moves twice as fast as the first. The player aims the turret with one finger, and it fires for as long as the finger is held down.

- **Win:** every module of the last wave is destroyed.
- **Between waves:** the player picks one of three turret upgrades. The cards are dealt as a fan: tap or swipe to look at a card, tap the centred card again to take it. There are ten upgrades, such as fire rate, damage, a spread volley, piercing and ricochet bolts, slowing cryo hits and a reactor shield. Every choice includes at least one card the player does not have yet, so all ten can be collected before the last wave. Upgrades last until the level restarts.
- **Lose:** any module reaches the reactor.
- **Weak spot:** the module with the red core. When it explodes, both of its neighbours lose half of their health.

## Running

- **Unity 6000.0.59f2** with Android Build Support.
- Start scene: `Assets/Scenes/BootstrapScene.unity`. In the Editor, Play always starts from it, whichever scene is open. Set the Game view to a portrait aspect ratio, for example 1080×2160.
- On a computer, the left mouse button stands in for the finger.

## Building the APK

1. `File → Build Profiles → Android → Switch Platform`.
2. `Build`. Addressables are built automatically together with the game.

Requires a phone with Android 8.1 or newer, ARM64.

## Project layout

| Path | Contents |
|---|---|
| `Assets/Code/Services` | Events, configs, game states, UI, effects, sound |
| `Assets/Code/Level` | Route, chain, turret, projectiles, waves, upgrades, win conditions |
| `Assets/Code/Installers` | Zenject bindings for the project and the scene |
| `Assets/Configs` | All balance values: waves, speed, health, fire rate, upgrades |
| `Assets/Tests/EditMode` | Rule tests: `Window → General → Test Runner` |

## Third-party content

- Zenject (MIT), DOTween (free version), Nunito font (SIL OFL).
- Models, textures and sounds were generated specifically for this project.
