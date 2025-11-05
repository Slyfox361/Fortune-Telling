using UnityEngine;

public class customerScript : MonoBehaviour
{
    [SerializeField] private bool tarotOrCrystal;
    [SerializeField] private bool accuracyOrHappiness;
    [SerializeField] private int money;
    [SerializeField] private int happiness = 100;
    [SerializeField] private int reputation; //not sure this is necesary
    [SerializeField] private string[] dialogueOptions; //not sure this is necesary
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int torc = Random.Range(0, 2);
        if (torc == 0)
        {
            tarotOrCrystal = true;
        }
        else
        {
            tarotOrCrystal = false;
        }
        int val = Random.Range(10, 50);
        money = val;
        torc = Random.Range(0, 2);
        if (torc == 0)
        {
            accuracyOrHappiness = true;
        }
        else
        {
            accuracyOrHappiness = false;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public string getDialogueOption(int pos) //not sure this is necesary
    {
        if (happiness >= 5)
        {
            return dialogueOptions[pos];
        }
        else
        {
            return dialogueOptions[pos + 1];
        }
    }

    public bool gettorc()
    {
        return tarotOrCrystal;
    }

    public void AddHappiness(int h)
    {
        happiness += h;
    }

    public int getHappiness()
    {
        return happiness;
    }

    public bool getaorh()
    {
        return accuracyOrHappiness;
    }
    
    public int getMoney()
    {
        return money;
    }
}
