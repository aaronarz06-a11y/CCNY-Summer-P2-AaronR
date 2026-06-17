using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int score;
    public ScoreArea[] zones;
    public float zoneTimer = 5f;
    public float gameTimer = 30f;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public Player player;
    public bool gameOver;
    public TMP_Text gameOverText;
    public TMP_Text finalScoreText;

    void Start()
    {
        //picks a score area
        PickZone();
    }

    void Update()
    {
        //active zone time
        zoneTimer -= Time.deltaTime;
        if (zoneTimer <= 0)
        {
            PickZone();
            zoneTimer = 15f;
        }
        
        //updates timer and score
        gameTimer -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.Ceil(gameTimer);
        scoreText.text = "Score: " + score;

        //in case player hasnt died but timer hit 0
        if (gameTimer <= 0 && !gameOver)
        {
            GameOver();
        }
    }

    void PickZone()
    {
        //loops through every zone
        for (int i = 0; i < zones.Length; i++)
        zones[i].activeZone = false;
        //chooses a random zone and activates it
        int randomZone = Random.Range(0, zones.Length);
        zones[randomZone].activeZone = true;
    }

    //text when game is over
    public void GameOver()
    {
        gameOver = true;
        gameOverText.gameObject.SetActive(true);
        finalScoreText.gameObject.SetActive(true);
        finalScoreText.text = "Final Score: " + score;
        Time.timeScale = 0;
    }
}
