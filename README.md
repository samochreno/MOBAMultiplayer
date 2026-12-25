# MOBA (multiplayer prototype)

The second MOBA prototype. It takes the movement, camera and HUD from the [offline version](https://github.com/samochreno/MOBAOffline) and puts two players in one session.

![Two players connected to the same game](docs/media/two-players.webp)

**Unity 2021.1.7f1 · C# · MLAPI · August 2021** · [Download for Windows](../../releases/tag/windows-build)

## About

One player hosts, another joins, and each controls their own capsule with their own camera and HUD. Movement is sent over the network. The HUD gained a proper ability timer with an active state, a radial cooldown and a countdown that switches to tenths in the last second.

| | |
|---|---|
| ![Active ability](docs/media/multiplayer-q-active-native.jpg) | ![Cooldown](docs/media/multiplayer-q-countdown-native.jpg) |
| The orange frame marks an active ability | The cooldown counts down |

## Controls

| Key | Action |
|---|---|
| Right click | Move |
| <kbd>Q</kbd> <kbd>W</kbd> <kbd>E</kbd> <kbd>R</kbd> <kbd>D</kbd> <kbd>F</kbd> | Start an ability timer |

To try it on one computer, start the game twice. Choose **Host game** in the first window and **Join game** in the second.

## Videos

GitHub can't play larger videos in the browser. Open one and choose **View raw** to download it.

| Video | Length | What it shows |
|---|---|---|
| [Gameplay](docs/videos/03-multiplayer-gameplay.mp4) | 0:57 | Hosting, joining, and one move seen by both players |
| [Unity editor tour](docs/videos/04-multiplayer-editor.mp4) | 1:37 | Menu, network manager and ability HUD |
| [Code tour](docs/videos/05-code-tour.mp4) | 3:08 | How the offline and multiplayer versions compare |

The game has no audio, so the videos are silent.

## Inside Unity

| | |
|---|---|
| ![Network manager](docs/media/multiplayer-editor-network-native.jpg) | ![HUD prefab](docs/media/multiplayer-editor-hud-prefab.jpg) |
| The network manager and player prefab | The ability HUD |

## Code worth a look

- [`Player.cs`](Project/Assets/Scripts/Core/Player.cs#L28-L79): only the owner reads input and keeps a camera.
- [`AbilityHolder.cs`](Project/Assets/Scripts/Core/AbilityHolder.cs#L65-L161): the ready, active and cooldown states.
- [`MenuScript.cs`](Project/Assets/Scripts/Core/MenuScript.cs): host or join from one scene.

<details>
<summary><b>How it fits together</b></summary>

```mermaid
flowchart LR
    subgraph Multi["Multiplayer · Scene"]
        MM["Host / Join menu"] --> MN["MLAPI manager and UNet transport"]
        MN --> MP["Player prefab per peer"]
        MP --> MC["Local camera and NavMesh movement"]
        MC --> MT["Owner transform sent to peers"]
        MP --> MH["Local HUD and ability timers"]
        MD["Dash asset and empty callbacks"] --> MH
    end
```

</details>

## Known limits

- Abilities only run their timers. Dash doesn't move the player yet.
- Joining connects to the same computer. There's no field for another address.

## Open the project

1. Clone with [Git LFS](https://git-lfs.com) installed.
2. Open the `Project` folder in Unity **2021.1.7f1**.
3. Open `Assets/Scenes/Scene.unity` and press Play.
4. To build it, first add that scene in **File → Build Settings**. The saved scene list is empty.

**Third-party packages:** MLAPI, TextMesh Pro.

<sub>Restored from a dated 2021 backup. See [project history](docs/HISTORY.md).</sub>
