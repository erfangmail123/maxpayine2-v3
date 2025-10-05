using UnityEngine;

// Simple mobile input wrapper to be used by PlayerController
public static class MobileInput
{
    public static Vector2 MoveAxis = Vector2.zero; // set by UI joystick script
    public static bool FirePressed = false; // bound to button onPointerDown/Up
    public static bool BulletTimePressed = false;
}
