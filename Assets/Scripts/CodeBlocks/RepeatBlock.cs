using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bloque "Repetir N veces" con forma de C (tipo Scratch).
///
/// Partes (las arma el menú BlocklyVR → Crear bloque Repetir):
/// - Encabezado: el bloque normal, con el texto "Repetir", el número y los botones − / +.
/// - Body: secuencia interna, la "boca" de la C, donde se encastran los bloques a repetir.
/// - Spine: barra lateral que se estira según lo que haya adentro.
/// - Foot: pie que cierra la C.
/// - Mouth: trigger invisible que cubre la boca (se crea al iniciar) para encastrar bloques adentro.
///
/// La altura total del bloque (TotalHeight) crece con el contenido, y BlockLayout
/// la usa para correr hacia abajo los bloques que siguen.
/// </summary>
public class RepeatBlock : MonoBehaviour
{
    public const int MinCount = 1;
    public const int MaxCount = 10;
    public const int DefaultCount = 2;

    [SerializeField, Range(MinCount, MaxCount)] private int count = DefaultCount;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text countLabel;
    [SerializeField] private Button decrementButton;
    [SerializeField] private Button incrementButton;

    [Header("Forma de C")]
    [SerializeField] private Transform body;
    [SerializeField] private Transform spine;
    [SerializeField] private Transform foot;
    [Tooltip("Altura del pie que cierra la C.")]
    [SerializeField] private float footHeight = 0.3f;
    [Tooltip("Centro vertical del encabezado respecto del origen del bloque.")]
    [SerializeField] private float slotCenterY = 0f;
    [Tooltip("Cuánto sobresale la barra lateral, repartido arriba y abajo, para tapar las uniones con el encabezado y el pie.")]
    [SerializeField] private float spineExtra = 0.3668f;

    private BoxCollider mouth;

    public int Count => count;
    public Transform Body => body;
    public TMP_Text CountLabel => countLabel;

    /// <summary>Alto de la boca de la C: lo que tenga adentro, o un lugar vacío como mínimo.</summary>
    public float BodyHeight
    {
        get
        {
            float height = 0f;
            if (body != null)
                foreach (Transform block in BlockLayout.GetOrderedBlocks(body))
                    height += BlockLayout.HeightOf(block);
            return Mathf.Max(BlockLayout.UnitHeight, height);
        }
    }

    /// <summary>Espacio vertical que ocupa el bloque completo: encabezado + boca + pie.</summary>
    public float TotalHeight => BlockLayout.UnitHeight + BodyHeight + footHeight;

    private void Awake()
    {
        if (decrementButton != null) decrementButton.onClick.AddListener(Decrement);
        if (incrementButton != null) incrementButton.onClick.AddListener(Increment);
        CreateMouth();
        RefreshLabel();
        RefreshShape();
    }

    /// <summary>Trigger que cubre la boca de la C: un bloque que entra ahí se encastra adentro.</summary>
    private void CreateMouth()
    {
        if (mouth != null || body == null) return;

        Transform parent = transform.childCount > 0 ? transform.GetChild(0) : transform; // Content
        var go = new GameObject("Mouth");
        go.layer = BlockLayout.InstructionLayer;
        go.transform.SetParent(parent, false);
        mouth = go.AddComponent<BoxCollider>();
        mouth.isTrigger = true;
        go.AddComponent<RepeatMouth>().Repeat = this;
    }

    private void OnDestroy()
    {
        if (decrementButton != null) decrementButton.onClick.RemoveListener(Decrement);
        if (incrementButton != null) incrementButton.onClick.RemoveListener(Increment);
    }

    private void OnValidate()
    {
        count = Mathf.Clamp(count, MinCount, MaxCount);
        RefreshLabel();
    }

    public void Increment() => SetCount(count + 1);
    public void Decrement() => SetCount(count - 1);

    public void SetCount(int value)
    {
        count = Mathf.Clamp(value, MinCount, MaxCount);
        RefreshLabel();
    }

    private void RefreshLabel()
    {
        if (countLabel != null) countLabel.text = count.ToString();
        if (decrementButton != null) decrementButton.interactable = count > MinCount;
        if (incrementButton != null) incrementButton.interactable = count < MaxCount;
    }

    /// <summary>Estira la barra lateral y baja el pie según el alto de la boca.</summary>
    public void RefreshShape()
    {
        float unit = BlockLayout.UnitHeight;
        float bodyHeight = BodyHeight;
        float headerBottom = slotCenterY - unit / 2f;

        if (spine != null)
        {
            spine.localPosition = new Vector3(spine.localPosition.x, headerBottom - bodyHeight / 2f, spine.localPosition.z);
            spine.localScale = new Vector3(spine.localScale.x, bodyHeight + spineExtra, spine.localScale.z);
        }

        if (foot != null)
        {
            foot.localPosition = new Vector3(foot.localPosition.x, headerBottom - bodyHeight - footHeight / 2f, foot.localPosition.z);
            foot.localScale = new Vector3(foot.localScale.x, footHeight, foot.localScale.z);
        }

        if (mouth != null)
        {
            // Mismo ancho y largo que el encabezado, corrido como el cuerpo y un poco
            // más bajo que la boca para no tocar el encabezado ni el pie.
            BoxCollider header = GetComponent<BoxCollider>();
            Vector3 size = header != null ? header.size : new Vector3(0.4f, unit, 2.3f);
            Vector3 center = header != null ? header.center : Vector3.zero;
            Vector3 indent = body != null ? body.localPosition : Vector3.zero;
            mouth.center = new Vector3(center.x + indent.x, headerBottom - bodyHeight / 2f, center.z + indent.z);
            mouth.size = new Vector3(size.x, bodyHeight * 0.8f, size.z);
        }
    }
}
