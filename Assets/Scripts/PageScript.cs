using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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
    private int pageMax = 6;
    private bool isBookOpen = false;
    InputAction clickAction;
    private Vector2 previousMousePosition;
    private Vector2 currentMousePosition;
    private Vector2 bookStartPosition;
    public GameObject soundManagerObject;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = soundManagerObject.GetComponent<AudioSource>();
        bookStartPosition = book.transform.position;
        openAndCloseButtonText = openAndCloseButton.GetComponentInChildren<TMP_Text>();
        clickAction = InputSystem.actions.FindAction("Interact");
        previousMousePosition = new Vector2(0, 0);
    }

    private void Update()
    {
        currentMousePosition = Input.mousePosition;
        /*
        float num1 = previousMousePosition.x + currentMousePosition.x;
        float num2 = previousMousePosition.y + currentMousePosition.y;
        float num3 = book.transform.position.x + num1;
        float num4 = book.transform.position.y + num2;
        */
        Vector2 mousePos = Input.mousePosition;
        float num1 = mousePos.x - previousMousePosition.x;
        float num2 = mousePos.y - previousMousePosition.y;
        float num3 = book.transform.position.x + num1;
        float num4 = book.transform.position.y + num2;
        Vector2 bookPos = new Vector2(num3, num4);
        if (clickAction.IsPressed())
        {
            book.transform.position = new Vector3(bookPos.x, bookPos.y, book.transform.position.z);
        }
        previousMousePosition = Input.mousePosition;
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
        audioSource.Play();
        book.transform.position = bookStartPosition;
        //book.anchoredPosition = new Vector2(0, 0);
        if (!isBookOpen)
        {
            isBookOpen = true;
            book.SetActive(true);
            openAndCloseButton.GetComponent<ButtonNameScript>().name = "Close Book";
            openAndCloseButtonText.text = "Close Book";
        }
        else if (isBookOpen)
        {
            isBookOpen = false;
            book.SetActive(false);
            openAndCloseButton.GetComponent<ButtonNameScript>().name = "Open Book";
            openAndCloseButtonText.text = "Open Book";
        }
    }

    public void ScaleUpBook()
    {
        book.transform.localScale = new Vector3(book.transform.localScale.x + 0.1f, book.transform.localScale.y + 0.1f, book.transform.localScale.z + 0.1f);
        book.transform.position = new Vector3(book.transform.position.x - 47f, book.transform.position.y - 25f, book.transform.position.z);
    }

    public void ScaleDownBook()
    {
        book.transform.localScale = new Vector3(book.transform.localScale.x - 0.1f, book.transform.localScale.y - 0.1f, book.transform.localScale.z - 0.1f);
        book.transform.position = new Vector3(book.transform.position.x + 46f, book.transform.position.y + 17f, book.transform.position.z);
    }
}
