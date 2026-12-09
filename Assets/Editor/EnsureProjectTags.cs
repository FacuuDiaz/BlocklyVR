#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Garantiza que los tags que usa el código (FindGameObjectWithTag / gameObject.tag)
// existan en el TagManager. Si falta alguno, Unity lanza
// "UnityException: Tag: X is not defined" en tiempo de ejecución.
[InitializeOnLoad]
public static class EnsureProjectTags
{
    private static readonly string[] RequiredTags = { "Main", "MainCodeblock", "Codeblock" };

    static EnsureProjectTags()
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0) return;

        var tagManager = new SerializedObject(assets[0]);
        SerializedProperty tags = tagManager.FindProperty("tags");
        bool changed = false;

        foreach (string tag in RequiredTags)
        {
            bool exists = false;
            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tag) { exists = true; break; }
            }
            if (exists) continue;

            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            changed = true;
            Debug.Log($"[EnsureProjectTags] Tag agregado: {tag}");
        }

        if (changed) tagManager.ApplyModifiedProperties();
    }
}
#endif
