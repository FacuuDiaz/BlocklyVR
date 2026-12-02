// using UnityEditor;
using UnityEngine;

public class App : MonoBehaviour
{

    public void ExitApplication()
    {
        //UnityEditor.EditorApplication.isPlaying = false;
        //For prod quit
        Application.Quit();

    }

}
