using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class HandController : MonoBehaviour
{
    [SerializeField] private GameObject trigger;
    [SerializeField] private GameObject grip;
    [SerializeField] private GameObject thumbstick;
    [SerializeField] private GameObject primary;
    [SerializeField] private GameObject secondary;

    [SerializeField] private InputActionReference OnPressGripButton;
    // Start is called before the first frame update
    private void OnEnable()
    {
        if (OnPressGripButton != null) OnPressGripButton.action.performed += OnPressGrip;
    }

    private void OnDisable()
    {
        if (OnPressGripButton != null) OnPressGripButton.action.performed -= OnPressGrip;
    }

    // Update is called once per frame
    public void OnPressGrip(InputAction.CallbackContext obj)
    {
        float isPressed = obj.ReadValue<float>();
        switch (isPressed)
        {
            case 1:
                trigger.SetActive(false);
                grip.SetActive(false);
                thumbstick.SetActive(false);
                primary.SetActive(true);
                secondary.SetActive(true);
                break;
            case 0:
                trigger.SetActive(true);
                grip.SetActive(true);
                thumbstick.SetActive(true);
                primary.SetActive(false);
                secondary.SetActive(false);
                break;
        }
    }
}
