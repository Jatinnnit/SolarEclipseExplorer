using UnityEngine;

public class RotationController : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed = 20f;

    public bool canRotate = true;

    void Update()
    {
        if (!canRotate)
            return;

        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}