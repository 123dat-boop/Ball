using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SocreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text coinText;
    public int scoreTemp = 0;
    private int score = 0;
    private int coin = 0;
    private int nextMilestone = 50;
    public int Score
    {
        get { return score; }
    }
    public void UpdateScoreUI()
    {
        scoreText.text = "" + score;
        coinText.text = "" + coin;
    }
    public void AddScore(int points)
    {
        score = score + points;
        scoreTemp = score;
        while (score >= nextMilestone)
        {
            int reward;
            if (nextMilestone == 50)
            {
                reward = 10;
            }else if (nextMilestone == 100)
            {
                reward = 15;
            }
            else
            {
                reward = 20;
            }
            coin = coin + reward;
            nextMilestone += 50;
            PlayerDataManager.DLplayer.ThemCoin(coin);
        }
        Debug.Log("diem: " + score);
        Debug.Log("coin: " + coin);
        UpdateScoreUI();
    }
    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (scoreText != null)
        {
            UpdateScoreUI();
        }
    }
}
