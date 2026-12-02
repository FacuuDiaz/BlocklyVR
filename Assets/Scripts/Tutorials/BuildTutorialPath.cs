using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildTutorialPath : MonoBehaviour
{
    public Dictionary<string, PathTutorialMovement.TutorialActionsAvailables> Asociations = new Dictionary<string, PathTutorialMovement.TutorialActionsAvailables>();
    public GameObject player;
    public Transform resetNode;
    private void Start()
    {
        Asociations.Add("Move", PathTutorialMovement.TutorialActionsAvailables.Move);
        Asociations.Add("TurnLeft", PathTutorialMovement.TutorialActionsAvailables.TurnLeft);
        Asociations.Add("TurnRight", PathTutorialMovement.TutorialActionsAvailables.TurnRight);
        Asociations.Add("Stop", PathTutorialMovement.TutorialActionsAvailables.Stop);
    }

    private Transform GetInstructionParents(GameObject go) => go.transform.GetChild(1);

    public void BuildPlayerPath()
    {
        GameObject MainObjects = GameObject.FindGameObjectWithTag("MainCodeblock");
        Transform myObject;
        GameObject AlternativeObject=null;
        print("Esta es la preparacion del camino");
        print(MainObjects);
        if (MainObjects == null)
        {
            AlternativeObject = GameObject.FindGameObjectWithTag("Codeblock");
            if (AlternativeObject == null) return;
            myObject = GetInstructionParents(AlternativeObject);
        }
        else
        {
            myObject = GetInstructionParents(MainObjects);
        }

        PathTutorialMovement.TutorialActions = new PathTutorialMovement.TutorialActionsAvailables[myObject.childCount + 1];
        if (MainObjects != null)
        {
            PathTutorialMovement.TutorialActions[0] = Asociations[MainObjects.name.Split("(")[0]];
        }
        else
        {
            PathTutorialMovement.TutorialActions[0] = Asociations[AlternativeObject.name.Split("(")[0]];
        }
        for (int index = 0; index < myObject.childCount; index++)
        {
            GameObject instruction = myObject.GetChild(index).gameObject;
            print("instruction: " + instruction);
            print("asociation: " + Asociations[instruction.name.Split("(")[0]]);
            PathTutorialMovement.TutorialActions[index + 1] = Asociations[instruction.name.Split("(")[0]];
        }

        for (int i = 0; i < PathTutorialMovement.TutorialActions.Length; i++)
        {
            print("next action: "+ PathTutorialMovement.TutorialActions[i]);
        }

    }
    public void ResetPlayer()
    {
        player.transform.position = resetNode.position;
    }

    public void ResetGlobalActionsMovements()
    {
        try
        {
            for (int i = 0; i <= PathTutorialMovement.TutorialActions.Length; i++)
            {
                PathTutorialMovement.TutorialActions[i] = PathTutorialMovement.TutorialActionsAvailables.Stop;
            }
        }
        catch
        {
            print("Entro al Catch con i: ");
        }
    }
}
