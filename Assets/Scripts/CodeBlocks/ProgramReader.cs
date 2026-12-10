using System.Collections.Generic;
using BlocklyVR.Program;
using UnityEngine;

/// <summary>
/// Lee el programa armado con bloques en la escena y lo convierte en nodos que
/// ProgramCompiler puede traducir a acciones o a texto. Cada Repetir se lee con
/// los bloques de su cuerpo adentro (recursivo, para los anidados).
/// </summary>
public static class ProgramReader
{
    /// <summary>El bloque principal y, debajo, los bloques de su cadena en orden.</summary>
    public static List<ProgramNode> Read(GameObject root)
    {
        var nodes = new List<ProgramNode>();
        if (root == null) return nodes;

        nodes.Add(NodeFor(root));
        nodes.AddRange(ReadSequence(BlockLayout.GetSequence(root)));
        return nodes;
    }

    private static List<ProgramNode> ReadSequence(Transform sequence)
    {
        var nodes = new List<ProgramNode>();
        foreach (Transform block in BlockLayout.GetOrderedBlocks(sequence))
            nodes.Add(NodeFor(block.gameObject));
        return nodes;
    }

    private static ProgramNode NodeFor(GameObject block)
    {
        RepeatBlock repeat = block.GetComponent<RepeatBlock>();
        if (repeat != null)
            return ProgramNode.Loop(block.name, repeat.Count, ReadSequence(repeat.Body), block);

        return new ProgramNode(block.name, InstructionNames.Normalize(block.name), block);
    }
}
