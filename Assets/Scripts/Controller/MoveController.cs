using UnityEngine;
using UnityEngine.InputSystem;

public class MoveController : MonoBehaviour
{   
    public Vector2 position;
    public Material selectedColor;
    public Material unselectedColor;
    public GameObject background;
    public GameObject button;
    [SerializeField] private InputActionReference activateButton;

    public InputActionReference touchAction; // Reference to your touch input action
    public UnityEngine.Events.UnityEvent onTouchCanceled; // Event to trigger when touch is canceled
    public InputActionReference primary2DAxisAction; // Reference to the Primary2DAxis input action

    private void Start()
    {
        activateButton.action.performed += OnActivate;
        touchAction.action.canceled += context => OnTouchCanceled();
        primary2DAxisAction.action.performed += context => OnPrimary2DAxisPerformed(context.ReadValue<Vector2>());
    }


    public void OnActivate(InputAction.CallbackContext obj){
        button.SetActive(true); 
    }
    void OnTouchCanceled()
    {
        // Trigger the event when touch is canceled
        onTouchCanceled.Invoke();
    }

    void OnPrimary2DAxisPerformed(Vector2 axisValue)
    {
        // Read the x and y values of the axis and use them as a tuple
        float x = Mathf.Round(axisValue.x);
        float y = Mathf.Round(axisValue.y);
        //print($"Axis Value: ({x}, {y})")
        float xPositionDesired = position.x;
        float yPositionDesired = position.y;
        if (x == xPositionDesired && y == yPositionDesired)
            background.GetComponent<Renderer>().material = selectedColor;
        else
            background.GetComponent<Renderer>().material = unselectedColor;
    }

}

