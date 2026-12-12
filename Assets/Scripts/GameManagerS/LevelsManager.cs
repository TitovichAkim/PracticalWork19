using System;
using System.Collections.Generic;
using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class LevelsManager : MonoBehaviour
{
    public Scores scores;
    public Text[] levelTexts;
    public Text allScoresText;
    public LevelButtonsInMM levelButtons;
    public Dictionary<string, int> levelScores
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

    private void Start ()
    {
        LoadProgress();
        InitializeUI();
        scores = GameObject.Find("Scores").GetComponent<Scores>();
        scores.LoseScore();
    }

    private void InitializeUI ()
    {
        for( int i = 1; i <=5; i++ )
        {
            string levelKey = $"Уровень {i}";
            levelTexts[i - 1].text = $"{levelKey} \nСчет: {levelScores[$"Уровень {i}"].ToString()}";
            if (i > 1 && levelScores[$"Уровень {i-1}"] > 0)
            {
                levelButtons.buttons[i-1].interactable = true;
            }
        }
        allScoresText.text = $"Общий счет: {allScores}";
    }

    private void LoadProgress()
    {
        levelScores = new Dictionary<string, int> ();
        for( int i = 1; i <= 5; i++ )
        {
            string key = $"Уровень {i}";

            //Для удаления сохраненных очков
            //PlayerPrefs.SetInt(key, 0);

            int score = PlayerPrefs.HasKey(key) != false ? PlayerPrefs.GetInt(key) : 0 ;
            levelScores.Add(key, score);
        }
    }
}
