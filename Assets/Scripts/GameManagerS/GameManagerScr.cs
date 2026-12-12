using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScr : MonoBehaviour
{
    public GameObject deathPanel;
    public GameObject levelMenuPanel;
    [SerializeField] private HealthAndLight healthAndLight;
    [SerializeField] private Player player;

    void Start ()
    {
        healthAndLight.playerHealth = player.health;
    }

    public void EndLevel ()
    {
        string levelKey =   $"Уровень {SceneManager.GetActiveScene().buildIndex}";
        int lastResult = PlayerPrefs.GetInt(levelKey);
        Scores scores = GameObject.Find("Scores").GetComponent<Scores>();
        int result = scores.scoresInCurrentLevel;
        scores.LoseScore();

        if(lastResult < result)
            PlayerPrefs.SetInt(levelKey, result);

        levelMenuPanel.SetActive(true);
        player.gameObject.GetComponent<PlayerInput>().enabled = false;
    }

    public void PlayerDeath ()
    {
        deathPanel.SetActive(true);
        EndLevel();
    }
    public void LoadScene (int levelIndex)
    {
        Scores scores = GameObject.Find("Scores").GetComponent<Scores>();
        scores.OnScoreChange -= gameObject.GetComponent<ScoreRenderer>().RenderScoreText;
        SceneManager.LoadScene(levelIndex);
    }
    public void RestartLevel ()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void LoadNextLevel ()
    {
        if(SceneManager.sceneCountInBuildSettings > SceneManager.GetActiveScene().buildIndex + 1)
            LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        else LoadScene(0);
    }
}
