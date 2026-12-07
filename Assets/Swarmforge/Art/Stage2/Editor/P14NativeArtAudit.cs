#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Swarmforge.Presentation;
using UnityEditor;
using UnityEngine;

namespace Swarmforge.Art.Editor
{
    /// <summary>
    /// P14 generated-prefab audit; deliberately read-only. It does not change
    /// P8 gameplay, URP settings, models, packages, or generated assets.
    /// Run AFTER Generate and Integrate P8 Art, not before.
    /// </summary>
    public static class P14NativeArtAudit
    {
        [MenuItem("SWARMFORGE/Stage 2/Validate P14 Native Integration (Read Only)")]
        public static void Validate()
        {
            var issues = new List<string>();
            V12Stage2ArtCatalog catalog = V12Stage2ArtCatalog.Load();
            if (catalog == null || !catalog.IsComplete)
            {
                issues.Add("Missing or incomplete P14 catalog: run Generate and Integrate P8 Art first.");
            }
            else
            {
                GameObject[] all =
                {
                    catalog.FriendlyMiniBot, catalog.RedEnemyRobot, catalog.AutoCannon,
                    catalog.X2Chest, catalog.PlayerBase, catalog.EnemyFortress, catalog.Arena
                };
                foreach (GameObject prefab in all)
                {
                    if (prefab == null) { issues.Add("A required native prefab is null."); continue; }
                    if (prefab.GetComponentsInChildren<Collider>(true).Length != 0 ||
                        prefab.GetComponentsInChildren<Rigidbody>(true).Length != 0)
                        issues.Add(prefab.name + " unexpectedly contains gameplay physics components.");
                }
                long city = Triangles(catalog.Arena, false);
                if (city < 82324L)
                    issues.Add("Arena has " + city + " triangles, expected at least 82324 after P14.");
                foreach (GameObject robot in new[] { catalog.FriendlyMiniBot, catalog.RedEnemyRobot })
                {
                    long minimum = robot == catalog.FriendlyMiniBot ? 4824L : 4912L;
                    long actual = Triangles(robot, true);
                    if (actual < minimum)
                        issues.Add(robot.name + " LOD0=" + actual + " triangles; expected P14 >= " + minimum + ".");
                    LODGroup group = robot.GetComponent<LODGroup>();
                    if (group == null || group.GetLODs().Length != 3)
                    {
                        issues.Add(robot.name + " must have 3 real native LODs.");
                        continue;
                    }
                    int levelIndex = 0;
                    foreach (LOD level in group.GetLODs())
                    {
                        bool metal = false;
                        foreach (Renderer renderer in level.renderers)
                        {
                            if (renderer == null) continue;
                            Material mat = renderer.sharedMaterial;
                            if (mat == null || mat.name != "P14_MechSurface") continue;
                            metal = true;
                            if (mat.shader == null || mat.shader.name != "Universal Render Pipeline/Lit" ||
                                !mat.HasProperty("_Metallic") || !mat.HasProperty("_Smoothness") ||
                                Mathf.Abs(mat.GetFloat("_Metallic") - .52f) > .001f ||
                                Mathf.Abs(mat.GetFloat("_Smoothness") - .66f) > .001f)
                                issues.Add(robot.name + " P14 metal shader/roughness is wrong at LOD" + levelIndex + ".");
                        }
                        if (!metal) issues.Add(robot.name + " missing P14_MechSurface at LOD" + levelIndex + ".");
                        levelIndex++;
                    }
                }
                foreach (string layer in new[] { "Asphalt", "Grass", "Pavement", "CityGlass" })
                {
                    Transform part = catalog.Arena.transform.Find("LOD0_" + layer);
                    if (part == null || part.GetComponent<Renderer>() == null ||
                        part.GetComponent<Renderer>().sharedMaterial == null)
                    {
                        issues.Add("Missing city PBR layer LOD0_" + layer + ".");
                        continue;
                    }
                    Material m = part.GetComponent<Renderer>().sharedMaterial;
                    if (m.GetTexture("_BaseMap") == null || m.GetTexture("_BumpMap") == null ||
                        m.GetTexture("_MetallicGlossMap") == null)
                        issues.Add(layer + " has missing Albedo/Normal/Metallic PBR maps.");
                }
                Debug.Log("[SWARMFORGE P14] Native triangles: Arena=" + city +
                    " FriendlyLOD0=" + Triangles(catalog.FriendlyMiniBot, true) +
                    " RedLOD0=" + Triangles(catalog.RedEnemyRobot, true));
            }
            Debug.Log("[SWARMFORGE P14] generated-prefab audit findings=" + issues.Count +
                ". Read-only: no source/prefab/project settings altered.");
            foreach (string issue in issues) Debug.LogWarning("[SWARMFORGE P14] " + issue);
            EditorUtility.DisplayDialog("SWARMFORGE Stage 2 / P14 native art",
                issues.Count == 0
                    ? "P14 mesh counts, LODs, material properties and seven native prefabs verified. This does NOT establish visual match, mobile FPS, or P8 test pass."
                    : issues.Count + " P14 issues. Inspect the Console [SWARMFORGE P14] messages and regenerate the seven native prefabs in a clean test project.",
                "OK");
        }

        private static long Triangles(GameObject prefab, bool lod0Only)
        {
            if (prefab == null) return 0L;
            long count = 0;
            foreach (MeshFilter filter in prefab.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                if (lod0Only && !filter.name.StartsWith("LOD0_", StringComparison.Ordinal))
                    continue;
                count += (long)filter.sharedMesh.GetIndexCount(0) / 3;
            }
            return count;
        }
    }
}
#endif
