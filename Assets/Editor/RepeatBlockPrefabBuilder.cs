using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

/// <summary>
/// Genera el prefab del bloque Repetir a partir de Instruction.prefab.
/// Menú: BlocklyVR → Crear bloque Repetir.
///
/// Se hace con código en vez de editar el YAML del prefab a mano: mide la malla
/// real del bloque para ubicar la barra lateral, el pie y los botones, y se puede
/// volver a correr si cambia el bloque base.
/// </summary>
public static class RepeatBlockPrefabBuilder
{
    private const string SourcePrefabPath = "Assets/CodeBlockBundle/Instruction.prefab";
    private const string OutputPrefabPath = "Assets/CodeBlockBundle/Repetir.prefab";
    private const string MaterialsFolder = "Assets/CodeBlockBundle/Materials";
    private const string EnabledMaterialSource = MaterialsFolder + "/green.mat";
    private const string DisabledMaterialSource = MaterialsFolder + "/unselectGreen.mat";
    private const string EnabledMaterialPath = MaterialsFolder + "/orange.mat";
    private const string DisabledMaterialPath = MaterialsFolder + "/unselectOrange.mat";

    private static readonly Color RepeatColor = new Color(1f, 0.55f, 0f, 1f);
    private static readonly Color RepeatDisabledColor = new Color(1f, 0.55f, 0f, 0.5254902f);

    private const float SpineWidth = 0.25f;   // ancho de la barra lateral (= sangría del cuerpo)
    private const float FootHeight = 0.3f;

    // Medidas en unidades del canvas del bloque (1920 x 998).
    private const float CanvasFontSize = 300f;
    private const float ButtonSize = 380f;

    [MenuItem("BlocklyVR/Crear bloque Repetir")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(OutputPrefabPath) != null &&
            !EditorUtility.DisplayDialog("Bloque Repetir",
                $"Ya existe {OutputPrefabPath}. ¿Querés regenerarlo?", "Regenerar", "Cancelar"))
            return;

        Material enabledMaterial = GetOrCreateMaterial(EnabledMaterialPath, EnabledMaterialSource, RepeatColor);
        Material disabledMaterial = GetOrCreateMaterial(DisabledMaterialPath, DisabledMaterialSource, RepeatDisabledColor);
        if (enabledMaterial == null || disabledMaterial == null) return;

        GameObject root = PrefabUtility.LoadPrefabContents(SourcePrefabPath);
        try
        {
            root.name = "Repetir";
            Transform content = root.transform.GetChild(0);

            Bounds header = LocalBounds(root.transform, content);
            foreach (MeshRenderer r in content.GetComponentsInChildren<MeshRenderer>())
                r.sharedMaterial = enabledMaterial;

            // Cuerpo: secuencia interna, corrida a la derecha el ancho de la barra lateral.
            var body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            body.SetSiblingIndex(2); // 0 = Content, 1 = Children (cadena), 2 = Body
            body.localPosition = new Vector3(0f, 0f, SpineWidth);

            Transform spine = CreatePart("Spine", content, enabledMaterial,
                new Vector3(header.center.x, 0f, header.min.z + SpineWidth / 2f),
                new Vector3(header.size.x, 1f, SpineWidth));
            Transform foot = CreatePart("Foot", content, enabledMaterial,
                new Vector3(header.center.x, 0f, header.center.z),
                new Vector3(header.size.x, FootHeight, header.size.z));

            // Interfaz: "Repetir", botón −, número, botón +.
            Canvas canvas = content.GetComponentInChildren<Canvas>(true);
            TMP_Text label = canvas.GetComponentInChildren<TMP_Text>(true);
            ConfigureText(label, "Repetir", new Vector2(-1300f, 0f), new Vector2(1100f, 600f), TextAlignmentOptions.MidlineRight);

            TMP_Text countLabel = Object.Instantiate(label.gameObject, label.transform.parent).GetComponent<TMP_Text>();
            countLabel.name = "Count";
            ConfigureText(countLabel, RepeatBlock.DefaultCount.ToString(), new Vector2(0f, 0f), new Vector2(450f, 600f), TextAlignmentOptions.Center);

            Button decrement = CreateButton("Decrement", "−", canvas.transform, label, new Vector2(-450f, 0f));
            Button increment = CreateButton("Increment", "+", canvas.transform, label, new Vector2(450f, 0f));

            if (canvas.GetComponent<TrackedDeviceGraphicRaycaster>() == null)
                canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();

            // Componente del bloque.
            RepeatBlock repeat = root.AddComponent<RepeatBlock>();
            var so = new SerializedObject(repeat);
            so.FindProperty("countLabel").objectReferenceValue = countLabel;
            so.FindProperty("decrementButton").objectReferenceValue = decrement;
            so.FindProperty("incrementButton").objectReferenceValue = increment;
            so.FindProperty("body").objectReferenceValue = body;
            so.FindProperty("spine").objectReferenceValue = spine;
            so.FindProperty("foot").objectReferenceValue = foot;
            so.FindProperty("footHeight").floatValue = FootHeight;
            so.FindProperty("slotCenterY").floatValue = header.center.y;
            so.ApplyModifiedPropertiesWithoutUndo();
            repeat.RefreshShape();

            BlockDisabled disabled = root.GetComponent<BlockDisabled>();
            if (disabled != null)
            {
                var dso = new SerializedObject(disabled);
                dso.FindProperty("repeat").objectReferenceValue = enabledMaterial;
                dso.FindProperty("disableRepeat").objectReferenceValue = disabledMaterial;
                dso.ApplyModifiedPropertiesWithoutUndo();
            }

            PrefabUtility.SaveAsPrefabAsset(root, OutputPrefabPath, out bool saved);
            if (!saved) { Debug.LogError($"[Repetir] No se pudo guardar {OutputPrefabPath}."); return; }
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(OutputPrefabPath);
        EditorGUIUtility.PingObject(Selection.activeObject);
        Debug.Log($"[Repetir] Prefab generado en {OutputPrefabPath}.");
    }

    private static Material GetOrCreateMaterial(string path, string sourcePath, Color color)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            if (!AssetDatabase.CopyAsset(sourcePath, path))
            {
                Debug.LogError($"[Repetir] No se pudo copiar {sourcePath} a {path}.");
                return null;
            }
            material = AssetDatabase.LoadAssetAtPath<Material>(path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    /// <summary>Caja que ocupan las mallas de "content", en el espacio local de "root".</summary>
    private static Bounds LocalBounds(Transform root, Transform content)
    {
        MeshRenderer[] renderers = content.GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length == 0)
            return new Bounds(Vector3.zero, new Vector3(0.4f, BlockLayout.UnitHeight, 2.3f));

        bool first = true;
        var bounds = new Bounds();
        foreach (MeshRenderer renderer in renderers)
        {
            MeshFilter filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) continue;
            Bounds mesh = filter.sharedMesh.bounds;
            Vector3 c = mesh.center, e = mesh.extents;
            for (int i = 0; i < 8; i++)
            {
                var corner = c + Vector3.Scale(e, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 local = root.InverseTransformPoint(renderer.transform.TransformPoint(corner));
                if (first) { bounds = new Bounds(local, Vector3.zero); first = false; }
                else bounds.Encapsulate(local);
            }
        }
        return bounds;
    }

    private static Transform CreatePart(string name, Transform parent, Material material, Vector3 localPosition, Vector3 localScale)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        Object.DestroyImmediate(part.GetComponent<Collider>()); // solo visual: el agarre usa el collider del encabezado
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = localScale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        return part.transform;
    }

    private static void ConfigureText(TMP_Text text, string value, Vector2 position, Vector2 size, TextAlignmentOptions alignment)
    {
        text.text = value;
        text.fontSize = CanvasFontSize;
        text.alignment = alignment;
        text.enableWordWrapping = false;
        text.raycastTarget = false; // que el texto no tape los botones
        RectTransform rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static Button CreateButton(string name, string symbol, Transform canvas, TMP_Text template, Vector2 position)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.layer = canvas.gameObject.layer;
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(canvas, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(ButtonSize, ButtonSize);

        var image = go.GetComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;
        image.color = Color.white;

        TMP_Text text = Object.Instantiate(template.gameObject, rect).GetComponent<TMP_Text>();
        text.name = "Text";
        ConfigureText(text, symbol, Vector2.zero, new Vector2(ButtonSize, ButtonSize), TextAlignmentOptions.Center);
        text.color = new Color(0.15f, 0.15f, 0.15f, 1f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        return button;
    }
}
