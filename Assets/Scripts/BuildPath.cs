using System.Collections.Generic;
using UnityEngine;

public class BuildPath : MonoBehaviour
{
    public static int currentFinalLevel = 0;
    public static GameObject InitialNode;
    public static GameObject FinalNode;
    public GameObject paths;

    // Posiciones de la mesa de programación en cada nivel final
    private static readonly Vector3[] PositionsDesk =
    {
        new Vector3(-10f, -8.58f, -20f),
        new Vector3(-111f, -3.75f, -32.14f),
        new Vector3(-233f, -3.75f, -41f),
        new Vector3(-233f, -3.75f, 112f),
    };

    private Transform GetInstructionParents(GameObject go) => go.transform.GetChild(1);

    // Hay un camino por nivel; con currentFinalLevel == 4 (pantalla de felicitaciones) no hay camino.
    private bool HasPathForCurrentLevel =>
        paths != null && currentFinalLevel >= 0 && currentFinalLevel < paths.transform.childCount;

    public void BuildPlayerPath()
    {
        GameObject mainObject = GameObject.FindGameObjectWithTag("MainCodeblock");
        if (mainObject == null)
        {
            Debug.LogWarning("[BuildPath] No hay bloque principal (tag MainCodeblock) para construir el camino.");
            return;
        }

        var actions = new List<PathMovement.ActionsAvailables>();
        AddAction(actions, mainObject);

        if (mainObject.transform.childCount > 1)
        {
            Transform children = GetInstructionParents(mainObject);
            for (int index = 0; index < children.childCount; index++)
                AddAction(actions, children.GetChild(index).gameObject);
        }

        PathMovement.Actions = actions.ToArray();
    }

    private static void AddAction(List<PathMovement.ActionsAvailables> actions, GameObject block)
    {
        if (InstructionNames.TryParse(block.name, out PathMovement.ActionsAvailables action))
            actions.Add(action);
        else
            Debug.LogWarning($"[BuildPath] Bloque '{block.name}' no corresponde a ninguna instrucción; se ignora.");
    }

    public void ResetPlayerPath(GameObject player)
    {
        if (!HasPathForCurrentLevel) return;
        Transform resetPos = paths.transform.GetChild(currentFinalLevel).GetChild(0);
        player.transform.position = resetPos.position;
    }

    public void ResetMainCodeblock()
    {
        GameObject main = GameObject.FindGameObjectWithTag("MainCodeblock");
        if (main != null) Destroy(main);
        ResetGlobalActionsMovements();
    }

    public void ResetGlobalActionsMovements()
    {
        if (PathMovement.Actions == null) return;
        for (int i = 0; i < PathMovement.Actions.Length; i++)
            PathMovement.Actions[i] = PathMovement.ActionsAvailables.Stop;
    }

    private Transform GetPathChildTransform(int currentLevel, bool last = false)
    {
        Transform path = paths.transform.GetChild(currentLevel);
        if (last)
            return path.GetChild(path.childCount - 1);
        return path.GetChild(0);
    }

    public void ResetCodingDesk(GameObject desk)
    {
        if (currentFinalLevel >= 0 && currentFinalLevel < PositionsDesk.Length)
        {
            if (currentFinalLevel == 2 || currentFinalLevel == 3)
                desk.transform.eulerAngles = new Vector3(0, 90, 0);
            desk.transform.position = PositionsDesk[currentFinalLevel];
        }

        if (!HasPathForCurrentLevel) return;
        InitialNode = GetPathChildTransform(currentFinalLevel).gameObject;
        FinalNode = GetPathChildTransform(currentFinalLevel, true).gameObject;
    }

    public static void AddCountLevel()
    {
        currentFinalLevel++;
    }

    public static void ResetCountLevel()
    {
        currentFinalLevel = 0;
    }
}
