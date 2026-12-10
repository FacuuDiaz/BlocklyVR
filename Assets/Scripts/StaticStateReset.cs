using Intructions;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Las variables static sobreviven a SceneManager.LoadScene. Sin este reseteo,
/// al volver a una escena el jugador arrancaba en el estado/nivel en que había
/// quedado (por ejemplo PathMovement.state == STOPPED o currentFinalLevel == 4).
/// Se registra solo al iniciar la app; no hace falta agregarlo a ninguna escena.
/// </summary>
public static class StaticStateReset
{
    private const string MenuSceneName = "Main";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ResetAll(resetLevelProgress: true);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        // El progreso de niveles solo se reinicia al volver al menú principal.
        ResetAll(resetLevelProgress: scene.name == MenuSceneName);
    }

    private static void ResetAll(bool resetLevelProgress)
    {
        // Ejecución del programa (TownScene)
        PathMovement.state = PathMovement.State.IDLE;
        PathMovement.Actions = new PathMovement.ActionsAvailables[25];
        PathMovement.ExecutingIndex = -1;
        PlayerMovement.state = PlayerMovement.State.STOP_MOVEMENT;
        PlayerMovement.targetPoint = null;
        PlayerMovement.moving = false;
        PlayerRotation.state = PlayerRotation.State.IDLE;
        BuildPath.InitialNode = null;
        BuildPath.FinalNode = null;
        if (resetLevelProgress) BuildPath.ResetCountLevel();

        // Tutoriales
        PathTutorialMovement.state = PathTutorialMovement.State.IDLE;
        PathTutorialMovement.TutorialActions = new PathTutorialMovement.TutorialActionsAvailables[5];
        PathTutorialMovement.ExecutingIndex = -1;

        // Panel de ejecución
        ProgramRun.Clear();

        // Bloques de código (CodeBlockBundle)
        Instruction.gameobjectGrabbed = null;
        LockInstructionPosition.GOTrigger = false;
        LockInstructionPosition.currentInstruction = null;
        SetLockPosition.isSetted = false;
    }
}
