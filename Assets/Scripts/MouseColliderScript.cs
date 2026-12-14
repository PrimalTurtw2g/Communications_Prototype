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
    private TMP_Text previousButtonText;
    private ButtonNameScript previousButtonNameScript;
    private Animator previousAnimator;
    private RaycastHit2D previousHit;
    private bool start = false;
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
        if (hit.transform != null)
        {
            previousHit = hit;
            previousButtonText = previousHit.collider.gameObject.GetComponentInChildren<TMP_Text>();
            previousButtonNameScript = previousHit.transform.gameObject.GetComponent<ButtonNameScript>();
            previousAnimator = previousHit.collider.gameObject.GetComponent<Animator>();
        }
        Vector2 raycastDestination = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        hit = Physics2D.Raycast(Input.mousePosition, raycastDestination, 1f, layerMask);
        if (hit.transform != null && hit.transform.tag != "Book")
        {
            buttonText = hit.collider.gameObject.GetComponentInChildren<TMP_Text>();
            buttonNameScript = hit.transform.gameObject.GetComponent<ButtonNameScript>();
            animator = hit.collider.gameObject.GetComponent<Animator>();

            buttonText.text = "<color=#3F194D>" + buttonNameScript.name + "</color>";
            animator.SetBool("Hover On", true);

            if (previousHit.transform != hit.transform && previousHit.transform != null)
            {
                previousButtonText.text = "<color=#FFCA06>" + previousButtonNameScript.name + "</color>";
                previousAnimator.SetBool("Hover On", false);
            }
        }
        else if (hit.transform != null && hit.transform.tag == "Book")
        {
            if (previousHit.transform.tag != "Book")
            {
                previousButtonText.text = "<color=#FFCA06>" + previousButtonNameScript.name + "</color>";
                animator.SetBool("Hover On", false);
            }
        }
        else if (hit.transform == null)
        {
            buttonText.text = "<color=#FFCA06>" + buttonNameScript.name + "</color>";
            animator.SetBool("Hover On", false);
        }
    }
}
