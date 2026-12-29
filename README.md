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
- **Enzo Dufour:** programming

## Cows, gas and tools (Enzo Dufour)

- **Cows:** a [state machine](Assets/Script/Gameplay/Cow/CowController.cs) on a NavMesh. Cows wander around, run away from the air horn and release gas when the horn is held long enough.
- **Gas clouds:** a second [state machine](Assets/Script/Gameplay/Fart/FartController.cs). A cloud follows its cow, then runs away from the player until it is vacuumed or disappears.
- **Tools:** the [air horn](Assets/Script/Gameplay/AirHorn/AirHorn.cs) and the [vacuum](Assets/Script/Gameplay/Vacuum/Vacuum.cs) drain a shared [battery](Assets/Script/S_Managers/BatteryManager.cs). It can be charged above its maximum but the extra energy then drains on its own. An empty battery ends the game.
- **Interface and audio:** [menus](Assets/Script/S_Managers/MenuManager.cs), [in-game interface](Assets/Script/S_Managers/UIManager.cs) and [sound playback](Assets/Script/S_Managers/AudioManager.cs).

The [upgrades](Assets/Script/S_Managers/UpgradeManager.cs) were programmed with Félix Sun.

## Open the project

Unity 6000.0.7f1, scene to play "Assets/Scenes/Menu.unity".

Third-party assets: Kenney fonts and icons, Water Stylized Shader.
