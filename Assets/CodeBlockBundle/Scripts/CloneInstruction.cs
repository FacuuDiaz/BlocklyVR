using JetBrains.Annotations;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class CloneInstruction : MonoBehaviour
{
    public GameObject ObjectToClone;
    [SerializeField] private Transform InvocatePosition;
    public bool canClone { get; set; } = true; // To prevent rapid cloning


    public void CloneInstructionGameobject()
    {
        if (ObjectToClone != null)
        {
            if (!canClone ) return;
            canClone = false;
            StartCoroutine(ResetCloneCooldown());
            Instantiate(ObjectToClone, InvocatePosition.position, transform.rotation);
        }
    }


    IEnumerator ResetCloneCooldown()
    {
        yield return new WaitForSeconds(1f); // Adjust the cooldown duration as needed
        canClone = true;
    }
}
