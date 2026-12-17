using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextButtonScript : MonoBehaviour
{
    public GameObject inputObject;
    public GameObject selectedGameObject;
    public int npcNum;
    public int roundNum;
    public int blockNum;
    public void testFunction()
    {
        Debug.Log("Hello!");
    }

    public void AssignHighlightGameObject(GameObject gameObject)
    {
        if (selectedGameObject != null)
        {
            selectedGameObject.SetActive(false);
        }
        if (selectedGameObject == gameObject)
        {
            selectedGameObject.SetActive(false);
            selectedGameObject = null;
            inputObject.SetActive(false);
        }
        else if (selectedGameObject != gameObject)
        {
            selectedGameObject = gameObject;
            npcNum = selectedGameObject.GetComponent<TextHighlightScript>().npcNum;
            roundNum = selectedGameObject.GetComponent<TextHighlightScript>().roundNum;
            blockNum = selectedGameObject.GetComponent<TextHighlightScript>().blockNum;
            Debug.Log("roundNum on click: " + roundNum);
            gameObject.SetActive(true);
        }
    }

    public void RightAnswer()
    {
        selectedGameObject.SetActive(false);
        selectedGameObject = null;
        inputObject.SetActive(false);
    }

    public void DeselectGameObject()
    {
        selectedGameObject.SetActive(false);
        selectedGameObject = null;
    }
}
