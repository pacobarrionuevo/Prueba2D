using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    private string levelSelectionStringName = "LevelSelection";

    public void GoToLevelSelection()
    {
        SceneManager.LoadScene(levelSelectionStringName);
    }
}
