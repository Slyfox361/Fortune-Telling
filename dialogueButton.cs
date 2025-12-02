using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System;

public class dialogueButton : MonoBehaviour
{
    [SerializeField] private Button selfBtn;
    [SerializeField] private int buttonNum;
    [SerializeField] private string textToDisplay;
    [SerializeField] private TMP_Text textObj;
    [SerializeField] private Image selfImage;
    public static event Action<bool> deactivateDialogue;
    public static event Action<int> sendDialogueOption;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selfBtn.onClick.AddListener(TaskOnClick);
    }
    
    void setAppearance(bool torf) //sets it to visible or invisible
    {
        selfImage.enabled = torf;
        textObj.enabled = torf;
    }

    void OnEnable() //event listeners
    {
        tarotCardsManagerScript.activateDialogue += setUpDialogue;
        deactivateDialogue += setAppearance;
    }

    void OnDisable()
    {
        tarotCardsManagerScript.activateDialogue -= setUpDialogue;
        deactivateDialogue -= setAppearance;
    }

    void setUpDialogue(string[][] options) //sets the button's dialogue based on the assigned number
    {
        //print("Given meanings: " + (options == null).ToString());
        if (buttonNum == 0)
        {
            textToDisplay = "I, er... I'm not sure what that means...";
        }
        else
        {
            textToDisplay = "This card means: ";
            if (buttonNum == 1)
            {
                foreach (string meaning in options[0])
                {
                    textToDisplay += (meaning + ", ");
                }
            }
            else
            {
                foreach (string meaning in options[1])
                {
                    textToDisplay += (meaning + ", ");
                }
            }
            textToDisplay = textToDisplay.Substring(0, textToDisplay.Length - 2);
        }

        textObj.SetText(textToDisplay);
        setAppearance(true);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void TaskOnClick() //events to send the details and to hide all buttons
    {
        //print(textObj.text);
        deactivateDialogue?.Invoke(false);
        sendDialogueOption?.Invoke(buttonNum);
        
    }
    
    public void setButtonNumber(int bn) //used to randomise the button's answers
    {
        buttonNum = bn;
    }
}
