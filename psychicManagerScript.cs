using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System;

public class psychicManagerScript : MonoBehaviour
{
    [SerializeField] private int lives = 5;
    [SerializeField] private int money;
    [SerializeField] private roundManager roundManager;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private GameObject displayGameOver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    
    void OnEnable() //event disptachers
    {
        roundManager.EndGame += GameOver;
    }

    void OnDisable()
    {
        roundManager.EndGame -= GameOver;
    }

    // Update is called once per frame
    void Update()
    {
        if (lives <= 0) //triggers end game
        {
            GameOver();
        }

        infoText.SetText("Money: " + money.ToString() + "\nLives: " + lives.ToString() + "\nRound: " + roundManager.GetRound());
    }

    public int getLives()
    {
        return lives;
    }

    public void updateMoney(int m) //used to gain money
    {
        money += m;
        print("current funds: " + money.ToString());
        print("current lives: " + lives.ToString());
    }

    public void updateLives(int l) //used to take a life off
    {
        lives += l;
    }
    
    void GameOver() //decides the ending based on the player stats
    {
        displayGameOver.SetActive(true);
        if (lives <= 0)
        {
            if (money < 200)
            {
                print("DEATH");
                gameOverText.SetText("Lives: " + lives.ToString() + "\nMoney: " + money.ToString() + "\nEnding: " + "DEATH!");
            }
            else
            {
                print("Run Away!");
                gameOverText.SetText("Lives: " + lives.ToString() + "\nMoney: " + money.ToString() + "\nEnding: " + "Run Away");
            }
        }
        else
        {
            if (money < 200)
            {
                print("Regular Spirit");
                gameOverText.SetText("Lives: " + lives.ToString() + "\nMoney: " + money.ToString() + "\nEnding: " + "Regular Spirit");
            }
            else
            {
                print("Spirit Ruler");
                gameOverText.SetText("Lives: " + lives.ToString() + "\nMoney: " + money.ToString() + "\nEnding: " + "Spirit Ruler");
            }
        }
    }
}
