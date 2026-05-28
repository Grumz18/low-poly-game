using UnityEngine;

namespace LowPolyGame.Core
{
    public sealed class Bootstrapper : MonoBehaviour
    {
        private const int TargetFrameRate = 60;

        private void Awake()
        {
            Application.targetFrameRate = TargetFrameRate;
            Application.runInBackground = true;
        }
    }
}
