using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ilumina un bloque tiñendo sus mallas (las de Content: en un Repetir incluye la
/// barra lateral y el pie, pero no los bloques encastrados adentro o debajo).
///
/// Usa MaterialPropertyBlock: no modifica los materiales compartidos y sigue
/// funcionando aunque BlockDisabled cambie el material del bloque.
/// </summary>
public static class BlockHighlight
{
    public static readonly Color SnapColor = new Color(0.55f, 1f, 1f, 1f);      // celeste: se va a encastrar acá
    public static readonly Color InvalidColor = new Color(1f, 0.15f, 0.15f, 1f); // rojo: no se puede encastrar
    public static readonly Color ExecutingColor = new Color(1f, 0.9f, 0.2f, 1f); // amarillo: instrucción en ejecución

    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly MaterialPropertyBlock Block = new MaterialPropertyBlock();
    private static readonly List<MeshRenderer> Renderers = new List<MeshRenderer>();

    /// <summary>
    /// Mezcla el color del bloque con "tint". amount entre 0 (sin cambio) y 1 (color pleno).
    /// Se puede llamar cada frame para animarlo.
    /// </summary>
    public static void Set(GameObject block, Color tint, float amount)
    {
        if (block == null) return;
        foreach (MeshRenderer renderer in RenderersOf(block))
        {
            Color baseColor = renderer.sharedMaterial != null && renderer.sharedMaterial.HasProperty(ColorId)
                ? renderer.sharedMaterial.color
                : Color.white;
            Color color = Color.Lerp(baseColor, tint, Mathf.Clamp01(amount));
            color.a = baseColor.a; // respeta la transparencia de los bloques desactivados

            renderer.GetPropertyBlock(Block);
            Block.SetColor(ColorId, color);
            renderer.SetPropertyBlock(Block);
        }
    }

    /// <summary>Vuelve el bloque a su color normal.</summary>
    public static void Clear(GameObject block)
    {
        if (block == null) return;
        foreach (MeshRenderer renderer in RenderersOf(block))
            renderer.SetPropertyBlock(null);
    }

    /// <summary>Intensidad que late entre min y max (para que el resaltado se note).</summary>
    public static float Pulse(float min, float max, float speed = 6f) =>
        Mathf.Lerp(min, max, 0.5f + 0.5f * Mathf.Sin(Time.time * speed));

    private static List<MeshRenderer> RenderersOf(GameObject block)
    {
        Renderers.Clear();
        Transform content = block.transform.childCount > 0 ? block.transform.GetChild(0) : block.transform;
        content.GetComponentsInChildren(true, Renderers);
        return Renderers;
    }
}
