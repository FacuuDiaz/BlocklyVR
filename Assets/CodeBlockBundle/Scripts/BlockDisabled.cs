using UnityEngine;

public class BlockDisabled : MonoBehaviour
{
    [SerializeField] private Material move;
    [SerializeField] private Material disableMove;
    [SerializeField] private Material turnLeft;
    [SerializeField] private Material disableTurnLeft;
    [SerializeField] private Material turnRight;
    [SerializeField] private Material disableTurnRight;

    private BoxCollider col;
    private Renderer render;

    private void Awake()
    {
        col = GetComponent<BoxCollider>();
        render = GetComponentInChildren<Renderer>();
    }

    void Update()
    {
        if (col == null || render == null) return;

        // Se normaliza el nombre: antes solo reconocía los nombres en español
        // (Avanzar/RotarDerecha/RotarIzquierda), pero las escenas los renombran
        // a Move/TurnLeft/TurnRight y el material de deshabilitado nunca se aplicaba.
        bool enabledBlock = col.enabled;
        Material target = null;
        switch (InstructionNames.Normalize(gameObject.name))
        {
            case InstructionNames.Move:
                target = enabledBlock ? move : disableMove;
                break;
            case InstructionNames.TurnRight:
                target = enabledBlock ? turnRight : disableTurnRight;
                break;
            case InstructionNames.TurnLeft:
                target = enabledBlock ? turnLeft : disableTurnLeft;
                break;
        }

        if (target != null && render.sharedMaterial != target)
            render.sharedMaterial = target;
    }
}
