using System.Collections.Generic;
using BlocklyVR.Program;
using UnityEngine;

public class BuildTutorialPath : MonoBehaviour
{
    public GameObject player;
    public Transform resetNode;

    public void BuildPlayerPath()
    {
        GameObject mainObject = GameObject.FindGameObjectWithTag("MainCodeblock");
        if (mainObject == null)
            mainObject = GameObject.FindGameObjectWithTag("Codeblock");
        if (mainObject == null)
        {
            Debug.LogWarning("[BuildTutorialPath] No hay bloque principal para construir el camino.");
            return;
        }

        List<ProgramNode> program = ProgramReader.Read(mainObject);
        bool ok = ProgramCompiler.TryCompile(program,
            out List<PathTutorialMovement.TutorialActionsAvailables> actions, out List<ProgramStep> steps, out string error,
            node => Debug.LogWarning($"[BuildTutorialPath] Bloque '{node.Name}' no corresponde a ninguna instrucción; se ignora."));
        if (!ok) Debug.LogWarning($"[BuildTutorialPath] {error}");
        PathTutorialMovement.TutorialActions = actions.ToArray(); // vacía si hubo error: el programa no se ejecuta
        if (ok) ProgramRun.Begin(ProgramRun.Runner.Tutorial, program, steps); else ProgramRun.Clear();
    }

    // Pose del jugador al cargar la escena. Antes Reset lo llevaba a resetNode y
    // solo cambiaba la posición: después de un desafío con giros quedaba en otro
    // lugar y mirando para otro lado.
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool hasStartPose;

    private void Awake()
    {
        if (player == null) return;
        startPosition = player.transform.position;
        startRotation = player.transform.rotation;
        hasStartPose = true;
    }

    /// <summary>Vuelve a poner al jugador donde y como estaba al arrancar la escena.</summary>
    public void ResetPlayer()
    {
        if (player == null) return;
        if (hasStartPose)
            player.transform.SetPositionAndRotation(startPosition, startRotation);
        else if (resetNode != null)
            player.transform.position = resetNode.position;
    }

    public void ResetGlobalActionsMovements()
    {
        if (PathTutorialMovement.TutorialActions == null) return;
        for (int i = 0; i < PathTutorialMovement.TutorialActions.Length; i++)
            PathTutorialMovement.TutorialActions[i] = PathTutorialMovement.TutorialActionsAvailables.Stop;
    }
}
