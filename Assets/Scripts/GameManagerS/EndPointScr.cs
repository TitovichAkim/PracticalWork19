using UnityEngine;

public class EndPointScr : MonoBehaviour
{
    public Scores scores;
    GameManagerScr gameManagerScr;
    private bool isEnd = false;
    private void Awake ()
    {
        scores = FindAnyObjectByType<Scores>();
        gameManagerScr = GameObject.Find("GameManagerObject").GetComponent<GameManagerScr>();

    }

    private void OnTriggerEnter2D (Collider2D collision)
    {
        if (!isEnd)
        {
            isEnd = true;
            Invoke("EndLevel", 1);
        }
    }

    void EndLevel ()
    {
        scores.GetScore(20);
        gameManagerScr.EndLevel();
    }
}
