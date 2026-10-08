using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MouseColliderScript : MonoBehaviour
{
    public GameObject mouseColliderObject;
    public Animator animator;
    public RaycastHit2D hit;
    public LayerMask layerMask;
    public TMP_Text buttonText;
    public ButtonNameScript buttonNameScript;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        string purpleText = "<color=#3F194D>";
        string yellowText = "color=#FFCA06";
        string text = "";
        //buttonText.text = text;
        mouseColliderObject.transform.position = Input.mousePosition;
        ContactFilter2D contactFilter = new ContactFilter2D();
        contactFilter.useTriggers = true;
        Vector2 raycastDestination = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(Input.mousePosition, raycastDestination, 1f, layerMask);
        if (hit.transform != null)
        {
            buttonText = hit.collider.gameObject.GetComponentInChildren<TMP_Text>();
            buttonNameScript = hit.transform.gameObject.GetComponent<ButtonNameScript>();
            buttonText.text = "<color=#3F194D>" + buttonNameScript.name + "</color>";
            /*
            if (buttonText.text != text)
            {
                text = "<color=#3F194D>" + buttonText.text + "</color>";
                buttonText.text = text;
            }
            */
            animator = hit.collider.gameObject.GetComponent<Animator>();
            animator.SetBool("Hover On", true);
        }
        else if (hit.transform == null)
        {
            buttonText.text = "<color=#FFCA06>" + buttonNameScript.name + "</color>";
            /*
            if (buttonText.text != text)
            {
                text = "<color=#FFCA06>" + buttonText.text + "</color>";
                buttonText.text = text;
            }
            */
            animator.SetBool("Hover On", false);
        }
    }
}
