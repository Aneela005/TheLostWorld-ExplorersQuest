# The Lost World – The Explorer's Quest (60% Implementation Prototype)

**Course:** Game Design and Development  
**Engine:** Unity 6 (`6000.6.3f1`) — C#  
**Group Members:** Moumna & Aneela  

---

## 🎮 Game Overview
*The Lost World – The Explorer’s Quest* is a 3D third-person educational adventure game aimed at players aged 10–16. Players control **Alex**, a curious 12-year-old explorer on a mission to recover scattered pieces of the ancient **Knowledge Crystal** by exploring themed worlds, avoiding hazards, and solving educational riddles.

---

## ✅ 60% Milestone Features Implemented (Level 1: Jungle World)
- **5-Button Main Menu & Animated Loading Screen:** Includes Play, How to Play, Settings (Volume Control), Credits, Exit, and a `0%–100%` progress loader (`MainMenuEnhancer.cs`).
- **3D Kid Explorer Movement & Camera:** Third-person movement (`WASD`), jumping (`Space`), and smooth camera follow with procedural limb animations (`PlayerController.cs`, `ProceduralAnimator.cs`).
- **Multi-Step Educational Quiz System:** Proximity-based `[E]` interaction with Clue Tablets and NPCs (`Ranger Leo` & `Scholar Maya`) featuring non-punitive hints on wrong answers (`InteractableNPC.cs`).
- **Patrolling & Chasing Enemy AI + Hazards:** 8-legged animated Jungle Spiders that patrol and pursue the player, river water hazards, and checkpoint respawning (`EnemyPatrolChase.cs`, `HazardAndCrystal.cs`).
- **HUD, Lives & Countdown Timer:** Tracks 3 Lives, Crystal count (`0/2`), Mission Objective, and a 4-minute (`04:00`) exploration countdown timer (`GameManager.cs`).

---

## 🕹️ Controls

| Key | Action |
| :--- | :--- |
| **W A S D / Arrow Keys** | Move Alex |
| **Spacebar** | Jump |
| **E** | Interact with NPCs & Clue Tablets |
| **Esc** | Pause / Resume Game |

---

## 🚀 How to Run the Playable Build
1. Download **`GameBuild.zip`** from this repository.
2. Extract the ZIP folder on a Windows PC.
3. Double-click **`TheLostWorld.exe`** to launch the game.

