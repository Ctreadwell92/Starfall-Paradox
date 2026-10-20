using UnityEngine;

public class ScreenWrap : MonoBehaviour {

        private Vector2 screenPos;
    private Vector2 screenExtents;
    private float newX;
    private float newY;
    private readonly Vector3 halfUnit = Vector3.one / 2;
    private SpriteRenderer rend;
    private Camera cam;

        private void Awake()
    {
        rend = GetComponent<SpriteRenderer>();
        cam = Camera.main;
    }

        void FixedUpdate () {
       
        screenPos = cam.WorldToViewportPoint(rend.bounds.center);

                screenExtents = (cam.WorldToViewportPoint(rend.bounds.extents) - halfUnit);

        
        if (screenPos.x > 1.0f + screenExtents.x)
        {
            newX = -screenExtents.x;
            newY = screenPos.y;
            SetNewPosition();
        }
        if (screenPos.x < 0 - screenExtents.x)
        {
            newX = 1.0f + screenExtents.x;
            newY = screenPos.y;
            SetNewPosition();
        }
        if (screenPos.y > 1.0f + screenExtents.y)
        {
            newY = -screenExtents.y;
            newX = screenPos.x;
            SetNewPosition();
        }
        if (screenPos.y < 0 - screenExtents.y)
        {
            newY = 1.0f + screenExtents.y;
            newX = screenPos.x;
            SetNewPosition();
        }
    }

    void SetNewPosition()
    {  
                transform.position = cam.ViewportToWorldPoint(new Vector3(newX, newY, 10));
    }
}