using Intructions;
using UnityEngine;
using UnityEngine.InputSystem;

public class Instruction : MonoBehaviour
{
    public int position = -1;
    public GameObject parent;
    // Secuencia donde está encastrado (Children de un bloque o Body de un Repetir). La completa BlockLayout.Place.
    [System.NonSerialized] public Transform sequence;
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
        foreach (Transform sequence in BlockLayout.GetAllSequences(gameObject))
            foreach (LockInstructionPosition s in sequence.GetComponentsInChildren<LockInstructionPosition>())
                Destroy(s);
    }

    public void RepositionateInstructions()
    {

    }

    public void DeleteInstruction(InputAction.CallbackContext obj)
    {
        // Todas las instancias reciben el evento; solo la instancia agarrada debe
        // procesarlo. Si no, con N bloques el borrado (y el corrimiento de
        // posiciones) se ejecutaba N veces.
        if (gameobjectGrabbed == null || gameobjectGrabbed != gameObject) return;

        Transform sequence = BlockLayout.SequenceOf(gameObject);
        int posDeleted = position;
        gameobjectGrabbed = null;

        // Destroy recién se aplica al final del frame: se saca el bloque de la
        // secuencia ahora para que no ocupe lugar al reacomodar los demás.
        transform.SetParent(null, true);
        Destroy(gameObject);

        if (sequence == null || posDeleted < 0) return;
        foreach (Transform block in BlockLayout.GetOrderedBlocks(sequence))
        {
            Instruction instruction = block.GetComponent<Instruction>();
            if (instruction != null && instruction.position > posDeleted)
                instruction.position--;
        }
        BlockLayout.Relayout(sequence);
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
