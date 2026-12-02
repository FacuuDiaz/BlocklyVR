using UnityEngine;
using UnityEngine.SceneManagement;
public class Levels : MonoBehaviour
{
    public enum AllLevels { LEVEL_1, LEVEL_2 }
    public static AllLevels CurrentLevel;

    public static void SetCurrentLevel(int level = 1)
    {
        switch (level)
        {
            case 1:
                CurrentLevel = AllLevels.LEVEL_1; break;
            case 2:
                CurrentLevel = AllLevels.LEVEL_2; break;
        }
    }

    public void SetLevel1() { SetCurrentLevel(1); }
    public void SetLevel2() { SetCurrentLevel(2); }

    private void DestroyContext()
    {
        GameObject dontDestroyOnLoadObjects = GameObject.FindGameObjectWithTag("Main");
        Destroy(dontDestroyOnLoadObjects);
    }

    public void ChangeMainScene()
    {
        SceneManager.LoadScene("Main");
    }
    public void ChangeMainSceneDestroyingContext()
    {
        DestroyContext();
        SceneManager.LoadScene("Main");
    }
    public void ChangeTownSceneDestroyingContext()
    {
        DestroyContext();
        SceneManager.LoadScene("TownScene");
    }

    public void ChangeFirstTutorialScene()
    {
        SceneManager.LoadScene("FirstTutorialScene");
    }

    public void ChangeSecondTutorialScene()
    {
        SceneManager.LoadScene("SecondTutorialScene");
    }


    public void ChangeLevelOne()
    {
        SceneManager.LoadScene("Level-1");
    }
    public void ChangeLevelTwo()
    {
        SceneManager.LoadScene("Level-2");
    }

    public void ChangeSceneOnLevel()
    {
        switch (CurrentLevel)
        {
            case AllLevels.LEVEL_1:
                ChangeLevelOne();
                break;
            case AllLevels.LEVEL_2:
                ChangeLevelTwo();
                break;
            default:
                break;
        }
    }
}
