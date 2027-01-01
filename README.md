# GorillaCosmetics Reborn Unity Project (PC Only)

Combined Unity 6 URP cosmetic exporter project for **[GorillaCosmetics Reborn](https://github.com/brady55435/GorillaCosmetics-reborn)**, integrating the Gorilla rig & custom cosmetics tools from **[wryser/CustomCosmeticsProject](https://github.com/wryser/CustomCosmeticsProject)**.

## Scenes
- **`Assets/Scenes/Scene.unity`** *(auto-opens on startup)* — Main Gorilla rig scene (`gorilla.fbx`, URP fur/face materials, and bone hierarchy for aligning hats, badges, holdables, and shirts).
- **`Assets/Scenes/SampleScene.unity`** — Classic GorillaCosmetics wardrobe/mirror preview scene.

## Supported Exporters
### `Window -> GorillaCosmetics` *(PC-Only `StandaloneWindows64`, no Android module required)*
- **Hat Exporter (`.hat`)** — `HatDescriptor`
- **Material Exporter (`.gmat`)** — `MaterialDescriptor`
- **Holdable Exporter (`.holdable`)** — `HoldableDescriptor` (`Left Hand Object` / `Right Hand Object`)
- **Badge Exporter (`.badge`)** — `BadgeDescriptor`
- **Shirt Exporter (`.gshirt`)** — `Body`, `Head`, `LeftUpper`, `RightUpper`, `LeftLower`, `RightLower`, `LeftHand`, `RightHand`

### `Custom Cosmetics` *(Wryser Exporters & Custom Inspector Windows)*
- Includes `HoldableExporter`, `HatExporter`, `BadgeExporter`, `MaterialExporter`, and the custom descriptor inspectors.

## Credits
- **wryser** — [`wryser/CustomCosmeticsProject`](https://github.com/wryser/CustomCosmeticsProject) (Gorilla rig, `CustomCosmetics.dll`, and Custom Cosmetics exporters/inspectors)
