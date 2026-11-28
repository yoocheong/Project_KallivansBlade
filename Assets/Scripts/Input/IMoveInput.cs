using UnityEngine;
using UnityEngine.InputSystem;

public interface IMoveInput
{
    public Vector2 Move { get; }
    public Vector2 Look { get; }
}
