using UnityEngine;

public class OrbitController : MonoBehaviour
{
    [SerializeField]
    private float orbitSpeed = 10f;

    public float OrbitSpeed
    {
        get => orbitSpeed;
        set => orbitSpeed = value;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, orbitSpeed * Time.deltaTime);
    }
}