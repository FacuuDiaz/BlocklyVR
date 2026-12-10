using System.Collections.Generic;
using BlocklyVR.Program;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mientras se ejecuta el programa, fija en la esquina superior izquierda de la vista
/// una copia de los bloques que se están ejecutando, y colorea el texto del bloque
/// en curso. Si está dentro de un Repetir, también se colorea el texto "Repetir" y
/// el número muestra la vuelta (por ejemplo 2/3).
///
/// Es una copia solo visual (sin colliders ni scripts): mover el programa real lo
/// sacaría de la mesa y se mezclaría con el agarre y el encastre. Se crea al
/// apretar Ejecutar y se borra al terminar o al reiniciar.
///
/// Se crea solo al iniciar la app; no hay que agregarlo a ninguna escena.
/// </summary>
public class PinnedProgramView : MonoBehaviour
{
    // Ubicación respecto de la cámara (metros): esquina superior izquierda de la vista.
    // Es hija de la cámara, así que queda quieta en la vista, sin movimiento propio.
    private const float Distance = 1.0f;
    private const float Left = 0.34f;
    private const float Up = 0.22f;

    // Tamaño máximo de la copia en la vista (metros).
    private const float MaxHeight = 0.28f;
    private const float MaxWidth = 0.21f;

    private const float LingerSeconds = 2.5f; // cuánto queda visible al terminar

    private static readonly Color NormalTextColor = Color.white;
    private static readonly Color ActiveTextColor = new Color(1f, 0.92f, 0.2f, 1f);
    private const float ActiveOutline = 0.25f;

    private static PinnedProgramView instance;

    private Transform anchor;                // hijo de la cámara
    private GameObject pinned;               // copia del programa

    // bloque original → textos de su copia (sin los de los botones − / +)
    private readonly Dictionary<GameObject, List<TMP_Text>> textsOf = new Dictionary<GameObject, List<TMP_Text>>();
    // Repetir original → texto del número en su copia, y el número original
    private readonly Dictionary<GameObject, (TMP_Text label, string count)> countOf = new Dictionary<GameObject, (TMP_Text, string)>();
    private readonly HashSet<GameObject> active = new HashSet<GameObject>();
    // Texto original ↔ texto copiado (para crear las etiquetas) y su bloque original.
    private readonly List<(GameObject block, TMP_Text original, TMP_Text copy, bool isCount)> textPairs =
        new List<(GameObject, TMP_Text, TMP_Text, bool)>();

    private int trackedRunId = -1;
    private float finishedAt = -1f;
    private int renderedIndex = int.MinValue;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (instance != null) return;
        var go = new GameObject(nameof(PinnedProgramView));
        DontDestroyOnLoad(go);
        instance = go.AddComponent<PinnedProgramView>();
    }

    private void LateUpdate()
    {
        ProgramRun.Info run = ProgramRun.Current;
        ProgramRun.Status status = ProgramRun.CurrentStatus;

        if (run == null || run.Id != trackedRunId)
        {
            DestroyPinned();
            trackedRunId = run != null ? run.Id : -1;
            finishedAt = -1f;
        }
        if (run == null) return;

        bool show = status == ProgramRun.Status.Running;
        if (status == ProgramRun.Status.Finished)
        {
            if (finishedAt < 0f) finishedAt = Time.time;
            show = Time.time - finishedAt < LingerSeconds;
        }

        if (!show)
        {
            DestroyPinned();
            return;
        }

        if (!AttachToCamera()) return;
        if (pinned == null)
        {
            if (run.Root == null) return; // el programa se borró
            CreatePinned(run.Root);
            renderedIndex = int.MinValue;
        }

        int index = status == ProgramRun.Status.Running ? ProgramRun.ExecutingIndex : -1;
        if (index != renderedIndex)
        {
            renderedIndex = index;
            Highlight(index >= 0 && index < run.Steps.Count ? run.Steps[index] : null);
        }
    }

    private void OnDisable() => DestroyPinned();

    // ------------------------------------------------------------------ resaltado

    private void Highlight(ProgramStep step)
    {
        active.Clear();
        if (step != null)
        {
            if (step.Node.Source is GameObject current) active.Add(current);
            foreach (LoopIteration loop in step.Loops)
                if (loop.Loop.Source is GameObject repeat) active.Add(repeat);
        }

        foreach (KeyValuePair<GameObject, List<TMP_Text>> block in textsOf)
        {
            bool isActive = active.Contains(block.Key);
            foreach (TMP_Text text in block.Value)
                SetTextStyle(text, isActive);
        }

        // Número del Repetir: la vuelta actual mientras se ejecuta lo de adentro.
        foreach (KeyValuePair<GameObject, (TMP_Text label, string count)> repeat in countOf)
        {
            if (repeat.Value.label == null) continue;
            string text = repeat.Value.count;
            if (step != null)
                foreach (LoopIteration loop in step.Loops)
                    if (ReferenceEquals(loop.Loop.Source, repeat.Key))
                        text = $"{loop.Iteration}/{loop.Count}";
            repeat.Value.label.text = text;
        }
    }

    private static void SetTextStyle(TMP_Text text, bool isActive)
    {
        if (text == null) return;
        text.color = isActive ? ActiveTextColor : NormalTextColor;
        text.fontStyle = isActive ? FontStyles.Bold : FontStyles.Normal;
        // Contorno negro: el amarillo se lee sobre cualquier color de bloque (también el naranja).
        text.outlineWidth = isActive ? ActiveOutline : 0f;
        text.outlineColor = Color.black;
    }

    // ------------------------------------------------------------------ copia

    private void CreatePinned(GameObject root)
    {
        // Se instancia debajo de un objeto inactivo: así no se ejecutan Awake/OnEnable
        // de los scripts del bloque (agarre, input, encastre) antes de quitarlos.
        var holder = new GameObject("PinnedProgram");
        holder.SetActive(false);
        holder.transform.SetParent(anchor, false);
        GameObject copy = Instantiate(root, holder.transform);
        copy.name = root.name;

        textsOf.Clear();
        countOf.Clear();
        textPairs.Clear();
        MapBlocks(root.transform, copy.transform);
        StripToVisual(copy);

        copy.transform.localPosition = Vector3.zero;
        copy.transform.localRotation = Quaternion.identity;
        copy.transform.localScale = Vector3.one;
        FaceCamera(copy.transform);
        FitToCorner(copy.transform);

        pinned = holder;
        holder.SetActive(true);
        BuildLabels(holder.transform);
    }

    // Recorre original y copia en paralelo (misma jerarquía) para saber qué textos
    // de la copia corresponden a cada bloque original.
    private void MapBlocks(Transform original, Transform copy)
    {
        if (original.GetComponent<Instruction>() != null)
        {
            List<TMP_Text> originals = BlockTexts(original);
            List<TMP_Text> copies = BlockTexts(copy);
            RepeatBlock repeat = copy.GetComponent<RepeatBlock>();
            int count = Mathf.Min(originals.Count, copies.Count);
            for (int i = 0; i < count; i++)
            {
                bool isCount = repeat != null && repeat.CountLabel == copies[i];
                textPairs.Add((original.gameObject, originals[i], copies[i], isCount));
            }
        }

        int children = Mathf.Min(original.childCount, copy.childCount);
        for (int i = 0; i < children; i++)
            MapBlocks(original.GetChild(i), copy.GetChild(i));
    }

    // Textos del propio bloque (Content), sin los de los botones − / +.
    private static List<TMP_Text> BlockTexts(Transform block)
    {
        Transform content = block.childCount > 0 ? block.GetChild(0) : block;
        var texts = new List<TMP_Text>();
        foreach (TMP_Text text in content.GetComponentsInChildren<TMP_Text>(true))
            if (text.GetComponentInParent<Selectable>(true) == null)
                texts.Add(text);
        return texts;
    }

    // Los textos copiados (UI dentro de un Canvas por bloque) no se dibujaban en la
    // copia. Se reemplazan por etiquetas de texto 3D propias, delante de los bloques,
    // con el mismo texto, lugar y tamaño que el original.
    private void BuildLabels(Transform space)
    {
        var created = new List<(TextMeshPro label, Vector2 size, bool isCount)>();
        foreach ((GameObject block, TMP_Text original, TMP_Text copy, bool isCount) in textPairs)
        {
            if (original == null || copy == null) continue;

            // Rectángulo que ocupa el texto, en el espacio de la vista.
            Bounds local = original.textBounds;
            if (local.size.x <= 0f || local.size.y <= 0f)
            {
                Rect r = copy.rectTransform.rect;
                local = new Bounds(r.center, r.size);
            }
            Vector3 a = space.InverseTransformPoint(copy.transform.TransformPoint(new Vector3(local.min.x, local.min.y, 0f)));
            Vector3 b = space.InverseTransformPoint(copy.transform.TransformPoint(new Vector3(local.max.x, local.max.y, 0f)));
            Vector3 center = (a + b) * 0.5f;
            Vector2 size = new Vector2(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y)) * 1.15f;
            if (size.x <= 0f || size.y <= 0f) continue;

            var go = new GameObject("Label " + original.text, typeof(RectTransform));
            go.transform.SetParent(space, false);
            var label = go.AddComponent<TextMeshPro>();
            label.font = original.font != null ? original.font : TMP_Settings.defaultFontAsset;
            label.text = original.text;
            label.alignment = TextAlignmentOptions.Center;
            label.enableWordWrapping = false;
            label.enableAutoSizing = true;
            label.fontSizeMin = 0.01f;
            label.fontSizeMax = 100f;
            label.color = NormalTextColor;
            label.sortingOrder = 50;
            label.rectTransform.sizeDelta = size;
            // Un poco delante de la cara de adelante de la copia (z = 0): nunca queda tapado.
            go.transform.localPosition = new Vector3(center.x, center.y, -0.003f);
            go.transform.localRotation = Quaternion.identity;

            copy.gameObject.SetActive(false);

            if (!textsOf.TryGetValue(block, out List<TMP_Text> list))
                textsOf[block] = list = new List<TMP_Text>();
            list.Add(label);
            if (isCount) countOf[block] = (label, original.text);
            created.Add((label, size, isCount));
        }

        EqualizeLongLabels(created);
    }

    // Con autoajuste en una sola línea, un texto largo ("Rotar izquierda") queda mucho
    // más chico que uno corto ("Avanzar"). A esos se les permite partirse en dos
    // líneas, con hasta el mismo tamaño de letra que el texto más grande.
    private static void EqualizeLongLabels(List<(TextMeshPro label, Vector2 size, bool isCount)> labels)
    {
        float reference = 0f;
        foreach (var item in labels)
        {
            item.label.ForceMeshUpdate();
            if (!item.isCount) reference = Mathf.Max(reference, item.label.fontSize);
        }
        if (reference <= 0f) return;

        foreach (var item in labels)
        {
            if (item.isCount || item.label.fontSize >= reference * 0.85f) continue;
            item.label.enableWordWrapping = true;
            item.label.fontSizeMax = reference;
            item.label.rectTransform.sizeDelta = new Vector2(item.size.x, item.size.y * 2.2f);
            item.label.ForceMeshUpdate();
        }
    }
    // Deja solo lo visual: mallas, canvas y textos.
    private static void StripToVisual(GameObject copy)
    {
        foreach (Selectable button in copy.GetComponentsInChildren<Selectable>(true))
            button.gameObject.SetActive(false); // oculta − / +

        // Si al copiar algún bloque tenía el material de "deshabilitado" (transparente),
        // se ve como normal: el transparente tapaba los textos.
        foreach (BlockDisabled look in copy.GetComponentsInChildren<BlockDisabled>(true))
            look.ApplyEnabledLook();

        // Los textos se dibujan después de las mallas de los bloques, siempre visibles.
        foreach (Canvas canvas in copy.GetComponentsInChildren<Canvas>(true))
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = 50;
        }

        foreach (MonoBehaviour behaviour in copy.GetComponentsInChildren<MonoBehaviour>(true))
            if (!(behaviour is Graphic) && !(behaviour is CanvasScaler))
                DestroyImmediate(behaviour);
        foreach (Rigidbody body in copy.GetComponentsInChildren<Rigidbody>(true))
            DestroyImmediate(body);
        foreach (Collider collider in copy.GetComponentsInChildren<Collider>(true))
            DestroyImmediate(collider);
    }

    // Gira la copia para que el texto de los bloques quede de frente a la cámara.
    // Se calcula con el texto real (no se supone la orientación del prefab): un
    // texto de UI se lee de frente cuando la cámara mira en su misma dirección
    // (forward del texto = forward de la cámara, up = up).
    private static void FaceCamera(Transform copy)
    {
        Transform text = null;
        foreach (TMP_Text candidate in copy.GetComponentsInChildren<TMP_Text>(true))
            if (candidate.GetComponentInParent<Selectable>(true) == null) { text = candidate.transform; break; }
        if (text == null) return;

        // Rotación del texto respecto de la copia; la copia se gira con la inversa.
        Quaternion textInCopy = Quaternion.Inverse(copy.rotation) * text.rotation;
        copy.localRotation = Quaternion.Inverse(textInCopy);
    }

    // Escala la copia para que entre en la esquina y la alinea por su borde superior
    // izquierdo (en el espacio de la vista: X derecha, Y arriba, Z hacia adelante).
    private static void FitToCorner(Transform copy)
    {
        Transform space = copy.parent;
        Bounds bounds = LocalBounds(copy, space);
        float height = Mathf.Max(bounds.size.y, 0.01f);
        float width = Mathf.Max(bounds.size.x, 0.01f);
        float scale = Mathf.Min(MaxHeight / height, MaxWidth / width);

        copy.localScale = Vector3.one * scale;
        bounds = LocalBounds(copy, space);
        // Borde izquierdo (min X), borde de arriba (max Y) y la cara de adelante en el ancla.
        copy.localPosition = -new Vector3(bounds.min.x, bounds.max.y, bounds.min.z);
    }

    private static Bounds LocalBounds(Transform root, Transform space)
    {
        bool first = true;
        var bounds = new Bounds(Vector3.zero, Vector3.zero);
        foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (filter.sharedMesh == null) continue;
            Bounds mesh = filter.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = mesh.center + Vector3.Scale(mesh.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 local = space.InverseTransformPoint(filter.transform.TransformPoint(corner));
                if (first) { bounds = new Bounds(local, Vector3.zero); first = false; }
                else bounds.Encapsulate(local);
            }
        }
        return bounds;
    }

    private void DestroyPinned()
    {
        if (pinned != null) Destroy(pinned);
        pinned = null;
        textsOf.Clear();
        countOf.Clear();
        textPairs.Clear();
        active.Clear();
    }

    // ------------------------------------------------------------------ cámara

    // Cuelga el ancla de la cámara con una pose local fija: la copia acompaña a la
    // cabeza exactamente, sin suavizado ni movimiento propio. Si cambia la cámara
    // (otra escena), se vuelve a crear.
    private bool AttachToCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return false;

        if (anchor == null || anchor.parent != cam.transform)
        {
            DestroyPinned();
            if (anchor != null) Destroy(anchor.gameObject);
            anchor = new GameObject("PinnedProgramAnchor").transform;
            anchor.SetParent(cam.transform, false);
            // Mismos ejes que la cámara; FaceCamera gira la copia según sus textos.
            anchor.localPosition = new Vector3(-Left, Up, Distance);
            anchor.localRotation = Quaternion.identity;
            anchor.localScale = Vector3.one;
        }
        return true;
    }
}
