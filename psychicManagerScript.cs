using UnityEngine;

public class psychicManagerScript : MonoBehaviour
{
    [SerializeField] private int lives = 3;
    [SerializeField] private int money;
    [SerializeField] private roundManager roundManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    
    void OnEnable()
    {
        customerManagerScript.crystalReading += temp;
        roundManager.EndGame += GameOver;
    }

    void OnDisable()
    {
        customerManagerScript.crystalReading -= temp;
        roundManager.EndGame -= GameOver;
    }

    // Update is called once per frame
    void Update()
    {
        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void updateMoney(int m)
    {
        money += m;
        print("current funds: " + money.ToString());
        print("current lives: " + lives.ToString());
    }

    public void removeLife()
    {
        lives--;
    }

    void temp()
    {
        print("other one");
        roundManager.startNewRound();
    }
    
    void GameOver()
    {
        if (lives < 0)
        {
            if (money < 150)
            {
                print("DEATH");
            }
            else
            {
                print("Run Away!");
            }
        }
        else
        {
            if (money < 150)
            {
                print("Regular Spirit");
            }
            else
            {
                print("Spirit Ruler");
            }
        }
    }
}
