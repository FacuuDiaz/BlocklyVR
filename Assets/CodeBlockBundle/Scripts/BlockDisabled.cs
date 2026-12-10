using UnityEngine;

public class BlockDisabled : MonoBehaviour
{
    [SerializeField] private Material move;
    [SerializeField] private Material disableMove;
    [SerializeField] private Material turnLeft;
    [SerializeField] private Material disableTurnLeft;
    [SerializeField] private Material turnRight;
    [SerializeField] private Material disableTurnRight;
    [SerializeField] private Material repeat;
    [SerializeField] private Material disableRepeat;

    private BoxCollider col;
    private Renderer[] renderers;

    private void Awake()
    {
        col = GetComponent<BoxCollider>();
        // Solo las mallas del propio bloque (Content): el Repetir tiene varias (encabezado,
        // barra lateral, pie) y los bloques encastrados debajo no deben cambiar de material.
        Transform content = transform.childCount > 0 ? transform.GetChild(0) : transform;
        renderers = content.GetComponentsInChildren<MeshRenderer>(true);
    }

    void Update()
    {
        if (col == null || renderers == null || renderers.Length == 0) return;
        Apply(renderers, MaterialFor(col.enabled));
    }

    /// <summary>
    /// Pone el material normal (habilitado) aunque el componente no se haya
    /// inicializado. Lo usa la copia del programa fijada en la vista.
    /// </summary>
    public void ApplyEnabledLook()
    {
        Transform content = transform.childCount > 0 ? transform.GetChild(0) : transform;
        Apply(content.GetComponentsInChildren<MeshRenderer>(true), MaterialFor(true));
    }

    private static void Apply(Renderer[] targets, Material target)
    {
        if (target == null) return;
        foreach (Renderer r in targets)
            if (r != null && r.sharedMaterial != target)
                r.sharedMaterial = target;
    }

    private Material MaterialFor(bool enabledBlock)
    {
        // Se normaliza el nombre: antes solo reconocía los nombres en español
        // (Avanzar/RotarDerecha/RotarIzquierda), pero las escenas los renombran
        // a Move/TurnLeft/TurnRight y el material de deshabilitado nunca se aplicaba.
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
            case InstructionNames.Repeat:
                target = enabledBlock ? repeat : disableRepeat;
                break;
        }

        return target;
    }
}
