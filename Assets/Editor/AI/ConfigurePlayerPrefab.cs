using LowPolyGame.Gameplay.Character;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LowPolyGame.Editor.AI
{
    public static class ConfigurePlayerPrefab
    {
        private const string ScenePath = "Assets/Scenes/GameScene.unity";
        private const string PrefabsFolder = "Assets/Prefabs";
        private const string CharactersFolder = "Assets/Prefabs/Characters";
        private const string PlayerPrefabPath = "Assets/Prefabs/Characters/Player.prefab";
        private const string CharacterModelPath = "Assets/Models/character-human.fbx";
        private const string ControllerPath = "Assets/Animations/Player/Player.controller";
        private const string PlayerName = "Player";
        private const string ModelName = "Model";
        private const float TargetModelHeight = 1.8f;
        private const float ControllerBottomY = -1f;

        [MenuItem("Tools/AI/Configure Player Prefab")]
        public static void Execute()
        {
            EnsureFolders();

            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject player = GameObject.Find(PlayerName);
            if (player == null)
            {
                throw new System.InvalidOperationException("GameScene must contain a Player GameObject.");
            }

            GameObject model = RebuildModelChild(player);
            Animator animator = ConfigureAnimator(model);
            PlayerAnimationBridge bridge = ConfigureAnimationBridge(player, animator);

            RemoveRootVisuals(player);
            PrefabUtility.SaveAsPrefabAssetAndConnect(player, PlayerPrefabPath, InteractionMode.AutomatedAction);

            EditorUtility.SetDirty(player);
            EditorUtility.SetDirty(model);
            EditorUtility.SetDirty(animator);
            EditorUtility.SetDirty(bridge);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(PrefabsFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }

            if (!AssetDatabase.IsValidFolder(CharactersFolder))
            {
                AssetDatabase.CreateFolder(PrefabsFolder, "Characters");
            }
        }

        private static GameObject RebuildModelChild(GameObject player)
        {
            Transform existingModel = player.transform.Find(ModelName);
            if (existingModel != null)
            {
                Object.DestroyImmediate(existingModel.gameObject);
            }

            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModelPath);
            if (modelAsset == null)
            {
                throw new System.InvalidOperationException($"Missing character model at {CharacterModelPath}.");
            }

            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, player.transform);
            model.name = ModelName;
            model.transform.localRotation = Quaternion.identity;

            FitModelToCharacterController(model);
            return model;
        }

        private static void FitModelToCharacterController(GameObject model)
        {
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                model.transform.localPosition = new Vector3(0f, ControllerBottomY, 0f);
                model.transform.localScale = Vector3.one;
                return;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            float height = Mathf.Max(bounds.size.y, Mathf.Epsilon);
            float scale = TargetModelHeight / height;
            model.transform.localScale = Vector3.one * scale;

            Bounds scaledBounds = CalculateWorldBounds(model);
            float yOffset = ControllerBottomY - model.transform.parent.InverseTransformPoint(new Vector3(0f, scaledBounds.min.y, 0f)).y;
            model.transform.localPosition += new Vector3(0f, yOffset, 0f);
        }

        private static Bounds CalculateWorldBounds(GameObject gameObject)
        {
            Renderer[] renderers = gameObject.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return bounds;
        }

        private static Animator ConfigureAnimator(GameObject model)
        {
            Animator animator = model.GetComponent<Animator>();
            if (animator == null)
            {
                animator = model.AddComponent<Animator>();
            }

            RuntimeAnimatorController controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
            if (controller != null)
            {
                animator.runtimeAnimatorController = controller;
            }

            animator.applyRootMotion = false;
            return animator;
        }

        private static PlayerAnimationBridge ConfigureAnimationBridge(GameObject player, Animator animator)
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController == null)
            {
                throw new System.InvalidOperationException("Player must contain a PlayerController.");
            }

            PlayerAnimationBridge bridge = player.GetComponent<PlayerAnimationBridge>();
            if (bridge == null)
            {
                bridge = player.AddComponent<PlayerAnimationBridge>();
            }

            SerializedObject serializedBridge = new SerializedObject(bridge);
            serializedBridge.FindProperty("animator").objectReferenceValue = animator;
            serializedBridge.FindProperty("playerController").objectReferenceValue = playerController;
            serializedBridge.ApplyModifiedPropertiesWithoutUndo();
            return bridge;
        }

        private static void RemoveRootVisuals(GameObject player)
        {
            Animator rootAnimator = player.GetComponent<Animator>();
            if (rootAnimator != null)
            {
                Object.DestroyImmediate(rootAnimator);
            }

            MeshRenderer meshRenderer = player.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                Object.DestroyImmediate(meshRenderer);
            }

            MeshFilter meshFilter = player.GetComponent<MeshFilter>();
            if (meshFilter != null)
            {
                Object.DestroyImmediate(meshFilter);
            }
        }
    }
}
