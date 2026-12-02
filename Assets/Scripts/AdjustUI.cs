using UnityEngine;
using UnityEngine.InputSystem;


public class AdjustUI : MonoBehaviour
{
    public GameObject player;
    public Transform playerCamera;
    public float distance = 1.0f;
    public float height = 1.5f;
    [SerializeField] private InputActionReference repositionateButton;

    private void Start()
    {
        repositionateButton.action.performed += OnRepositionate;
    }


    public void RepositionMenu()
    {
        // Calculate the target position based on the camera's forward direction
        Vector3 targetPosition = new Vector3(player.transform.position.x + distance, player.transform.position.y + height, player.transform.position.z);

        // Move the object to the calculated position
        transform.position = targetPosition;
        transform.LookAt(transform.position + playerCamera.forward, playerCamera.up);
    }

    public void OnRepositionate(InputAction.CallbackContext obj)
    {
        RepositionMenu();
    }
}
