using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ArrowRenderer : MonoBehaviour
{
    public Vector2 startPoint;
    public Vector2 vector;

    public float tipLength = 0.5f;
    public float tipAngle = 160;

    private LineRenderer linePart;
    private LineRenderer tipPart;

    // Automatically update the arrow whenever it's edited in the inspector
    public void OnValidate()
    {
        RenderArrow();
    }

    public void RenderArrow()
    {
        // ArrowRenderer requires LineRenderer component, so this shouldn't ever throw any errors
        if (!linePart)
        {
            linePart = GetComponent<LineRenderer>();
        }
        // If the arrow tip hasn't been found yet, get it
        if (!tipPart)
        {
            GameObject child = transform.GetChild(0).gameObject;
            if (child.TryGetComponent(out LineRenderer linePart))
            {
                tipPart = linePart;
            }
            else
            {
                Debug.LogError("Couldn't find arrow tip for arrow renderer '" + name + "'!");
                return;
            }
        }

        // Set the points of the arrow shaft
        Vector3[] points = new Vector3[2];
        Vector3 trueStartPoint = transform.position + new Vector3(startPoint.x, startPoint.y);
        points[0] = trueStartPoint;
        points[1] = trueStartPoint + new Vector3(vector.x, vector.y);
        linePart.positionCount = 2;
        linePart.SetPositions(points);

        // Set the points of the arrow tip
        Vector3[] tipPoints = new Vector3[3];
        tipPoints[1] = points[1];
        // "offset" is the direction of the vector rotated by however many degrees
        Vector3 offset1 = (Quaternion.Euler(0,0,tipAngle) * vector).normalized * tipLength;
        Vector3 offset2 = (Quaternion.Euler(0,0,-tipAngle) * vector).normalized * tipLength;
        tipPoints[0] = points[1] + offset1;
        tipPoints[2] = points[1] + offset2;
        tipPart.positionCount = 3;
        tipPart.SetPositions(tipPoints);
    }
}
