# GorillaCosmetics Reborn Unity Project (PC Only)

Unity cosmetic exporter project for **[GorillaCosmetics Reborn](https://github.com/brady55435/GorillaCosmetics-reborn)**.

## Supported Exporters (`Window -> GorillaCosmetics`)
- **Hat Exporter (`.hat`)** — attach `HatDescriptor` (`Assets/Plugins/CustomCosmetics.dll`)
- **Material Exporter (`.gmat`)** — attach `MaterialDescriptor` + a `Renderer` with your material
- **Holdable Exporter (`.holdable`)** — attach `HoldableDescriptor` and assign `Left Hand Object` / `Right Hand Object` (auto-creates `(L)` and `(R)` slots in-game)
- **Badge Exporter (`.badge`)** — attach `BadgeDescriptor`

All exporters build **PC-only (`StandaloneWindows64`)** AssetBundles — no Android Build Support module is required.
