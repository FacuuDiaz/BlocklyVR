using Intructions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class TurnRightExample : MonoBehaviour
{
    public GameObject go;
    [SerializeField] private InputActionReference createGrabable;
    [SerializeField] private Transform InvocatePosition;
    private bool canClone = true; // To prevent rapid cloning
    public GameObject currentInstructionClone;
    void Start()
    {
        createGrabable.action.performed += CreateInstruction;
    }

    public void setCurrentIntructionClone(GameObject newIntructionClone) => currentInstructionClone = newIntructionClone;
    public void cleanCurrentInstructionClone() => currentInstructionClone = null;
    public void CreateInstruction(InputAction.CallbackContext obj)
    {
        if (!canClone || currentInstructionClone == null) return;
        canClone = false;
        StartCoroutine(ResetCloneCooldown());
        GameObject clone = Instantiate(currentInstructionClone.gameObject, InvocatePosition.position, go.transform.rotation);
    }

    IEnumerator ResetCloneCooldown()
    {
        yield return new WaitForSeconds(1.5f); // Adjust the cooldown duration as needed
        canClone = true;
    }

}

