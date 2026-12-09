using UnityEngine;

public class App : MonoBehaviour
{
    public void ExitApplication()
    {
#if UNITY_EDITOR
        // Application.Quit() no hace nada dentro del editor: detenemos el Play Mode.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
