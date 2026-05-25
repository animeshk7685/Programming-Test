using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScoreManager : MonoBehaviour
{

    public static int score;
    public static int highScore;
    public static int lastScore;
    public Text highScoreText;
    public Text lastScoreText;
    Text text;

    void Awake()
    {
        text = GetComponent<Text>();
        score = 0;
        lastScore = PlayerPrefs.GetInt("LastScore", 0);
        lastScoreText.text = "Last Score: " + lastScore;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore;    
    }

    void Update()
    {
        text.text = "Score: " + score;
        // Debug.Log("Score: " + score);
    }

}