using System;
using UnityEngine;

namespace LowPolyGame.Core.Events
{
    [CreateAssetMenu(menuName = "Events/Void Event Channel")]
    public sealed class VoidEventChannel : ScriptableObject
    {
        public event Action OnEventRaised;

        public void RaiseEvent()
        {
            OnEventRaised?.Invoke();
        }
    }
}
