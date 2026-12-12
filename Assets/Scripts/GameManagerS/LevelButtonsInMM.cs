using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelButtonsInMM : MonoBehaviour
{
    public Button[] buttons;

    public void LoadLevel (int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }
}
