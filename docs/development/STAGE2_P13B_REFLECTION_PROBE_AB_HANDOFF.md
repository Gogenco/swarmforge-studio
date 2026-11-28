# SWARMFORGE Stage 2 / P13B Reflection Probe and URP importer isolation

Owner source: https://github.com/Gogenco/swarmforge-studio/issues/4#issuecomment-7247022894
Baseline before this diagnostic: `22142c2b59c517b93b74de86d2ed8678653277e4`.

## Known Owner Unity evidence (2026-11-29)
Unity **6000.3.28f1**, Unity Registry URP/Core/Shader Graph **17.3.0**, URP Config **17.0.3**. Seven generated/bound art prefabs, active `SWARMFORGE_URP`, preflight `findings=0`, P8 combat, HP bars and Win/Lose working by Owner report. **Reimport All was already tried and FAILED to clear these errors**:

- `Host type is not matching any asset type at Path Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractive.shadergraph`
- `Host type is not matching any asset type at Path Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader`

Earlier Editor.log additionally mentioned AutodeskInteractiveTransparent.shadergraph and TraceRenderingLayerMask.urtshader. Stack traces have passed through both `AssetPostprocessingInternal:PostprocessAllAssets` and `ScriptableRuntimeReflectionSystemWrapper:Internal_ScriptableRuntimeReflectionSystemWrapper_TickRealtimeProbes`. This suggests at least two potential triggers. Neither a URP version mismatch nor the P13B ReflectionProbe is yet proven the cause.

## Exact change — opt-in and reversible
`V12TrialView` still creates exactly the SAME one-shot realtime 64px reflection probe by default. ONLY in Unity Editor, the session key `SWARMFORGE.P13B.AB.DisableRealtimeReflectionProbe` can block BOTH the probe GameObject and the `RenderProbe()` call. It does not change shader loading, art materials, scene serialization, quality settings, game simulation or player builds. Default OFF: no toggle active, original probe ON. Closing Unity resets the Editor session key.

Unity menu `SWARMFORGE > Stage 2 > Diagnostics > Disable P13B Realtime Probe (A-B)`:
- **Unchecked:** Original path / probe ON, `RenderProbe()` occurs.
- **Checked:** Isolated path / probe completely absent, no `RenderProbe()`.
- Stop and Play again after each toggle. Console logs `[SWARMFORGE P13B A/B]` state when scene is built. Toggle again (unchecked), or close Unity, to restore original behavior.

Additional optional menu `SWARMFORGE > Stage 2 > Diagnostics > Inspect URP Package Importers (Read Only)`: only `AssetImporter.GetAtPath` and `AssetDatabase.GetMainAssetTypeAtPath` for exact two current and two historical package asset paths; never forces an import. It reports registered importer class and main asset type, or exceptions. These calls may themselves elicit Unity import diagnostics, so use only as a separate controlled step.

## A/B protocol (fresh separate Unity project)
1. Preserve the previous working P13B folder. Extract the new exact GitHub HEAD ZIP in a DIFFERENT path. Open with Unity 6000.3.28f1. Generate art via `SWARMFORGE > Stage 2 > Generate and Integrate P8 Art` only if fresh project catalog is missing. Run existing `Validate URP and P13B Rendering` menu, record findings and Graphics/Quality URP.
2. **A / Baseline**, checkbox UNCHECKED. STOP Play, CLEAR Console (disable Collapse; enable Error Pause only if desired). Note whether errors arise while EDITOR IDLE. Press PLAY, wait for scene and 9:16 Game, note exact error count, first full stack trace, timestamp and probe GameObject `V12_Trial_City_Reflection`. STOP and observe whether errors recur. Save Editor.log; do not perform Reimport All here.
3. **B / Probe isolated**, check menu item. STOP, CLEAR Console; again observe EDITOR IDLE, then PLAY 9:16; confirm Console states `Runtime ReflectionProbe omitted` and `V12_Trial_City_Reflection` is ABSENT. Record first full error and whether failures at `AssetPostprocessingInternal` vs `TickRealtimeProbes` differ. STOP, repeat if necessary; do not change package versions or URP settings between A and B.
4. **A restored**, uncheck menu (or close and reopen Editor), then repeat PLAY: probe must reappear with same native P13B city. If wanting package importer metadata, run the separate read-only inspector AFTER A/B so it does not contaminate error timings.
5. Run full Unity EditMode/PlayMode including new `V12Trial_P13BOptInProbeAB_ChangesOnlyProbeNotP8Snapshot` with the CHECKBOX UNCHECKED on final acceptance run. The existing P13B HP test accepts both modes; the A/B test restores its initial session flag in `finally`. Report actual test counts rather than old historical results.

### Interpretation
- **Importer errors during idle in A and B**: this probe is NOT a necessary condition; investigate Unity package custom importer, Shader Graph editor extensions, duplicated meta/GUID/package cache and clean official URP sample project / Unity issue tracker using fresh logs. Do NOT delete PackageCache or blindly downgrade packages.
- **TickRealtimeProbes stack appears ONLY in A/ON, disappears in B/OFF** while import errors persist: isolate realtime probe render trigger; removing/deactivating a probe is NOT evidence that package importer itself is repaired.
- **Both categories disappear in B and recur in A**: probe-triggered import/realtime path is a strong candidate; review Unity rendering compatibility and consider an approved non-realtime/baked fallback AFTER owner evidence.
- **No meaningful difference**: P13B probe is unlikely the root cause. Escalate package importer repro on a clean Unity 6000.3.28f1 URP project and provide both Editor.logs.
- **Crashes or missing art**: STOP, preserve logs, use prior baseline and don't continue other scene edits.

## Validation and constraints
Developer cannot run Unity Editor in this environment. New Unity compilation, scene loading, PlayMode and importer behavior **NOT VERIFIED**; this commit creates a controlled experiment, not a confirmed fix. Before/after diff is LIMITED TO two source C# files, a new Editor diagnostic script and its .meta, and this handoff document. P8 30Hz sim, x2 two real bots t/t+8 at identical X, 12s boost, one left HP5 chest, HP2/HP3, C1–C6 center battle, FortniteHP40/BaseHP3, Win/Lose/Restart/Replay, both base HP bars, and legacy Battle.unity are untouched. No main, merge, Actions or package modifications.
