using LowPolyGame.Gameplay.Character;
using LowPolyGame.Gameplay.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace LowPolyGame.Editor.AI
{
    public static class ConfigureLevelInfrastructure
    {
        private const string PlayerTag = "Player";
        private const string InteractableTag = "Interactable";
        private const string EnvironmentLayerName = "Environment";
        private const string PlayerPrefabPath = "Assets/Prefabs/Characters/Player.prefab";
        private const string InteractableFolder = "Assets/Prefabs/Interactables";
        private const string CollectibleCoinPrefabPath = "Assets/Prefabs/Interactables/Collectible_Coin.prefab";
        private const string CollectibleCoinMaterialPath = "Assets/Prefabs/Interactables/Collectible_Coin.mat";
        private const string InputActionAssetPath = "Assets/InputSystem_Actions.inputactions";
        private const string InteractActionReferencePath = "Assets/Settings/Input/PlayerInteract.inputactionreference.asset";
        private const string LevelScenePath = "Assets/Scenes/Level_01.unity";

        [MenuItem("Tools/AI/Configure Level Infrastructure")]
        public static void Execute()
        {
            EnsureTag(PlayerTag);
            EnsureTag(InteractableTag);
            int environmentLayer = EnsureLayer(EnvironmentLayerName);
            Physics.IgnoreLayerCollision(0, environmentLayer, false);

            InputActionReference interactReference = LoadOrCreateInteractActionReference();
            ConfigurePlayerPrefab(interactReference);
            CreateCollectibleCoinPrefab();
            CreateLevelScene();

            AssetDatabase.SaveAssets();
        }

        private static InputActionReference LoadOrCreateInteractActionReference()
        {
            InputActionReference existingReference = AssetDatabase.LoadAssetAtPath<InputActionReference>(InteractActionReferencePath);
            if (existingReference != null)
            {
                return existingReference;
            }

            InputActionAsset inputActionAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionAssetPath);
            if (inputActionAsset == null)
            {
                throw new System.InvalidOperationException($"Missing InputActionAsset at {InputActionAssetPath}.");
            }

            InputAction interactAction = inputActionAsset.FindAction("Player/Interact", true);
            InputActionReference actionReference = InputActionReference.Create(interactAction);
            AssetDatabase.CreateAsset(actionReference, InteractActionReferencePath);
            return actionReference;
        }

        private static void ConfigurePlayerPrefab(InputActionReference interactReference)
        {
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                prefabRoot.tag = PlayerTag;

                PlayerStats playerStats = prefabRoot.GetComponent<PlayerStats>();
                if (playerStats == null)
                {
                    playerStats = prefabRoot.AddComponent<PlayerStats>();
                }

                InteractionDetector interactionDetector = prefabRoot.GetComponent<InteractionDetector>();
                if (interactionDetector == null)
                {
                    interactionDetector = prefabRoot.AddComponent<InteractionDetector>();
                }

                SerializedObject serializedDetector = new SerializedObject(interactionDetector);
                serializedDetector.FindProperty("interactAction").objectReferenceValue = interactReference;
                serializedDetector.FindProperty("interactionRadius").floatValue = 1.5f;
                serializedDetector.FindProperty("interactionMask").intValue = ~0;
                serializedDetector.ApplyModifiedPropertiesWithoutUndo();

                EditorUtility.SetDirty(playerStats);
                EditorUtility.SetDirty(interactionDetector);
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlayerPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        private static void CreateCollectibleCoinPrefab()
        {
            EnsureFolder("Assets/Prefabs", "Interactables");

            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.name = "Collectible_Coin";
            coin.tag = InteractableTag;
            coin.transform.localScale = new Vector3(0.6f, 0.08f, 0.6f);

            Collider collider = coin.GetComponent<Collider>();
            collider.isTrigger = true;

            Collectible collectible = coin.AddComponent<Collectible>();
            SerializedObject serializedCollectible = new SerializedObject(collectible);
            serializedCollectible.FindProperty("amount").intValue = 1;
            serializedCollectible.FindProperty("type").enumValueIndex = (int)CollectibleType.XP;
            serializedCollectible.FindProperty("destroyOnCollect").boolValue = true;
            serializedCollectible.ApplyModifiedPropertiesWithoutUndo();

            Renderer renderer = coin.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material material = AssetDatabase.LoadAssetAtPath<Material>(CollectibleCoinMaterialPath);
                if (material == null)
                {
                    material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                    material.name = "Collectible_Coin";
                    material.color = new Color(1f, 0.78f, 0.12f);
                    AssetDatabase.CreateAsset(material, CollectibleCoinMaterialPath);
                }

                renderer.sharedMaterial = material;
            }

            PrefabUtility.SaveAsPrefabAsset(coin, CollectibleCoinPrefabPath);
            Object.DestroyImmediate(coin);
        }

        private static void CreateLevelScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject mainCamera = new GameObject("Main Camera");
            mainCamera.tag = "MainCamera";
            mainCamera.transform.SetPositionAndRotation(new Vector3(0f, 8f, -12f), Quaternion.Euler(35f, 0f, 0f));
            Camera camera = mainCamera.AddComponent<Camera>();
            camera.fieldOfView = 55f;
            mainCamera.AddComponent<AudioListener>();

            GameObject sun = new GameObject("Directional Light");
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;

            GameObject testPlane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            testPlane.name = "TestGround";
            testPlane.layer = LayerMask.NameToLayer(EnvironmentLayerName);
            testPlane.transform.localScale = new Vector3(2f, 1f, 2f);

            GameObject playerSpawn = new GameObject("PlayerSpawn");
            playerSpawn.transform.position = new Vector3(0f, 1.1f, 0f);

            GameObject playerSpawnerObject = new GameObject("PlayerSpawner");
            playerSpawnerObject.transform.position = playerSpawn.transform.position;
            LowPolyGame.Core.Level.PlayerSpawner playerSpawner = playerSpawnerObject.AddComponent<LowPolyGame.Core.Level.PlayerSpawner>();
            SerializedObject serializedSpawner = new SerializedObject(playerSpawner);
            serializedSpawner.FindProperty("playerPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            serializedSpawner.FindProperty("spawnPoint").objectReferenceValue = playerSpawn.transform;
            serializedSpawner.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, LevelScenePath);
        }

        private static void EnsureFolder(string parentFolder, string childFolderName)
        {
            string folderPath = $"{parentFolder}/{childFolderName}";
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            AssetDatabase.CreateFolder(parentFolder, childFolderName);
        }

        private static void EnsureTag(string tagName)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tags = tagManager.FindProperty("tags");

            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tagName)
                {
                    return;
                }
            }

            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tagName;
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static int EnsureLayer(string layerName)
        {
            int existingLayer = LayerMask.NameToLayer(layerName);
            if (existingLayer >= 0)
            {
                return existingLayer;
            }

            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            for (int i = 8; i < layers.arraySize; i++)
            {
                SerializedProperty layer = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(layer.stringValue))
                {
                    continue;
                }

                layer.stringValue = layerName;
                tagManager.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }

            throw new System.InvalidOperationException($"No free layer slot found for {layerName}.");
        }
    }
}
