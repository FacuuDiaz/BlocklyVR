using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ubicación de los bloques encastrados.
///
/// Los bloques se encastran en "secuencias":
/// - Children (GetChild(1)) de un bloque principal: la cadena que va debajo de él.
/// - Body de un Repetir: los bloques que están adentro de la C.
///
/// Cada bloque de una secuencia guarda en Instruction.position su orden, en
/// Instruction.parent el bloque dueño de la secuencia y en Instruction.sequence
/// la secuencia en sí.
///
/// Los bloques se ubican uno debajo del otro según la altura de cada uno
/// (HeightOf). Un Repetir mide más según lo que tenga adentro; cuando cambia,
/// se reacomoda todo lo que está debajo y los Repetir que lo contienen.
/// </summary>
public static class BlockLayout
{
    /// <summary>Altura de un bloque simple.</summary>
    public const float UnitHeight = 0.62f;

    /// <summary>Cantidad máxima de Repetir uno dentro de otro.</summary>
    public const int MaxNesting = 3;

    public const int RootLayer = 6;        // bloque principal de una cadena
    public const int InstructionLayer = 7; // bloque suelto o encastrado

    private const int SequenceChildIndex = 1;

    // ---------------------------------------------------------------- secuencias

    /// <returns>La cadena (Children) del bloque, o null si no tiene.</returns>
    public static Transform GetSequence(GameObject block)
    {
        if (block == null) return null;
        Transform t = block.transform;
        return t.childCount > SequenceChildIndex ? t.GetChild(SequenceChildIndex) : null;
    }

    /// <returns>El cuerpo (boca de la C) si el bloque es un Repetir, o null.</returns>
    public static Transform GetBody(GameObject block)
    {
        if (block == null) return null;
        RepeatBlock repeat = block.GetComponent<RepeatBlock>();
        return repeat != null ? repeat.Body : null;
    }

    /// <summary>Todas las secuencias propias del bloque: su cadena y, si es un Repetir, su cuerpo.</summary>
    public static IEnumerable<Transform> GetAllSequences(GameObject block)
    {
        Transform chain = GetSequence(block);
        if (chain != null) yield return chain;
        Transform body = GetBody(block);
        if (body != null) yield return body;
    }

    /// <summary>True si la secuencia es el cuerpo de un Repetir.</summary>
    public static bool IsBody(Transform sequence)
    {
        if (sequence == null || sequence.parent == null) return false;
        RepeatBlock repeat = sequence.parent.GetComponent<RepeatBlock>();
        return repeat != null && repeat.Body == sequence;
    }

    /// <summary>Secuencia donde está encastrado el bloque, o null si está suelto o es principal.</summary>
    public static Transform SequenceOf(GameObject block)
    {
        if (block == null) return null;
        Instruction instruction = block.GetComponent<Instruction>();
        if (instruction == null || instruction.position < 0 || instruction.parent == null) return null;

        if (instruction.sequence != null) return instruction.sequence;

        // Bloques que vienen armados en la escena: no tienen la secuencia guardada.
        Transform parent = block.transform.parent;
        foreach (Transform sequence in GetAllSequences(instruction.parent))
            if (sequence == parent) return sequence;
        return GetSequence(instruction.parent);
    }

    // ---------------------------------------------------------------- alturas

    /// <summary>Espacio vertical que ocupa un bloque dentro de una secuencia.</summary>
    public static float HeightOf(Transform block)
    {
        if (block == null) return UnitHeight;
        RepeatBlock repeat = block.GetComponent<RepeatBlock>();
        return repeat != null ? repeat.TotalHeight : UnitHeight;
    }

    /// <summary>Bloques de una secuencia ordenados por Instruction.position.</summary>
    public static List<Transform> GetOrderedBlocks(Transform sequence)
    {
        var blocks = new List<Transform>();
        if (sequence == null) return blocks;

        for (int i = 0; i < sequence.childCount; i++)
            blocks.Add(sequence.GetChild(i));

        blocks.Sort((a, b) =>
        {
            int byPosition = PositionOf(a).CompareTo(PositionOf(b));
            return byPosition != 0 ? byPosition : a.GetSiblingIndex().CompareTo(b.GetSiblingIndex());
        });
        return blocks;
    }

    private static int PositionOf(Transform block)
    {
        Instruction instruction = block.GetComponent<Instruction>();
        return instruction != null && instruction.position >= 0 ? instruction.position : int.MaxValue;
    }

    /// <summary>
    /// Vuelve a ubicar todos los bloques de una secuencia, uno debajo del otro, y
    /// ordena la jerarquía para que coincida con Instruction.position. Si la
    /// secuencia es el cuerpo de un Repetir, ajusta la C y reacomoda hacia arriba.
    /// </summary>
    public static void Relayout(Transform sequence)
    {
        if (sequence == null) return;

        // En una cadena, el primer bloque va debajo del bloque dueño completo (un
        // Repetir ocupa más). En el cuerpo, va justo debajo del encabezado del Repetir.
        float y = IsBody(sequence) ? -UnitHeight : -HeightOf(sequence.parent);

        List<Transform> blocks = GetOrderedBlocks(sequence);
        for (int i = 0; i < blocks.Count; i++)
        {
            Transform block = blocks[i];
            block.SetSiblingIndex(i);
            block.localPosition = new Vector3(0f, y, 0f);
            block.localRotation = Quaternion.identity;
            y -= HeightOf(block);
        }

        if (IsBody(sequence))
            OnRepeatResized(sequence.parent.gameObject);
    }

    /// <summary>
    /// El cuerpo de un Repetir cambió de alto: se estira la C, se corre la cadena
    /// que cuelga de él (si es principal) y se reacomoda la secuencia que lo contiene.
    /// </summary>
    private static void OnRepeatResized(GameObject repeatObject)
    {
        RepeatBlock repeat = repeatObject.GetComponent<RepeatBlock>();
        if (repeat != null) repeat.RefreshShape();

        Relayout(GetSequence(repeatObject));                // cadena debajo de un Repetir principal
        Relayout(SequenceOf(repeatObject));                 // sigue hacia arriba si está anidado
    }

    // ---------------------------------------------------------------- anidado

    /// <summary>Cuántos Repetir contienen a la secuencia (1 para el cuerpo de un Repetir de primer nivel).</summary>
    public static int NestingOf(Transform sequence)
    {
        int depth = 0;
        for (Transform t = sequence; t != null; t = t.parent)
            if (IsBody(t)) depth++;
        return depth;
    }

    /// <summary>Cuántos Repetir anidados tiene la cadena (el bloque y los que cuelgan de él).</summary>
    public static int NestingInside(GameObject chainRoot)
    {
        int depth = RepeatDepth(chainRoot);
        foreach (Transform block in GetOrderedBlocks(GetSequence(chainRoot)))
            depth = Mathf.Max(depth, RepeatDepth(block.gameObject));
        return depth;
    }

    private static int RepeatDepth(GameObject block)
    {
        Transform body = GetBody(block);
        if (body == null) return 0;
        int inner = 0;
        foreach (Transform child in GetOrderedBlocks(body))
            inner = Mathf.Max(inner, RepeatDepth(child.gameObject));
        return 1 + inner;
    }

    /// <summary>True si la cadena se puede encastrar en la secuencia sin pasar el límite de anidado.</summary>
    public static bool CanNest(Transform sequence, GameObject chainRoot) =>
        NestingOf(sequence) + NestingInside(chainRoot) <= MaxNesting;

    // ---------------------------------------------------------------- encastre

    /// <summary>Bloque principal de la cadena a la que pertenece el bloque (él mismo si está suelto).</summary>
    public static GameObject ChainRoot(GameObject block)
    {
        GameObject current = block;
        for (int guard = 0; current != null && guard < 64; guard++)
        {
            Instruction instruction = current.GetComponent<Instruction>();
            if (instruction == null || instruction.position < 0 || instruction.parent == null)
                return current;
            current = instruction.parent;
        }
        return current;
    }

    /// <summary>Encastra el bloque en la secuencia, en la posición indicada.</summary>
    public static void Place(GameObject block, Transform sequence, int position)
    {
        if (block == null || sequence == null) return;

        Instruction instruction = block.GetComponent<Instruction>();
        if (instruction != null)
        {
            instruction.SetPosition(position);
            instruction.SetParent(sequence.parent.gameObject);
            instruction.sequence = sequence;
        }

        if (block.transform.parent != sequence)
            block.transform.SetParent(sequence, true);

        Relayout(sequence);
        SetLockPosition.SyncGrabScale(block.transform); // evita que el bloque agarrado se achique
    }

    /// <summary>
    /// Saca un bloque encastrado de su secuencia (con su contenido, si es un
    /// Repetir) y lo deja suelto. Los bloques que estaban debajo suben a ocupar
    /// el lugar. No hace nada con el bloque principal ni con bloques sueltos.
    /// </summary>
    /// <returns>true si el bloque estaba encastrado y se sacó.</returns>
    public static bool Detach(GameObject block)
    {
        if (block == null || block.layer == RootLayer) return false;
        Instruction instruction = block.GetComponent<Instruction>();
        if (instruction == null || instruction.position < 0 || instruction.parent == null) return false;

        Transform sequence = SequenceOf(block);
        int removed = instruction.position;

        instruction.SetPosition(-1);
        instruction.SetParent(null);
        instruction.sequence = null;
        block.layer = InstructionLayer;
        block.tag = "Untagged";
        if (block.transform.parent != null) block.transform.SetParent(null, true);

        if (sequence == null) return true;
        foreach (Transform other in GetOrderedBlocks(sequence))
        {
            Instruction otherInstruction = other.GetComponent<Instruction>();
            if (otherInstruction != null && otherInstruction.position > removed)
                otherInstruction.position--;
        }
        Relayout(sequence);
        return true;
    }

    /// <summary>Encastra el bloque al final de la secuencia.</summary>
    public static void Append(GameObject block, Transform sequence)
    {
        if (block == null || sequence == null) return;
        int count = sequence.childCount - (block.transform.parent == sequence ? 1 : 0);
        Place(block, sequence, count);
    }

    /// <summary>
    /// Agrega una cadena entera al final de la secuencia: primero su bloque
    /// principal y después los bloques que tenía debajo, en orden. Los Repetir
    /// se llevan su contenido. El bloque principal pasa a ser un bloque común.
    /// </summary>
    public static void MergeChain(Transform into, GameObject chainRoot)
    {
        if (into == null || chainRoot == null || into.IsChildOf(chainRoot.transform)) return;

        // Se copia la lista antes de mover: reubicar un bloque lo saca de la secuencia.
        List<Transform> tail = GetOrderedBlocks(GetSequence(chainRoot));

        Append(chainRoot, into);
        foreach (Transform block in tail)
            Append(block.gameObject, into);

        chainRoot.layer = InstructionLayer;
        chainRoot.tag = "Untagged";
    }
}
