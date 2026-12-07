#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Swarmforge.Art.Editor
{
    /// <summary>
    /// Diagnostic-only A/B switch. No asset, scene, package, project setting,
    /// gameplay, player-build or saved preference is modified.
    /// SessionState survives domain reloads but resets after closing Unity.
    /// </summary>
    public static class P13BReflectionProbeIsolation
    {
        private const string Key =
            "SWARMFORGE.P13B.AB.DisableRealtimeReflectionProbe";
        private const string ToggleMenu =
            "SWARMFORGE/Stage 2/Diagnostics/Disable P13B Realtime Probe (A-B)";
        private const string ReportMenu =
            "SWARMFORGE/Stage 2/Diagnostics/Inspect URP Package Importers (Read Only)";

        [MenuItem(ToggleMenu, false, 240)]
        public static void ToggleProbe()
        {
            bool disabled = !SessionState.GetBool(Key, false);
            SessionState.SetBool(Key, disabled);
            Menu.SetChecked(ToggleMenu, disabled);
            Debug.Log("[SWARMFORGE P13B A/B] ReflectionProbe=" +
                (disabled ? "OFF (isolation)" : "ON (baseline)") +
                ". STOP and then PLAY again to apply. " +
                "The flag resets when this Unity Editor closes.");
        }

        [MenuItem(ToggleMenu, true)]
        public static bool ValidateToggle()
        {
            Menu.SetChecked(ToggleMenu, SessionState.GetBool(Key, false));
            return true;
        }

        [MenuItem(ReportMenu, false, 241)]
        public static void InspectImporters()
        {
            // Only inspect metadata. No AssetDatabase.Refresh, ImportAsset,
            // ReimportAll, Package Manager mutations or reflection renders.
            // If importer access itself logs an error, capture that evidence.
            var paths = new[]
            {
                "Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractive.shadergraph",
                "Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader",
                "Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractiveTransparent.shadergraph",
                "Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader"
            };
            Debug.Log("[SWARMFORGE P13B A/B] Inspecting package importer metadata " +
                "(no forced reimport). ReflectionProbe isolation=" +
                (SessionState.GetBool(Key, false) ? "OFF" : "ON") + ".");
            foreach (string path in paths)
            {
                try
                {
                    AssetImporter importer = AssetImporter.GetAtPath(path);
                    Type assetType = AssetDatabase.GetMainAssetTypeAtPath(path);
                    string imp = importer == null ? "(null)" : importer.GetType().FullName;
                    string typ = assetType == null ? "(null)" : assetType.FullName;
                    Debug.Log("[SWARMFORGE P13B import] " + path +
                        " | importer=" + imp + " | mainType=" + typ);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[SWARMFORGE P13B import] " + path +
                        " | metadata lookup threw " + ex.GetType().Name +
                        ": " + ex.Message);
                }
            }
            Debug.Log("[SWARMFORGE P13B A/B] Inspection finished. " +
                "Compare fresh Editor.log during idle, Play and Stop in both modes.");
        }
    }
}
#endif
