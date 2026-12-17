using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.InputSystem;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueScript : MonoBehaviour
{
    public AudioSource npcSound;
    public AudioSource npcSoundHigh;
    public AudioSource npcSoundLow;
    private AudioSource[] npcSoundArray = new AudioSource[3];

    private int[] timer1Array = new int[3];
    private int[] timer2Array = new int[3];
    private int[] timer3Array = new int[3];
    public int[][] timerArrayArray = new int[3][];
    private int timerAmount;

    //public int inputFieldNum = 0;
    private bool quickText = false;
    private int clickBufferInt = 0;
    private bool clickReady = false;
    private bool stopTimer = false;

    public GameObject button1_1;
    public GameObject button1_2;
    public GameObject button1_3;
    public GameObject button2_1;
    public GameObject button2_2;
    public GameObject button2_3;
    public GameObject button2_2b;
    public GameObject button2_3b;
    public GameObject button3_1;
    public GameObject button3_2;
    public GameObject button3_3;
    public GameObject button3_2b;
    public GameObject button3_3b;
    public GameObject button1;
    public GameObject button2;
    public GameObject button3;
    public GameObject[] button1Array = new GameObject[3];
    public GameObject[] button2Array = new GameObject[5];
    public GameObject[] button3Array = new GameObject[5];
    public GameObject[][] buttonArrayArray = new GameObject[3][];

    public GameObject highlight1_1;
    public GameObject highlight1_2;
    public GameObject highlight1_3;
    public GameObject highlight2_1;
    public GameObject highlight2_2;
    public GameObject highlight2_3;
    public GameObject highlight2_2b;
    public GameObject highlight2_3b;
    public GameObject highlight3_1;
    public GameObject highlight3_2;
    public GameObject highlight3_3;
    public GameObject highlight3_2b;
    public GameObject highlight3_3b;
    public GameObject highlight1;
    public GameObject highlight2;
    public GameObject highlight3;
    public GameObject[] highlight1Array = new GameObject[3];
    public GameObject[] highlight2Array = new GameObject[5];
    public GameObject[] highlight3Array = new GameObject[5];
    public GameObject[][] highlightArrayArray = new GameObject[3][];

    public GameObject block1_1;
    public GameObject block1_2;
    public GameObject block1_3;
    public GameObject block2_1;
    public GameObject block2_2;
    public GameObject block2_3;
    public GameObject block2_2b;
    public GameObject block2_3b;
    public GameObject block3_1;
    public GameObject block3_2;
    public GameObject block3_3;
    public GameObject block3_2b;
    public GameObject block3_3b;
    public GameObject block1;
    public GameObject block2;
    public GameObject block3;
    public GameObject[] block1Array = new GameObject[3];
    public GameObject[] block2Array = new GameObject[5];
    public GameObject[] block3Array = new GameObject[5];
    public GameObject[][] blockArrayArray = new GameObject[3][];

    private string sampleText;
    private string sampleText2;
    private string sampleText2b;
    private string sampleText3;
    private string sampleText3b;
    private string corneliaText1;
    private string corneliaText2;
    private string corneliaText3;
    private string corneliaText4;
    private string corneliaText5;
    private string corneliaText6;
    private string corneliaText7;
    private string corneliaText8;
    private string corneliaText9;
    private string corneliaText10;
    private string corneliaText11;
    private string corneliaText12;
    private string corneliaText13;
    private string morsecodeText1;
    private string morsecodeText2;
    private string morsecodeText3;
    private string morsecodeText4;
    private string morsecodeText5;
    private string[] corneliaTextArray1;
    private string[] corneliaTextArray2;
    private string[] corneliaTextArray3;
    private string[] corneliaTextArray4;
    private string[][] corneliaTextArrayArray;
    private string[] sampleTextArray;
    private string[] sampleTextArray2;
    private string[] sampleTextArray3;
    private string[][] sampleTextArrayArray;
    private string[] morsecodeTextArray1;
    private string[] morsecodeTextArray2;
    private string[] morsecodeTextArray3;
    private string[][] morsecodeTextArrayArray;
    private string[][][] textArrayArrayArray;
    private string[] loopArray;
    private int loopNum;
    private string displayText;
    public GameObject textObject;
    InputAction clickAction;
    private bool textIsFinished;
    public GameObject bookButton;
    public GameObject bookObject;
    public GameObject backgroundObject;
    public GameObject npc0Object;
    public GameObject npc1Object;
    public GameObject npc2Object;
    public GameObject[] npcObjectArray;
    public GameObject option1Button;
    public GameObject option2Button;
    public GameObject option3Button;
    public SpriteRenderer spriteRenderer;
    public SpriteRenderer spriteRenderer2;
    public SpriteRenderer spriteRenderer3;
    public SpriteRenderer[] spriteRendererArray;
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
    private option[] corneliaOption1Array = new option[3];
    private option[] corneliaOption2Array = new option[3];
    private option[] corneliaOption3Array = new option[3];
    private option[][] corneliaOptionArrayArray = new option[3][];
    private option[] morsecodeOption1Array = new option[3];
    private option[] morsecodeOption2Array = new option[3];
    private option[] morsecodeOption3Array = new option[3];
    private option[][] morsecodeOptionArrayArray = new option[3][];
    private option[][][] optionArrayArrayArray = new option[4][][];
    private int npcNum = 0;
    private int roundNum = 0;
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
    public TMP_FontAsset morsecodeFont;
    public GameObject nextTextButton;
    public GameObject previousTextButton;
    public GameObject npcNameBox;
    private bool isTimerActive;
    public GameObject soundManagerObject;
    private AudioSource buttonAudioSource;
    public GameObject soundManagerObject2;
    private AudioSource buttonAudioSource2;
    public Animator corneliaAnimator;
    public Animator wingdingsAnimator;
    public Animator morsecodeAnimator;
    public Animator[] animatorArray;
    public GameObject polycule;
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
        npcSoundArray[0] = npcSound;
        npcSoundArray[1] = npcSoundHigh;
        npcSoundArray[2] = npcSoundLow;

        timer1Array[0] = 300;
        timer1Array[1] = 400;
        timer1Array[2] = 500;
        timer2Array[0] = 300;
        timer2Array[1] = 400;
        timer2Array[2] = 500;
        timer3Array[0] = 300;
        timer3Array[1] = 400;
        timer3Array[2] = 500;
        timerArrayArray[0] = timer1Array;
        timerArrayArray[1] = timer2Array;
        timerArrayArray[2] = timer3Array;
        //textIsFinished = true;

        button1Array[0] = button1_1;
        button1Array[1] = button1_2;
        button1Array[2] = button1_3;
        button2Array[0] = button2_1;
        button2Array[1] = button2_2;
        button2Array[2] = button2_3;
        Debug.Log(button2Array.Length);
        button2Array[3] = button2_2b;
        button2Array[4] = button2_3b;
        button3Array[0] = button3_1;
        button3Array[1] = button3_2;
        button3Array[2] = button3_3;
        button3Array[3] = button3_2b;
        button3Array[4] = button3_3b;
        buttonArrayArray[0] = button1Array;
        buttonArrayArray[1] = button2Array;
        buttonArrayArray[2] = button3Array;

        highlight1Array[0] = highlight1_1;
        highlight1Array[1] = highlight1_2;
        highlight1Array[2] = highlight1_3;
        highlight2Array[0] = highlight2_1;
        highlight2Array[1] = highlight2_2;
        highlight2Array[2] = highlight2_3;
        highlight2Array[3] = highlight2_2b;
        highlight2Array[4] = highlight2_3b;
        highlight3Array[0] = highlight3_1;
        highlight3Array[1] = highlight3_2;
        highlight3Array[2] = highlight3_3;
        highlight3Array[3] = highlight3_2b;
        highlight3Array[4] = highlight3_3b;
        highlightArrayArray[0] = highlight1Array;
        highlightArrayArray[1] = highlight2Array;
        highlightArrayArray[2] = highlight3Array;

        block1Array[0] = block1_1;
        block1Array[1] = block1_2;
        block1Array[2] = block1_3;
        block2Array[0] = block2_1;
        block2Array[1] = block2_2;
        block2Array[2] = block2_3;
        block2Array[3] = block2_2b;
        block2Array[4] = block2_3b;
        block3Array[0] = block3_1;
        block3Array[1] = block3_2;
        block3Array[2] = block3_3;
        block3Array[3] = block3_2b;
        block3Array[4] = block3_3b;
        blockArrayArray[0] = block1Array;
        blockArrayArray[1] = block2Array;
        blockArrayArray[2] = block3Array;

        animatorArray = new Animator[3];
        animatorArray[0] = corneliaAnimator;
        animatorArray[1] = wingdingsAnimator;
        animatorArray[2] = morsecodeAnimator;
        buttonAudioSource = soundManagerObject.GetComponent<AudioSource>();
        buttonAudioSource2 = soundManagerObject2.GetComponent<AudioSource>();
        npcObjectArray = new GameObject[3];
        npcObjectArray[0] = npc0Object;
        npcObjectArray[1] = npc1Object;
        npcObjectArray[2] = npc2Object;
        spriteRenderer = npc0Object.GetComponent<SpriteRenderer>();
        spriteRenderer2 = npc1Object.GetComponent<SpriteRenderer>();
        spriteRenderer3 = npc2Object.GetComponent<SpriteRenderer>();
        spriteRendererArray = new SpriteRenderer[3];
        spriteRendererArray[0] = spriteRenderer;
        spriteRendererArray[1] = spriteRenderer2;
        spriteRendererArray[2] = spriteRenderer3;
        sampleText = "hi, i’m wenda.. nice to meet you. sorry i am a bit flushed, i just ran here straight from work! so… do you have a job?";
        sampleText2 = "nice. i'm working an internship right now. takes up a lot of my time but it’s worth it.";
        sampleText2b = "whenever i have time off i just chill with my cat, she’s the best. do you like cats?";
        sampleText3  = "gemini! yeah she’s the best. we spend most our evenings watching late night tv, popcorn and hot whiskey";
        sampleText3b = "calms me down after a long day. how do you spend your evenings?";
        corneliaText1 = "Oh, hey there! First time being here?";
        corneliaText2 = "Yeah, I guessed that, you just have that look about you.";
        corneliaText3 = "This speed date night might be a little different to the ones you're used to. ";
        corneliaText4 = "Every date you're sat with will be speaking in a different language.";
        corneliaText5 = "Nothing you can’t work out though! That’s the point, y’know, meet some… interesting individuals!";
        corneliaText6 = "And you look like a quick learner.";
        corneliaText7 = "Here, I can introduce you to how this usually goes down. I’ll be your first date! Lucky you, huh?";
        corneliaText8 = "Don’t be nervous, have this notebook, and you’ll get on just fine! ";
        corneliaText9 = "Just answer my questions and we can get to know each other! I’ll try go easy.";
        corneliaText10 = "(Each question you are presented has one correct option, decipher them and select the right one! Or else you fail the date and move on to the next)";
        corneliaText11 = "Pb qdph lv Fruqhold. L kdyh ehhq krvwlqj wklv vshhg gdwlqj hyhqw hyhub bhdu iru wkuhh bhduv! Gr brx olnh wkh yhqxh?";
        corneliaText12 = "Jrrg wr khdu. Pb dxqw rzqv wkh sodfh, vr vkh zrxog eh kdssb wr khdu wkdw. Vr, duh brx vlqjoh?";
        corneliaText13 = "Zkdw d shuihfw sodfh iru brx wr eh dw wkhq! Brx’uh suhwwb jrrg dw wklv, L’p lpsuhvvhg. L wklqn brx duh uhdgb wr jr, odvw txhvwlrq… zloo brx exb ph d gulqn iru ehlqj vxfk d jrrg krvw?     (dqg gdwh!)";
        morsecodeText1 = "hi. the name is maurice. i study music, currently in a band. we play gigs now and then. are you into music?";
        morsecodeText2 = "good. its a dealbreaker for me if not. my total passion is music, that’s why i moved here,";
        morsecodeText3 = "the music scene is so diverse. do you have any hobbies or passions?";
        morsecodeText4 = "cool, im not one to stay at home often, i try to spend my weekends going club to club.";
        morsecodeText5 = "the nightlife here is pretty vibrant, i know some good spots too, i could show you if you’re into that?";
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
        corneliaTextArray1 = new string[10];
        corneliaTextArray2 = new string[1];
        corneliaTextArray3 = new string[1];
        corneliaTextArray4 = new string[1];
        corneliaTextArrayArray = new string[4][];
        corneliaTextArrayArray[0] = corneliaTextArray1;
        corneliaTextArrayArray[1] = corneliaTextArray2;
        corneliaTextArrayArray[2] = corneliaTextArray3;
        corneliaTextArrayArray[3] = corneliaTextArray4;
        corneliaTextArray1[0] = corneliaText1;
        corneliaTextArray1[1] = corneliaText2;
        corneliaTextArray1[2] = corneliaText3;
        corneliaTextArray1[3] = corneliaText4;
        corneliaTextArray1[4] = corneliaText5;
        corneliaTextArray1[5] = corneliaText6;
        corneliaTextArray1[6] = corneliaText7;
        corneliaTextArray1[7] = corneliaText8;
        corneliaTextArray1[8] = corneliaText9;
        corneliaTextArray1[9] = corneliaText10;
        corneliaTextArray2[0] = corneliaText11;
        corneliaTextArray3[0] = corneliaText12;
        corneliaTextArray4[0] = corneliaText13;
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
        morsecodeTextArray1 = new string[1];
        morsecodeTextArray2 = new string[2];
        morsecodeTextArray3 = new string[2];
        morsecodeTextArrayArray = new string[3][];
        morsecodeTextArray1[0] = morsecodeText1;
        morsecodeTextArray2[0] = morsecodeText2;
        morsecodeTextArray2[1] = morsecodeText3;
        morsecodeTextArray3[0] = morsecodeText4;
        morsecodeTextArray3[1] = morsecodeText5;
        morsecodeTextArrayArray[0] = morsecodeTextArray1;
        morsecodeTextArrayArray[1] = morsecodeTextArray2;
        morsecodeTextArrayArray[2] = morsecodeTextArray3;
        textArrayArrayArray = new string[3][][];
        textArrayArrayArray[0] = corneliaTextArrayArray;
        textArrayArrayArray[1] = sampleTextArrayArray;
        textArrayArrayArray[2] = morsecodeTextArrayArray;
        clickAction = InputSystem.actions.FindAction("Interact");
        loopNum = 0;
        option npc1option1 = ConstructOption(false, "chat what is a job?");
        option1Array[0] = npc1option1;
        option npc1option2 = ConstructOption(true, "i work part time yeah!");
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
        option cornelia1option1 = ConstructOption(false, "Just speak English??");
        corneliaOption1Array[0] = cornelia1option1;
        option cornelia1option2 = ConstructOption(true, "Bhv");
        corneliaOption1Array[1] = cornelia1option2;
        option cornelia1option3 = ConstructOption(false, "Qr");
        corneliaOption1Array[2] = cornelia1option3;
        option cornelia2option1 = ConstructOption(false, "I don’t get this at all.");
        corneliaOption2Array[0] = cornelia2option1;
        option cornelia2option2 = ConstructOption(true, "Bhv. L dp yhub, yhub vlqjoh.");
        corneliaOption2Array[1] = cornelia2option2;
        option cornelia2option3 = ConstructOption(false, "L dfwxdoob kdyh d zlih zdlwlqj dw krph iru ph.");
        corneliaOption2Array[2] = cornelia2option3;
        option cornelia3option1 = ConstructOption(false, "Rn L’p ilqlvkhg zlwk brx, qhaw gdwh zdlwhu! ");
        corneliaOption3Array[0] = cornelia3option1;
        option cornelia3option2 = ConstructOption(true, "L zloo. L jxhvv… ");
        corneliaOption3Array[1] = cornelia3option2;
        option cornelia3option3 = ConstructOption(false, "L zloo qrw…");
        corneliaOption3Array[2] = cornelia3option3;
        corneliaOptionArrayArray[0] = corneliaOption1Array;
        corneliaOptionArrayArray[1] = corneliaOption2Array;
        corneliaOptionArrayArray[2] = corneliaOption3Array;
        option morsecode1option1 = ConstructOption(true, "i like listening to music");
        morsecodeOption1Array[0] = morsecode1option1;
        option morsecode1option2 = ConstructOption(false, "i have no big interest to be honest");
        morsecodeOption1Array[1] = morsecode1option2;
        option morsecode1option3 = ConstructOption(false, "i like white noise and that’s about it");
        morsecodeOption1Array[2] = morsecode1option3;
        option morsecode2option1 = ConstructOption(false, "yeah, like doing your mom");
        morsecodeOption2Array[0] = morsecode2option1;
        option morsecode2option2 = ConstructOption(true, "i do, playing video games is up there.");
        morsecodeOption2Array[1] = morsecode2option2;
        option morsecode2option3 = ConstructOption(false, "you sound like a pretentious ass");
        morsecodeOption2Array[2] = morsecode2option3;
        option morsecode3option1 = ConstructOption(false, "that will cut into my bedtime");
        morsecodeOption3Array[0] = morsecode3option1;
        option morsecode3option2 = ConstructOption(false, "sounds like a headache waiting to happen");
        morsecodeOption3Array[1] = morsecode3option2;
        option morsecode3option3 = ConstructOption(true, "sounds like a good time");
        morsecodeOption3Array[2] = morsecode3option3;
        morsecodeOptionArrayArray[0] = morsecodeOption1Array;
        morsecodeOptionArrayArray[1] = morsecodeOption2Array;
        morsecodeOptionArrayArray[2] = morsecodeOption3Array;
        optionArrayArrayArray[1] = corneliaOptionArrayArray;
        optionArrayArrayArray[2] = optionsArrayArray;
        optionArrayArrayArray[3] = morsecodeOptionArrayArray;
    }

    // Update is called once per frame
    void Update()
    {
        if (clickAction.IsPressed())
        {
            if (clickBufferInt == 0)
            {
                //Debug.Log("Left click");
                MouseClicked();
                StartCoroutine(ClickBuffer());
            }
            else
            {
                clickBufferInt = 2;
            }
        }
    }

    IEnumerator ClickBuffer()
    {
        for (clickBufferInt = 2; clickBufferInt > 0; clickBufferInt--)
        {
            //Debug.Log("clickBufferInt: " + clickBufferInt);
            yield return new WaitForSeconds(0.01f);
        }
        clickBufferInt = 0;
    }

    public void StartGame()
    {
        buttonAudioSource.Play();
        buttonAudioSource2.Play();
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
        StartCoroutine(FadeNPC(1f, 0.01f, 0f, 1f, npcObjectArray[roundNum], roundNum));
    }

    public void SpawmNPC()
    {

    }

    IEnumerator FadeNPC(float waitTime, float incrementNum, float startNum, float endNum, GameObject npcObject, int roundNumber)
    {
        Debug.Log("Fading NPC");
        Debug.Log("roundNumber: " + roundNumber);
        if (startNum == 0f)
        {
            npcObjectArray[roundNumber].SetActive(true);
        }
        if (startNum == 1f)
        {
            npcNameBox.SetActive(false);
        }
        float colourNum = startNum;
        //Debug.Log(spriteRenderer.color);
        for (int i = 0; i < 100; i++)
        {
            spriteRendererArray[roundNumber].color = new Color(255, 255, 255, colourNum);
            colourNum = colourNum + incrementNum;
            yield return new WaitForSeconds(0.005f);
        }
        spriteRendererArray[roundNumber].color = new Color(255, 255, 255, endNum);
        if (startNum == 1f)
        {
            npcObjectArray[roundNumber].SetActive(false);
        }
        for (int i = 0; i < (waitTime * 100); i++)
        {
            yield return new WaitForSeconds(0.01f);
        }
        if (startNum == 0f)
        {
            clickReady = true;
        }
        //Debug.Log("HHHHHHHHHHHHHHHHHHHHHHHH" + roundNumber + "HHHH" + startNum);
        if (roundNumber < 1 && startNum == 0f)
        {
            Debug.Log("Pixel Font");
            npcNameBox.SetActive(true);
            npcNameBox.GetComponentInChildren<TMP_Text>().text = "Cornelia";
            textObject.GetComponent<TMP_Text>().font = pixelFont;
            StartCoroutine(TextAnimation(textArrayArrayArray[roundNumber][npcNum], false));
        }
        else if (roundNumber < 2 && startNum == 0f)
        {
            npcNameBox.SetActive(true);
            textObject.GetComponent<TMP_Text>().font = wingdingsFont;
            option1Button.GetComponentInChildren<TMP_Text>().font = wingdingsFont;
            option2Button.GetComponentInChildren<TMP_Text>().font = wingdingsFont;
            option3Button.GetComponentInChildren<TMP_Text>().font = wingdingsFont;
            npcNameBox.GetComponentInChildren<TMP_Text>().text = "Wenda";
            StartCoroutine(TextAnimation(textArrayArrayArray[roundNumber][npcNum], false));
        }
        else if (roundNumber < 3 && startNum == 0f)
        {
            npcNameBox.SetActive(true);
            textObject.GetComponent<TMP_Text>().font = morsecodeFont;
            option1Button.GetComponentInChildren<TMP_Text>().font = morsecodeFont;
            option2Button.GetComponentInChildren<TMP_Text>().font = morsecodeFont;
            option3Button.GetComponentInChildren<TMP_Text>().font = morsecodeFont;
            npcNameBox.GetComponentInChildren<TMP_Text>().text = "Maurice";
            StartCoroutine(TextAnimation(textArrayArrayArray[roundNumber][npcNum], false));
        }
        else if (startNum == 1f)
        {
            StartCoroutine(FadeNPC(1f, 0.01f, 0f, 1f, npcObjectArray[roundNum], roundNum));
        }
        else if (roundNumber >= 3)
        {
            FinishGame();
        }
    }

    public void FinishGame()
    {
        StopCoroutine(Timer(0));
        timerBoxObject.SetActive(false);
        if (score == 0)
        {
            polycule.SetActive(true);
        }
        else
        {
            TMP_Text[] finishText = finishObject.GetComponentsInChildren<TMP_Text>();
            finishText[1].text = "You got " + score + " out of 3\n" +
                "dates successful!";
            finishObject.SetActive(true);
        }
        
    }

    IEnumerator SlideOptions(bool isVisible)
    {
        float num = 0;
        float num2 = 9;
        RectTransform optionsPanelRect = optionsPanel.GetComponent<RectTransform>();
        if (!isVisible)
        {
            num = 1;
            clickReady = false;
        }
        else if (isVisible)
        {
            num = -1;
        }
        for (int i = 0; i < 140; i++)
        {
            //optionsPanel.transform.position = new Vector3(transform.position.x + 3, transform.position.y, transform.position.z);
            optionsPanelRect.anchoredPosition = new Vector2(optionsPanelRect.anchoredPosition.x - (num2 * num), optionsPanelRect.anchoredPosition.y);
            //Debug.Log("roundNum: " + roundNum);
            npcObjectArray[roundNum].transform.position = new Vector2(npcObjectArray[roundNum].transform.position.x - ((num2 * num) / 80), npcObjectArray[roundNum].transform.position.y);
            backgroundObject.transform.position = new Vector3(backgroundObject.transform.position.x - ((num2 * num) / 80), backgroundObject.transform.position.y, backgroundObject.transform.position.z);
            num2 = (num2 - 0.012f) * 0.975f;
            yield return new WaitForSeconds(0.0025f);
        }
        if (npcNum == 4)
        {
            textObject.GetComponent<TMP_Text>().text = "";
            StartCoroutine(FadeNPC(1f, -0.01f, 1f, 0f, npcObjectArray[roundNum], roundNum));
            roundNum++;
            npcNum = 0;
            if (roundNum == 3)
            {
                FinishGame();
            }
        }
        if (isVisible)
        {
            //StartCoroutine(FadeNPC(1f, -0.01f, 1f, 0f));
        }
        else if (!isVisible)
        {
            Debug.Log("End Dialogue");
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
            //loopArray = sampleTextArrayArray[npcNum];
            textState = false;
            //Debug.Log(loopNum);
            if (loopNum > 9)
            {
                //Debug.Log("loopNum 10");
                npcNum++;
                loopNum = 0;
            }
            int tempNum = npcNum;
            if (roundNum > 0 && npcNum > 0)
            {
                tempNum = npcNum - 1;
            }
            loopArray = textArrayArrayArray[roundNum][tempNum];
            //Debug.Log("roundNum: " + roundNum);
            //Debug.Log("npcNum: " + npcNum);
            StartCoroutine(TextAnimation(loopArray, textState));
        }
        else if (!textIsFinished && clickReady)
        {
            //Debug.Log("quickText = true");
            quickText = true;
        }
    }

    public void StartDialogue()
    {
        bookButton.SetActive(false);
        loopNum = 0;
    }

    public void EndDialogue()
    {
        //Debug.Log("buttonArrayArray[npcNum - 1].Length: " + buttonArrayArray[npcNum - 1].Length);
        Debug.Log("EndDialogue() roundNum: " + roundNum);
        Debug.Log("EndDialogue() npcNum: " + npcNum);
        Debug.Log("buttonArrayArray[roundNum].Length: " + buttonArrayArray[roundNum].Length);
        if (buttonArrayArray[roundNum].Length == 3 || npcNum == 1)
        {
            Debug.Log("Length = 3");
            buttonArrayArray[roundNum][npcNum - 1].SetActive(true);
            highlightArrayArray[roundNum][npcNum - 1].SetActive(true);
        }
        else if (buttonArrayArray[roundNum].Length > 3)
        {
            Debug.Log("Length = 5");
            buttonArrayArray[roundNum][npcNum + 1].SetActive(true);
            highlightArrayArray[roundNum][npcNum + 1].SetActive(true);
        }
            timeActive = true;
        int tempNum = roundNum;
        if (roundNum > 1)
        {
            tempNum = roundNum - 1;
        }
        //Debug.Log("tempNum: " + tempNum);
        //Debug.Log("roundNum: " + roundNum);
        //Debug.Log("npcNum: " + npcNum);
        if (textArrayArrayArray[tempNum + 1][npcNum - 1].Length > 1 && roundNum > 0)
        {
            previousTextButton.SetActive(true);
        }
        timeNum = 10;
        timerBoxObject.SetActive(true);
        if (!isTimerActive)
        {
            //Debug.Log("Timer started");
            //Debug.Log("Timer this round: " + timerArrayArray[roundNum][npcNum - 1]);
            StartCoroutine(Timer(timerArrayArray[roundNum][npcNum - 1]));
            timerAmount = timerArrayArray[roundNum][npcNum - 1];
        }
        isTimerActive = true;
        bookButton.SetActive(true);
        loopNum = 0;
    }

    public void NextText()
    {
        buttonAudioSource.Play();
        int tempNum = npcNum;
        if (roundNum > 0)
        {
            tempNum = npcNum - 1;
        }
        if (textObject.GetComponent<TMP_Text>().text == textArrayArrayArray[roundNum][tempNum][0])
        {
            buttonArrayArray[roundNum][tempNum].SetActive(false);
            buttonArrayArray[roundNum][tempNum + 2].SetActive(true);
            highlightArrayArray[roundNum][tempNum].SetActive(false);
            highlightArrayArray[roundNum][tempNum + 2].SetActive(true);
            blockArrayArray[roundNum][tempNum].SetActive(false);
            blockArrayArray[roundNum][tempNum + 2].SetActive(true);
            textObject.GetComponent<TMP_Text>().text = textArrayArrayArray[roundNum][tempNum][1];
            previousTextButton.SetActive(true);
            nextTextButton.SetActive(false);
        }
    }

    public void PreviousText()
    {
        buttonAudioSource.Play();
        Debug.Log("roundNum: " + roundNum);
        Debug.Log("npcNum: " + npcNum);
        int tempNum = npcNum;
        if (roundNum > 0)
        {
            tempNum = npcNum - 1;
        }
        if (textObject.GetComponent<TMP_Text>().text == textArrayArrayArray[roundNum][tempNum][1])
        {
            buttonArrayArray[roundNum][tempNum + 2].SetActive(false);
            buttonArrayArray[roundNum][tempNum].SetActive(true);
            highlightArrayArray[roundNum][tempNum + 2].SetActive(false);
            highlightArrayArray[roundNum][tempNum].SetActive(true);
            blockArrayArray[roundNum][tempNum + 2].SetActive(false);
            blockArrayArray[roundNum][tempNum].SetActive(true);
            textObject.GetComponent<TMP_Text>().text = textArrayArrayArray[roundNum][tempNum][0];
            previousTextButton.SetActive(false);
            nextTextButton.SetActive(true);
        }
    }

    public void NextDialogue()
    {
        StartCoroutine(TextAnimation(textArrayArrayArray[roundNum][npcNum], false));
    }

    // This numerator will take in an array of strings. It will loop each ""time for each string. Only when the last string is finished printing will the buttons re-enable.
    IEnumerator TextAnimation(string[] stringArray, bool isTalking)
    {
        int ranNum2 = 0;
        textState = isTalking;
        //Debug.Log("isTalking: " + isTalking);
        textIsFinished = false;
        loopArray = stringArray;
        displayText = "";
        textObject.GetComponent<TMP_Text>().text = displayText;
        if (loopNum < stringArray.Length)
        {
            for (int i = 0; i < stringArray[loopNum].Length; i++)
            {
                if (i % 4 == 0)
                {
                    int ranNum = Random.Range(0, 3);
                    if (ranNum == ranNum2)
                    {
                        ranNum--;
                        if (ranNum == -1)
                        {
                            ranNum = 2;
                        }
                    }
                    npcSoundArray[ranNum].Play();
                    ranNum2 = ranNum;
                }
                if (quickText)
                {
                    displayText = stringArray[loopNum];
                    textObject.GetComponent<TMP_Text>().text = displayText;
                    quickText = false;
                    break;
                }
                displayText = displayText + stringArray[loopNum][i];
                textObject.GetComponent<TMP_Text>().text = displayText;
                yield return new WaitForSeconds(0.025f);
            }
            textIsFinished = true;
            loopNum++;
            //Debug.Log(loopNum);
            //Debug.Log(stringArray.Length);
        }
        else if (loopNum == stringArray.Length && stringArray.Length < 6)
        {
            Debug.Log("isTalking: " + isTalking);
            if (!isTalking)
            {
                if (npcNum == 0)
                {
                    Debug.Log("npcNum is Zero");
                    npcNum++;
                }
                option1Button.GetComponentInChildren<ButtonNameScript>().name = optionArrayArrayArray[roundNum + 1][npcNum - 1][0].optionText;
                option1Button.GetComponentInChildren<TMP_Text>().text = optionArrayArrayArray[roundNum + 1][npcNum - 1][0].optionText;
                option2Button.GetComponentInChildren<ButtonNameScript>().name = optionArrayArrayArray[roundNum + 1][npcNum - 1][1].optionText;
                option2Button.GetComponentInChildren<TMP_Text>().text = optionArrayArrayArray[roundNum + 1][npcNum - 1][1].optionText;
                option3Button.GetComponentInChildren<ButtonNameScript>().name = optionArrayArrayArray[roundNum + 1][npcNum - 1][2].optionText;
                option3Button.GetComponentInChildren<TMP_Text>().text = optionArrayArrayArray[roundNum + 1][npcNum - 1][2].optionText;
                //textObject.GetComponent<TMP_Text>().text = sampleTextArrayArray[npcNum][sampleTextArrayArray[npcNum].Length - 1]

                if (roundNum == 0 && npcNum == 0)
                {
                    //npcNum++;
                }
                else
                {
                    int tempNum = npcNum;
                    if (roundNum > 0)
                    {
                        tempNum = npcNum - 1;
                    }
                    //Debug.Log("Start round");
                    //Debug.Log("npcNum: " + npcNum);
                    //Debug.Log("roundNum: " + roundNum);
                    textObject.GetComponent<TMP_Text>().text = textArrayArrayArray[roundNum][tempNum][textArrayArrayArray[roundNum][tempNum].Length - 1];
                    StartCoroutine(SlideOptions(false));
                }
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
        //StopCoroutine(Timer(10));
        stopTimer = true;
        isTimerActive = false;
        buttonArrayArray[roundNum][npcNum - 1].SetActive(false);
        highlightArrayArray[roundNum][npcNum - 1].SetActive(false);
        blockArrayArray[roundNum][npcNum - 1].SetActive(false);
        if (blockArrayArray[roundNum].Length == 5 && npcNum > 1)
        {
            Debug.Log("5");
            buttonArrayArray[roundNum][npcNum + 1].SetActive(false);
            highlightArrayArray[roundNum][npcNum + 1].SetActive(false);
            blockArrayArray[roundNum][npcNum + 1].SetActive(false);
        }
        //inputFieldNum++;
        buttonAudioSource.Play();
        bookObject.SetActive(false);
        previousTextButton.SetActive(false);
        nextTextButton.SetActive(false);
        bookButton.SetActive(false);
        StopCoroutine(Timer(0));
        timerBoxObject.SetActive(false);
        Debug.Log("Check Options");
        Debug.Log("optionNum: " + optionNum);
        if (optionNum == 3)
        {
            //StopCoroutine(Timer(10));
            animatorArray[roundNum].SetTrigger("Angry");
            npcNum = 4;
            StartCoroutine(SlideOptions(true));
        }
        else if (optionArrayArrayArray[roundNum + 1][npcNum - 1][optionNum].isCorrect == false)
        {
            animatorArray[roundNum].SetTrigger("Angry");
            //FinishGame();
            //StartCoroutine(FadeNPC(1f, -0.01f, 1f, 0f, npcObjectArray[roundNum], roundNum));
            //roundNum++;
            npcNum = 4;
            StartCoroutine(SlideOptions(true));
        }
        else if (optionArrayArrayArray[roundNum + 1][npcNum - 1][optionNum].isCorrect == true)
        {
            StartCoroutine(SlideOptions(true));
            npcNum++;
            if (npcNum == 4)
            {
                score++;
            }
            Debug.Log("npcNum: " + npcNum);
            Debug.Log("roundNum: " + roundNum);
            if (roundNum == 2 && npcNum == 4)
            {
                FinishGame();
            }
            else if (npcNum == 4)
            {
                Debug.Log("npcNum: " + npcNum);
            }
            else
            {
                clickReady = true;
                int tempNum = npcNum;
                if (roundNum > 0 && npcNum > 0)
                {
                    tempNum = npcNum - 1;
                }
                StartCoroutine(TextAnimation(textArrayArrayArray[roundNum][tempNum], true));
            }
        }
        Debug.Log("roundNum: " + roundNum);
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
        stopTimer = false;
        var stopBug = false;
        timerBoxObject.SetActive(true);
        if (timeActive)
        {
            for (int timeNum = time; timeNum >= 0; timeNum--)
            {
                //Debug.Log("Time: " + timeNum);
                //Debug.Log(stopBug);
                if (timeNum > 0)
                {
                    if (stopTimer)
                    {
                        Debug.Log("stopTimer is true");
                        StopCoroutine(Timer(10));
                        stopTimer = false;
                        stopBug = true;
                        break;
                    }
                    timerObject.GetComponent<TMP_Text>().text = "Time: " + timeNum;
                    yield return new WaitForSeconds(1f);
                }
                if (timeNum <= 0 && stopBug == false)
                {
                    Debug.Log("End of Coroutine");
                    StopCoroutine(Timer(10));
                    optionNum = 3;
                    CheckOptions();
                    //FinishGame();
                }
                stopBug = false;
            }
        }
        else
        {
            timerBoxObject.SetActive(false);
            StopCoroutine(Timer(99));
        }
    }
}
