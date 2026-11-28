using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [SerializeField] float minHalfHeight = 12f;
    [SerializeField] float minHalfWidth = 17f;

    [SerializeField] float victoryHalfHeight = 3f;
    [SerializeField] float zoomSpeed = 2.5f;

    Camera cam;
    bool zoom;
    Vector3 target;

    void Awake() => cam = GetComponent<Camera>();

    public void ZoomOn(Vector2 point)
    {
        zoom = true;
        target = new Vector3(point.x, point.y, transform.position.z);
    }

    void Update()
    {
        if (!zoom)
        {
            cam.orthographicSize = Mathf.Max(minHalfHeight, minHalfWidth / cam.aspect);
            return;
        }

        float t = 1f - Mathf.Exp(-zoomSpeed * Time.deltaTime);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, victoryHalfHeight, t);
        transform.position = Vector3.Lerp(transform.position, target, t);
    }
}
