using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TwentyFifthHour.EditorTools
{
    // Editor-only script. It is not part of the game build.
    // Menu: Tools > The 25th Hour > Build Chronovale Blockout
    // It builds a grey-box town inside the open scene, under one object called "Chronovale".
    // Running it again replaces the old "Chronovale" object.
    // Materials are saved to Assets/Chronovale/Materials so they stay in the project.
    public static class ChronovaleBlockout
    {
        private const string RootName = "Chronovale";
        private const string MaterialFolder = "Assets/Chronovale/Materials";

        private static readonly Color SnowColor = new Color(0.82f, 0.86f, 0.95f);
        private static readonly Color IceColor = new Color(0.55f, 0.85f, 1f);
        private static readonly Color TowerColor = new Color(0.3f, 0.3f, 0.38f);
        private static readonly Color ClockFaceColor = new Color(0.9f, 0.9f, 0.82f);
        private static readonly Color HandColor = new Color(0.1f, 0.1f, 0.12f);
        private static readonly Color TreeColor = new Color(0.08f, 0.24f, 0.17f);
        private static readonly Color TrunkColor = new Color(0.25f, 0.16f, 0.1f);
        private static readonly Color PoleColor = new Color(0.12f, 0.12f, 0.15f);
        private static readonly Color LampColor = new Color(1f, 0.85f, 0.55f);
        private static readonly Color WindowColor = new Color(1f, 0.8f, 0.45f);
        private static readonly Color GoldColor = new Color(0.85f, 0.7f, 0.3f);
        private static readonly Color GiftColor = new Color(0.6f, 0.1f, 0.12f);
        private static readonly Color PlinthColor = new Color(0.35f, 0.35f, 0.42f);
        private static readonly Color PlayerColor = new Color(0.85f, 0.3f, 0.35f);

        [MenuItem("Tools/The 25th Hour/Build Chronovale Blockout")]
        public static void Build()
        {
            GameObject previous = GameObject.Find(RootName);
            if (previous != null)
            {
                Object.DestroyImmediate(previous);
            }

            GameObject root = new GameObject(RootName);
            Transform rootTransform = root.transform;

            SetupLighting(rootTransform);
            BuildGround(rootTransform);
            BuildClockTower(rootTransform);
            BuildBuildings(rootTransform);
            BuildTrees(rootTransform);
            BuildStreetLamps(rootTransform);

            GameObject gameManager = CreateGameManager(rootTransform);
            GameHUD hud = gameManager.GetComponent<GameHUD>();

            BuildPocketWatch(rootTransform, hud);
            BuildGiftBox(rootTransform, hud);
            GameObject player = BuildPlayer(rootTransform, hud);
            ConfigureMainCamera(player.transform);
            BuildShortLoop(rootTransform, hud, player);
            BuildFallingSnow(rootTransform);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Selection.activeGameObject = player;
            Debug.Log("Chronovale blockout built. Save the scene with Ctrl+S.");
        }

        // ---------- Environment ----------

        private static void SetupLighting(Transform root)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.03f;
            RenderSettings.fogColor = new Color(0.1f, 0.09f, 0.22f);
            RenderSettings.ambientLight = new Color(0.18f, 0.18f, 0.32f);

            Light sun = null;
            GameObject existingSun = GameObject.Find("Directional Light");
            if (existingSun != null)
            {
                sun = existingSun.GetComponent<Light>();
            }

            if (sun == null)
            {
                GameObject sunObject = new GameObject("Moonlight");
                sunObject.transform.SetParent(root, false);
                sun = sunObject.AddComponent<Light>();
                sun.type = LightType.Directional;
            }

            sun.color = new Color(0.5f, 0.56f, 0.9f);
            sun.intensity = 0.6f;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static void BuildGround(Transform root)
        {
            // The top of the ground is at y = 0. Everything else stands on it.
            Spawn(PrimitiveType.Cube, "Snow Ground", root, new Vector3(0f, -0.5f, 0f), new Vector3(90f, 1f, 90f), SnowColor);
        }

        private static void BuildClockTower(Transform root)
        {
            Transform tower = CreateGroup("Clock Tower", root);

            Spawn(PrimitiveType.Cube, "Tower Body", tower, new Vector3(0f, 11f, 30f), new Vector3(6f, 22f, 6f), TowerColor);
            Spawn(PrimitiveType.Cube, "Tower Spire", tower, new Vector3(0f, 24.5f, 30f), new Vector3(2f, 5f, 2f), TowerColor);

            // A cylinder rotated 90 degrees on X becomes a disc facing the town square (towards -Z).
            GameObject face = Spawn(PrimitiveType.Cylinder, "Clock Face", tower, new Vector3(0f, 18f, 26.9f), new Vector3(1.6f, 0.05f, 1.6f), ClockFaceColor);
            face.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            Spawn(PrimitiveType.Cube, "Hand Long", tower, new Vector3(0f, 18.6f, 26.8f), new Vector3(0.12f, 1.2f, 0.05f), HandColor);
            Spawn(PrimitiveType.Cube, "Hand Short", tower, new Vector3(0.35f, 18f, 26.8f), new Vector3(0.7f, 0.12f, 0.05f), HandColor);
        }

        private static void BuildBuildings(Transform root)
        {
            Transform buildings = CreateGroup("Buildings", root);

            AddBuilding(buildings, new Vector3(-10f, 0f, -8f), new Vector3(5f, 6f, 5f), new Color(0.2f, 0.18f, 0.28f));
            AddBuilding(buildings, new Vector3(-14f, 0f, 4f), new Vector3(4f, 9f, 6f), new Color(0.24f, 0.2f, 0.26f));
            AddBuilding(buildings, new Vector3(8f, 0f, -10f), new Vector3(6f, 7f, 5f), new Color(0.22f, 0.22f, 0.3f));
            AddBuilding(buildings, new Vector3(12f, 0f, 6f), new Vector3(5f, 5f, 5f), new Color(0.26f, 0.2f, 0.22f));
            AddBuilding(buildings, new Vector3(-6f, 0f, -18f), new Vector3(7f, 11f, 6f), new Color(0.18f, 0.2f, 0.3f));
            AddBuilding(buildings, new Vector3(16f, 0f, -4f), new Vector3(4f, 8f, 4f), new Color(0.24f, 0.22f, 0.3f));
        }

        // A simple box building with one warm window on its front face.
        private static void AddBuilding(Transform parent, Vector3 basePosition, Vector3 size, Color color)
        {
            Spawn(PrimitiveType.Cube, "Building", parent, basePosition + Vector3.up * (size.y * 0.5f), size, color);

            float windowZ = basePosition.z + size.z * 0.5f + 0.03f;
            Spawn(PrimitiveType.Cube, "Window", parent, new Vector3(basePosition.x, size.y * 0.6f, windowZ), new Vector3(0.9f, 1.2f, 0.05f), WindowColor);
        }

        private static void BuildTrees(Transform root)
        {
            Transform trees = CreateGroup("Christmas Trees", root);

            AddTree(trees, new Vector3(-7f, 0f, 6f));
            AddTree(trees, new Vector3(-9f, 0f, 10f));
            AddTree(trees, new Vector3(7f, 0f, 2f));
            AddTree(trees, new Vector3(9f, 0f, -3f));
            AddTree(trees, new Vector3(-2f, 0f, -10f));
            AddTree(trees, new Vector3(5f, 0f, 14f));
        }

        // A trunk with a squashed sphere on top, which reads as a tree at low poly.
        private static void AddTree(Transform parent, Vector3 basePosition)
        {
            Transform tree = CreateGroup("Tree", parent);
            Spawn(PrimitiveType.Cube, "Trunk", tree, basePosition + Vector3.up * 0.6f, new Vector3(0.4f, 1.2f, 0.4f), TrunkColor);
            Spawn(PrimitiveType.Sphere, "Foliage", tree, basePosition + Vector3.up * 2.4f, new Vector3(2.2f, 2.8f, 2.2f), TreeColor);
        }

        private static void BuildStreetLamps(Transform root)
        {
            Transform lamps = CreateGroup("Street Lamps", root);

            AddStreetLamp(lamps, new Vector3(-4f, 0f, -4f));
            AddStreetLamp(lamps, new Vector3(4f, 0f, -4f));
            AddStreetLamp(lamps, new Vector3(-4f, 0f, 8f));
            AddStreetLamp(lamps, new Vector3(4f, 0f, 8f));
        }

        // A pole, a glowing bulb and one point light. Shadows are off to keep the old laptop fast.
        private static void AddStreetLamp(Transform parent, Vector3 basePosition)
        {
            Transform lamp = CreateGroup("Street Lamp", parent);
            Spawn(PrimitiveType.Cylinder, "Pole", lamp, basePosition + Vector3.up * 2.5f, new Vector3(0.12f, 2.5f, 0.12f), PoleColor);
            Spawn(PrimitiveType.Sphere, "Bulb", lamp, basePosition + Vector3.up * 5.1f, new Vector3(0.4f, 0.4f, 0.4f), LampColor);

            GameObject lightObject = new GameObject("Lamp Light");
            lightObject.transform.SetParent(lamp, false);
            lightObject.transform.position = basePosition + Vector3.up * 4.7f;
            Light lampLight = lightObject.AddComponent<Light>();
            lampLight.type = LightType.Point;
            lampLight.color = LampColor;
            lampLight.intensity = 3f;
            lampLight.range = 12f;
            lampLight.shadows = LightShadows.None;
        }

        // ---------- Interactive objects ----------

        private static GameObject CreateGameManager(Transform root)
        {
            GameObject manager = new GameObject("GameManager");
            manager.transform.SetParent(root, false);

            TimeDebtManager timeDebt = manager.AddComponent<TimeDebtManager>();
            GameHUD hud = manager.AddComponent<GameHUD>();
            AssignReference(hud, "timeDebt", timeDebt);
            return manager;
        }

        private static void BuildPocketWatch(Transform root, GameHUD hud)
        {
            Transform watchGroup = CreateGroup("Pocket Watch", root);
            Spawn(PrimitiveType.Cube, "Watch Plinth", watchGroup, new Vector3(3f, 0.45f, 6f), new Vector3(1f, 0.9f, 1f), PlinthColor);
            GameObject watch = Spawn(PrimitiveType.Cylinder, "Pocket Watch", watchGroup, new Vector3(3f, 1f, 6f), new Vector3(0.25f, 0.05f, 0.25f), GoldColor);

            WatchInteractable interactable = watch.AddComponent<WatchInteractable>();
            AssignReference(interactable, "hud", hud);
            SetString(interactable, "prompt", "Press E to look at the pocket watch");
        }

        private static void BuildGiftBox(Transform root, GameHUD hud)
        {
            Transform giftGroup = CreateGroup("Gift", root);
            GameObject gift = Spawn(PrimitiveType.Cube, "Gift Box", giftGroup, new Vector3(-3f, 0.4f, 5f), new Vector3(0.8f, 0.8f, 0.8f), GiftColor);
            Spawn(PrimitiveType.Cube, "Gift Ribbon", giftGroup, new Vector3(-3f, 0.82f, 5f), new Vector3(0.1f, 0.02f, 0.84f), GoldColor);

            Interactable interactable = gift.AddComponent<Interactable>();
            AssignReference(interactable, "hud", hud);
            SetString(interactable, "prompt", "Press E to look at the gift");
            SetString(interactable, "message", "Paper still warm from someone's hands.");
        }

        // ---------- Player ----------

        private static GameObject BuildPlayer(Transform root, GameHUD hud)
        {
            // Capsule is 2 units tall with its pivot in the middle, so y = 1 puts its feet on the ground.
            GameObject player = Spawn(PrimitiveType.Capsule, "Player", root, new Vector3(0f, 1f, 0f), Vector3.one, PlayerColor);
            player.tag = "Player";

            // CharacterController replaces the capsule collider, as the design requires.
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.4f;

            player.AddComponent<PlayerController>();
            player.AddComponent<FreezeAbility>();

            PlayerInteraction interaction = player.AddComponent<PlayerInteraction>();
            AssignReference(interaction, "hud", hud);

            return player;
        }

        private static void ConfigureMainCamera(Transform player)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogWarning("No camera tagged MainCamera was found. Add one, then build the blockout again.");
                return;
            }

            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.08f, 0.06f, 0.18f);

            MouseLook mouseLook = mainCamera.GetComponent<MouseLook>();
            if (mouseLook == null)
            {
                mouseLook = mainCamera.gameObject.AddComponent<MouseLook>();
            }

            AssignReference(mouseLook, "target", player);
        }

        // ---------- Short loop: freeze the crate to open the gate, then reach the tower ----------

        private static void BuildShortLoop(Transform root, GameHUD hud, GameObject player)
        {
            Transform loop = CreateGroup("Short Loop", root);

            // The crate sits on the path. Freezing it (F) opens the gate.
            GameObject crate = Spawn(PrimitiveType.Cube, "Chime Crate", loop, new Vector3(0f, 0.45f, 2.5f), new Vector3(0.9f, 0.9f, 0.9f), new Color(0.45f, 0.3f, 0.15f));
            crate.AddComponent<Rigidbody>();
            Freezable freezable = crate.AddComponent<Freezable>();

            // The cyan shell is shown while the crate is frozen. It has no collider, so it does not change the crate's collision.
            GameObject shell = Spawn(PrimitiveType.Cube, "Ice Shell", crate.transform, Vector3.zero, new Vector3(1.15f, 1.15f, 1.15f), IceColor);
            Object.DestroyImmediate(shell.GetComponent<BoxCollider>());
            AssignReference(freezable, "frozenIndicator", shell);

            // The gate: a tall block across the path. It sinks when the crate is frozen.
            GameObject gate = Spawn(PrimitiveType.Cube, "Gate", loop, new Vector3(0f, 1.6f, 8f), new Vector3(4.5f, 3.2f, 0.6f), TowerColor);
            GateController gateController = gate.AddComponent<GateController>();
            AssignReference(gateController, "requiredFreeze", freezable);
            AssignReference(gateController, "hud", hud);

            // The ending: an invisible trigger at the foot of the clock tower.
            GameObject endingObject = new GameObject("Ending Trigger");
            endingObject.transform.SetParent(loop, false);
            endingObject.transform.localPosition = new Vector3(0f, 1.5f, 24f);
            BoxCollider endingBox = endingObject.AddComponent<BoxCollider>();
            endingBox.isTrigger = true;
            endingBox.size = new Vector3(4f, 3f, 3f);
            EndingTrigger ending = endingObject.AddComponent<EndingTrigger>();
            AssignReference(ending, "hud", hud);
            AssignReference(ending, "player", player.GetComponent<PlayerController>());
        }

        // Falling snow over the square. One particle system, kept small for the browser.
        private static void BuildFallingSnow(Transform root)
        {
            GameObject snowObject = new GameObject("Falling Snow");
            snowObject.transform.SetParent(root, false);
            snowObject.transform.localPosition = new Vector3(0f, 14f, 8f);

            ParticleSystem snow = snowObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = snow.main;
            main.startLifetime = 9f;
            main.startSpeed = 0.6f;
            main.startSize = 0.08f;
            main.startColor = new Color(0.9f, 0.93f, 1f, 0.8f);
            main.maxParticles = 300;
            main.gravityModifier = 0.05f;

            ParticleSystem.EmissionModule emission = snow.emission;
            emission.rateOverTime = 30f;

            ParticleSystem.ShapeModule shape = snow.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(60f, 1f, 60f);

            ParticleSystem.NoiseModule noise = snow.noise;
            noise.enabled = true;
            noise.strength = 0.3f;

            // The default particle material is missing in this render setup, so the snow would show pink. Use a simple built-in material.
            snowObject.GetComponent<ParticleSystemRenderer>().sharedMaterial = GetSnowMaterial();
        }

        private static Material GetSnowMaterial()
        {
            string path = MaterialFolder + "/Snow.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            EnsureFolder("Assets", "Chronovale");
            EnsureFolder("Assets/Chronovale", "Materials");

            material = new Material(Shader.Find("Sprites/Default"));
            material.color = Color.white;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        // ---------- Helpers ----------

        private static Transform CreateGroup(string groupName, Transform parent)
        {
            GameObject group = new GameObject(groupName);
            group.transform.SetParent(parent, false);
            return group.transform;
        }

        private static GameObject Spawn(PrimitiveType type, string objectName, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(type);
            obj.name = objectName;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = GetMaterial(color);
            return obj;
        }

        // Assigns an object reference to a private [SerializeField] field, the same as dragging it in the Inspector.
        private static void AssignReference(Object owner, string fieldName, Object value)
        {
            SerializedObject serialized = new SerializedObject(owner);
            SerializedProperty property = serialized.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError("Field '" + fieldName + "' was not found on " + owner.name + ".");
                return;
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // Sets a text field, the same as typing it in the Inspector.
        private static void SetString(Object owner, string fieldName, string value)
        {
            SerializedObject serialized = new SerializedObject(owner);
            SerializedProperty property = serialized.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError("Field '" + fieldName + "' was not found on " + owner.name + ".");
                return;
            }

            property.stringValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // One saved material per colour, reused by every object with that colour.
        private static Material GetMaterial(Color color)
        {
            string path = MaterialFolder + "/Mat_" + ColorUtility.ToHtmlStringRGB(color) + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            EnsureFolder("Assets", "Chronovale");
            EnsureFolder("Assets/Chronovale", "Materials");

            material = new Material(FindLitShader());
            if (material.HasProperty("_BaseColor"))
            {
                // Universal Render Pipeline and most newer shaders use _BaseColor.
                material.SetColor("_BaseColor", color);
            }
            else
            {
                material.color = color;
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Shader FindLitShader()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit != null)
            {
                return urpLit;
            }

            return Shader.Find("Standard");
        }

        private static void EnsureFolder(string parentFolder, string folderName)
        {
            if (!AssetDatabase.IsValidFolder(parentFolder + "/" + folderName))
            {
                AssetDatabase.CreateFolder(parentFolder, folderName);
            }
        }
    }
}
