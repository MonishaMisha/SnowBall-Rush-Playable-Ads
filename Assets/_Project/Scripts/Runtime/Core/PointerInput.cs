using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SnowballRush
{
    // Legacy Input Manager on purpose: the Input System package adds ~1 MB to a WebGL build
    // and a playable only needs one finger.
    public static class PointerInput
    {
        static readonly List<RaycastResult> UiHits = new List<RaycastResult>();

        public static bool TryGetPosition(out Vector2 position)
        {
            if (Input.touchCount > 0)
            {
                position = Input.GetTouch(0).position;
                return true;
            }
            if (Input.GetMouseButton(0))
            {
                position = Input.mousePosition;
                return true;
            }
            position = default;
            return false;
        }

        /// <summary>A press this frame that didn't land on a UI raycast target (e.g. INSTALL).</summary>
        public static bool WasPressedOnGameThisFrame()
        {
            Vector2 position;
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
                position = Input.GetTouch(0).position;
            else if (Input.GetMouseButtonDown(0))
                position = Input.mousePosition;
            else
                return false;

            return !IsOverUI(position);
        }

        // Raycasts directly rather than using IsPointerOverGameObject, which can miss a touch
        // on the frame it begins if this runs before the EventSystem has updated.
        static bool IsOverUI(Vector2 position)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
                return false;

            eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = position }, UiHits);
            bool hit = UiHits.Count > 0;
            UiHits.Clear();
            return hit;
        }
    }
}
