using UnityEngine;
using UnityEngine.SceneManagement;

// Navegación entre escenas, llamada desde botones de la UI.
// El progreso dentro de TownScene se maneja con BuildPath.currentFinalLevel.
public class Levels : MonoBehaviour
{
    private void DestroyContext()
    {
        GameObject dontDestroyOnLoadObjects = GameObject.FindGameObjectWithTag("Main");
        if (dontDestroyOnLoadObjects != null) Destroy(dontDestroyOnLoadObjects);
    }

    // Carga una escena solo si está en Build Settings; si no, deja un error claro
    // en vez de la excepción genérica de SceneManager.
    private static void LoadSceneSafe(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[Levels] La escena '{sceneName}' no está en File > Build Settings.");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }

    public void ChangeMainScene()
    {
        LoadSceneSafe("Main");
    }

    // Botón "Salir del tutorial" de FirstTutorialScene / SecondTutorialScene
    // (está como override de un prefab ButtonPrimary).
    public void ChangeMainSceneDestroyingContext()
    {
        DestroyContext();
        LoadSceneSafe("Main");
    }

    public void ChangeTownSceneDestroyingContext()
    {
        DestroyContext();
        LoadSceneSafe("TownScene");
    }

    public void ChangeFirstTutorialScene()
    {
        LoadSceneSafe("FirstTutorialScene");
    }

    public void ChangeSecondTutorialScene()
    {
        LoadSceneSafe("SecondTutorialScene");
    }
}
