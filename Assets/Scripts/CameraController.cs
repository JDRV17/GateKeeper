using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    //public GameObject player;
    [SerializeField] private Transform playerTarget;
    [SerializeField] private float distance = 5f;
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 60f;
    [SerializeField] private Vector3 targetOffset = new Vector3(0, 1.5f, 0);

    [SerializeField] private LayerMask collisionLayers;
    [SerializeField] private float cameraRadius = 0.2f;
    [SerializeField] private float adjustmentSpeed = 10f;

    private float yaw;
    private float pitch;
    private float currentDistance;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        currentDistance = distance;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (playerTarget == null) return;

        //Limit rotation reach
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        yaw += mouseDelta.x * sensitivity;
        pitch -= mouseDelta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Vector3 targetPosition = playerTarget.position + targetOffset;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredOffsetDir = rotation * new Vector3(0, 0, -distance);

        //Prevents the camera from crossing through walls
        float targetDist = distance;
        RaycastHit hit;
        if (Physics.SphereCast(targetPosition, cameraRadius, desiredOffsetDir.normalized, out hit, distance, collisionLayers))
        {
            targetDist = Mathf.Clamp(hit.distance - cameraRadius, 0.5f, distance);
        }
        currentDistance = Mathf.Lerp(currentDistance, targetDist, Time.deltaTime * adjustmentSpeed);

        Vector3 finalOffsetDir = rotation * new Vector3(0, 0, -currentDistance);
        transform.position = targetPosition + finalOffsetDir;
        transform.LookAt(targetPosition);
    }
}
