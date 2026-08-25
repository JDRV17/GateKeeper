using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private float distance = 5f;
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 60f;
    [SerializeField] private Vector3 targetOffset = new Vector3(0, 1.5f, 0);

    private float yaw;
    private float pitch;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        yaw += mouseDelta.x * sensitivity;
        pitch -= mouseDelta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Vector3 targetPosition = player.transform.position + targetOffset;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offsetDir = rotation * new Vector3(0, 0, -distance);

        transform.position = targetPosition + offsetDir;
        transform.LookAt(targetPosition);
    }
}
