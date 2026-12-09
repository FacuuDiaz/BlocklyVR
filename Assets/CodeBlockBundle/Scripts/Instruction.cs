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

    // Suscribir en OnEnable y desuscribir en OnDisable evita callbacks sobre
    // objetos destruidos (MissingReferenceException) al borrar bloques o cambiar de escena.
    private void OnEnable()
    {
        if (ActivateInstructions != null) ActivateInstructions.action.performed += ReactivateColliders;
        if (EliminateInstruction != null) EliminateInstruction.action.performed += DeleteInstruction;
    }

    private void OnDisable()
    {
        if (ActivateInstructions != null) ActivateInstructions.action.performed -= ReactivateColliders;
        if (EliminateInstruction != null) EliminateInstruction.action.performed -= DeleteInstruction;
    }

    public void SetCurrentGOGrabbed(GameObject go) { gameobjectGrabbed = go; }
    public void DeleteCurrentGOGrabbed() { gameobjectGrabbed = null; }


    public void ReactivateColliders(InputAction.CallbackContext obj)
    {
        GetComponent<SetLockPosition>().ChangeCollidersChildren();
        LockInstructionPosition script = GetComponent<LockInstructionPosition>();
        if (script != null) script.finish = true;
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
            // Todas las instancias reciben el evento; solo la instancia agarrada debe
            // procesarlo. Si no, con N bloques el borrado (y el corrimiento de
            // posiciones) se ejecutaba N veces.
            if (gameobjectGrabbed == null || gameobjectGrabbed != gameObject) return;
            GameObject parent = gameobjectGrabbed.GetComponent<Instruction>().parent;
            int posDeleted = gameobjectGrabbed.GetComponent<Instruction>().position;
            Destroy(gameobjectGrabbed);
            gameobjectGrabbed = null;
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
            // El bloque no tiene padre o hijos: no hay nada que reordenar.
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
