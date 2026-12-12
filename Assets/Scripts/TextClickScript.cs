using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextClickScript : MonoBehaviour
{
    public GameObject highlightObject;
    public bool isClicked;

    public void clickCheck()
    {
        if (!isClicked)
        {
            isClicked = true;
        }
        else
        {
            isClicked = false;
            highlightObject.SetActive(false);
        }
    }
}
