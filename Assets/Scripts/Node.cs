using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour
{
    //Aristas del nodo
    [SerializeField] private Transform North;
    [SerializeField] private Transform West;
    [SerializeField] private Transform South;
    [SerializeField] private Transform East;
    private Transform[] nodeEdges = new Transform[4];

    private void Awake()
    {
        /*
        Posicion de los nodos

                            0           
                            |
                      1 -- nodo -- 3
                            |
                            2

                            N
                            |
                      O -- nodo -- E
                            |
                            S
         */

        nodeEdges[0] = North;
        nodeEdges[1] = West;
        nodeEdges[2] = South;
        nodeEdges[3] = East;
    }
    public Transform GetNextPoint(int orientation)
    {
        return nodeEdges[orientation];
    }
}
