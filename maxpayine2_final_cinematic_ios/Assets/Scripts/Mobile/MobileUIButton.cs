using UnityEngine;
using UnityEngine.EventSystems;

public class MobileUIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonType { Fire, BulletTime }
    public ButtonType type;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (type == ButtonType.Fire) MobileInput.FirePressed = true;
        if (type == ButtonType.BulletTime) MobileInput.BulletTimePressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (type == ButtonType.Fire) MobileInput.FirePressed = false;
        if (type == ButtonType.BulletTime) MobileInput.BulletTimePressed = false;
    }
}
