using System.Collections.Generic;
using UnityEngine;

public class BuildPath : MonoBehaviour
{
    public static int currentFinalLevel = 0;
    public static GameObject InitialNode;
    public static GameObject FinalNode;
    public GameObject paths;
    public Dictionary<string, PathMovement.ActionsAvailables> Asociations = new Dictionary<string, PathMovement.ActionsAvailables>();

    private void Start()
    {
        Asociations.Add("Move", PathMovement.ActionsAvailables.Move);
        Asociations.Add("TurnLeft", PathMovement.ActionsAvailables.TurnLeft);
        Asociations.Add("TurnRight", PathMovement.ActionsAvailables.TurnRight);
        Asociations.Add("Stop", PathMovement.ActionsAvailables.Stop);
    }

    private Transform GetInstructionParents(GameObject go) => go.transform.GetChild(1);

    public void BuildPlayerPath()
    {
        GameObject MainObjects = GameObject.FindGameObjectWithTag("MainCodeblock");
        print("Esta es la preparacion del camino");
        print(MainObjects);
        if (MainObjects == null) return;
        Transform myObject = GetInstructionParents(MainObjects); 

        PathMovement.Actions = new PathMovement.ActionsAvailables[myObject.childCount+1];
        PathMovement.Actions[0] = Asociations[MainObjects.name.Split("(")[0]];
        for (int index=0; index < myObject.childCount; index++)
        {
            GameObject instruction = myObject.GetChild(index).gameObject;
            print("instruction: " + instruction);
            print("asociation: " + Asociations[instruction.name.Split("(")[0]]);
            PathMovement.Actions[index+1]= Asociations[instruction.name.Split("(")[0]];
        }
             
    }

    public void ResetPlayerPath(GameObject player)
    {
        Transform resetPos = paths.transform.GetChild(currentFinalLevel).transform.GetChild(0);
        player.transform.position = resetPos.position;
    }

    public void ResetMainCodeblock()
    {
        GameObject main = GameObject.FindGameObjectWithTag("MainCodeblock");
        Destroy(main);
        /*if (main.transform.childCount > 0)
        {
            for (int i = main.transform.childCount; i - 1 >= 0; i--)
            {
                Destroy(main.transform.GetChild(i - 1).gameObject);
            }
        }*/
        ResetGlobalActionsMovements();
    }

    public void ResetGlobalActionsMovements()
    {
        try
        {
            for (int i = 0; i <= PathMovement.Actions.Length; i++)
            {
                PathMovement.Actions[i] = PathMovement.ActionsAvailables.Stop;
                print("Try con i: " + i);
            }
        }
        catch {
            print("Entro al Catch con i: ");
        }
    }

    private Transform GetPathChildTransform(int currentLevel, bool last = false)
    {
        Transform path = paths.transform.GetChild(currentLevel);
        if (last)
            return path.GetChild(path.childCount-1);
        return path.GetChild(0);
    }

    public void ResetCodingDesk(GameObject desk)
    { /*
       Puntos de posicionamiento de la desk en el level final
       */
        Vector3 [] positionsDesk = new Vector3[4];

        positionsDesk[0] = new Vector3(-10f,-8.58f,-20f);
        positionsDesk[1] = new Vector3(-111f, -3.75f, -32.14f); // new Vector3(-111f,-8.58f,-20);
        positionsDesk[2] = new Vector3(-233f, -3.75f, -41f); // new Vector3(-222f, -8.58f, -41); //Vector3(-233.220001,-3.75200009,-41.8899994)
        positionsDesk[3] = new Vector3(-233f, -3.75f, 112f);// Vector3(-222f, -8.58f, 114); // Vector3(-233.955582,-3.75500011,112.490402)


        //Transform resetPos = GetPathChildTransform(currentFinalLevel); // paths.transform.GetChild(currentFinalLevel).transform.GetChild(0);
        try
        {
            if (currentFinalLevel == 2 || currentFinalLevel == 3) {
                desk.transform.eulerAngles = new Vector3(0, 90, 0);
            }
            desk.transform.position = positionsDesk[currentFinalLevel];
        }
        catch
        {
            desk.transform.position = positionsDesk[0];
        }

        InitialNode = GetPathChildTransform(currentFinalLevel).gameObject;
        FinalNode = GetPathChildTransform(currentFinalLevel,true).gameObject;
    }

    public static void AddCountLevel()
    {
        currentFinalLevel++;
    }
    public static void ResetCountLevel()
    {
        currentFinalLevel=0;

    }
}
