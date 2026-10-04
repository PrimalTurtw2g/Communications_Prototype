using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PageScript : MonoBehaviour
{
    public List<GameObject> pageList = new List<GameObject>();
    public GameObject nextPageButton;
    public GameObject previousPageButton;
    public GameObject book;
    public GameObject openAndCloseButton;
    private TMP_Text openAndCloseButtonText;
    private int pageNum = 1;
    private int pageMin = 1;
    private int pageMax = 2;
    private bool isBookOpen = false;

    private void Awake()
    {
        openAndCloseButtonText = openAndCloseButton.GetComponentInChildren<TMP_Text>();
    }
    public void NextPage()
    {
        Debug.Log("Next Page");
        if (pageNum < pageMax)
        {
            pageNum++;
            ChangePage();
        }
    }

    public void PreviousPage()
    {
        Debug.Log("Previous Page");
        if (pageNum > pageMin)
        {
            pageNum--;
            ChangePage();
        }
    }

    private void ChangePage()
    {
        Debug.Log("pageNum: " + pageNum);
        for (int i = 0; i < pageList.Count; i++)
        {
            if (i + 1 == pageNum)
            {
                pageList[i].SetActive(true);
            }
            else
            {
                pageList[i].SetActive(false);
            }
        }
        if (pageNum == pageMin)
        {
            previousPageButton.SetActive(false);
            nextPageButton.SetActive(true);
        }
        else if (pageNum == pageMax)
        {
            nextPageButton.SetActive(false);
            previousPageButton.SetActive(true);
        }
        else
        {
            nextPageButton.SetActive(true);
            previousPageButton.SetActive(true);
        }
    }

    public void OpenAndCloseBook()
    {
        if (!isBookOpen)
        {
            isBookOpen = true;
            book.SetActive(true);
            openAndCloseButtonText.text = "Close Book";
        }
        else if (isBookOpen)
        {
            isBookOpen = false;
            book.SetActive(false);
            openAndCloseButtonText.text = "Open Book";
        }
    }
}
