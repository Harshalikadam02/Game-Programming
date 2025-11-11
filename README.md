# Assassin Escape - A Unity AI Project by HARSHALI KADAM

"Assassin Escape" is a 3D stealth-action game developed in Unity. The player must navigate three distinct levels, find a key, and reach an exit, all while evading a persistent, AI-driven-assassin. This project serves as a portfolio piece demonstrating skills in AI programming, level design, and core gameplay logic in C#.

![Screenshot of your game](game-screenshot-1.png)

## 🚀 Key Features

* **3 Distinct Levels:** Each level features a unique layout, requiring the player to adapt their strategy.
* **Stealth & Evade Gameplay:** The core loop is built on avoiding enemies, not confronting them.
* **Dynamic UI:** The UI updates in real-time to reflect the player's current objective ("Find the Key" -> "KEY PICKED").
* **Full Game Loop:** The project is a complete, playable game with a main menu, three levels, a win screen, and a lose screen.

## 🤖 Technical Highlights: AI & C#

This project was a deep dive into creating intelligent, dynamic, and efficient AI agents.

### 1. AI Pathfinding (Navigation)
* **Core Technology:** The assassins are powered by Unity's **`NavMeshAgent`** system.
* **Dynamic Following:** Each AI agent uses a `AINavigator.cs` script to find the player's `GameObject` (via the "Player" tag) and set its `agent.destination` to the player's position every frame. This ensures the AI is always pursuing the player.
* **Complex Level Navigation:** The levels were designed with multiple "islands" of terrain. To create a unified, complex path, I baked the NavMesh using `NavMeshSurface` set to `Collect Objects: All` and used invisible "bridge" colliders (Static, with Mesh Renderer disabled) to connect otherwise unreachable areas.

### 2. AI Spawning (Dynamic Instantiation)
* **Problem:** Hard-coding AI spawns is inflexible.
* **Solution:** I wrote a `AISpawner.cs` script that instantiates a set number of AI prefabs at runtime.
* **Safe & Valid Spawning:** The spawner doesn't just pick a random spot. It uses `NavMesh.SamplePosition` to find the *closest valid point* on the baked NavMesh. It then performs a `Physics.OverlapBox` check against an "Obstacle" `LayerMask` to ensure the AI doesn't spawn inside a building or another object, guaranteeing a valid, non-stuck spawn every time.

### 3. Core Game Logic (C#)
* **Player & World Interaction:** The `PlayerController.cs` script manages all player interactions. It uses `OnTriggerEnter` to check the `Tag` of objects it collides with.
* **State Management:** The script uses a simple boolean (`hasKey`) to manage the player's state. The door will not load the next scene unless `hasKey == true`.
* **Event-Driven Audio:** To solve the race condition where `SceneManager.LoadScene` would cut off the audio, I used an `Invoke()` command. When the door is triggered, it plays the `doorOpenSound` and *then* calls the `LoadNextScene()` function after a delay equal to the `doorOpenSound.length`.
* **Lose Condition:** The `AINavigator.cs` script also uses `OnTriggerEnter`. If the AI's trigger collider enters an object tagged "Player," it immediately calls `SceneManager.LoadScene("Lose")` to trigger the game-over state.