using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class CreateInstructionGrabbable : MonoBehaviour
{
    public GameObject go;
    [SerializeField] private InputActionReference createGrabable;
    [SerializeField] private Transform InvocatePosition;
    private bool canClone = true; // To prevent rapid cloning
    public static GameObject currentInstructionClone;
    void Start()
    {
        createGrabable.action.performed +=  CreateInstruction;
    }

    public static void setCurrentIntructionClone(GameObject newIntructionClone) => currentInstructionClone = newIntructionClone;
    public static void cleanCurrentInstructionClone() => currentInstructionClone = null;
    public void CreateInstruction(InputAction.CallbackContext obj)
    {
        if (!canClone || currentInstructionClone == null) return;
        canClone = false;
        StartCoroutine(ResetCloneCooldown());
        GameObject clone = Instantiate(currentInstructionClone.gameObject, InvocatePosition.position, go.transform.rotation);
        XRGrabInteractable xrGrabInteractable = clone.GetComponent<XRGrabInteractable>();
        xrGrabInteractable.trackPosition = true;
        Destroy(clone.GetComponent<CreateGrabbable>());
    }

    IEnumerator ResetCloneCooldown()
    {
        yield return new WaitForSeconds(1f); // Adjust the cooldown duration as needed
        canClone = true;
    }


}
