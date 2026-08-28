using UnityEngine;
using UnityEngine.InputSystem;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Transform doorTransform;

    [SerializeField] private float openDistance = 3f;
    [SerializeField] private float speed = 5f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;
    private bool isPlayerInside = false;

    void Start()
    {
        if (doorTransform == null && transform.childCount > 0)
        {
            doorTransform = transform.GetChild(0);
        }

        if (doorTransform != null)
        {
            closedPosition = doorTransform.position;
            openPosition = closedPosition + new Vector3(0f, openDistance, 0f);
        }
        else
        {
            Debug.LogError("DoorController: No se ha asignado el objeto 'doorTransform'.", this);
        }
    }

    void Update()
    {
        if (doorTransform != null)
        {
            Vector3 targetPosition = isOpen ? openPosition : closedPosition;
            doorTransform.position = Vector3.Lerp(doorTransform.position, targetPosition, Time.deltaTime * speed);
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (isPlayerInside)
            {
                isOpen = !isOpen;
            }
        }
    }

    public void ToggleDoor()
    {
        if (isPlayerInside)
        {
            isOpen = !isOpen;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }
}