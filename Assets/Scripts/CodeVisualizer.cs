using BlocklyVR.Program;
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

        text.text = ProgramCompiler.ToCode(ProgramReader.Read(blocks));
    }
}
