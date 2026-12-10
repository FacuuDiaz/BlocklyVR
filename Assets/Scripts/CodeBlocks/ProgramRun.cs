using System.Collections.Generic;
using BlocklyVR.Program;

/// <summary>
/// Programa que se mandó a ejecutar (lo registran BuildTutorialPath y BuildPath al
/// apretar Ejecutar). PinnedProgramView lo usa para mostrar el programa fijo en
/// la vista y resaltar la instrucción en curso.
/// </summary>
public static class ProgramRun
{
    public enum Runner { Tutorial, Levels }
    public enum Status { NotStarted, Running, Finished }

    public sealed class Info
    {
        public int Id { get; internal set; }
        public Runner Runner { get; internal set; }
        public IReadOnlyList<ProgramStep> Steps { get; internal set; }
        /// <summary>Bloque principal del programa en la escena.</summary>
        public UnityEngine.GameObject Root { get; internal set; }
    }

    private static int nextId;

    public static Info Current { get; private set; }

    public static void Begin(Runner runner, List<ProgramNode> nodes, List<ProgramStep> steps)
    {
        // Se descarta un índice que pudo quedar de una ejecución anterior.
        if (runner == Runner.Tutorial) PathTutorialMovement.ExecutingIndex = -1;
        else PathMovement.ExecutingIndex = -1;

        Current = new Info
        {
            Id = ++nextId,
            Runner = runner,
            Steps = steps ?? new List<ProgramStep>(),
            Root = nodes != null && nodes.Count > 0 ? nodes[0].Source as UnityEngine.GameObject : null,
        };
    }

    public static void Clear() => Current = null;

    /// <summary>Índice de la acción en ejecución según quién ejecuta el programa (-1 si no arrancó).</summary>
    public static int ExecutingIndex =>
        Current == null ? -1
        : Current.Runner == Runner.Tutorial ? PathTutorialMovement.ExecutingIndex
        : PathMovement.ExecutingIndex;

    /// <summary>Estado de la ejecución del programa actual.</summary>
    public static Status CurrentStatus
    {
        get
        {
            if (Current == null) return Status.NotStarted;
            bool finished = Current.Runner == Runner.Tutorial
                ? PathTutorialMovement.state == PathTutorialMovement.State.FINISHED
                : PathMovement.state == PathMovement.State.FINISHED;
            if (finished) return Status.Finished;
            return ExecutingIndex >= 0 ? Status.Running : Status.NotStarted;
        }
    }
}
