using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionUI : MonoBehaviour
{
    private string level1 = "Level1";
    private string level2 = "Level2";
    private string level3 = "Level3";

    public void GoToLevel1()
    {
        SceneManager.LoadScene(level1);
    }
    public void GoToLevel2()
    {
        SceneManager.LoadScene(level2);
    }
    public void GoToLevel3()
    {
        SceneManager.LoadScene(level3);
    }
}
