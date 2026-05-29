using UnityEngine;

namespace LowPolyGame.Core.Input
{
    public interface IInputProvider
    {
        Vector2 Movement { get; }

        Vector3 MovementDirection { get; }

        bool JumpPressed { get; }

        bool JumpReleased { get; }
    }
}
