# CowBoo

**1st prize "Best Game" at the Franco-Belgian Game Jam 2025.**

Scare the cows with an air horn, vacuum the gas they release and bring enough of it to the tank to supply the city.

Made in Unity by an international team of 6. [Play it on itch.io](https://dirtscientist.itch.io/cowboo)

## Team

- **Erika Mariia Molchanova:** production, art, animation
- **Rico Parmentier:** art, animation
- **Rémy Masselot:** game design, sound design
- **Félix Sun:** game design, programming (cow spawning, gas stations, upgrades)
- **Antoine Califice:** VFX, programming
- **Enzo Dufour:** programming (cows, gas, tools, player, interface, audio)

## Cows, gas, tools and interface (Enzo Dufour)

- **Cows:** a [state machine](Assets/Script/Gameplay/Cow/CowController.cs) on a NavMesh. Cows [wander around](Assets/Script/Gameplay/Cow/States/PeaceState.cs), [run away](Assets/Script/Gameplay/Cow/States/AfraidState.cs) from the air horn and [release gas while they run](Assets/Script/Gameplay/Cow/States/FartState.cs) when the horn is held long enough.
- **Editor tools for the cows:** an [Inspector button](Assets/Script/Gameplay/Editor/CowNavMeshUtility.cs) puts one cow or every cow of the scene back on the NavMesh. A gizmo shows the path and the current state above each cow.
- **Gas clouds:** a second [state machine](Assets/Script/Gameplay/Fart/FartController.cs). A cloud follows its cow, then runs away from the player until it is vacuumed or disappears.
- **Tools:** the [air horn](Assets/Script/Gameplay/AirHorn/AirHorn.cs) has two power levels and the [vacuum](Assets/Script/Gameplay/Vacuum/Vacuum.cs) pulls the clouds inside a cone. Both drain a shared [battery](Assets/Script/S_Managers/BatteryManager.cs) that the collected gas recharges. It can be charged above its maximum but the extra energy then drains on its own. An empty battery ends the game.
- **Player:** [movement](Assets/Script/Gameplay/Player/PlayerMovement.cs), camera and [input](Assets/Script/Input/InputReader.cs) for keyboard, mouse and gamepad. The game [detects the device in use](Assets/Script/S_Managers/InputDeviceManager.cs) and hides the cursor on gamepad.
- **Interface:** the [main menu](Assets/Script/S_Managers/MenuManager.cs) with its volume and display settings, the [battery gauge](Assets/Script/UI/BatteryUI.cs), the [switch between game, upgrade and end screens](Assets/Script/S_Managers/UIManager.cs) and the [end screen](Assets/Script/UI/EndGameUI.cs) with the score and play time.
- **Audio:** [sound playback](Assets/Script/S_Managers/AudioManager.cs) by name, used by the whole game.
- **After the jam:** three months later, a rework of the cow navigation, the interface, the sound and the upgrade menu.

The [upgrades](Assets/Script/S_Managers/UpgradeManager.cs) were programmed with Félix Sun.

## Open the project

Unity 6000.0.7f1, scene to play `Assets/Scenes/Menu`.

Third-party assets: Kenney fonts and icons, Water Stylized Shader.
