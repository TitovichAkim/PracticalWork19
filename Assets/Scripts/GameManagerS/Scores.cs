using System;
using UnityEngine;

public class Scores : MonoBehaviour
{
    public event Action<string> OnScoreChange;
    public static Scores Instance
    {
        get; private set;
    }
    public int scoresInCurrentLevel
    {
        get; private set;
    }

    private void Awake ()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this);
        }
    }
    public void GetScore (int score)
    {
        scoresInCurrentLevel += score;
        OnScoreChange?.Invoke(scoresInCurrentLevel.ToString());
    }
    public void LoseScore ()
    {
        scoresInCurrentLevel = 0;
    }
}
