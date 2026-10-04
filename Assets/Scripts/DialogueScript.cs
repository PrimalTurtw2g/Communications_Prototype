using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.InputSystem;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueScript : MonoBehaviour
{
    private string sampleText;
    private string sampleText2;
    private string sampleText2b;
    private string sampleText3;
    private string sampleText3b;
    private string[] sampleTextArray;
    private string[] sampleTextArray2;
    private string[] sampleTextArray3;
    private string[][] sampleTextArrayArray;
    private string[] loopArray;
    private int loopNum;
    private string displayText;
    public GameObject textObject;
    InputAction clickAction;
    private bool textIsFinished;
    public GameObject bookButton;
    public GameObject bookObject;
    public GameObject backgroundObject;
    public GameObject npc1Object;
    public GameObject option1Button;
    public GameObject option2Button;
    public GameObject option3Button;
    public SpriteRenderer spriteRenderer;
    public GameObject startButton;
    public GameObject optionsPanel;
    public GameObject timerObject;
    public GameObject timerBoxObject;
    private bool timeActive;
    private int optionNum;
    private option[] option1Array = new option[3];
    private option[] option2Array = new option[3];
    private option[] option3Array = new option[3];
    private option[][] optionsArrayArray = new option[3][];
    private int npcNum = 0;
    private int score = 0;
    public int timeNum;
    public GameObject finishObject;
    private string npc1response1a;
    private string npc1response2a;
    private string npc1response3a;
    private string npc1response3b;
    private string npc1responseTimeout;
    private string[] npc1response1array;
    private string[] npc1response2array;
    private string[] npc1response3array;
    private string[] npc1responseTimeoutArray;
    private characterStruct[] npcArray = new characterStruct[3];
    private bool textState;
    public TMP_FontAsset pixelFont;
    public TMP_FontAsset wingdingsFont;
    public GameObject nextTextButton;
    public GameObject previousTextButton;
    public GameObject npcNameBox;
    public struct characterStruct
    {
        public GameObject characterObject;
        public string[][] responseArray;
    }

    public struct option
    {
        public string optionText;
        public bool isCorrect;
    }
    // Start is called before the first frame update
    void Awake()
    {
        sampleText = "hi, i’m wenda.. nice to meet you. sorry i am a bit flushed, i just ran here straight from work! so… do you have a job?";
        sampleText2 = "nice. i'm working an internship right now. takes up a lot of my time but it’s worth it.";
        sampleText2b = "whenever i have time off i just chill with my cat, she’s the best. do you like cats?";
        sampleText3  = "gemini! yeah she’s the best. we spend most our evenings watching late night tv, popcorn and hot whiskey…";
        sampleText3b = "calms me down after a long day. how do you spend your evenings?";
        npc1response1a = "I'm not a fan of Solomon. I hate chess";
        npc1response2a = "I would love to have tea with her and hear her stories!";
        npc1response3a = "Rat King is overrated. I don't get the hype.";
        npc1response3b = "Yeah he's a rat, so what?";
        npc1responseTimeout = "Uhh sorry I forgot I need to go uh... Do something else. Goodbye.";
        npc1response1array = new string[] { npc1response1a};
        npc1response2array = new string[] { npc1response2a };
        npc1response3array = new string[] { npc1response3a, npc1response3b };
        npc1responseTimeoutArray = new string[] { npc1responseTimeout };
        characterStruct morsecodeNPC = ConstructNPC(npc1response1array, npc1response2array, npc1response3array, npc1responseTimeoutArray);
        npcArray[0] = morsecodeNPC;
        sampleTextArray = new string[1];
        sampleTextArray2 = new string[2];
        sampleTextArray3 = new string[2];
        sampleTextArrayArray = new string[3][];
        sampleTextArray[0] = sampleText;
        sampleTextArray2[0] = sampleText2;
        sampleTextArray2[1] = sampleText2b;
        sampleTextArray3[0] = sampleText3;
        sampleTextArray3[1] = sampleText3b;
        sampleTextArrayArray[0] = sampleTextArray;
        sampleTextArrayArray[1] = sampleTextArray2;
        sampleTextArrayArray[2] = sampleTextArray3;
        clickAction = InputSystem.actions.FindAction("Interact");
        loopNum = 0;
        spriteRenderer = npc1Object.GetComponent<SpriteRenderer>();
        option npc1option1 = ConstructOption(false, "chat what is a job?");
        option1Array[0] = npc1option1;
        option npc1option2 = ConstructOption(true, "i work part-time yeah!");
        option1Array[1] = npc1option2;
        option npc1option3 = ConstructOption(false, "i work with your mom lol");
        option1Array[2] = npc1option3;
        option npc2option1 = ConstructOption(false, "i love killing cats ahaha");
        option2Array[0] = npc2option1;
        option npc2option2 = ConstructOption(false, "dogs are better than cats xd");
        option2Array[1] = npc2option2;
        option npc2option3 = ConstructOption(true, "i love cats, what's her name?");
        option2Array[2] = npc2option3;
        option npc3option1 = ConstructOption(false, "i can’t say i remember most my evenings");
        option3Array[0] = npc3option1;
        option npc3option2 = ConstructOption(true, "i like to relax at home, take it easy");
        option3Array[1] = npc3option2;
        option npc3option3 = ConstructOption(false, "club, another club, bus, no sleep");
        option3Array[2] = npc3option3;

        optionsArrayArray[0] = option1Array;
        optionsArrayArray[1] = option2Array;
        optionsArrayArray[2] = option3Array;
    }

    // Update is called once per frame
    void Update()
    {
        if (clickAction.IsPressed())
        {
            //Debug.Log("Left click");
            MouseClicked();
        }
    }

    public void StartGame()
    {
        StartCoroutine(Game(1f));
    }

    IEnumerator Game(float waitTime)
    {
        startButton.SetActive(false);
        for (int i = 0; i < (waitTime * 100); i++)
        {
            yield return new WaitForSeconds(0.01f);
        }
        Debug.Log("Game started");
        StartCoroutine(FadeNPC(1f, 0.01f, 0f, 1f));
    }

    public void SpawmNPC()
    {

    }

    IEnumerator FadeNPC(float waitTime, float incrementNum, float startNum, float endNum)
    {
        float colourNum = startNum;
        //Debug.Log(spriteRenderer.color);
        for (int i = 0; i < 100; i++)
        {
            spriteRenderer.color = new Color(255, 255, 255, colourNum);
            colourNum = colourNum + incrementNum;
            yield return new WaitForSeconds(0.005f);
        }
        spriteRenderer.color = new Color(255, 255, 255, endNum);
        for (int i = 0; i < (waitTime * 100); i++)
        {
            yield return new WaitForSeconds(0.01f);
        }
        if (npcNum < 3)
        {
            npcNameBox.SetActive(true);
            textObject.GetComponent<TMP_Text>().font = wingdingsFont;
            StartCoroutine(TextAnimation(sampleTextArray, false));
        }
        else if (npcNum >= 3)
        {
            FinishGame();
        }
    }

    public void FinishGame()
    {
        TMP_Text[] finishText = finishObject.GetComponentsInChildren<TMP_Text>();
        finishText[1].text = "You got " + score + " out of 1\n" +
            "dates successful!";
        StopCoroutine(Timer(0));
        timerBoxObject.SetActive(false);
        finishObject.SetActive(true);
    }

    IEnumerator SlideOptions(bool isVisible)
    {
        float num = 0;
        float num2 = 9;
        RectTransform optionsPanelRect = optionsPanel.GetComponent<RectTransform>();
        if (!isVisible)
        {
            num = 1;
        }
        else if (isVisible)
        {
            num = -1;
        }
        for (int i = 0; i < 140; i++)
        {
            //optionsPanel.transform.position = new Vector3(transform.position.x + 3, transform.position.y, transform.position.z);
            optionsPanelRect.anchoredPosition = new Vector2(optionsPanelRect.anchoredPosition.x - (num2 * num), optionsPanelRect.anchoredPosition.y);
            npc1Object.transform.position = new Vector2(npc1Object.transform.position.x - ((num2 * num) / 80), npc1Object.transform.position.y);
            backgroundObject.transform.position = new Vector3(backgroundObject.transform.position.x - ((num2 * num) / 80), backgroundObject.transform.position.y, backgroundObject.transform.position.z);
            num2 = (num2 - 0.012f) * 0.975f;
            yield return new WaitForSeconds(0.0025f);
        }
        if (isVisible)
        {
            //StartCoroutine(FadeNPC(1f, -0.01f, 1f, 0f));
        }
        else if (!isVisible)
        {
            EndDialogue();
        }
    }

    public void NumberStep(float distance, float amount)
    {
        float num1 = distance / amount;
        //float num2 = ;
    }

    public void MouseClicked()
    {
        if (textIsFinished)
        {
            textIsFinished = false;
            loopArray = sampleTextArrayArray[npcNum];
            textState = false;
            StartCoroutine(TextAnimation(loopArray, textState));
        }
    }

    public void StartDialogue()
    {
        bookButton.SetActive(false);
        loopNum = 0;
    }

    public void EndDialogue()
    {
        timeActive = true;
        previousTextButton.SetActive(true);
        //StartCoroutine(Timer(300));
        timeNum = 300;
        timerObject.SetActive(true);
        bookButton.SetActive(true);
        loopNum = 0;
    }

    public void NextText()
    {
        if (textObject.GetComponent<TMP_Text>().text == sampleTextArrayArray[npcNum][0])
        {
            textObject.GetComponent<TMP_Text>().text = sampleTextArrayArray[npcNum][1];
            previousTextButton.SetActive(true);
            nextTextButton.SetActive(false);
        }
    }

    public void PreviousText()
    {
        if (textObject.GetComponent<TMP_Text>().text == sampleTextArrayArray[npcNum][1])
        {
            textObject.GetComponent<TMP_Text>().text = sampleTextArrayArray[npcNum][0];
            previousTextButton.SetActive(false);
            nextTextButton.SetActive(true);
        }
    }

    public void NextDialogue()
    {
        StartCoroutine(TextAnimation(sampleTextArray, false));
    }

    // This numerator will take in an array of strings. It will loop each ""time for each string. Only when the last string is finished printing will the buttons re-enable.
    IEnumerator TextAnimation(string[] stringArray, bool isTalking)
    {
        textState = isTalking;
        Debug.Log("isTalking: " + isTalking);
        textIsFinished = false;
        loopArray = stringArray;
        displayText = "";
        textObject.GetComponent<TMP_Text>().text = displayText;
        //Debug.Log(stringArray);
        //Debug.Log(loopNum);
        
        if (loopNum < stringArray.Length)
        {
            for (int i = 0; i < stringArray[loopNum].Length; i++)
            {
                displayText = displayText + stringArray[loopNum][i];
                textObject.GetComponent<TMP_Text>().text = displayText;
                yield return new WaitForSeconds(0.025f);
            }
            textIsFinished = true;
            loopNum++;
        }
        else if (loopNum == stringArray.Length)
        {
            Debug.Log("isTalking: " + isTalking);
            if (!isTalking)
            {
                /*
                option1Button.GetComponentInChildren<TMP_Text>().text = option1Array[0].optionText;
                option2Button.GetComponentInChildren<TMP_Text>().text = option1Array[1].optionText;
                option3Button.GetComponentInChildren<TMP_Text>().text = option1Array[2].optionText;
                */
                option1Button.GetComponentInChildren<TMP_Text>().text = optionsArrayArray[npcNum][0].optionText;
                option2Button.GetComponentInChildren<TMP_Text>().text = optionsArrayArray[npcNum][1].optionText;
                option3Button.GetComponentInChildren<TMP_Text>().text = optionsArrayArray[npcNum][2].optionText;
                textObject.GetComponent<TMP_Text>().text = sampleTextArrayArray[npcNum][sampleTextArrayArray[npcNum].Length - 1];
                StartCoroutine(SlideOptions(false));
            }
            else if (isTalking)
            {
                npcNameBox.SetActive(false);
                StartCoroutine(SlideOptions(false));
            }
        }
    }

    public void Option1()
    {
        optionNum = 0;
        CheckOptions();
    }

    public void Option2()
    {
        optionNum = 1;
        CheckOptions();
    }

    public void Option3()
    {
        optionNum = 2;
        CheckOptions();
    }

    public void CheckOptions()
    {
        bookObject.SetActive(false);
        previousTextButton.SetActive(false);
        nextTextButton.SetActive(false);
        bookButton.SetActive(false);
        StopCoroutine(Timer(0));
        timerBoxObject.SetActive(false);
        Debug.Log("Check Options");
        Debug.Log("optionNum: " + optionNum);
        //textObject.GetComponent<TMP_Text>().font = pixelFont;
        //StartCoroutine(TextAnimation(npcArray[npcNum].responseArray[optionNum], true));
        if (optionNum == 3)
        {

        }
        else if (optionsArrayArray[npcNum][optionNum].isCorrect == false)
        {
            FinishGame();
        }
        else if (optionsArrayArray[npcNum][optionNum].isCorrect == true)
        {
            StartCoroutine(SlideOptions(true));
            npcNum++;
            if (npcNum == 3)
            {
                score++;
                FinishGame();
            }
            else
            {
                StartCoroutine(TextAnimation(sampleTextArrayArray[npcNum], true));
                //score++;
            }
        }
    }
    public characterStruct ConstructNPC(string[] stringArray1, string[] stringArray2, string[] stringArray3, string[] stringArray4)
    {
        characterStruct npc = new characterStruct();
        npc.responseArray = new string[4][];
        npc.responseArray[0] = stringArray1;
        npc.responseArray[1] = stringArray2;
        npc.responseArray[2] = stringArray3;
        npc.responseArray[3] = stringArray4;
        return npc;
    }

    public string[] ConstructResponse(int arrayLength, string string1)
    {
        string[] stringArray = new string[arrayLength];
        for (int i = 0; i < arrayLength; i++)
        {

        }
        return stringArray;
    }

    public option ConstructOption(bool isCorrect, string text)
    {
        option option = new option();
        option.optionText = text;
        option.isCorrect = isCorrect;
        return option;
    }

    IEnumerator Timer(int time)
    {
        timerBoxObject.SetActive(true);
        if (timeActive)
        {
            for (int timeNum = time; timeNum >= 0; timeNum--)
            {
                Debug.Log("Time: " + timeNum);
                if (timeNum != 0)
                {
                    timerObject.GetComponent<TMP_Text>().text = "Time: " + timeNum;
                    yield return new WaitForSeconds(1f);
                }
                //Debug.Log("Time passed");
                else if (timeNum == 0)
                {
                    optionNum = 3;
                    CheckOptions();
                }
            }
        }
        else
        {
            timerBoxObject.SetActive(false);
            StopCoroutine(Timer(99));
        }
    }
}
