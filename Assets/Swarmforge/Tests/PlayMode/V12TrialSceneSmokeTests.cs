using System.Collections;
using NUnit.Framework;
using Swarmforge.Presentation;
using Swarmforge.Simulation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Swarmforge.Tests
{
    public sealed class V12TrialSceneSmokeTests
    {
        [UnityTest]
        public IEnumerator V12Trial_P13BHealthDisplayUsesActualBalanceAndRestarts()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.CurrentSnapshot.BaseHP, Is.EqualTo(3));
            Assert.That(entry.CurrentSnapshot.FortressHP, Is.EqualTo(40));
            Assert.That(V12BaseHealthDisplay.Label(entry.CurrentSnapshot.BaseHP, 3), Is.EqualTo("3/3"));
            Assert.That(V12BaseHealthDisplay.Label(entry.CurrentSnapshot.FortressHP, 40), Is.EqualTo("40/40"));
            Assert.That(V12BaseHealthDisplay.Fraction(2, 3), Is.EqualTo(2f / 3f).Within(.0001f));
            Assert.That(V12BaseHealthDisplay.Fraction(39, 40), Is.EqualTo(.975f).Within(.0001f));
            Assert.That(V12BaseHealthDisplay.Fraction(0, 3), Is.Zero);
            entry.RestartMatch();
            Assert.That(entry.CurrentSnapshot.BaseHP, Is.EqualTo(3));
            Assert.That(entry.CurrentSnapshot.FortressHP, Is.EqualTo(40));
            var probe = GameObject.Find("V12_Trial_City_Reflection");
#if UNITY_EDITOR
            if (UnityEditor.SessionState.GetBool(
                "SWARMFORGE.P13B.AB.DisableRealtimeReflectionProbe", false))
            {
                Assert.That(probe, Is.Null,
                    "Opt-in Editor A/B mode must omit the runtime probe.");
            }
            else
#endif
            {
                Assert.That(probe, Is.Not.Null, "Generate and bind P13B native art first.");
                Assert.That(probe.GetComponent<ReflectionProbe>().resolution, Is.EqualTo(64));
            }
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator V12Trial_P13BOptInProbeAB_ChangesOnlyProbeNotP8Snapshot()
        {
            // This is the same test-only key used by the Editor menu and
            // runtime View. Always restore it even if NUnit fails.
            const string key = "SWARMFORGE.P13B.AB.DisableRealtimeReflectionProbe";
            bool previous = UnityEditor.SessionState.GetBool(key, false);
            try
            {
                UnityEditor.SessionState.SetBool(key, true);
                SceneManager.LoadScene("V12_Trial");
                yield return null;
                yield return null;
                Assert.That(GameObject.Find("V12_Trial_City_Reflection"), Is.Null);
                var without = Object.FindFirstObjectByType<V12TrialEntryPoint>();
                Assert.That(without, Is.Not.Null);
                Assert.That(without.CurrentSnapshot, Is.Not.Null);
                ulong config = without.CurrentSnapshot.ConfigHash;
                int baseHP = without.CurrentSnapshot.BaseHP;
                int fortHP = without.CurrentSnapshot.FortressHP;
                int boxHP = without.CurrentSnapshot.BoxHP;

                UnityEditor.SessionState.SetBool(key, false);
                SceneManager.LoadScene("V12_Trial");
                yield return null;
                yield return null;
                var with = Object.FindFirstObjectByType<V12TrialEntryPoint>();
                Assert.That(with, Is.Not.Null);
                Assert.That(GameObject.Find("V12_Trial_City_Reflection"), Is.Not.Null,
                    "The default P13B reflection path must remain available.");
                Assert.That(with.CurrentSnapshot.ConfigHash, Is.EqualTo(config));
                Assert.That(with.CurrentSnapshot.BaseHP, Is.EqualTo(baseHP));
                Assert.That(with.CurrentSnapshot.FortressHP, Is.EqualTo(fortHP));
                Assert.That(with.CurrentSnapshot.BoxHP, Is.EqualTo(boxHP));
                Assert.That(V12TrialSimulation.BoostFollowupDelayTicks, Is.EqualTo(8));
            }
            finally
            {
                UnityEditor.SessionState.SetBool(key, previous);
            }
        }
#endif

        [UnityTest]
        public IEnumerator V12Trial_Stage2SevenNativePrefabsAreBoundWithoutChangingCombat()
        {
            // Artist-generated native Mesh/Material/Prefab assets must first be
            // bound using SWARMFORGE > Stage 2 > Generate and Integrate P8 Art.
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            V12Stage2ArtCatalog art = V12Stage2ArtCatalog.Load();
            Assert.That(art, Is.Not.Null, "Run Stage 2 Generate and Integrate P8 Art in Unity before tests.");
            Assert.That(art.IsComplete, Is.True, "All seven actual Art Director prefabs must be assigned.");
            GameObject arena = GameObject.Find("Trial_Art_Arena");
            GameObject cannon = GameObject.Find("P2_Auto_Cannon");
            GameObject chest = GameObject.Find("X2_Destructible_Box");
            GameObject friend = GameObject.Find("P2_MiniBot");
            GameObject fortress = GameObject.Find("P2_Enemy_Fortress");
            GameObject baseRoot = GameObject.Find("Player_Base");
            Assert.That(arena, Is.Not.Null);
            Assert.That(cannon, Is.Not.Null);
            Assert.That(chest, Is.Not.Null);
            Assert.That(friend, Is.Not.Null);
            Assert.That(fortress, Is.Not.Null);
            Assert.That(baseRoot, Is.Not.Null);
            Assert.That(arena.GetComponentsInChildren<MeshFilter>().Length, Is.GreaterThan(0));
            Assert.That(cannon.GetComponentsInChildren<MeshFilter>().Length, Is.GreaterThan(0));
            Assert.That(chest.GetComponentsInChildren<MeshFilter>().Length, Is.GreaterThan(0));
            Assert.That(friend.GetComponentsInChildren<MeshFilter>().Length, Is.GreaterThan(0));
            // Reworked P9 cannon local muzzle +Z .9535 still ends at true shot Z=0.
            float muzzleZ = cannon.transform.position.z + .9535f * cannon.transform.localScale.z;
            Assert.That(Mathf.Abs(muzzleZ), Is.LessThan(.025f));
            Assert.That(Mathf.Abs(friend.transform.position.x - cannon.transform.position.x),
                Is.LessThan(.0001f), "Green bot must appear from the same muzzle X without lateral fan-out.");
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.CurrentSnapshot.RawShots, Is.EqualTo(1));
            Assert.That(entry.CurrentSnapshot.BoxHP, Is.EqualTo(5));
            Assert.That(entry.CurrentSnapshot.FortressHP, Is.EqualTo(40));
        }

        [UnityTest]
        public IEnumerator V12Trial_P12PortraitFramingAndHeroScalePreserveLogicalMuzzle()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var art = V12Stage2ArtCatalog.Load();
            Assert.That(art, Is.Not.Null,
                "Generate and Integrate P8 Art in Unity before Stage 2 acceptance tests.");
            Assert.That(art.IsComplete, Is.True);
            var cameraObject = GameObject.Find("V12_Trial_Camera");
            var cannon = GameObject.Find("P2_Auto_Cannon");
            var green = GameObject.Find("P2_MiniBot");
            Assert.That(cameraObject, Is.Not.Null);
            Assert.That(cannon, Is.Not.Null);
            Assert.That(green, Is.Not.Null);
            Camera cam = cameraObject.GetComponent<Camera>();
            Assert.That(cam, Is.Not.Null);
            Assert.That(cam.orthographic, Is.False,
                "P11 Owner approved a true perspective trial, not a flat top-down map.");
            Assert.That(cam.fieldOfView, Is.InRange(57f, 59f));
            Assert.That(cam.transform.eulerAngles.y, Is.InRange(0f, .01f),
                "No yaw drift is allowed until touch aim is Unity-retested.");
            Assert.That(cam.transform.eulerAngles.x, Is.InRange(35f, 41f),
                "P12 must look forward into the street instead of overhead.");
            Assert.That(green.transform.localScale.x, Is.InRange(.75f, .85f));
            Assert.That(cannon.transform.localScale.x, Is.GreaterThanOrEqualTo(.8f));
            Assert.That(Mathf.Abs(cannon.transform.position.z +
                .9535f * cannon.transform.localScale.z), Is.LessThan(.025f));
            Assert.That(Mathf.Abs(green.transform.position.x - cannon.transform.position.x),
                Is.LessThan(.0001f), "P8 x2 and solo paths must remain at captured aim X.");
            var fillLight = GameObject.Find("V12_Trial_Cool_Fill");
            Assert.That(fillLight, Is.Not.Null);
            Assert.That(fillLight.GetComponent<Light>().shadows, Is.EqualTo(LightShadows.None));
        }

        [UnityTest]
        public IEnumerator V12Trial_FinalCityNativeArenaAndDaylightPreserveP8PlayableLandmarks()
        {
            // Requires the Owner's editor generation before Test Runner:
            // SWARMFORGE > Stage 2 > Generate and Integrate P8 Art.
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            V12Stage2ArtCatalog art = V12Stage2ArtCatalog.Load();
            Assert.That(art, Is.Not.Null, "Generate and Integrate P8 Art in Unity first.");
            Assert.That(art.IsComplete, Is.True);
            GameObject city = GameObject.Find("Trial_Art_Arena");
            GameObject baseRoot = GameObject.Find("Player_Base");
            GameObject fortress = GameObject.Find("P2_Enemy_Fortress");
            GameObject cannon = GameObject.Find("P2_Auto_Cannon");
            GameObject chest = GameObject.Find("X2_Destructible_Box");
            GameObject green = GameObject.Find("P2_MiniBot");
            GameObject cameraObject = GameObject.Find("V12_Trial_Camera");
            Assert.That(city, Is.Not.Null);
            Assert.That(baseRoot, Is.Not.Null);
            Assert.That(fortress, Is.Not.Null);
            Assert.That(cannon, Is.Not.Null);
            Assert.That(chest, Is.Not.Null);
            Assert.That(green, Is.Not.Null);
            Assert.That(cameraObject, Is.Not.Null);
            Camera cam = cameraObject.GetComponent<Camera>();
            Assert.That(cam.orthographic, Is.False);
            Assert.That(cam.fieldOfView, Is.InRange(57f, 59f));
            Assert.That(cam.backgroundColor.b, Is.GreaterThan(.85f));
            Assert.That(cam.transform.eulerAngles.x, Is.InRange(35f, 41f));
            Assert.That(green.transform.localScale.x, Is.InRange(.75f, .80f));
            Assert.That(Mathf.Abs(green.transform.position.x - cannon.transform.position.x),
                Is.LessThan(.0001f), "P8 green muzzle aim X must remain exact.");
            Assert.That(Mathf.Abs(cannon.transform.position.z +
                .9535f * cannon.transform.localScale.z), Is.LessThan(.025f));
            foreach (GameObject landmark in new[] { cannon, chest, baseRoot, fortress })
            {
                Vector3 projected = cam.WorldToViewportPoint(landmark.transform.position);
                Assert.That(projected.z, Is.GreaterThan(0f), landmark.name + " is behind city camera");
                Assert.That(projected.x, Is.InRange(.01f, .99f), landmark.name + " is cropped in X");
                Assert.That(projected.y, Is.InRange(.01f, .99f), landmark.name + " is cropped in Y");
            }
            var sun = GameObject.Find("V12_Trial_Light").GetComponent<Light>();
            Assert.That(sun.shadows, Is.EqualTo(LightShadows.Soft));
            Assert.That(sun.shadowStrength, Is.InRange(.2f, .4f));
            var citySurface = city.transform.Find("LOD0_Surface");
            Assert.That(citySurface, Is.Not.Null);
            Assert.That(citySurface.GetComponent<Renderer>().shadowCastingMode,
                Is.EqualTo(UnityEngine.Rendering.ShadowCastingMode.On));
            foreach (Collider collider in city.GetComponentsInChildren<Collider>(true))
                Assert.Fail("City art must not introduce physics collisions: " + collider.name);
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.CurrentSnapshot.FortressHP, Is.EqualTo(40));
            Assert.That(entry.CurrentSnapshot.BoxHP, Is.EqualTo(5));
        }

        [UnityTest]
        public IEnumerator V12Trial_P12HeroModelIsReadableWithoutCrossingTrueX2Gap()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            Camera cam = GameObject.Find("V12_Trial_Camera").GetComponent<Camera>();
            GameObject green = GameObject.Find("P2_MiniBot");
            GameObject cannon = GameObject.Find("P2_Auto_Cannon");
            Assert.That(cam, Is.Not.Null);
            Assert.That(green, Is.Not.Null);
            Assert.That(cannon, Is.Not.Null);
            Assert.That(cam.orthographic, Is.False);
            Assert.That(green.transform.localScale.x, Is.InRange(.77f, .79f));
            Assert.That(green.transform.localScale.y, Is.InRange(.79f, .81f));
            Assert.That(green.transform.localScale.z, Is.InRange(.56f, .59f));
            Assert.That(Mathf.Abs(green.transform.position.x - cannon.transform.position.x),
                Is.LessThan(.0001f));
            float minimumGap = 7f * 340f * 18f / 51000f;
            Assert.That(1.315f * green.transform.localScale.z, Is.LessThan(minimumGap),
                "P12 native mesh body depth must leave space for true +8 tick follower.");
            Vector3 foot = cam.WorldToViewportPoint(green.transform.position);
            Vector3 helmet = cam.WorldToViewportPoint(green.transform.position +
                Vector3.up * (3.2078f * green.transform.localScale.y));
            Assert.That(helmet.y - foot.y, Is.GreaterThan(.10f),
                "P12 foreground green mech should be readable at 9:16.");
            Assert.That(V12TrialSimulation.BoostFollowupDelayTicks, Is.EqualTo(8));
        }

        [UnityTest]
        public IEnumerator V12Trial_P11PerspectiveAimRailMapsTouchToActualCannonX()
        {
            // Camera perspective MUST NOT remap a bottom-screen drag to
            // another lane. Compare the exact helper used by ReadPointer's
            // V12TrialView path against the real projected muzzle plane.
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            Camera cam = GameObject.Find("V12_Trial_Camera").GetComponent<Camera>();
            Assert.That(cam.orthographic, Is.False);
            var definition = V12P2Presets.Create(2);
            float leftWorldX = -3.2f, rightWorldX = 3.2f;
            float left = cam.WorldToScreenPoint(new Vector3(leftWorldX, .5f, 0f)).x;
            float right = cam.WorldToScreenPoint(new Vector3(rightWorldX, .5f, 0f)).x;
            float center = cam.WorldToScreenPoint(new Vector3(0f, .5f, 0f)).x;
            Assert.That(left, Is.LessThan(center));
            Assert.That(center, Is.LessThan(right));
            Assert.That(V12TrialAimProjection.ScreenToAim(cam, left,
                definition.CannonMinX, definition.CannonMaxX,
                leftWorldX, rightWorldX), Is.EqualTo(definition.CannonMinX));
            Assert.That(V12TrialAimProjection.ScreenToAim(cam, right,
                definition.CannonMinX, definition.CannonMaxX,
                leftWorldX, rightWorldX), Is.EqualTo(definition.CannonMaxX));
            Assert.That(V12TrialAimProjection.ScreenToAim(cam, center,
                definition.CannonMinX, definition.CannonMaxX,
                leftWorldX, rightWorldX), Is.EqualTo(0));
            GameObject cannon = GameObject.Find("P2_Auto_Cannon");
            GameObject green = GameObject.Find("P2_MiniBot");
            Assert.That(Mathf.Abs(cannon.transform.position.x - green.transform.position.x),
                Is.LessThan(.0001f), "True green P8 shot stays on the muzzle line.");
            Assert.That(V12TrialSimulation.BoostFollowupDelayTicks, Is.EqualTo(8));
        }

        [UnityTest]
        public IEnumerator V12Trial_FirstSoloMiniBotRendersAtExactCannonMuzzleX()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            GameObject cannon = GameObject.Find("P2_Auto_Cannon");
            GameObject bot = GameObject.Find("P2_MiniBot");
            Assert.That(entry, Is.Not.Null);
            Assert.That(cannon, Is.Not.Null);
            Assert.That(bot, Is.Not.Null);
            Assert.That(entry.CurrentSnapshot.Bots.Count, Is.GreaterThan(0));
            Assert.That(Mathf.Abs(bot.transform.position.x - cannon.transform.position.x),
                Is.LessThan(.00001f), "The initial green MiniBot must emerge at barrel center, never at ID-based ±X.");
        }

        [UnityTest]
        public IEnumerator V12Trial_SceneAndDeterministicX2BothUseOneMuzzleLaneWithRealGap()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            GameObject cannon = GameObject.Find("P2_Auto_Cannon");
            Assert.That(entry, Is.Not.Null);
            Assert.That(cannon, Is.Not.Null);
            Assert.That(entry.CurrentSnapshot.CannonX, Is.EqualTo(0));
            Assert.That(V12TrialSimulation.BoostFollowupDelayTicks, Is.EqualTo(8));

            // PlayMode runtime simulation on the actual P2 scene profile;
            // no frame-time-dependent visual tween can mask overlapping bots.
            foreach (int hp in new[] { 2, 3 })
            {
                var sim = new V12TrialSimulation(new V12MatchConfig(V12P2Presets.Create(hp)));
                Assert.That(sim.SubmitAim(0, 1, -950), Is.True);
                Assert.That(sim.SubmitAim(180, 2, 0), Is.True);
                for (int tick = 0; tick <= 188; tick++) sim.AdvanceOneTick();
                int count = 0, front = 0, back = 0;
                foreach (V12TrialUnitView bot in sim.Snapshot().Bots)
                    if (bot.X == 0)
                    {
                        if (count == 0) front = bot.Position;
                        else if (count == 1) back = bot.Position;
                        count++;
                        Assert.That(V12FormationLayout.ForBot(bot.Position, 51000),
                            Is.EqualTo(Vector2.zero), "Green bots cannot have lateral/fake depth offsets.");
                    }
                Assert.That(count, Is.EqualTo(2));
                Assert.That(Mathf.Abs(front - back), Is.GreaterThanOrEqualTo(7 * 340),
                    "The two real bots must be separated by actual authoritative forward distance.");
                Assert.That(sim.Snapshot().BoxHP, Is.EqualTo(0));
                Assert.That(sim.Snapshot().BoostMultiplier, Is.EqualTo(2));
                Assert.That(GameObject.Find("V12_Trial_Camera"), Is.Not.Null);
                Assert.That(GameObject.Find("X2_Destructible_Box"), Is.Not.Null);
            }
        }

        [UnityTest]
        public IEnumerator V12Trial_StandaloneSceneLoadsWithBoxAndCorrectHP()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.CurrentBotHP, Is.EqualTo(2));
            Assert.That(entry.CurrentSnapshot, Is.Not.Null);
            Assert.That(entry.CurrentSnapshot.BoxHP, Is.EqualTo(5));
            Assert.That(entry.CurrentSnapshot.FortressHP, Is.EqualTo(40),
                "Owner-approved P2 HP40 must be loaded from the Unity HP2 asset.");
            Assert.That(entry.CurrentSnapshot.Outcome, Is.EqualTo(MatchOutcome.Playing));
            Assert.That(entry.CurrentSnapshot.RawShots, Is.EqualTo(1),
                "Scene should fire one MiniBot immediately at tick zero.");
            Assert.That(entry.CurrentSnapshot.ConfigHash,
                Is.EqualTo(new V12MatchConfig(V12P2Presets.Create(2)).ConfigHash),
                "Authored HP2 ScriptableObject must match the approved one-per-second fallback.");
            Assert.That(GameObject.Find("V12_Trial_Camera"), Is.Not.Null);
            Assert.That(GameObject.Find("X2_Destructible_Box"), Is.Not.Null);
            Assert.That(GameObject.Find("P2_Auto_Cannon"), Is.Not.Null);
            Assert.That(GameObject.Find("Gate_x3"), Is.Null,
                "A separate P2 scene must not accidentally instantiate the old VS-01 gates.");
        }

        [UnityTest]
        public IEnumerator V12Trial_Hp3SwitchAndRestartReplaceSimulationWithoutLosingScene()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            Assert.That(entry, Is.Not.Null);
            entry.SelectHP(3);
            yield return null;
            Assert.That(entry.CurrentBotHP, Is.EqualTo(3));
            Assert.That(entry.CurrentSnapshot.ConfigHash, Is.Not.EqualTo(0));
            Assert.That(entry.CurrentSnapshot.ConfigHash,
                Is.EqualTo(new V12MatchConfig(V12P2Presets.Create(3)).ConfigHash),
                "Authored HP3 ScriptableObject must match the approved one-per-second fallback.");
            Assert.That(entry.CurrentSnapshot.BoxMaxHP, Is.EqualTo(5));
            Assert.That(entry.CurrentSnapshot.FortressHP, Is.EqualTo(40),
                "Owner-approved P2 HP40 must be loaded from the Unity HP3 asset.");
            entry.RestartMatch();
            Assert.That(entry.SimulationTick, Is.EqualTo(0));
            Assert.That(entry.CurrentSnapshot.BoxHP, Is.EqualTo(5));
            Assert.That(entry.CurrentSnapshot.RawShots, Is.EqualTo(1));
            Assert.That(GameObject.Find("X2_Destructible_Box"), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator V12Trial_BackgroundPauseDoesNotAdvanceAndResumeWorks()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            Assert.That(entry, Is.Not.Null);
            entry.SendMessage("OnApplicationPause", true);
            int paused = entry.SimulationTick;
            yield return null;
            yield return null;
            Assert.That(entry.IsSuspended, Is.True);
            Assert.That(entry.SimulationTick, Is.EqualTo(paused));
            entry.ResumeFromSuspend();
            Assert.That(entry.IsSuspended, Is.False);
        }

        [UnityTest]
        public IEnumerator V12Trial_SideBoxVisualIsClearOfCentralCombatAndSceneKeepsOneChest()
        {
            SceneManager.LoadScene("V12_Trial");
            yield return null;
            yield return null;
            var entry = Object.FindFirstObjectByType<V12TrialEntryPoint>();
            GameObject cannon = GameObject.Find("P2_Auto_Cannon");
            GameObject rewardBox = GameObject.Find("X2_Destructible_Box");
            Assert.That(entry, Is.Not.Null);
            Assert.That(cannon, Is.Not.Null);
            Assert.That(rewardBox, Is.Not.Null);
            Assert.That(rewardBox.transform.position.x,
                Is.LessThan(cannon.transform.position.x - 2.5f),
                "The functional chest must be clearly to the left of center in the real 3D scene.");
            Assert.That(Object.FindObjectsByType<V12TrialEntryPoint>(FindObjectsSortMode.None).Length,
                Is.EqualTo(1));
            Assert.That(entry.CurrentSnapshot.BoxHP, Is.EqualTo(5));
            // The simulated enemy X is authoritative, independent of any
            // red visual formation and without waiting six wall-clock seconds.
            var sim = new V12TrialSimulation(new V12MatchConfig(V12P2Presets.Create(2)));
            for (int tick = 0; tick <= 180; tick++) sim.AdvanceOneTick();
            Assert.That(sim.Snapshot().Enemies.Count, Is.EqualTo(4));
            foreach (V12TrialUnitView enemy in sim.Snapshot().Enemies)
                Assert.That(enemy.X, Is.EqualTo(0));
        }

    }
}
