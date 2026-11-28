# SWARMFORGE — Stage 2 P13B visual rejection and shader/URP diagnosis

Status: **VISUAL NOT ACCEPTED / RENDER ISSUE NOT CLOSED / P8 MANUAL GAMEPLAY REPORTED WORKING**.

## Authoritative target and scope

The Owner-approved portrait concept is the 942×1670 image **Neon Swarmforge Base Defense.png** (2026-11-28). Owner art brief: GitHub Art Issue #5 comment 7245403852. Do not treat that image as a flat scene background. Actual playable Unity output must contain editable 3D geometry and functional gameplay, with the existing P8 numeric balance, one real side x2 crate, real MiniBots and real base HP bars.

Visual differences still requiring an Art Director-led *source art* pass and real Unity 9:16 comparison:
1. Broad wet boulevard, perspective road and lane marking composition; reflections and streetlighting, no narrow overhead corridor.
2. Visible tall glass/steel *street-facing facades on both sides*; actual 3D floors/window rhythm, not flat strips.
3. Large readable articulated armored MiniBots and red enemies, not small cubes; actual P8 green x2 one lane t and t+8 must not overlap.
4. Lush non-spherical 3D flowers/trees, landscaping, benches, lamps, cafe props and sky depth.
5. Near cyan friendly fortified wall with green **3/3** HP bar ON FRONT; far red fortress with red **40/40** above. The reference's 100/100 HP values are NOT the approved P8 balance. Existing UI may occlude top fortress: retain current gameplay controls until Stage4 UI approval.

**No new gameplay authorization:** Do not add extra working crates, new projectile hit damage, 100HP balance or 5HP robot-base attacks from concept art.

## Source-level URP concern verified

Current GitHub PR #26 contains `Packages/manifest.json` with `com.unity.render-pipelines.universal` at **17.3.0**, but this source tree does NOT currently carry `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/QualitySettings.asset`, or a committed active URP Render Pipeline Asset. **A package dependency is not proof that URP is ACTIVE** in a fresh project. Assign a URP Asset (with Universal Renderer) under Project Settings > Graphics (Default Render Pipeline) and check Project Settings > Quality override before interpreting PBR material behavior.

Historical Owner `Editor.log` saved 2026-11-14 shows Unity 6000.3.28f1 errors:
- `Host type is not matching any asset type` at `Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractiveTransparent.shadergraph`;
- same at `Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader`.
These are **Unity package-cache import paths**, not model files in SWARMFORGE. This **does not prove** the exact same errors persist on P13B 2026-11-29; obtain current console log before modifying package versions or making a claimed fix. Do NOT edit files inside `Library/PackageCache` or `.github/workflows`.

## Repeatable, low-risk Owner verification in Unity 6000.3.28f1

1. Preserve a backup of the Owner-tested working P8/P13B project. Open a **fresh** exact-head ZIP folder in Unity Hub (not the previous `Library` cache).
2. Open Unity **Window > Package Manager**. Verify installed Universal RP 17.3.0 and its resolved dependencies are compatible with this Editor. If importing fails, capture the **first full red Console error and stack trace** (and a new Editor.log). Don't guess shader names.
3. Check **Edit > Project Settings > Graphics > Default Render Pipeline** and **Edit > Project Settings > Quality > Render Pipeline**. If no active URP Asset, use `Assets > Create > Rendering > URP Asset (with Universal Renderer)` and assign it under Graphics (and Quality if an override is used). These are Unity Editor changes; source checkout is not automatically configured unless their project assets/settings are saved and committed in a separate controlled step.
4. Run `SWARMFORGE > Stage 2 > Validate URP and P13B Rendering` (READ ONLY). Resolve any reported missing/unsupported URP Lit, missing native prefab catalog, missing model LODs or P12 surface PBR bindings. This menu changes **no files or gameplay**.
5. Only after URP imports successfully, run `SWARMFORGE > Stage 2 > Generate and Integrate P8 Art` to rebuild the 7 real P13B native prefabs and all PBR materials from the latest source. Inspect the generated 3D city and bot mesh, source PNG normal/mask textures and shader variants. Old prefabs are stale.
6. Play `Assets/Swarmforge/Scenes/V12_Trial.unity` in **9:16**. Capture real Game View image and compare with exact approved PNG, including screen coordinates of base, fortress, left x2, building facades, street, robots, lighting and HP bars. Run full EditMode + PlayMode, verify one-lane t/t+8 x2, center contact damage, HP2/HP3, 40/40 & 3/3, outcomes/restart/replay, legacy VS01 Battle scene, device profiler.

If import errors persist, classify the failure using exact `Editor.log` and report the first **package path, importer type, package versions, failing stack trace and timestamp**. Deleting a working project's generated data without backup can cause a long reimport; the fresh-folder retest is preferred. Do not change URP versions or source gameplay without a known failure.

## Boundaries

This follow-up introduces only the opt-in read-only Unity Editor diagnostics menu and these instructions. **It is not an Art rework, not an observed shader fix, not an accepted new camera, and not a new PASS**. Do not claim visual fidelity or cleared Console until real Unity screenshots and error-free test output exist. Stage 2 remains **BLOCKED / NOT FINAL**. Main, GitHub Actions, P8 simulation, PR merge state and VS01 must remain unchanged.
