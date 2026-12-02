using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockDisabled : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Material move;
    [SerializeField] private Material disableMove;
    [SerializeField] private Material turnLeft;
    [SerializeField] private Material disableTurnLeft;
    [SerializeField] private Material turnRight;
    [SerializeField] private Material disableTurnRight;

    // Update is called once per frame
    void Update()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        Renderer render = GetComponentInChildren<Renderer>();
        string name = this.gameObject.name.Split(" ")[0];
        if (!col.enabled){
            switch (name)
            {
                case "Avanzar":
                    render.material = disableMove;   
                    break;
                case "RotarDerecha":
                    render.material = disableTurnRight;
                    break;
                case "RotarIzquierda":
                    render.material = disableTurnLeft;
                    break;
            }
        }
        else
        {
            switch (name)
            {
                case "Avanzar":
                    render.material = move;
                    break;
                case "RotarDerecha":
                    render.material = turnRight;
                    break;
                case "RotarIzquierda":
                    render.material = turnLeft;
                    break;
            }
        }

    }
}
