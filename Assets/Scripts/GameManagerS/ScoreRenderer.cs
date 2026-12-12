using UnityEngine;
using UnityEngine.UI;

public class ScoreRenderer : MonoBehaviour
{
    public Text scoreText;
    public Text endScoreText;

    private void Awake ()
    {
        if(GameObject.Find("Scores") != null)
            GameObject.Find("Scores").GetComponent<Scores>().OnScoreChange += RenderScoreText;
    }

    public void RenderScoreText (string inputStr)
    {
        scoreText.text = inputStr;
        endScoreText.text = inputStr;
    }
}
