using DigitalTwin.Core;
using DigitalTwin.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DigitalTwin.Editor
{
    /// <summary>
    /// Procedurally builds a placeholder-quality ("blockout") supermarket scene wired up to
    /// the digital twin: narrow crowded aisles, a flickering light and PA announcements,
    /// a checkout queue with scanner beeping, NPCs and a cashier as gaze targets, and a
    /// player rig with DigitalTwinComponent + GazeTracker + logger + debug overlay attached.
    ///
    /// This uses primitives (cubes, capsules, planes) rather than real supermarket assets,
    /// since none are available in this project - swap them for real models/prefabs once
    /// you have an asset pack, the trigger/marker components will keep working unchanged.
    /// </summary>
    public static class BuildSupermarketScene
    {
        private const string ScenePath = "Assets/Scenes/Supermarket.unity";
        private const string ProfilePath = "Assets/ScriptableObjects/SampleProfiles/SampleChild_AuditoryHypersensitive.asset";

        [MenuItem("Tools/Digital Twin/Build Supermarket Scene")]
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildLighting();
            BuildFloor();
            GameObject player = BuildPlayer();
            var twin = player.GetComponent<DigitalTwinComponent>();

            BuildAisle(twin, x: -4f, marker: SensoryDomain.Auditory, label: "canned goods aisle (near speaker)");
            BuildCrowdedAisle(twin, x: 0f);
            BuildAisle(twin, x: 4f, marker: SensoryDomain.Visual, label: "promo display aisle");
            BuildCheckoutQueue(twin, z: 7f);
            BuildStoreAmbience(twin);
            BuildExitMarker();

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);

            Debug.Log($"Supermarket scene built at {ScenePath}. Player has DigitalTwinComponent/GazeTracker/TwinStateLogger/TwinDebugOverlay attached - " +
                      "swap the placeholder capsule for a real XR Origin rig and reassign references when testing on headset.");
        }

        private static void BuildLighting()
        {
            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            light.intensity = 1f;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.5f, 0.5f);
        }

        private static void BuildFloor()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = new Vector3(3f, 1f, 3f); // 30x30 units
            floor.AddComponent<GazeTargetMarker>().target = GazeTarget.Floor;
        }

        private static GameObject BuildPlayer()
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = "PlaceholderBody";
            capsule.transform.SetParent(player.transform, false);
            Object.DestroyImmediate(capsule.GetComponent<Collider>());
            player.AddComponent<CapsuleCollider>().height = 1.8f;
            player.transform.position = new Vector3(0f, 0.9f, -9f);

            // Unity only fires OnTriggerEnter/Stay if at least one side has a Rigidbody;
            // kinematic + no gravity since the player is moved directly (teleport/locomotion), not by physics.
            var rb = player.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var cameraGO = new GameObject("Camera (replace with XR Origin)");
            cameraGO.tag = "MainCamera";
            cameraGO.transform.SetParent(player.transform, false);
            cameraGO.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            cameraGO.AddComponent<Camera>();

            ASDProfile profile = LoadOrCreateSampleProfile();

            var twin = player.AddComponent<DigitalTwinComponent>();
            twin.SetProfile(profile);

            var gazeTracker = player.AddComponent<GazeTracker>();
            gazeTracker.Configure(twin, cameraGO.transform);

            player.AddComponent<TwinStateLogger>();
            player.AddComponent<TwinDebugOverlay>();

            return player;
        }

        private static ASDProfile LoadOrCreateSampleProfile()
        {
            var existing = AssetDatabase.LoadAssetAtPath<ASDProfile>(ProfilePath);
            if (existing != null) return existing;

            var profile = ScriptableObject.CreateInstance<ASDProfile>();
            profile.displayName = "Sample Child (Auditory Hypersensitive)";
            profile.auditorySensitivity = 1.8f;
            System.IO.Directory.CreateDirectory("Assets/ScriptableObjects/SampleProfiles");
            AssetDatabase.CreateAsset(profile, ProfilePath);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static void BuildAisle(DigitalTwinComponent twin, float x, SensoryDomain marker, string label)
        {
            GameObject parent = new GameObject($"Aisle_x{x}");
            parent.transform.position = new Vector3(x, 0f, -2f);

            BuildShelfRow(parent.transform, offsetX: -0.8f);
            BuildShelfRow(parent.transform, offsetX: 0.8f);

            GameObject triggerGO = new GameObject($"{label}_Stimulus");
            triggerGO.transform.SetParent(parent.transform, false);
            var box = triggerGO.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.4f, 2f, 8f);

            if (marker == SensoryDomain.Auditory)
            {
                triggerGO.AddComponent<AuditoryStimulusTrigger>().Configure(twin, intensity: 0.5f, label: label);
            }
            else
            {
                triggerGO.AddComponent<VisualStimulusTrigger>().Configure(twin, intensity: 0.4f, label: label);
            }
        }

        private static void BuildCrowdedAisle(DigitalTwinComponent twin, float x)
        {
            GameObject parent = new GameObject($"Aisle_x{x}_Crowded");
            parent.transform.position = new Vector3(x, 0f, -2f);

            BuildShelfRow(parent.transform, offsetX: -0.6f);
            BuildShelfRow(parent.transform, offsetX: 0.6f);

            for (int i = 0; i < 3; i++)
            {
                BuildNpc(parent.transform, new Vector3(Random.Range(-0.3f, 0.3f), 0.9f, -3f + i * 2.5f), $"Shopper_{i}");
            }

            GameObject triggerGO = new GameObject("CrowdedAisle_Stimulus");
            triggerGO.transform.SetParent(parent.transform, false);
            var box = triggerGO.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.0f, 2f, 8f); // narrower gap = more "crowded"
            triggerGO.AddComponent<SocialProximityTrigger>()
                .Configure(twin, intensity: 0.5f, label: "crowded narrow aisle", repeat: 4f);
        }

        private static void BuildShelfRow(Transform parent, float offsetX)
        {
            for (int i = 0; i < 4; i++)
            {
                GameObject shelf = GameObject.CreatePrimitive(PrimitiveType.Cube);
                shelf.name = "Shelf";
                shelf.transform.SetParent(parent, false);
                shelf.transform.localPosition = new Vector3(offsetX, 1f, -3f + i * 2f);
                shelf.transform.localScale = new Vector3(0.6f, 2f, 1.8f);
                shelf.AddComponent<GazeTargetMarker>().target = GazeTarget.Shelf;
            }
        }

        private static void BuildNpc(Transform parent, Vector3 localPos, string npcName)
        {
            GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = npcName;
            npc.transform.SetParent(parent, false);
            npc.transform.localPosition = localPos;
            npc.AddComponent<GazeTargetMarker>().target = GazeTarget.NPC;
        }

        private static void BuildCheckoutQueue(DigitalTwinComponent twin, float z)
        {
            GameObject parent = new GameObject("Checkout");
            parent.transform.position = new Vector3(0f, 0f, z);

            GameObject counter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            counter.name = "CheckoutCounter";
            counter.transform.SetParent(parent.transform, false);
            counter.transform.localPosition = new Vector3(0f, 0.5f, 1.5f);
            counter.transform.localScale = new Vector3(2f, 1f, 0.6f);

            GameObject cashier = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            cashier.name = "Cashier";
            cashier.transform.SetParent(parent.transform, false);
            cashier.transform.localPosition = new Vector3(0f, 0.9f, 2f);
            cashier.AddComponent<GazeTargetMarker>().target = GazeTarget.CashierFace;

            for (int i = 0; i < 3; i++)
            {
                BuildNpc(parent.transform, new Vector3(0.3f, 0.9f, -1.5f - i * 1.2f), $"QueueShopper_{i}");
            }

            GameObject queueTrigger = new GameObject("Queue_Stimulus");
            queueTrigger.transform.SetParent(parent.transform, false);
            var box = queueTrigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 1f, -1f);
            box.size = new Vector3(1.5f, 2f, 5f);

            queueTrigger.AddComponent<AuditoryStimulusTrigger>()
                .Configure(twin, intensity: 0.45f, label: "checkout scanner beeping", repeat: 3f);
            queueTrigger.AddComponent<SocialProximityTrigger>()
                .Configure(twin, intensity: 0.4f, label: "waiting in checkout queue", repeat: 5f);
        }

        private static void BuildStoreAmbience(DigitalTwinComponent twin)
        {
            var ambience = new GameObject("StoreAmbience");

            ambience.AddComponent<PeriodicStimulusEmitter>()
                .Configure(twin, SensoryDomain.Auditory, stimulusIntensity: 0.4f, stimulusLabel: "PA announcement", minSeconds: 15f, maxSeconds: 30f);

            // A second emitter for the flickering light, on its own GameObject so each
            // keeps an independent random interval.
            var flickerGO = new GameObject("FlickeringLight");
            flickerGO.transform.SetParent(ambience.transform, false);
            flickerGO.AddComponent<PeriodicStimulusEmitter>()
                .Configure(twin, SensoryDomain.Visual, stimulusIntensity: 0.35f, stimulusLabel: "flickering fluorescent light", minSeconds: 6f, maxSeconds: 12f);
        }

        private static void BuildExitMarker()
        {
            GameObject exit = GameObject.CreatePrimitive(PrimitiveType.Cube);
            exit.name = "ExitDoor";
            exit.transform.position = new Vector3(-3f, 1f, -10f);
            exit.transform.localScale = new Vector3(1.5f, 2f, 0.2f);
            exit.AddComponent<GazeTargetMarker>().target = GazeTarget.Exit;
        }
    }
}
