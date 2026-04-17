using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Dialoge : MonoBehaviour
{
    [SerializeField] private Animator dialogAnimator;
    [SerializeField] private float delay;
    [SerializeField] private string[] dialogTexts;
    [SerializeField] private Text dialogTextComponent;
    [SerializeField] private Button nextButton;
    [SerializeField] private float typingSpeed = 0.05f;
    
    private int currentTextIndex = 0;
    private bool isTyping;

    public bool flagTask = false; 

    void Start()
    {
        if (nextButton != null)
            nextButton.onClick.AddListener(NextText);
        nextButton.gameObject.SetActive(false);
        Invoke("ShowDialog", delay);
    }
    
    void ShowDialog()
    {
        dialogAnimator.SetBool("startOpen", true);
        currentTextIndex = 0;
        StartCoroutine(TypeText(dialogTexts[currentTextIndex]));
    }
    
    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogTextComponent.text = "";
        
        foreach (char c in text)
        {
            dialogTextComponent.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        
        isTyping = false;
        nextButton.gameObject.SetActive(true);
    }
    
    void NextText()
    {
        if (isTyping) return;
        
        currentTextIndex++;
        
        if (currentTextIndex < dialogTexts.Length)
        {
            nextButton.gameObject.SetActive(false);
            StartCoroutine(TypeText(dialogTexts[currentTextIndex]));
        }
        else
        {
            CloseDialog();
        }
    }
    
    public void CloseDialog()
    {
        flagTask = true;
        dialogAnimator.SetBool("startOpen", false);
        nextButton.gameObject.SetActive(false);
    }

}
