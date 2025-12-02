using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;

public class customerManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private customerScript currentCustomer;
    public static event Action tarotReading;
    public static event Action crystalReading;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        summonCustomer();
        StartCoroutine(choosePath());
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnEnable() //event listeners
    {
        roundManager.NewRound += newRound;
    }

    void OnDisable()
    {
        roundManager.NewRound -= newRound;
    }

    void summonCustomer() //instantiates a new customer
    {
        GameObject newCust = Instantiate(customerPrefab);
        currentCustomer = newCust.GetComponent<customerScript>();
    }

    IEnumerator choosePath() //starts a new round accorind to the cutomer's desires
    {
        yield return new WaitForSeconds(1f);

        if (getTarotOrCrystal())
        {
            tarotReading?.Invoke();
            if (currentCustomer.getaorh())
            {
                customerDialogue(2);
            }
            else
            {
                customerDialogue(0);
            }
            
        }
        else
        {
            crystalReading?.Invoke();
            if (currentCustomer.getaorh())
            {
                customerDialogue(3);
            }
            else
            {
                customerDialogue(1);
            }
            
        }
    }

    void newRound() //just summons a new customer and sets the right path
    {
        Destroy(currentCustomer.gameObject);
        summonCustomer();
        StartCoroutine(choosePath());
    }

    public void customerDialogue(int pos) //sets the customer's dialogue text
    {
        string textToDisplay = currentCustomer.getDialogueOption(pos);
        dialogueText.SetText(textToDisplay);
    }

    //getters for other scripts
    public int getCurrentCustomerHappienss()
    {
        return currentCustomer.getHappiness();
    }

    public bool getTarotOrCrystal()
    {
        return currentCustomer.gettorc();
    }

    public int payThePsychic() //retunrs the money the customer is willing to pay
    {
        if (currentCustomer.getHappiness() >= 100)
        {
            customerDialogue(9);
            return currentCustomer.getMoney();
        }
        else
        {
            customerDialogue(10);
            return currentCustomer.getMoney() / 2;
        }
    }

    public void updateCustomerHappiness(string whatHappened, bool PosOrNeg, bool crystal = false) //according to the answer, changes the customer's happiness (currently only works for Tarot Cards, maybe need a ploymorph?)
    {
        bool aorh = currentCustomer.getaorh();
        int happinessFactor = 10;
        if (crystal)
        {
            happinessFactor = 50;
        }

        if (whatHappened == "confused")
        {
            customerDialogue(8);
        }

        if (!aorh) //depending on what the customer cares about
        {
            if (PosOrNeg == true)
            {
                currentCustomer.AddHappiness(happinessFactor);
                print("+" + happinessFactor.ToString() + " happiness");
                customerDialogue(6);
            }
            else
            {
                currentCustomer.AddHappiness(-happinessFactor);
                print("-" + happinessFactor.ToString() + " happiness");
                customerDialogue(7);
            }
        }
        else
        {
            if (whatHappened == "correct")
            {
                currentCustomer.AddHappiness(happinessFactor);
                print("+" + happinessFactor.ToString() + " happiness");
                customerDialogue(4);
            }
            else if (whatHappened == "incorrect")
            {
                currentCustomer.AddHappiness(-happinessFactor);
                print("-" + happinessFactor.ToString() + " happiness");
                customerDialogue(5);
            }
        }
        //print("customer happiness: " + currentCustomer.getHappiness().ToString());
    }
}
