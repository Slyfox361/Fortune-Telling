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
        setAppearance(false);
    }
    
    void setAppearance(bool torf)
    {
        selfImage.enabled = torf;
        textObj.enabled = torf;
    }

    void OnEnable()
    {
        tarotCardsManagerScript.activateDialogue += setUpDialogue;
        deactivateDialogue += setAppearance;
    }

    void OnDisable()
    {
        tarotCardsManagerScript.activateDialogue -= setUpDialogue;
        deactivateDialogue -= setAppearance;
    }

    void setUpDialogue(string[][] options)
    {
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

    void TaskOnClick()
    {
        print(textObj.text);
        setAppearance(false);
        sendDialogueOption?.Invoke(buttonNum);
        deactivateDialogue?.Invoke(false);
    }
    
    public void setButtonNumber(int bn)
    {
        buttonNum = bn;
    }
}
