# GorillaCosmetics Reborn Unity Project (PC Only)

Combined Unity cosmetic exporter project for **[GorillaCosmetics Reborn](https://github.com/brady55435/GorillaCosmetics-reborn)**, integrating the Gorilla rig & custom cosmetics tools from **[wryser/CustomCosmeticsProject](https://github.com/wryser/CustomCosmeticsProject)**.

## Scenes
- **`Assets/Scenes/Scene.unity`** — Main Gorilla rig scene (`gorilla.fbx`, fur/face materials, and bone hierarchy for aligning hats, badges, and holdables).
- **`Assets/Scenes/SampleScene.unity`** — Classic GorillaCosmetics wardrobe/mirror preview scene.

## Supported Exporters
### `Window -> GorillaCosmetics` *(PC-Only `StandaloneWindows64`, no Android module required)*
- **Hat Exporter (`.hat`)** — `HatDescriptor`
- **Material Exporter (`.gmat`)** — `MaterialDescriptor`
- **Holdable Exporter (`.holdable`)** — `HoldableDescriptor` (`Left Hand Object` / `Right Hand Object`)
- **Badge Exporter (`.badge`)** — `BadgeDescriptor`

### `Custom Cosmetics` *(Wryser Exporters & Custom Inspector Windows)*
- Includes `HoldableExporter`, `HatExporter`, `BadgeExporter`, `MaterialExporter`, and the custom descriptor inspectors.

## Credits
- **wryser** — [`wryser/CustomCosmeticsProject`](https://github.com/wryser/CustomCosmeticsProject) (Gorilla rig, `CustomCosmetics.dll`, and Custom Cosmetics exporters/inspectors)
