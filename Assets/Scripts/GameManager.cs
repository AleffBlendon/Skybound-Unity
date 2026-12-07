using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static int score;
    public static int deaths;

    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI deathsText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GameObject.Find("Score").GetComponent<TextMeshProUGUI>();
        deathsText = GameObject.Find("Deaths").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTexts();
    }

    void UpdateTexts()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();

        if (deathsText != null)
            deathsText.text = deaths.ToString();
    }
}