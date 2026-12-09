using Intructions;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SetLockPosition : MonoBehaviour
{
    public static bool isSetted = false;
    public void SetScriptPosition()
    {
        if (!isSetted)
        {
            if (GetComponent<LockInstructionPosition>() != null)
            {
                return;
            }
            gameObject.AddComponent<LockInstructionPosition>();
            ChangeCollidersChildren(false);
        }
    }

    public void ChangeCollidersChildren(bool activate = true)
    {
        Transform childrenParent = gameObject.transform.GetChild(1);
        if (childrenParent.childCount > 0)
        {
            BoxCollider[] colliders = childrenParent.gameObject.GetComponentsInChildren<BoxCollider>();
            foreach (BoxCollider collider in colliders)
            {
                collider.enabled = activate;
            }
        }
    }

    public void DeleteScriptPosition()
    {
        if (isSetted) {
            if (GetComponent<LockInstructionPosition>() != null)
                Destroy(gameObject.GetComponent<LockInstructionPosition>());
            isSetted = false;
            ChangeCollidersChildren();
        }
    }
    // XRGrabInteractable (XRI 2.6) reaplica cada frame el localScale que guardó al agarrar.
    // Si el bloque cambia de padre mientras está agarrado, ese valor queda relativo al padre
    // viejo y el bloque se achica. Se actualiza con la escala local nueva.
    public static void SyncGrabScale(Transform block)
    {
        XRGrabInteractable grab = block.GetComponent<XRGrabInteractable>();
        if (grab != null) grab.SetTargetLocalScale(block.localScale);
    }

    public float ChildrenPosition(int index) { return index == 0 ? -0.62f : -0.62f * (index + 1); }
    public void PositioningInstruction()
    {
        int position = GetComponent<Instruction>().position;
        if (position != -1 && this.gameObject.layer != 6)
        {
            GameObject parent = GetComponent<Instruction>().parent;
            transform.position = parent.transform.position;
            transform.rotation = parent.transform.rotation;
            //transform.localScale = new Vector3(1f,1f,1f);
            float pos = ChildrenPosition(position);
            transform.SetParent(parent.transform.GetChild(1));
            transform.localPosition = transform.localPosition + new Vector3(0f, pos,0f);
            SyncGrabScale(transform);
        }
    }
}
