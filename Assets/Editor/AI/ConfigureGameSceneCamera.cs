using Cinemachine;
using LowPolyGame.Core.Camera;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LowPolyGame.Editor.AI
{
    public static class ConfigureGameSceneCamera
    {
        private const string ScenePath = "Assets/Scenes/GameScene.unity";
        private const string ConfigPath = "Assets/Settings/Camera/DefaultRPGCameraConfig.asset";
        private const string VirtualCameraName = "RPG Virtual Camera";
        private const string EnvironmentLayerName = "Environment";
        private const int VirtualCameraPriority = 10;
        private const float DefaultFOV = 55f;
        private const float DefaultHeight = 8f;
        private const float DefaultDistance = 14f;
        private const float DefaultAngle = 35f;
        private const float DefaultYaw = 0f;
        private const float ZoomFOV = 42f;
        private const float ZoomDuration = 0.35f;
        private const BindingFlags InstanceFieldFlags = BindingFlags.Instance | BindingFlags.NonPublic;

        [MenuItem("Tools/AI/Configure Game Scene Camera")]
        public static void Execute()
        {
            CameraConfig config = LoadOrCreateConfig();
            ApplyConfigDefaults(config);
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                throw new System.InvalidOperationException("GameScene must contain a Player GameObject.");
            }

            UnityEngine.Camera mainCamera = Object.FindAnyObjectByType<UnityEngine.Camera>();
            if (mainCamera == null)
            {
                throw new System.InvalidOperationException("GameScene must contain a Camera.");
            }

            CinemachineBrain brain = mainCamera.GetComponent<CinemachineBrain>();
            if (brain == null)
            {
                brain = mainCamera.gameObject.AddComponent<CinemachineBrain>();
            }

            brain.m_UpdateMethod = CinemachineBrain.UpdateMethod.SmartUpdate;
            brain.m_BlendUpdateMethod = CinemachineBrain.BrainUpdateMethod.LateUpdate;
            mainCamera.fieldOfView = config.DefaultFOV;
            ConfigurePlayerInputProvider(player, mainCamera.transform);
            ConfigureEnvironmentLayer(player);

            CinemachineVirtualCamera virtualCamera = FindOrCreateVirtualCamera();
            Transform playerTransform = player.transform;

            virtualCamera.m_Follow = playerTransform;
            virtualCamera.m_LookAt = null;
            virtualCamera.m_Priority = VirtualCameraPriority;
            virtualCamera.m_Lens.FieldOfView = config.DefaultFOV;
            float cameraDistance = config.DefaultDistance;
            virtualCamera.transform.position = playerTransform.position + Quaternion.Euler(0f, config.DefaultYaw, 0f) * new Vector3(0f, config.DefaultHeight, -cameraDistance);
            virtualCamera.transform.rotation = Quaternion.Euler(config.DefaultAngle, config.DefaultYaw, 0f);

            ConfigureFramingTransposer(virtualCamera, cameraDistance);
            RemoveRotationControls(virtualCamera);
            ConfigureCollider(virtualCamera);
            ConfigureManager(virtualCamera, config);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static CameraConfig LoadOrCreateConfig()
        {
            CameraConfig config = AssetDatabase.LoadAssetAtPath<CameraConfig>(ConfigPath);
            if (config != null)
            {
                EditorUtility.SetDirty(config);
                AssetDatabase.SaveAssetIfDirty(config);
                return config;
            }

            config = ScriptableObject.CreateInstance<CameraConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            return config;
        }

        private static void ApplyConfigDefaults(CameraConfig config)
        {
            SerializedObject serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("defaultFOV").floatValue = DefaultFOV;
            serializedConfig.FindProperty("defaultHeight").floatValue = DefaultHeight;
            serializedConfig.FindProperty("defaultDistance").floatValue = DefaultDistance;
            serializedConfig.FindProperty("defaultAngle").floatValue = DefaultAngle;
            serializedConfig.FindProperty("defaultYaw").floatValue = DefaultYaw;
            serializedConfig.FindProperty("zoomFOV").floatValue = ZoomFOV;
            serializedConfig.FindProperty("zoomDuration").floatValue = ZoomDuration;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssetIfDirty(config);
        }

        private static CinemachineVirtualCamera FindOrCreateVirtualCamera()
        {
            GameObject virtualCameraObject = GameObject.Find(VirtualCameraName);
            if (virtualCameraObject == null)
            {
                virtualCameraObject = new GameObject(VirtualCameraName);
            }

            CinemachineVirtualCamera virtualCamera = virtualCameraObject.GetComponent<CinemachineVirtualCamera>();
            if (virtualCamera == null)
            {
                virtualCamera = virtualCameraObject.AddComponent<CinemachineVirtualCamera>();
            }

            return virtualCamera;
        }

        private static void ConfigureFramingTransposer(CinemachineVirtualCamera virtualCamera, float cameraDistance)
        {
            CinemachineFramingTransposer framingTransposer = virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
            if (framingTransposer == null)
            {
                framingTransposer = virtualCamera.AddCinemachineComponent<CinemachineFramingTransposer>();
            }

            framingTransposer.m_TrackedObjectOffset = Vector3.zero;
            framingTransposer.m_LookaheadTime = 0f;
            framingTransposer.m_LookaheadSmoothing = 0f;
            framingTransposer.m_LookaheadIgnoreY = true;
            framingTransposer.m_XDamping = 0.75f;
            framingTransposer.m_YDamping = 0.75f;
            framingTransposer.m_ZDamping = 0.75f;
            framingTransposer.m_ScreenX = 0.5f;
            framingTransposer.m_ScreenY = 0.55f;
            framingTransposer.m_CameraDistance = cameraDistance;
            framingTransposer.m_DeadZoneWidth = 0.5f;
            framingTransposer.m_DeadZoneHeight = 0.5f;
            framingTransposer.m_SoftZoneWidth = 0.8f;
            framingTransposer.m_SoftZoneHeight = 0.8f;
            framingTransposer.m_UnlimitedSoftZone = false;
        }

        private static void RemoveRotationControls(CinemachineVirtualCamera virtualCamera)
        {
            virtualCamera.DestroyCinemachineComponent<CinemachineComposer>();
            virtualCamera.DestroyCinemachineComponent<CinemachinePOV>();
            virtualCamera.DestroyCinemachineComponent<CinemachineOrbitalTransposer>();
        }

        private static void ConfigureCollider(CinemachineVirtualCamera virtualCamera)
        {
            CinemachineCollider collider = virtualCamera.GetComponent<CinemachineCollider>();
            if (collider == null)
            {
                collider = virtualCamera.gameObject.AddComponent<CinemachineCollider>();
            }

            int environmentMask = LayerMask.GetMask(EnvironmentLayerName);
            collider.m_CollideAgainst = environmentMask;
            collider.m_AvoidObstacles = environmentMask != 0;
            collider.m_MinimumDistanceFromTarget = 1f;
            collider.m_CameraRadius = 0.25f;
            collider.m_Strategy = CinemachineCollider.ResolutionStrategy.PullCameraForward;
            collider.m_Damping = 0.2f;
            collider.m_DampingWhenOccluded = 0.1f;
        }

        private static void ConfigureManager(CinemachineVirtualCamera virtualCamera, CameraConfig config)
        {
            RPGCameraManager manager = virtualCamera.GetComponent<RPGCameraManager>();
            if (manager == null)
            {
                manager = virtualCamera.gameObject.AddComponent<RPGCameraManager>();
            }

            typeof(RPGCameraManager).GetField("cameraConfig", InstanceFieldFlags)?.SetValue(manager, config);
            typeof(RPGCameraManager).GetField("virtualCamera", InstanceFieldFlags)?.SetValue(manager, virtualCamera);
            EditorUtility.SetDirty(manager);
        }

        private static void ConfigureEnvironmentLayer(GameObject player)
        {
            int environmentLayer = EnsureLayer(EnvironmentLayerName);
            if (environmentLayer < 0)
            {
                return;
            }

            Collider[] colliders = Object.FindObjectsByType<Collider>();
            foreach (Collider sceneCollider in colliders)
            {
                if (sceneCollider == null || sceneCollider.transform.IsChildOf(player.transform))
                {
                    continue;
                }

                sceneCollider.gameObject.layer = environmentLayer;
                EditorUtility.SetDirty(sceneCollider.gameObject);
            }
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

            Debug.LogWarning($"No free layer slot found for {layerName}.");
            return -1;
        }

        private static void ConfigurePlayerInputProvider(GameObject player, Transform cameraTransform)
        {
            MonoBehaviour[] behaviours = player.GetComponents<MonoBehaviour>();

            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour == null || behaviour.GetType().Name != "PlayerInputProvider")
                {
                    continue;
                }

                SerializedObject serializedProvider = new SerializedObject(behaviour);
                serializedProvider.FindProperty("cameraTransform").objectReferenceValue = cameraTransform;
                serializedProvider.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(behaviour);
                return;
            }
        }
    }
}
