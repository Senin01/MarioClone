# Pip's Quest

A small 2D side-scrolling platformer for Unity **2021.3**. It uses the classic genre mechanics but has its own characters, art, sounds and levels.

## Run it

1. Open the project in Unity 2021.3.
2. Open `Assets/Mario/SampleScene.unity` and press **Play**.

You don't need to set anything up in the scene. `GameBootstrap` starts the game automatically. Sprites (text pixel art), sound effects (synthesised) and levels (text maps) are all generated in code.

## Controls

| Action | Keys |
| --- | --- |
| Move | Arrow keys / A, D |
| Jump (hold for higher) | Space / Z / W / Up |
| Run | Shift / X |
| Pause | Esc / P / Enter |

## Gameplay

- **Beetles** (purple): jump on them. Chaining stomps in one jump scores more.
- **Thornbacks** (green, spiky): landing on them hurts. Bump the block under them to knock them out.
- **Star blocks** give coins or a **Sun Berry**. Some bricks hold several coins.
- The Sun Berry makes Pip big. Big Pip can smash bricks and survives one hit.
- 100 coins give an extra life. Falling in a pit or running out of time costs a life.
- Touch the flag at the end of the stage. The higher you touch it, the more it scores, and leftover time becomes bonus points.

## Editing levels

The levels are text maps in `Assets/Platformer/Scripts/LevelData.cs`. Each one has 15 rows, and the legend is in that file. To add a stage, add another `LevelDef`.

## Code layout (`Assets/Platformer/Scripts`)

| File | Purpose |
| --- | --- |
| `GameManager.cs` | Game flow, score/lives/timer, HUD |
| `PlayerController.cs` | Movement physics, stomping, power states, death, goal sequence |
| `Enemy.cs`, `Block.cs`, `Items.cs`, `Effects.cs` | Enemies, hittable blocks, coins/power-up/flag, particles |
| `LevelBuilder.cs`, `LevelData.cs` | Turning text maps into the level |
| `Art.cs`, `SpriteFactory.cs`, `Sfx.cs` | Generated art and sound |
| `CameraFollow.cs`, `Layers.cs`, `GameBootstrap.cs` | Camera, physics layers, auto-start |
