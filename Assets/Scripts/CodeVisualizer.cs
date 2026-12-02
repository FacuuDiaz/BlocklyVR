using UnityEngine;
using UnityEngine.UI;

public class CodeVisualizer : MonoBehaviour
{
    public Text text;
    private GameObject blocks;
    public GameObject main;
    private void Start()
    {
        if (main != null)
            blocks = main;
        else
            blocks = GameObject.FindWithTag("MainCodeblock");
    }
    private void Update()
    {
        if (blocks != null)
        {
            string content = blocks.name.Split("(")[0] + "();\n\t";
            
            for (int i = 0; i < blocks.transform.GetChild(1).childCount; i++)
            {
                if (i > 0) content += "\t";
                Transform Instruction = blocks.transform.GetChild(1).GetChild(i);
                content += Instruction.name.Split("(")[0] + "();\n";
            }

            text.text = "Program Main() {\r\n\t"+ content +"\t\r\n}";
        }
    }
}
