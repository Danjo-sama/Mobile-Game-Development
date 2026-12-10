using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class RaycastDebug : MonoBehaviour
{
    void Update()
    {
        Vector2 pos;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            pos = Touchscreen.current.primaryTouch.position.ReadValue();
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            pos = Mouse.current.position.ReadValue();
        else return;

        var data = new PointerEventData(EventSystem.current) { position = pos };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);

        Debug.Log($"Pointer at {pos} | UI hits: {results.Count}" +
                  (results.Count > 0 ? $" | top: {results[0].gameObject.name}" : ""));
    }
}