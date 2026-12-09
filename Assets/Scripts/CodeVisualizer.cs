using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class CodeVisualizer : MonoBehaviour
{
    public Text text;
    public GameObject main;

    private GameObject blocks;
    private const float SearchInterval = 0.5f;
    private float nextSearchTime;

    private void Update()
    {
        // Antes el bloque principal se buscaba solo en Start: si se destruía
        // (ResetMainCodeblock) o se creaba después, el texto quedaba congelado.
        if (blocks == null)
        {
            if (main != null)
                blocks = main;
            else if (Time.time >= nextSearchTime)
            {
                nextSearchTime = Time.time + SearchInterval;
                blocks = GameObject.FindWithTag("MainCodeblock");
            }
        }

        if (text == null) return;

        var content = new StringBuilder("Program Main() {\n");
        if (blocks != null)
        {
            AppendLine(content, blocks.name);
            if (blocks.transform.childCount > 1)
            {
                Transform children = blocks.transform.GetChild(1);
                for (int i = 0; i < children.childCount; i++)
                    AppendLine(content, children.GetChild(i).name);
            }
        }
        content.Append("}");
        text.text = content.ToString();
    }

    private static void AppendLine(StringBuilder sb, string gameObjectName)
    {
        string name = InstructionNames.Normalize(gameObjectName) ?? gameObjectName.Split('(')[0].Trim();
        sb.Append('\t').Append(name).Append("();\n");
    }
}
