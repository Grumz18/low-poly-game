using UnityEngine;

namespace LowPolyGame.Core.Camera
{
    [CreateAssetMenu(menuName = "Camera/RPG Camera Config", fileName = "RPGCameraConfig")]
    public sealed class CameraConfig : ScriptableObject
    {
        [Header("Default View")]
        [SerializeField, Min(1f)] private float defaultFOV = 55f;
        [SerializeField, Min(0f)] private float defaultHeight = 7f;
        [SerializeField, Min(1f)] private float defaultDistance = 12f;
        [SerializeField, Range(0f, 89f)] private float defaultAngle = 35f;
        [SerializeField, Range(-180f, 180f)] private float defaultYaw = 0f;

        [Header("Zoom")]
        [SerializeField, Min(1f)] private float zoomFOV = 42f;
        [SerializeField, Min(0f)] private float zoomDuration = 0.35f;

        public float DefaultFOV => defaultFOV;
        public float DefaultHeight => defaultHeight;
        public float DefaultDistance => defaultDistance;
        public float DefaultAngle => defaultAngle;
        public float DefaultYaw => defaultYaw;
        public float ZoomFOV => zoomFOV;
        public float ZoomDuration => zoomDuration;
    }
}
