using UnityEngine;
using UnityEngine.InputSystem;


public class AdjustUI : MonoBehaviour
{
    public GameObject player;
    public Transform playerCamera;
    public float distance = 1.0f;
    public float height = 1.5f;
    [SerializeField] private InputActionReference repositionateButton;

    private void OnEnable()
    {
        if (repositionateButton != null) repositionateButton.action.performed += OnRepositionate;
    }

    private void OnDisable()
    {
        if (repositionateButton != null) repositionateButton.action.performed -= OnRepositionate;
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
        // El mismo click del joystick resetea un panel movido con GrabbableUIPanel.
        // Si el panel estaba movido (o se acaba de resetear), el reset tiene prioridad.
        GrabbableUIPanel panel = GetComponent<GrabbableUIPanel>();
        if (panel != null && (panel.IsDisplaced || panel.LastResetFrame == Time.frameCount))
        {
            panel.ResetToHome();
            return;
        }
        RepositionMenu();
    }
}
