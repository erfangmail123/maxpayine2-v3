
using System;
using UnityEngine;

/// <summary>
/// Input helper that supports both the old Input (Input.GetKey/GetMouseButton)
/// and tries to fall back to the new Input System via reflection if available.
/// Usage: InputHelper.GetButton("BulletTime") or GetAxis("Horizontal")
/// Default mappings (if using old Input): "BulletTime" => RightMouse / LeftShift
/// </summary>
public static class InputHelper
{
    // check once if new input system is present
    static bool newSystemChecked = false;
    static bool hasNewInputSystem = false;
    static Type keyboardType = null;
    static Type mouseType = null;
    static Func<object> getKeyboard = null;
    static Func<object> getMouse = null;

    static void CheckNewSystem()
    {
        if (newSystemChecked) return;
        newSystemChecked = true;
        try
        {
            // Try to find Keyboard type from the new Input System assembly.
            keyboardType = Type.GetType("UnityEngine.InputSystem.Keyboard, Unity.InputSystem");
            mouseType = Type.GetType("UnityEngine.InputSystem.Mouse, Unity.InputSystem");
            if (keyboardType != null) hasNewInputSystem = true;
            if (hasNewInputSystem)
            {
                var keyboardProperty = keyboardType.GetProperty("current");
                if (keyboardProperty != null)
                {
                    getKeyboard = () => keyboardProperty.GetValue(null, null);
                }
                var mouseProperty = mouseType?.GetProperty("current");
                if (mouseProperty != null)
                {
                    getMouse = () => mouseProperty.GetValue(null, null);
                }
            }
        }
        catch
        {
            hasNewInputSystem = false;
        }
    }

    public static bool GetButton(string name)
    {
        CheckNewSystem();
        if (hasNewInputSystem)
        {
            try
            {
                // support "BulletTime" mapping: right mouse button or left shift
                if (name == "BulletTime")
                {
                    // Right mouse
                    var mouse = getMouse?.Invoke();
                    if (mouse != null)
                    {
                        var rightButton = mouse.GetType().GetProperty("rightButton")?.GetValue(mouse, null);
                        var wasPressed = (bool) rightButton.GetType().GetProperty("isPressed")?.GetValue(rightButton, null);
                        if (wasPressed) return true;
                    }
                    // Left shift
                    var kb = getKeyboard?.Invoke();
                    if (kb != null)
                    {
                        var leftShiftKey = keyboardType.GetProperty("leftShift")?.GetValue(kb, null);
                        var isPressed = (bool) leftShiftKey.GetType().GetProperty("isPressed")?.GetValue(leftShiftKey, null);
                        if (isPressed) return true;
                    }
                }
                // fallback to false for unknown mappings
                return false;
            }
            catch
            {
                // if reflection fails, fallback to old Input
            }
        }
        // old input fallback
        if (name == "BulletTime")
        {
            return Input.GetMouseButton(1) || Input.GetKey(KeyCode.LeftShift);
        }
        if (name == "Fire")
        {
            return Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
        }
        // support axis-like names
        return false;
    }

    public static float GetAxis(string axisName)
    {
        // if new input system present we could implement more, but fallback to old Input.GetAxis
        try { return Input.GetAxis(axisName); } catch { return 0f; }
    }
}
