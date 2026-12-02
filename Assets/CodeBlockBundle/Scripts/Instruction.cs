using Intructions;
using UnityEngine;
using UnityEngine.InputSystem;

public class Instruction : MonoBehaviour
{
    public int position = -1;
    public GameObject parent;
    [SerializeField] private InputActionReference ActivateInstructions;
    [SerializeField] private InputActionReference EliminateInstruction;
    public static GameObject gameobjectGrabbed;

    private void Start()
    {
        ActivateInstructions.action.performed += ReactivateColliders;
        EliminateInstruction.action.performed += DeleteInstruction;
    }

    public void SetCurrentGOGrabbed(GameObject go) { gameobjectGrabbed = go; }
    public void DeleteCurrentGOGrabbed() { gameobjectGrabbed = null; }


    public void ReactivateColliders(InputAction.CallbackContext obj)
    {
        print("Entro en la accion");
        GetComponent<SetLockPosition>().ChangeCollidersChildren();
        try
        {
            LockInstructionPosition script = GetComponent<LockInstructionPosition>();
            script.finish = true;
        }
        catch
        {
            print("This object no have LockPosition Script");
        }
        foreach (LockInstructionPosition s in transform.GetChild(1).gameObject.GetComponentsInChildren<LockInstructionPosition>()) { 
            Destroy(s);
        }
    }

    public void RepositionateInstructions()
    {

    }

    public void DeleteInstruction(InputAction.CallbackContext obj)
    {
        try
        {
            if (gameobjectGrabbed == null) return;
            GameObject parent = gameobjectGrabbed.GetComponent<Instruction>().parent;
            int posDeleted = gameobjectGrabbed.GetComponent<Instruction>().position;
            Destroy(gameobjectGrabbed);
            if (parent == null) return;
            Transform childs = parent.transform.GetChild(1);
            Instruction[] positions = childs.GetComponentsInChildren<Instruction>();
            foreach(Instruction block in positions)
            {
                if (block.position > posDeleted)
                {
                    block.position--;
                    block.GetComponent<SetLockPosition>().PositioningInstruction();
                }
            }
        }
        catch
        {
            print("Not parent child found");
        }
    }

    public void SetPosition(int pos)
    {
        position = pos;
    }

    public void SetParent(GameObject newParent)
    {
        parent = newParent;
    }
}
