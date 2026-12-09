using System.Collections.Generic;
using UnityEngine;

public class BuildTutorialPath : MonoBehaviour
{
    public GameObject player;
    public Transform resetNode;

    private Transform GetInstructionParents(GameObject go) => go.transform.GetChild(1);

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

        var actions = new List<PathTutorialMovement.TutorialActionsAvailables>();
        AddAction(actions, mainObject);

        if (mainObject.transform.childCount > 1)
        {
            Transform children = GetInstructionParents(mainObject);
            for (int index = 0; index < children.childCount; index++)
                AddAction(actions, children.GetChild(index).gameObject);
        }

        PathTutorialMovement.TutorialActions = actions.ToArray();
    }

    private static void AddAction(List<PathTutorialMovement.TutorialActionsAvailables> actions, GameObject block)
    {
        if (InstructionNames.TryParse(block.name, out PathTutorialMovement.TutorialActionsAvailables action))
            actions.Add(action);
        else
            Debug.LogWarning($"[BuildTutorialPath] Bloque '{block.name}' no corresponde a ninguna instrucción; se ignora.");
    }

    public void ResetPlayer()
    {
        player.transform.position = resetNode.position;
    }

    public void ResetGlobalActionsMovements()
    {
        if (PathTutorialMovement.TutorialActions == null) return;
        for (int i = 0; i < PathTutorialMovement.TutorialActions.Length; i++)
            PathTutorialMovement.TutorialActions[i] = PathTutorialMovement.TutorialActionsAvailables.Stop;
    }
}
