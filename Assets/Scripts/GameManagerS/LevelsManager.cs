using System;
using System.Collections.Generic;
using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class LevelsManager : MonoBehaviour
{
    public int scoresInCurrenrLevel
    {
        get;
        private set;
    }
    public Text[] levelTexts;
    public Text allScoresText;

    public Dictionary<string, int> levelScores
    {
        get;
        private set;
    }

    public Dictionary<string, bool> levelPassed
    {
        get;
        private set;
    }

    public int allScores
    {
        get
        {
            int sum = 0;
            foreach(var score in levelScores)
            {
                sum += score.Value;
            }
            return sum;
        }
    }
    private void Awake ()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    private void Start ()
    {
        LoadProgress();
        InitializeUI();
    }

    private void InitializeUI ()
    {
        for( int i = 1; i <=5; i++ )
        {
            string levelKey = $"Уровень {i}";
            levelTexts[i -1].text = $"{levelKey} \nСчет: {levelScores[$"Уровень {i}"].ToString()}";
        }
        allScoresText.text = $"Общий счет: {allScores}";
    }

    private void SaveProgress ()
    {
        foreach(var score in levelScores) 
        { 
            PlayerPrefs.SetInt(score.Key, score.Value);
        }

        foreach(var score in levelPassed)
        {
            PlayerPrefs.SetInt(score.Key, score.Value ? 1 : 0);
        }
    }

    private void LoadProgress()
    {
        levelScores = new Dictionary<string, int> { };
        levelPassed = new Dictionary<string, bool> { };
        for( int i = 1; i <= 5; i++ )
        {
            string key = $"Уровень {i}";
            int score = PlayerPrefs.HasKey(key) != false ? PlayerPrefs.GetInt(key) : 0 ;
            levelScores.Add(key, score);
            levelPassed.Add(key, score > 0);
        }
    }

    public void OnLevelWasLoaded (int level)
    {
        SaveProgress();
        if( level == 0 ) 
            InitializeUI();
    }
}
