using UnityEngine;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;

//struct as it is immutable
public struct tarotCard //custom structure to store the cards (instead of using a ton of gameobjects)
{
    private string name; //name of the card
    private Sprite image; //the image of the card
    private string[][] meanings; //a list of lists to store the meanings [0] is normal, [1] is reversed (cause some cards are just evil)
    private int reversed; //whether the card is normal or reversed as an integer to use as an index for meanings
    public bool positiveOrNegative; //whether the upright meanings are generally positive or negative

    public tarotCard(string n, Sprite i, string[][] m, int r, bool p) //sets all the fields
    {
        name = n;
        image = i;
        meanings = m;
        reversed = r;
        positiveOrNegative = p;
    }

    //lots of getters and setters
    public string GetName()
    {
        return name;
    }

    public string[][] GetMeanings()
    {
        return meanings;
    }

    public Sprite GetImage()
    {
        return image;
    }

    public int GetReversed()
    {
        return reversed;
    }

    public void SetReversed(int r)
    {
        reversed = r;
    }

    public bool getPosOrNeg()
    {
        return positiveOrNegative;
    }
}


public class tarotCardsManagerScript : MonoBehaviour
{
    private Stack<tarotCard> tarotCardsStack; //stack of the cards struct
    private System.Random rng = new System.Random(); //for better random
    private int numOfCards; //just so i can mess with the number
    [SerializeField] private GameObject cardPrefab; //used to instatiate the cards
    [SerializeField] private Vector3[] cardPositions; //to store where the cards will be placed in the cross
    public static event Action<string[][]> activateDialogue; //event to activate the ui buttons
    private tarotCard drawncard; //to allow other methods to use this until it moves on
    [SerializeField] private dialogueButton[] buttons; //just to swap them around
    private int totalDrawnCards = 0; //to keep track of the drawn cards
    [SerializeField] private customerManagerScript custManager; //to work with the customers
    [SerializeField] private psychicManagerScript psyManager; //to work with the customers
    [SerializeField] private roundManager roundManager; //to sort the rounds
    [SerializeField] private int correctAnswers; //counts how many tarot meanings were correct
    [SerializeField] private Transform cameraPos;

    //these are for listening for events
    void OnEnable()
    {
        dialogueButton.sendDialogueOption += checkDialogue;
        customerManagerScript.tarotReading += startTarots;
    }

    void OnDisable()
    {
        dialogueButton.sendDialogueOption -= checkDialogue;
        customerManagerScript.tarotReading -= startTarots;
    }

    void startTarots() //starts the tarot cards
    {
        numOfCards = 78;
        correctAnswers = 0;
        cameraPos.position = new Vector3(0,0,-10);
        makeCardList();
        shuffleCards();
        PosInCardsLayout();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void makeCardList() //take data from a csv of all the cards and adds them to the list of structs
    {
        //reading the csv file
        string path = Application.dataPath + "/myStuff/cardsStuff/tarotCardsData.csv";
        string[] lines = File.ReadAllLines(path);
        tarotCardsStack = new Stack<tarotCard>();

        foreach (string line in lines)
        {
            string[] values = line.Split(","); //splits the columns
            string[] meaningssep1 = values[1].Split(" - "); //splits the meanings
            string[] meaningssep2 = values[2].Split(" - ");
            bool posorneg = true;
            if (values[4] == "TRUE") //changes the string TRUE or FALSE to a boolean
            {
                posorneg = true;
            }
            else
            {
                posorneg = false;
            }

            tarotCardsStack.Push(new tarotCard(
                values[0],
                Resources.Load<Sprite>(values[3]),
                new string[][] { meaningssep1, meaningssep2 },
                1,
                posorneg
            )); //adding a new card to the stack
        }
    }

    void shuffleCards() //mixes the cards up, including whether they are reversed or not
    {
        List<tarotCard> listofcards = tarotCardsStack.ToList();

        for (int oldI = 0; oldI < numOfCards; oldI++)
        {
            int newI = UnityEngine.Random.Range(0 + oldI, numOfCards);

            int r = rng.Next(0, 2);

            tarotCard temp = listofcards[oldI];
            temp.SetReversed(r);
            listofcards[oldI] = listofcards[newI];
            listofcards[newI] = temp;
        }

        tarotCardsStack = new Stack<tarotCard>(listofcards);
    }

    public void PosInCardsLayout() //will set the card spawning and dialogue options in motion
    {
        //print(debugMessage);
        drawncard = DrawCard(cardPositions[totalDrawnCards], totalDrawnCards);
        print(drawncard.GetName());
        swapButtonsAround();
        activateDialogue?.Invoke(drawncard.GetMeanings());
    }

    void checkDialogue(int btn) //recieves the data selected from the dialogue options and handles it
    {
        switch (btn)
        {
            case 0:
                print("confused option");
                custManager.updateCustomerHappiness("confused", false);
                break;
            case 1:
                if (drawncard.GetReversed() == 0)
                {
                    print("yay correct!");
                    custManager.updateCustomerHappiness("correct", drawncard.getPosOrNeg());
                    correctAnswers++;
                }
                else
                {
                    print("nope!");
                    custManager.updateCustomerHappiness("incorrect", drawncard.getPosOrNeg());
                }
                break;
            case 2:
                if (drawncard.GetReversed() == 1)
                {
                    print("yay correct!");
                    custManager.updateCustomerHappiness("correct", drawncard.getPosOrNeg());
                    correctAnswers++;
                }
                else
                {
                    print("nope!");
                    custManager.updateCustomerHappiness("incorrect", drawncard.getPosOrNeg());
                }
                break;
        }

        if (totalDrawnCards < 10) //checking if all the cards have been drawn
        {
            PosInCardsLayout();
        }
        else 
        {
            print(correctAnswers.ToString() + "/10");
            print("Customer happiness: " + custManager.getCurrentCustomerHappienss().ToString());
            endTarots();
        }
    }
    
    void endTarots() //handles the end of the tarot cards
    {
        if (correctAnswers < 5) //checking if the 'spirits are displeased' (less than half correct)
        {
            psyManager.updateLives(-1);
        }
        else if (correctAnswers > 7)
        {
            psyManager.updateLives(1);
        }
        psyManager.updateMoney(custManager.payThePsychic()); //paying accoridng to the customer's happiness

        GameObject[] allcards = GameObject.FindGameObjectsWithTag("card"); //removing all the card game objects
        foreach (GameObject card in allcards)
        {
            Destroy(card);
        }
        makeCardList(); //resetting the stack
        shuffleCards();
        totalDrawnCards = 0;

        if (psyManager.getLives() <= 0)
        {
            roundManager.endRounds();
        }
        else
        {
            roundManager.startNewRound(); //continues to the next round
        }

        
    }

    tarotCard DrawCard(Vector3 pos, int i) //instantiates the card on the top of the stack and sets its sprite and position
    {
        int index = UnityEngine.Random.Range(0, numOfCards);

        tarotCard returncard = tarotCardsStack.Pop();

        GameObject newcard = Instantiate(cardPrefab);
        newcard.transform.position = pos;
        if (i == 1) //rotates the card if it's in position 2
        {
            newcard.transform.eulerAngles = new Vector3(0, 0, -90f);
        }
        SpriteRenderer newcardren = newcard.GetComponent<SpriteRenderer>();
        newcardren.sprite = returncard.GetImage();

        if (returncard.GetReversed() == 1)
        {
            newcardren.flipY = true;
        }

        totalDrawnCards++;
        return returncard;
    }

    void swapButtonsAround() //mixes up the buttons
    {
        List<int> numbers = new List<int> { 0, 1, 2 };
        foreach (dialogueButton btn in buttons)
        {
            int index = UnityEngine.Random.Range(0, numbers.Count);
            btn.setButtonNumber(numbers[index]);
            numbers.RemoveAt(index);
        }
    }

    /*
    void debugDisplayCardList() //just to check it all works in the console
    {
        foreach (tarotCard card in tarotCardsStack)
        {
            print(card.GetName() + " sprite -> " + card.GetImage().name);
            foreach (string[] meaningList in card.GetMeanings())
            {
                foreach (string meaning in meaningList)
                {
                    print(meaning);
                }
            }
        }
    }
    */
}
