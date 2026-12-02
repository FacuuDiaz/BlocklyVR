using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutputConsole : MonoBehaviour
{
    private void Start()
    {
        print("---------------------AWAKE-------------------------------");
        /*print(ObjectPersist.ActionsPath);
        print("Index: "+ ObjectPersist.IndexActionsPath);
        print(ObjectPersist.ActionsPath.Length);
        for (int i = 0; i < ObjectPersist.ActionsPath.Length && i < 10; i++)
        {
            print(ObjectPersist.ActionsPath[i]);
        }*/
        print(PathMovement.Actions);
        // print("Index: "+ ObjectPersist.IndexActionsPath);
        print(PathMovement.Actions.Length);
        for (int i = 0; i < PathMovement.Actions.Length && i < 10; i++)
        {
            print(PathMovement.Actions[i]);
        }
        print("---------------------------------------------------------");
    }


}
