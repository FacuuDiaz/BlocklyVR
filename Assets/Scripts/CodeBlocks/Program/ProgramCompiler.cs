using System;
using System.Collections.Generic;
using System.Text;

namespace BlocklyVR.Program
{
    /// <summary>Un bloque del programa, ya leído de la escena.</summary>
    public sealed class ProgramNode
    {
        private static readonly IReadOnlyList<ProgramNode> NoBody = new ProgramNode[0];

        /// <summary>Nombre del GameObject, por ejemplo "Move (1)(Clone)".</summary>
        public string Name { get; }

        /// <summary>Instrucción canónica (Move, TurnLeft, Repeat...), o null si el bloque no es una instrucción.</summary>
        public string Instruction { get; }

        /// <summary>Objeto de la escena que generó el nodo (puede ser null en pruebas).</summary>
        public object Source { get; }

        /// <summary>True si es un bloque Repetir.</summary>
        public bool IsLoop { get; }

        /// <summary>Cantidad de repeticiones (solo para Repetir).</summary>
        public int Count { get; }

        /// <summary>Bloques dentro del Repetir, en orden (vacío para los demás bloques).</summary>
        public IReadOnlyList<ProgramNode> Body { get; }

        public ProgramNode(string name, string instruction, object source = null)
        {
            Name = name ?? string.Empty;
            Instruction = instruction;
            Source = source;
            Body = NoBody;
        }

        private ProgramNode(string name, int count, IReadOnlyList<ProgramNode> body, object source)
        {
            Name = name ?? string.Empty;
            Instruction = "Repeat";
            Source = source;
            IsLoop = true;
            Count = Math.Max(0, count);
            Body = body ?? NoBody;
        }

        /// <summary>Crea un nodo Repetir.</summary>
        public static ProgramNode Loop(string name, int count, IReadOnlyList<ProgramNode> body, object source = null) =>
            new ProgramNode(name, count, body, source);

        /// <summary>Texto que se muestra en la vista de código.</summary>
        public string DisplayName => Instruction ?? Name.Split('(')[0].Trim();
    }

    /// <summary>Vuelta actual de un Repetir: Iteration va de 1 a Count.</summary>
    public readonly struct LoopIteration
    {
        public ProgramNode Loop { get; }
        public int Iteration { get; }
        public int Count => Loop.Count;

        public LoopIteration(ProgramNode loop, int iteration)
        {
            Loop = loop;
            Iteration = iteration;
        }
    }

    /// <summary>
    /// Paso de la ejecución: qué bloque generó la acción y en qué vuelta de cada
    /// Repetir que lo contiene está (del más externo al más interno).
    /// </summary>
    public sealed class ProgramStep
    {
        public ProgramNode Node { get; }
        public IReadOnlyList<LoopIteration> Loops { get; }

        public ProgramStep(ProgramNode node, IReadOnlyList<LoopIteration> loops)
        {
            Node = node;
            Loops = loops;
        }
    }

    /// <summary>
    /// Traducción única del programa de bloques, usada por BuildPath (niveles),
    /// BuildTutorialPath (tutoriales), CodeVisualizer (vista de código) y el
    /// panel de ejecución. Cada Repetir se expande N veces en la lista plana de
    /// acciones, así que PathMovement y PathTutorialMovement no necesitan saber de bucles.
    /// </summary>
    public static class ProgramCompiler
    {
        /// <summary>Máximo de acciones que puede generar un programa (evita programas gigantes).</summary>
        public const int MaxActions = 200;

        // Protección extra contra estructuras corruptas; el límite real de anidado
        // (BlockLayout.MaxNesting) se controla al encastrar.
        private const int MaxDepth = 16;

        // ------------------------------------------------------------ acciones

        /// <summary>
        /// Convierte los nodos en la lista plana de acciones. Devuelve false (con
        /// el motivo en error) si el programa pasa el límite de acciones.
        /// </summary>
        /// <param name="onUnknown">Se llama por cada bloque que no es una instrucción (se ignora).</param>
        public static bool TryCompile<TAction>(IEnumerable<ProgramNode> nodes, out List<TAction> actions, out string error,
            Action<ProgramNode> onUnknown = null, int maxActions = MaxActions)
            where TAction : struct, Enum
        {
            return TryCompile(nodes, out actions, out _, out error, onUnknown, maxActions);
        }

        /// <summary>
        /// Igual que TryCompile, y además devuelve la traza: steps[i] dice qué bloque
        /// generó actions[i] y en qué vuelta de cada Repetir está.
        /// </summary>
        public static bool TryCompile<TAction>(IEnumerable<ProgramNode> nodes, out List<TAction> actions, out List<ProgramStep> steps,
            out string error, Action<ProgramNode> onUnknown = null, int maxActions = MaxActions)
            where TAction : struct, Enum
        {
            actions = new List<TAction>();
            steps = new List<ProgramStep>();
            error = null;

            int total = CountActions(nodes);
            if (total > maxActions)
            {
                error = $"El programa genera {total} acciones y el máximo es {maxActions}. Bajá la cantidad de repeticiones.";
                return false;
            }

            Expand(nodes, actions, steps, new List<LoopIteration>(), onUnknown, 0);
            return true;
        }

        /// <summary>
        /// Igual que TryCompile, pero si el programa pasa el límite devuelve una
        /// lista vacía (el programa no se ejecuta).
        /// </summary>
        public static List<TAction> Compile<TAction>(IEnumerable<ProgramNode> nodes, Action<ProgramNode> onUnknown = null)
            where TAction : struct, Enum
        {
            TryCompile(nodes, out List<TAction> actions, out _, onUnknown);
            return actions;
        }

        private static void Expand<TAction>(IEnumerable<ProgramNode> nodes, List<TAction> actions, List<ProgramStep> steps,
            List<LoopIteration> loops, Action<ProgramNode> onUnknown, int depth)
            where TAction : struct, Enum
        {
            if (nodes == null || depth > MaxDepth) return;

            foreach (ProgramNode node in nodes)
            {
                if (node == null) continue;

                if (node.IsLoop)
                {
                    for (int i = 0; i < node.Count; i++)
                    {
                        loops.Add(new LoopIteration(node, i + 1));
                        Expand(node.Body, actions, steps, loops, i == 0 ? onUnknown : null, depth + 1); // avisa una sola vez
                        loops.RemoveAt(loops.Count - 1);
                    }
                }
                else if (node.Instruction != null && Enum.TryParse(node.Instruction, out TAction action))
                {
                    actions.Add(action);
                    steps.Add(new ProgramStep(node, loops.ToArray()));
                }
                else
                {
                    onUnknown?.Invoke(node);
                }
            }
        }

        /// <summary>
        /// Cantidad de acciones que genera el programa una vez expandidos los
        /// Repetir (cuenta todo bloque que no sea Repetir).
        /// </summary>
        public static int CountActions(IEnumerable<ProgramNode> nodes) => Count(nodes, 0);

        private static int Count(IEnumerable<ProgramNode> nodes, int depth)
        {
            if (nodes == null || depth > MaxDepth) return 0;
            long total = 0;
            foreach (ProgramNode node in nodes)
            {
                if (node == null) continue;
                total += node.IsLoop ? (long)node.Count * Count(node.Body, depth + 1) : 1;
                if (total > int.MaxValue) return int.MaxValue;
            }
            return (int)total;
        }

        // ------------------------------------------------------------ código

        /// <summary>Texto del programa para la vista de código, con los Repetir como for.</summary>
        public static string ToCode(IEnumerable<ProgramNode> nodes)
        {
            var code = new StringBuilder(string.Join("\n", ToCodeLines(nodes, out _)));

            int total = CountActions(nodes);
            if (total > MaxActions)
                code.Append($"\n// Demasiadas acciones ({total}, máximo {MaxActions}): no se va a ejecutar.");
            return code.ToString();
        }

        /// <summary>
        /// Líneas del código (sin saltos de línea) y, en lineOf, la línea de cada bloque:
        /// para un Repetir es la línea del for. Sirve para resaltar la instrucción en ejecución.
        /// </summary>
        public static List<string> ToCodeLines(IEnumerable<ProgramNode> nodes, out Dictionary<ProgramNode, int> lineOf)
        {
            var lines = new List<string> { "Program Main() {" };
            lineOf = new Dictionary<ProgramNode, int>();
            AppendCode(lines, lineOf, nodes, 1);
            lines.Add("}");
            return lines;
        }

        private static void AppendCode(List<string> lines, Dictionary<ProgramNode, int> lineOf, IEnumerable<ProgramNode> nodes, int depth)
        {
            if (nodes == null || depth > MaxDepth) return;
            string indent = new string('\t', depth);

            foreach (ProgramNode node in nodes)
            {
                if (node == null) continue;

                lineOf[node] = lines.Count;
                if (node.IsLoop)
                {
                    string v = LoopVariable(depth - 1);
                    lines.Add(indent + $"for (int {v} = 0; {v} < {node.Count}; {v}++) {{");
                    AppendCode(lines, lineOf, node.Body, depth + 1);
                    lines.Add(indent + "}");
                }
                else
                {
                    lines.Add(indent + node.DisplayName + "();");
                }
            }
        }

        // i, j, k para los primeros niveles; después i3, i4...
        private static string LoopVariable(int level) => level < 3 ? ((char)('i' + level)).ToString() : "i" + level;
    }
}
