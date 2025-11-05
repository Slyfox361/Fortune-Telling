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

    void OnEnable()
    {
        roundManager.NewRound += newRound;
    }

    void OnDisable()
    {
        roundManager.NewRound -= newRound;
    }

    void summonCustomer()
    {
        GameObject newCust = Instantiate(customerPrefab);
        currentCustomer = newCust.GetComponent<customerScript>();
    }

    IEnumerator choosePath()
    {
        yield return new WaitForSeconds(1f);

        if (getTarotOrCrystal())
        {
            tarotReading?.Invoke();
            customerDialogue(0);
        }
        else
        {
            crystalReading?.Invoke();
            customerDialogue(1);
        }
    }

    void newRound()
    {
        Destroy(currentCustomer.gameObject);
        summonCustomer();
        StartCoroutine(choosePath());
    }

    public void customerDialogue(int pos)
    {
        string textToDisplay = currentCustomer.getDialogueOption(pos);
        dialogueText.SetText(textToDisplay);
    }

    public int getCurrentCustomerHappienss()
    {
        return currentCustomer.getHappiness();
    }

    public bool getTarotOrCrystal()
    {
        return currentCustomer.gettorc();
    }

    public int payThePsychic()
    {
        if (currentCustomer.getHappiness() >= 100)
        {
            return currentCustomer.getMoney();
        }
        else
        {
            return currentCustomer.getMoney() / 2;
        }
    }

    public void updateCustomerHappiness(string whatHappened, bool PosOrNeg)
    {
        bool aorh = currentCustomer.getaorh();

        if (whatHappened == "confused")
        {
            customerDialogue(6);
        }

        if (!aorh)
        {
            if (PosOrNeg == true)
            {
                currentCustomer.AddHappiness(10);
                print("+10 happiness");
                customerDialogue(4);
            }
            else
            {
                currentCustomer.AddHappiness(-10);
                print("-10 happiness");
                customerDialogue(5);
            }
        }
        else
        {
            if (whatHappened == "correct")
            {
                currentCustomer.AddHappiness(10);
                print("+10 happiness");
                customerDialogue(2);
            }
            else if (whatHappened == "incorrect")
            {
                currentCustomer.AddHappiness(-10);
                print("-10 happiness");
                customerDialogue(3);
            }
        }
    }
}
