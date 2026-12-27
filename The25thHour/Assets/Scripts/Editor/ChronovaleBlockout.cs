using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TwentyFifthHour.EditorTools
{
    // Editor-only script. It is not part of the game build.
    // Menu: Tools > The 25th Hour > Build Chronovale Blockout
    // It builds the Chronovale town (Clock Square and the bell tower) inside the open scene,
    // under one object called "Chronovale". Running it again replaces the old "Chronovale" object.
    // Materials are saved to Assets/Chronovale/Materials so they stay in the project.
    public static class ChronovaleBlockout
    {
        private const string RootName = "Chronovale";
        private const string MaterialFolder = "Assets/Chronovale/Materials";

        private static readonly Color SnowColor = new Color(0.82f, 0.86f, 0.95f);
        private static readonly Color StoneColor = new Color(0.38f, 0.38f, 0.46f);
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

        // Warm bulb positions on a tree's foliage ellipsoid (centre at 2.4 units up, radius about 1.1 x 1.4).
        private static readonly Vector3[] TreeLightOffsets =
        {
            new Vector3(0.9f, 2.2f, 0.4f),
            new Vector3(-1f, 2.6f, 0.2f),
            new Vector3(0.2f, 3.4f, -0.75f),
            new Vector3(-0.3f, 1.5f, -0.9f)
        };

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
            BuildBellTower(rootTransform);
            BuildBuildings(rootTransform);
            BuildTrees(rootTransform);
            BuildFountain(rootTransform);
            BuildAbandonedGifts(rootTransform);
            BuildStreetLamps(rootTransform);

            GameObject gameManager = CreateGameManager(rootTransform);
            GameHUD hud = gameManager.GetComponent<GameHUD>();

            BuildPocketWatch(rootTransform, hud);
            BuildGiftBox(rootTransform, hud);
            GameObject player = BuildPlayer(rootTransform, hud);
            ConfigureMainCamera(player.transform);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Selection.activeGameObject = player;
            Debug.Log("Chronovale blockout built. Save the scene with Ctrl+S.");
        }

        // ---------- Environment ----------

        private static void SetupLighting(Transform root)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.035f;
            RenderSettings.fogColor = new Color(0.07f, 0.09f, 0.2f);
            RenderSettings.ambientLight = new Color(0.14f, 0.16f, 0.28f);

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

            // Real-time shadows are expensive on an older laptop and in WebGL, so the moonlight does not cast them.
            sun.shadows = LightShadows.None;
        }

        private static void BuildGround(Transform root)
        {
            // The top of the ground is at y = 0. Everything else stands on it.
            Spawn(PrimitiveType.Cube, "Snow Ground", root, new Vector3(0f, -0.5f, 0f), new Vector3(90f, 1f, 90f), SnowColor);

            // A cobblestone path runs from the start point to the foot of the clock tower.
            Spawn(PrimitiveType.Cube, "Cobblestone Path", root, new Vector3(0f, 0.02f, 14f), new Vector3(4f, 0.04f, 26f), StoneColor);
        }

        // The 25th Hour's landmark: a tall tower with a clock that reads 11:59.
        private static void BuildClockTower(Transform root)
        {
            Transform tower = CreateGroup("Clock Tower", root);

            Spawn(PrimitiveType.Cube, "Tower Body", tower, new Vector3(0f, 11f, 30f), new Vector3(6f, 22f, 6f), TowerColor);
            Spawn(PrimitiveType.Cube, "Tower Belfry", tower, new Vector3(0f, 23f, 30f), new Vector3(7f, 2f, 7f), TowerColor);
            Spawn(PrimitiveType.Cube, "Tower Snow Cap", tower, new Vector3(0f, 24.12f, 30f), new Vector3(7.2f, 0.25f, 7.2f), SnowColor);
            Spawn(PrimitiveType.Cube, "Tower Spire", tower, new Vector3(0f, 27.5f, 30f), new Vector3(2.4f, 7f, 2.4f), TowerColor);

            // Discs face the square (towards -Z): a cylinder rotated 90 degrees on X lies flat against the front.
            GameObject rim = Spawn(PrimitiveType.Cylinder, "Clock Rim", tower, new Vector3(0f, 18f, 26.92f), new Vector3(1.9f, 0.04f, 1.9f), GoldColor);
            rim.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            GameObject face = Spawn(PrimitiveType.Cylinder, "Clock Face", tower, new Vector3(0f, 18f, 26.88f), new Vector3(1.6f, 0.03f, 1.6f), ClockFaceColor);
            face.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            // 11:59: the minute hand sits just before twelve, and the hour hand is almost at twelve.
            // Each hand is a child of a pivot at the centre of the face, so rotating the pivot swings the hand around the centre.
            Transform minutePivot = CreateGroup("Minute Hand Pivot", tower);
            minutePivot.localPosition = new Vector3(0f, 18f, 26.82f);
            minutePivot.localRotation = Quaternion.Euler(0f, 0f, 6f);
            Spawn(PrimitiveType.Cube, "Minute Hand", minutePivot, new Vector3(0f, 0.6f, 0f), new Vector3(0.1f, 1.2f, 0.05f), HandColor);

            Transform hourPivot = CreateGroup("Hour Hand Pivot", tower);
            hourPivot.localPosition = new Vector3(0f, 18f, 26.82f);
            hourPivot.localRotation = Quaternion.Euler(0f, 0f, 1f);
            Spawn(PrimitiveType.Cube, "Hour Hand", hourPivot, new Vector3(0f, 0.4f, 0f), new Vector3(0.14f, 0.8f, 0.05f), HandColor);

            Spawn(PrimitiveType.Sphere, "Clock Centre Pin", tower, new Vector3(0f, 18f, 26.8f), new Vector3(0.2f, 0.2f, 0.2f), HandColor);
        }

        // A small, distant bell tower to one side of the town, faded by the fog.
        private static void BuildBellTower(Transform root)
        {
            Transform bell = CreateGroup("Distant Bell Tower", root);
            Vector3 basePosition = new Vector3(-32f, 0f, 52f);

            Spawn(PrimitiveType.Cube, "Bell Tower Shaft", bell, basePosition + Vector3.up * 9f, new Vector3(4f, 18f, 4f), TowerColor);
            Spawn(PrimitiveType.Cube, "Bell Tower Belfry", bell, basePosition + Vector3.up * 19f, new Vector3(5f, 2f, 5f), TowerColor);
            Spawn(PrimitiveType.Cube, "Bell Tower Spire", bell, basePosition + Vector3.up * 22.5f, new Vector3(1.6f, 4f, 1.6f), TowerColor);

            // One warm window, facing the town (towards -Z).
            Spawn(PrimitiveType.Cube, "Bell Tower Window", bell, new Vector3(basePosition.x, 12f, basePosition.z - 2.03f), new Vector3(1.1f, 1.6f, 0.05f), WindowColor);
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

        // A box building with one warm window and a thin snow cap on the roof.
        private static void AddBuilding(Transform parent, Vector3 basePosition, Vector3 size, Color color)
        {
            Spawn(PrimitiveType.Cube, "Building", parent, basePosition + Vector3.up * (size.y * 0.5f), size, color);

            Spawn(PrimitiveType.Cube, "Snow Cap", parent, basePosition + Vector3.up * (size.y + 0.04f), new Vector3(size.x * 0.92f, 0.08f, size.z * 0.92f), SnowColor);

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

        // A trunk, a squashed foliage sphere, and four warm bulbs on its surface.
        private static void AddTree(Transform parent, Vector3 basePosition)
        {
            Transform tree = CreateGroup("Tree", parent);
            Spawn(PrimitiveType.Cube, "Trunk", tree, basePosition + Vector3.up * 0.6f, new Vector3(0.4f, 1.2f, 0.4f), TrunkColor);
            Spawn(PrimitiveType.Sphere, "Foliage", tree, basePosition + Vector3.up * 2.4f, new Vector3(2.2f, 2.8f, 2.2f), TreeColor);

            foreach (Vector3 offset in TreeLightOffsets)
            {
                Spawn(PrimitiveType.Sphere, "Tree Light", tree, basePosition + offset, new Vector3(0.14f, 0.14f, 0.14f), LampColor);
            }
        }

        // A frozen fountain: a stone basin, a cyan sheet of ice, and a column with a frozen jet.
        private static void BuildFountain(Transform root)
        {
            Transform fountain = CreateGroup("Frozen Fountain", root);
            Vector3 centre = new Vector3(0f, 0f, -10f);

            Spawn(PrimitiveType.Cylinder, "Fountain Basin", fountain, centre + Vector3.up * 0.4f, new Vector3(3f, 0.4f, 3f), PlinthColor);
            Spawn(PrimitiveType.Cylinder, "Frozen Water", fountain, centre + Vector3.up * 0.8f, new Vector3(2.6f, 0.03f, 2.6f), IceColor);
            Spawn(PrimitiveType.Cylinder, "Fountain Column", fountain, centre + Vector3.up * 1.6f, new Vector3(0.4f, 0.8f, 0.4f), PlinthColor);
            Spawn(PrimitiveType.Cylinder, "Frozen Jet", fountain, centre + Vector3.up * 2.5f, new Vector3(0.8f, 0.05f, 0.8f), IceColor);
        }

        // Gifts left behind in the square. The one with the interaction is built separately.
        private static void BuildAbandonedGifts(Transform root)
        {
            Transform gifts = CreateGroup("Abandoned Gifts", root);

            AddGift(gifts, new Vector3(6f, 0f, -2f), new Vector3(0.7f, 0.6f, 0.7f), new Color(0.15f, 0.35f, 0.25f));
            AddGift(gifts, new Vector3(-6f, 0f, -3f), new Vector3(0.6f, 0.5f, 0.6f), new Color(0.2f, 0.3f, 0.5f));
            AddGift(gifts, new Vector3(-2f, 0f, -2f), new Vector3(0.5f, 0.4f, 0.5f), new Color(0.45f, 0.3f, 0.12f));
        }

        private static void AddGift(Transform parent, Vector3 basePosition, Vector3 size, Color color)
        {
            Spawn(PrimitiveType.Cube, "Gift", parent, basePosition + Vector3.up * (size.y * 0.5f), size, color);
            Spawn(PrimitiveType.Cube, "Gift Ribbon", parent, basePosition + Vector3.up * (size.y + 0.01f), new Vector3(size.x * 1.02f, 0.02f, 0.08f), GoldColor);
        }

        private static void BuildStreetLamps(Transform root)
        {
            Transform lamps = CreateGroup("Street Lamps", root);

            // Only the first two lamps cast real light. The others are glowing bulbs, to keep the scene light for WebGL.
            AddStreetLamp(lamps, new Vector3(-4f, 0f, -4f), true);
            AddStreetLamp(lamps, new Vector3(4f, 0f, -4f), true);
            AddStreetLamp(lamps, new Vector3(-4f, 0f, 8f), false);
            AddStreetLamp(lamps, new Vector3(4f, 0f, 8f), false);
        }

        // A pole and a glowing bulb. The point light is optional.
        private static void AddStreetLamp(Transform parent, Vector3 basePosition, bool withLight)
        {
            Transform lamp = CreateGroup("Street Lamp", parent);
            Spawn(PrimitiveType.Cylinder, "Pole", lamp, basePosition + Vector3.up * 2.5f, new Vector3(0.12f, 2.5f, 0.12f), PoleColor);
            Spawn(PrimitiveType.Sphere, "Bulb", lamp, basePosition + Vector3.up * 5.1f, new Vector3(0.4f, 0.4f, 0.4f), LampColor);

            if (!withLight)
            {
                return;
            }

            GameObject lightObject = new GameObject("Lamp Light");
            lightObject.transform.SetParent(lamp, false);
            lightObject.transform.position = basePosition + Vector3.up * 4.7f;
            Light lampLight = lightObject.AddComponent<Light>();
            lampLight.type = LightType.Point;
            lampLight.color = LampColor;
            lampLight.intensity = 2f;
            lampLight.range = 9f;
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
            Transform giftGroup = CreateGroup("Gift Interactable", root);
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

            // CharacterController replaces the capsule collider, as the design requires.
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.4f;

            player.AddComponent<PlayerController>();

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
            mainCamera.backgroundColor = new Color(0.05f, 0.07f, 0.16f);

            MouseLook mouseLook = mainCamera.GetComponent<MouseLook>();
            if (mouseLook == null)
            {
                mouseLook = mainCamera.gameObject.AddComponent<MouseLook>();
            }

            AssignReference(mouseLook, "target", player);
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
