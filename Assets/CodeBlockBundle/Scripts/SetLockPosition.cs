using Intructions;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SetLockPosition : MonoBehaviour
{
    // Ya no se usa: antes condicionaba DeleteScriptPosition, pero nunca se ponía en
    // true y los colliders de los bloques encastrados no se volvían a activar.
    public static bool isSetted = false;

    // Al agarrar el bloque (First Select Entered).
    public void SetScriptPosition()
    {
        // Un bloque encastrado se puede volver a agarrar para moverlo a otro lado:
        // sale de su secuencia y queda suelto (los de abajo suben). El principal se
        // sigue llevando el programa entero.
        if (BlockLayout.Detach(gameObject))
        {
            // XRI devuelve el bloque al padre que tenía al soltarlo; ya no corresponde.
            XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
            if (grab != null) grab.retainTransformParent = false;
        }

        if (GetComponent<LockInstructionPosition>() != null) return;
        gameObject.AddComponent<LockInstructionPosition>();
        ChangeCollidersChildren(false); // mientras se arrastra, solo encastra el bloque agarrado
    }

    public void ChangeCollidersChildren(bool activate = true)
    {
        // Cadena y, si es un Repetir, también el contenido de la C.
        foreach (Transform sequence in BlockLayout.GetAllSequences(gameObject))
            foreach (BoxCollider collider in sequence.GetComponentsInChildren<BoxCollider>(true))
                collider.enabled = activate;
    }

    // Al soltar el bloque (Last Select Exited) y al dejar de apuntarlo (Hover Exited).
    public void DeleteScriptPosition()
    {
        // Hover Exited también llega mientras se sigue sosteniendo: ahí no se toca nada.
        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return;

        LockInstructionPosition script = GetComponent<LockInstructionPosition>();
        if (script != null) Destroy(script);
        // Los bloques de abajo vuelven a poder agarrarse (y dejan de verse deshabilitados).
        ChangeCollidersChildren();
    }

    // XRGrabInteractable (XRI 2.6) reaplica cada frame el localScale que guardó al agarrar.
    // Si el bloque cambia de padre mientras está agarrado, ese valor queda relativo al padre
    // viejo y el bloque se achica. Se actualiza con la escala local nueva.
    public static void SyncGrabScale(Transform block)
    {
        XRGrabInteractable grab = block.GetComponent<XRGrabInteractable>();
        if (grab != null) grab.SetTargetLocalScale(block.localScale);
    }

    // Al soltar un bloque que ya estaba encastrado, vuelve a su lugar en la cadena.
    public void PositioningInstruction()
    {
        Instruction instruction = GetComponent<Instruction>();
        if (instruction == null || instruction.position == -1 || instruction.parent == null) return;
        if (gameObject.layer == BlockLayout.RootLayer) return;

        BlockLayout.Place(gameObject, BlockLayout.SequenceOf(gameObject), instruction.position);
    }
}
