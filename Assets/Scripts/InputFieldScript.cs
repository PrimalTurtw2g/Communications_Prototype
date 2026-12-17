using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldScript : MonoBehaviour
{
    public BlockTextScript blockTextScript;
    public TextButtonScript textButtonScript;
    public GameObject xObject;
    private TMP_InputField inputField;

    private void Awake()
    {
        inputField = gameObject.GetComponent<TMP_InputField>();
    }

    public void AnswerCheck()
    {
        //inputField.text = "eeeeeeeeeee";
        //Debug.Log(inputField.text);
        //Debug.Log(textButtonScript.blockNum);
        //Debug.Log(blockTextScript.answer);
        Debug.Log("npcNum: " + textButtonScript.npcNum);
        Debug.Log("roundNum: " + textButtonScript.roundNum);
        Debug.Log("blockNum: " + textButtonScript.blockNum);
        Debug.Log(blockTextScript.answer[textButtonScript.npcNum][textButtonScript.roundNum][textButtonScript.blockNum]);
        string textLower = inputField.text.ToLower();
        if (textLower == blockTextScript.answer[textButtonScript.npcNum][textButtonScript.roundNum][textButtonScript.blockNum])
        {
            //Debug.Log(blockTextScript.answer[textButtonScript.npcNum][textButtonScript.roundNum][textButtonScript.blockNum]);
            textButtonScript.selectedGameObject.GetComponent<TextHighlightScript>().textObject.SetActive(true);
            inputField.text = "";
            textButtonScript.RightAnswer();
        }
        else
        {
            StartCoroutine(xTimer());
        }
    }
    IEnumerator xTimer()
    {
        xObject.SetActive(true);
        for (int i = 0; i < 1; i++)
        {
            yield return new WaitForSeconds(1f);
        }
        xObject.SetActive(false);
    }
}
