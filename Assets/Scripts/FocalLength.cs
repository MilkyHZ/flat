using UnityEngine;

public class FocalLength : MonoBehaviour
{
    public float focalLength = 100f;

    public float GetPerspectiveScale(float z)
    {
        if (z <= -focalLength) return 0f;
        return focalLength / (focalLength + z);
    }

    public Vector3 ProjectToScreen(Vector3 fakePosition)
    {
        float scale = GetPerspectiveScale(fakePosition.z);
        return new Vector3(fakePosition.x * scale, fakePosition.y * scale, 0f);
    }
}
