using UnityEngine;
using UnityEngine.InputSystem;

public class NewInputSystemReader : IInputService
{
    public Vector2 MoveAxis
    {
        get
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return Vector2.zero;

            float x = 0f;
            float y = 0f;

            if (keyboard.wKey.isPressed) y += 1f;
            if (keyboard.sKey.isPressed) y -= 1f;
            if (keyboard.aKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed) x += 1f;

            return new Vector2(x, y).normalized;
        }
    }

    public Vector2 LookAxis
    {
        get
        {
            var mouse = Mouse.current;
            if (mouse == null) return Vector2.zero;

            return mouse.delta.ReadValue();
        }
    }
}
