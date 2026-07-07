using UnityEngine;

public class EclipseController : MonoBehaviour
{
    [Header("References")]
    public Transform sun;
    public Transform earth;
    public Transform moon;

    [Header("Orbit Controllers")]
    public OrbitController earthOrbitController;
    public OrbitController moonOrbitController;

    [Header("Rotation Controllers")]
    public RotationController earthRotationController;
    public RotationController moonRotationController;

    [Header("Camera")]
    public Camera mainCamera;

    private Vector3 moonStartPos;
    private Vector3 moonStartScale;

    private Vector3 cameraStartPos;
    private Quaternion cameraStartRot;
    private Transform originalMoonParent;

    void Start()
    {
        originalMoonParent = moon.parent;
        moonStartPos = moon.localPosition;
        moonStartScale = moon.localScale;

        cameraStartPos = mainCamera.transform.position;
        cameraStartRot = mainCamera.transform.rotation;
    }

    public void StartEclipse(EclipseType type)
    {
        Debug.Log("THIS OBJECT = " + gameObject.name);

        Debug.Log("Earth Rotation Assigned = " + (earthRotationController != null));
        Debug.Log("Moon Rotation Assigned = " + (moonRotationController != null));
        Debug.Log("Earth Orbit: " + earthOrbitController);
        Debug.Log("Moon Orbit: " + moonOrbitController);
        Debug.Log("Earth Rotation: " + earthRotationController);
        Debug.Log("Moon Rotation: " + moonRotationController);
        earthOrbitController.enabled = false;
        moonOrbitController.enabled = false;

        if (earthRotationController == null)
        {
            Debug.LogError("EARTH ROTATION CONTROLLER IS NULL");
        }
        else
        {
            Debug.Log("Earth Rotation Controller OK");
            earthRotationController.canRotate = false;
        }

        if (moonRotationController == null)
        {
            Debug.LogError("MOON ROTATION CONTROLLER IS NULL");
        }
        else
        {
            Debug.Log("Moon Rotation Controller OK");
            moonRotationController.canRotate = false;
        }

        moon.localScale = moonStartScale;

        moon.SetParent(null);

        Vector3 direction = (earth.position - sun.position).normalized;

        switch (type)
        {
            case EclipseType.Total:
                moon.position = earth.position - direction * 2.5f;
                break;

            case EclipseType.Partial:
                moon.position = earth.position - direction * 2.5f + Vector3.up * 0.4f;
                break;

            case EclipseType.Annular:
                moon.position = earth.position - direction * 2.5f;
                moon.localScale = moonStartScale * 0.75f;
                break;

            case EclipseType.Hybrid:
                moon.position = earth.position - direction * 2.5f + Vector3.up * 0.2f;
                moon.localScale = moonStartScale * 0.9f;
                break;
        }

        mainCamera.transform.position = earth.position + new Vector3(0, 2, -6);
        mainCamera.transform.LookAt(sun);
    }

    public void ResetEclipse()
    {
        earthOrbitController.enabled = true;
        moonOrbitController.enabled = true;

        earthRotationController.canRotate = true;
        moonRotationController.canRotate = true;

        moon.SetParent(originalMoonParent);

        moon.localPosition = moonStartPos;
        moon.localScale = moonStartScale;

        mainCamera.transform.position = cameraStartPos;
        mainCamera.transform.rotation = cameraStartRot;
    }
}