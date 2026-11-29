#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Swarmforge.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Swarmforge.Art.Editor
{
    /// <summary>
    /// Read-only Stage 2/P13B graphics audit. Intentionally does not edit
    /// Packages, ProjectSettings, generated materials, or simulation state.
    /// Requires the Owner's exact Unity build for meaningful results.
    /// </summary>
    public static class Stage2RenderPreflight
    {
        private const string ArtRoot = "Assets/Swarmforge/Art/Stage2/";
        private const string Generated = ArtRoot + "Generated/";

        [MenuItem("SWARMFORGE/Stage 2/Validate URP and P13B Rendering")]
        public static void Validate()
        {
            var issues = new List<string>();
            RenderPipelineAsset active = GraphicsSettings.currentRenderPipeline;
            RenderPipelineAsset global = GraphicsSettings.defaultRenderPipeline;
            RenderPipelineAsset quality = QualitySettings.renderPipeline;

            if (active == null || active.GetType().Name != "UniversalRenderPipelineAsset")
                issues.Add("No active Universal Render Pipeline Asset. Create an 'URP Asset (with Universal Renderer)' via Assets > Create > Rendering, assign it under Project Settings > Graphics > Default Render Pipeline, and check any Quality-level override. An installed URP package alone is not an active pipeline.");

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null || !lit.isSupported)
                issues.Add("URP/Lit shader is missing or unsupported. Inspect the exact Unity Console import errors and URP package installation before regenerating art.");

            V12Stage2ArtCatalog catalog = V12Stage2ArtCatalog.Load();
            if (catalog == null || !catalog.IsComplete)
                issues.Add("Stage 2 Resources art catalog is missing/incomplete. After a healthy URP import, run SWARMFORGE > Stage 2 > Generate and Integrate P8 Art; do not reuse old generated P11/P12 prefabs.");
            else
            {
                GameObject[] prefabs =
                {
                    catalog.FriendlyMiniBot, catalog.RedEnemyRobot, catalog.AutoCannon,
                    catalog.X2Chest, catalog.PlayerBase, catalog.EnemyFortress, catalog.Arena
                };
                foreach (GameObject prefab in prefabs)
                {
                    if (prefab == null) { issues.Add("One of the seven art prefab references is null."); continue; }
                    Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
                    if (renderers.Length == 0) issues.Add(prefab.name + " has no Renderer components.");
                    foreach (Renderer renderer in renderers)
                    {
                        Material mat = renderer.sharedMaterial;
                        if (mat == null || mat.shader == null || !mat.shader.isSupported ||
                            mat.shader.name == "Hidden/InternalErrorShader")
                            issues.Add(prefab.name + "/" + renderer.name + " has a missing, pink or unsupported shader.");
                    }
                    if (prefab.GetComponentsInChildren<Collider>(true).Length != 0)
                        issues.Add(prefab.name + " unexpectedly contains a physics Collider.");
                }
                foreach (GameObject bot in new[] { catalog.FriendlyMiniBot, catalog.RedEnemyRobot })
                {
                    if (bot == null) continue;
                    LODGroup lod = bot.GetComponent<LODGroup>();
                    if (lod == null || lod.GetLODs().Length != 3)
                        issues.Add(bot.name + " is missing the P12/P13 three-level LODGroup.");
                }
            }

            foreach (string category in new[] { "Asphalt", "Pavement", "Grass", "CityGlass" })
            {
                string path = Generated + "Materials/P12_" + category + ".mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null)
                {
                    issues.Add(path + " missing: regenerate native P13B art after URP repair.");
                    continue;
                }
                if (mat.GetTexture("_BaseMap") == null ||
                    mat.GetTexture("_BumpMap") == null ||
                    mat.GetTexture("_MetallicGlossMap") == null)
                    issues.Add(path + " missing one of its PBR Albedo/Normal/Mask bindings.");
            }

            Debug.Log("SWARMFORGE Stage2 render audit: Unity " + Application.unityVersion +
                "; active pipeline=" + (active != null ? active.name : "BUILT-IN / NONE") +
                "; Graphics default=" + (global != null ? global.name : "NONE") +
                "; Quality override=" + (quality != null ? quality.name : "NONE") +
                "; findings=" + issues.Count + ". No files/settings were changed.");
            foreach (string issue in issues)
                Debug.LogWarning("[SWARMFORGE P13B RENDER PREFLIGHT] " + issue);

            EditorUtility.DisplayDialog("SWARMFORGE Stage 2 / URP audit",
                issues.Count == 0
                    ? "Source/material pipeline checks passed. This does not prove absence of Unity package import errors, visual quality or performance. Run full Unity tests and review Console."
                    : issues.Count + " issue(s) found. Read Unity Console messages prefixed [SWARMFORGE P13B RENDER PREFLIGHT]. No settings were changed.",
                "OK");
        }
    }
}
#endif
