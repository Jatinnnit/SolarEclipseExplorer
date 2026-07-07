using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;

    public float distance = 20f;
    public float rotationSpeed = 5f;
    public float zoomSpeed = 10f;

    float xAngle = 20f;
    float yAngle = 0f;

    void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButton(0))
        {
            yAngle += Input.GetAxis("Mouse X") * rotationSpeed;
            xAngle -= Input.GetAxis("Mouse Y") * rotationSpeed;
        }

        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance, 8f, 40f);

        Quaternion rotation = Quaternion.Euler(xAngle, yAngle, 0);

        Vector3 direction = rotation * new Vector3(0, 0, -distance);

        transform.position = target.position + direction;

        transform.LookAt(target);
    }
}