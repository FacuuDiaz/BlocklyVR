using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MergeInstructions : MonoBehaviour
{
    // Start is called before the first frame update
    public static GameObject CreateParentMerge(Vector3 initialPosition)
    {
        GameObject mergedObject = new GameObject("MergedObject");
        mergedObject.transform.position = new Vector3(0f,0f,0f);
        Rigidbody rb = mergedObject.AddComponent<Rigidbody>();
        // Establecer las restricciones del Rigidbody
        rb.constraints = RigidbodyConstraints.FreezePositionX |
                         RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezePositionZ |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezeRotationZ;
        rb.useGravity = false;
        XRGrabInteractable script = mergedObject.AddComponent<XRGrabInteractable>();
        BoxCollider box = mergedObject.AddComponent<BoxCollider>();
        script.colliders.Add(box);
        mergedObject.transform.position = initialPosition;
        return mergedObject;

    }


    public static GameObject CreateParent(Vector3 initialPos)
    {
        GameObject mergedObject = GameObject.Find("MergedObject");
        if (mergedObject) return mergedObject;
        if (initialPos == null) initialPos = new Vector3(0f,0f,0f);
        return CreateParentMerge(initialPos);
    }
}
