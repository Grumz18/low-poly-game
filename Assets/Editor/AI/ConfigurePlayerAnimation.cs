using System.Collections.Generic;
using System.IO;
using LowPolyGame.Gameplay.Character;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LowPolyGame.Editor.AI
{
    public static class ConfigurePlayerAnimation
    {
        private const string ScenePath = "Assets/Scenes/GameScene.unity";
        private const string AnimationFolder = "Assets/Animations";
        private const string PlayerAnimationFolder = "Assets/Animations/Player";
        private const string ControllerPath = "Assets/Animations/Player/Player.controller";
        private const string CharacterModelPath = "Assets/Models/character-human.fbx";
        private const string PlayerName = "Player";

        [MenuItem("Tools/AI/Configure Player Animation")]
        public static void Execute()
        {
            EnsureAnimationFolders();
            ConfigureCharacterClipLooping();

            AnimatorController controller = LoadOrCreateController();
            Dictionary<string, AnimationClip> clips = FindAnimationClips();
            ConfigureController(controller, clips);

            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject player = GameObject.Find(PlayerName);
            if (player == null)
            {
                throw new System.InvalidOperationException("GameScene must contain a Player GameObject.");
            }

            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController == null)
            {
                throw new System.InvalidOperationException("Player must contain a PlayerController.");
            }

            Animator animator = player.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                animator = player.AddComponent<Animator>();
            }

            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            EditorUtility.SetDirty(animator);

            PlayerAnimationBridge bridge = player.GetComponent<PlayerAnimationBridge>();
            if (bridge == null)
            {
                bridge = player.AddComponent<PlayerAnimationBridge>();
            }

            SerializedObject serializedBridge = new SerializedObject(bridge);
            serializedBridge.FindProperty("animator").objectReferenceValue = animator;
            serializedBridge.FindProperty("playerController").objectReferenceValue = playerController;
            serializedBridge.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(bridge);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static void EnsureAnimationFolders()
        {
            if (!AssetDatabase.IsValidFolder(AnimationFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Animations");
            }

            if (!AssetDatabase.IsValidFolder(PlayerAnimationFolder))
            {
                AssetDatabase.CreateFolder(AnimationFolder, "Player");
            }
        }

        private static AnimatorController LoadOrCreateController()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller != null)
            {
                return controller;
            }

            return AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        }

        private static Dictionary<string, AnimationClip> FindAnimationClips()
        {
            Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>();
            string[] clipNames =
            {
                "idle",
                "walk",
                "sprint",
                "jump",
                "fall",
                "attack-melee",
                "attack-kick",
                "die",
                "crouch"
            };

            HashSet<string> desiredNames = new HashSet<string>(clipNames);
            string[] assetGuids = AssetDatabase.FindAssets("t:AnimationClip", new[] { "Assets" });

            foreach (string assetGuid in assetGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(assetGuid);
                Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);

                foreach (Object asset in assets)
                {
                    if (asset is not AnimationClip clip || clip.name.StartsWith("__preview__", System.StringComparison.Ordinal))
                    {
                        continue;
                    }

                    string normalizedName = NormalizeClipName(clip.name);
                    if (!desiredNames.Contains(normalizedName) || clips.ContainsKey(normalizedName))
                    {
                        continue;
                    }

                    clips.Add(normalizedName, clip);
                }
            }

            return clips;
        }

        private static string NormalizeClipName(string clipName)
        {
            string normalizedName = Path.GetFileNameWithoutExtension(clipName).Trim().ToLowerInvariant();
            int pipeIndex = normalizedName.LastIndexOf('|');
            if (pipeIndex >= 0 && pipeIndex < normalizedName.Length - 1)
            {
                normalizedName = normalizedName[(pipeIndex + 1)..];
            }

            int atIndex = normalizedName.LastIndexOf('@');
            if (atIndex >= 0 && atIndex < normalizedName.Length - 1)
            {
                normalizedName = normalizedName[(atIndex + 1)..];
            }

            return normalizedName;
        }

        private static void ConfigureCharacterClipLooping()
        {
            ModelImporter importer = AssetImporter.GetAtPath(CharacterModelPath) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning($"Unable to configure animation clips. Missing model importer at {CharacterModelPath}.");
                return;
            }

            ModelImporterClipAnimation[] clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0)
            {
                clips = importer.defaultClipAnimations;
            }

            bool changed = false;

            for (int i = 0; i < clips.Length; i++)
            {
                string clipName = NormalizeClipName(clips[i].name);
                bool shouldLoop = ShouldLoopClip(clipName);
                bool shouldLoopPose = ShouldLoopPose(clipName);

                if (clips[i].loopTime != shouldLoop)
                {
                    clips[i].loopTime = shouldLoop;
                    changed = true;
                }

                if (clips[i].loopPose != shouldLoopPose)
                {
                    clips[i].loopPose = shouldLoopPose;
                    changed = true;
                }
            }

            if (!changed)
            {
                return;
            }

            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }

        private static bool ShouldLoopClip(string clipName)
        {
            return clipName is "idle" or "walk" or "sprint" or "fall" or "crouch";
        }

        private static bool ShouldLoopPose(string clipName)
        {
            return clipName is "idle" or "walk" or "sprint";
        }

        private static void ConfigureController(AnimatorController controller, IReadOnlyDictionary<string, AnimationClip> clips)
        {
            EnsureParameter(controller, "Speed", AnimatorControllerParameterType.Float);
            EnsureParameter(controller, "IsGrounded", AnimatorControllerParameterType.Bool);
            EnsureParameter(controller, "VerticalVelocity", AnimatorControllerParameterType.Float);

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            AnimatorState idle = GetOrCreateState(stateMachine, "Idle", clips, "idle", new Vector3(240f, 80f, 0f));
            AnimatorState walk = GetOrCreateState(stateMachine, "Walk", clips, "walk", new Vector3(480f, 80f, 0f));
            AnimatorState sprint = GetOrCreateState(stateMachine, "Sprint", clips, "sprint", new Vector3(720f, 80f, 0f));
            AnimatorState jump = GetOrCreateState(stateMachine, "Jump", clips, "jump", new Vector3(480f, 240f, 0f));
            AnimatorState fall = GetOrCreateState(stateMachine, "Fall", clips, "fall", new Vector3(720f, 240f, 0f));

            stateMachine.defaultState = idle;

            EnsureTransition(idle, walk, "Speed", AnimatorConditionMode.Greater, 0.1f);
            EnsureTransition(walk, idle, "Speed", AnimatorConditionMode.Less, 0.1f);
            EnsureTransition(walk, sprint, "Speed", AnimatorConditionMode.Greater, 0.75f);
            EnsureTransition(sprint, walk, "Speed", AnimatorConditionMode.Less, 0.75f);
            EnsureTransition(idle, jump, "VerticalVelocity", AnimatorConditionMode.Greater, 0.1f);
            EnsureTransition(walk, jump, "VerticalVelocity", AnimatorConditionMode.Greater, 0.1f);
            EnsureTransition(sprint, jump, "VerticalVelocity", AnimatorConditionMode.Greater, 0.1f);
            EnsureTransition(jump, fall, "VerticalVelocity", AnimatorConditionMode.Less, 0f);
            EnsureTransition(fall, idle, "IsGrounded", AnimatorConditionMode.If, 0f);

            EditorUtility.SetDirty(controller);
        }

        private static void EnsureParameter(AnimatorController controller, string parameterName, AnimatorControllerParameterType parameterType)
        {
            foreach (AnimatorControllerParameter parameter in controller.parameters)
            {
                if (parameter.name == parameterName)
                {
                    return;
                }
            }

            controller.AddParameter(parameterName, parameterType);
        }

        private static AnimatorState GetOrCreateState(
            AnimatorStateMachine stateMachine,
            string stateName,
            IReadOnlyDictionary<string, AnimationClip> clips,
            string clipName,
            Vector3 position)
        {
            foreach (ChildAnimatorState childState in stateMachine.states)
            {
                if (childState.state.name == stateName)
                {
                    AssignClip(childState.state, clips, clipName);
                    return childState.state;
                }
            }

            AnimatorState state = stateMachine.AddState(stateName, position);
            AssignClip(state, clips, clipName);
            return state;
        }

        private static void AssignClip(AnimatorState state, IReadOnlyDictionary<string, AnimationClip> clips, string clipName)
        {
            if (clips.TryGetValue(clipName, out AnimationClip clip))
            {
                state.motion = clip;
            }
        }

        private static void EnsureTransition(
            AnimatorState from,
            AnimatorState to,
            string parameterName,
            AnimatorConditionMode conditionMode,
            float threshold)
        {
            foreach (AnimatorStateTransition transition in from.transitions)
            {
                if (transition.destinationState == to)
                {
                    return;
                }
            }

            AnimatorStateTransition newTransition = from.AddTransition(to);
            newTransition.hasExitTime = false;
            newTransition.duration = 0.1f;
            newTransition.AddCondition(conditionMode, threshold, parameterName);
        }
    }
}
