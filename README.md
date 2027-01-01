<div align="center">

# Squid Game in Unity

**A 3D survival game in two levels: freeze on Red Light, then pick the right glass on the bridge.**

🏆 **First prize, Inter-Subject Project Competition** ([certificate](#award)), Game Development course, COMSATS University. Made by a student team.

![Unity](https://img.shields.io/badge/Unity-6.3%20LTS-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-gameplay-512BD4)
![URP](https://img.shields.io/badge/Render-URP%2017-1F6FEB)
![Platforms](https://img.shields.io/badge/Runs%20on-Windows%20%7C%20Web-0B8A6A)

### [▶ Play Level 1 in your browser: squid-game-unity.vercel.app](https://squid-game-unity.vercel.app)

Use a computer with a keyboard. The first visit downloads about 37 MB.

<img src="docs/screenshots/red-light.jpg" alt="Level 1 during Red Light: the doll faces the players and eliminated contestants lie on the sand" width="900">

</div>

> [!NOTE]
> This is an unofficial, non-commercial fan project and is not affiliated with Netflix. It contains cartoon blood.

## The game

**Level 1: Red Light, Green Light**
- Run while the doll sings and faces away. When she turns, anyone still moving is eliminated.
- A crowd of computer-controlled contestants runs with you. Each one picks its own speed and moment to stop, so some of them get it wrong.
- The song gets faster as the clock runs down, which leaves you less time to move.
- A RUN / STOP sign follows the doll's head. Reach the finish line before two minutes are up.

**Cutscene**
- A short scene with two characters links the levels. You can skip it.

**Level 2: Glass Bridge**
- Jump from panel to panel across the arena. In each pair, one panel holds and the other shatters.
- You have five tries and two minutes. Fall and you start again from the platform.

## Screenshots

| Main menu | Green Light | Red Light |
|---|---|---|
| <img src="docs/screenshots/menu.jpg" alt="Main menu with Play and Quit buttons" width="300"> | <img src="docs/screenshots/green-light.jpg" alt="Contestants running towards the doll" width="300"> | <img src="docs/screenshots/red-light.jpg" alt="The doll watching the players" width="300"> |
| **Cutscene** | **Glass Bridge** | **Mid-jump** |
| <img src="docs/screenshots/cutscene.jpg" alt="Two characters talking in the cutscene" width="300"> | <img src="docs/screenshots/glass-bridge.jpg" alt="The glass bridge seen from the starting platform" width="300"> | <img src="docs/screenshots/glass-jump.jpg" alt="The player jumping between glass panels" width="300"> |

## Award

First position in Game Development at the Inter-Subject Project Competition, Department of Computer Science, COMSATS University Islamabad, Abbottabad Campus, on 18 December 2025.

<img src="docs/certificate.jpeg" alt="First position certificate for Game Development" width="600">

## Controls

| Action | Keyboard and mouse |
|---|---|
| Move | `W` `A` `S` `D` or arrow keys |
| Jump (Level 2) | `Space` |
| Look around | Mouse |

## Open it in Unity

You need [Git](https://git-scm.com) and [Unity](https://unity.com/download) **6000.3.0f1** (Unity 6.3 LTS).

```bash
git clone --depth 1 https://github.com/sayyam1864/squid-game-unity.git
```

1. In Unity Hub choose **Add > Add project from disk** and pick the cloned folder.
2. Open it. The first import takes several minutes because Unity processes every model and texture.
3. Open `Assets/Scenes/0.unity` and press **Play**.

All models, textures and sounds the game uses are in the repository, so nothing else needs to be downloaded by hand.

## How it works

| Script | What it does |
|---|---|
| [`Girl.cs`](Assets/Scripts/Girl.cs) | Runs the Red Light, Green Light cycle: sings, turns the head, scans for movement and eliminates |
| [`EventManager.cs`](Assets/Scripts/EventManager.cs) | Sends "singing" and "scanning" events, so the doll never needs to know about each contestant |
| [`NPC.cs`](Assets/Scripts/NPC.cs) | Contestants. Extends `Player` with a random speed and stopping time |
| [`Player.cs`](Assets/Scripts/Player.cs) | Physics-based movement, elimination effects and the finish line in Level 1 |
| [`ThirdPersonRigidbodyController.cs`](Assets/Scripts/ThirdPersonRigidbodyController.cs) | Camera-relative movement, jumping, tries and respawning in Level 2 |
| [`CutsceneController.cs`](Assets/Scripts/CutsceneController.cs) | Plays the cutscene, handles Skip and fades into Level 2 |

```
Assets/
├── Scenes/            # 0 menu, 1 Red Light Green Light, CutScene2, 2 Glass Bridge
├── Scripts/           # gameplay code
├── Editor/            # one-click build for the web demo
├── WebGLTemplates/    # the page around the web demo
├── Prefab/, Prefabs/  # player, contestants, guards, blood, glass
└── Models/, characters/, Audio/, ...
web/                   # built web demo (menu and Level 1), served by Vercel
```

Built with Unity 6.3, the Universal Render Pipeline, the Input System, Cinemachine 3, Timeline and TextMesh Pro.

## Build the web demo

Install **Web Build Support** for the editor in Unity Hub, then choose **Tools > Build Web Demo (Level 1)**. The result goes to `web/`. On Vercel, import the repository and set the root directory to `web`; no build command is needed.

## What differs from the competition version

- The opening cutscene is not included, because its soundtrack came from the official trailer. **Play** goes straight to Level 1.
- Unused asset packs were removed.
- **Restart** in Level 2 now restarts Level 2. It used to load a different level.

## About the commit history

We built this as a group project during the semester and used Unity Version Control to manage it. I uploaded this public copy to GitHub later as a complete project, so the history here starts with one large commit and doesn't show the earlier work.

## Credits

The models, music and sounds come from many creators. They are listed with their licences in [CREDITS.md](CREDITS.md). *Squid Game* belongs to Netflix.
