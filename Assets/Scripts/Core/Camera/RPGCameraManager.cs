using System.Collections;
using Cinemachine;
using UnityEngine;

namespace LowPolyGame.Core.Camera
{
    [DisallowMultipleComponent]
    public sealed class RPGCameraManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CameraConfig cameraConfig;
        [SerializeField] private CinemachineVirtualCamera virtualCamera;

        private Coroutine zoomRoutine;

        private void Awake()
        {
            if (virtualCamera == null)
            {
                virtualCamera = GetComponent<CinemachineVirtualCamera>();
            }

            if (virtualCamera == null)
            {
                Debug.LogError("RPGCameraManager requires a CinemachineVirtualCamera reference.", this);
                enabled = false;
                return;
            }

            if (cameraConfig == null)
            {
                Debug.LogError("RPGCameraManager requires a CameraConfig reference.", this);
                enabled = false;
                return;
            }

            ApplyFieldOfView(cameraConfig.DefaultFOV);
        }

        public void Zoom(float targetFOV, float duration)
        {
            if (virtualCamera == null)
            {
                return;
            }

            if (zoomRoutine != null)
            {
                StopCoroutine(zoomRoutine);
            }

            zoomRoutine = StartCoroutine(ZoomRoutine(targetFOV, duration));
        }

        public void ResetCamera()
        {
            if (cameraConfig == null)
            {
                return;
            }

            Zoom(cameraConfig.DefaultFOV, cameraConfig.ZoomDuration);
        }

        private IEnumerator ZoomRoutine(float targetFOV, float duration)
        {
            float clampedTargetFOV = Mathf.Max(1f, targetFOV);
            float clampedDuration = Mathf.Max(0f, duration);
            float startFOV = virtualCamera.m_Lens.FieldOfView;

            if (Mathf.Approximately(clampedDuration, 0f))
            {
                ApplyFieldOfView(clampedTargetFOV);
                zoomRoutine = null;
                yield break;
            }

            float elapsed = 0f;

            while (elapsed < clampedDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / clampedDuration);
                ApplyFieldOfView(Mathf.Lerp(startFOV, clampedTargetFOV, t));
                yield return null;
            }

            ApplyFieldOfView(clampedTargetFOV);
            zoomRoutine = null;
        }

        private void ApplyFieldOfView(float fieldOfView)
        {
            LensSettings lens = virtualCamera.m_Lens;
            lens.FieldOfView = fieldOfView;
            virtualCamera.m_Lens = lens;
        }
    }
}
