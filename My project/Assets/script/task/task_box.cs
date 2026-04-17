using UnityEngine;
using UnityEngine.UI;

public class task_box : MonoBehaviour
{
    [SerializeField] private Animator taskBoxAnimator;
    [SerializeField] private Button myButton;
    [SerializeField] private string[] TaskTexts;
    [SerializeField] private Text TaskText;

    private void Update()
    {
        myButton.onClick.AddListener(OnButtonClick);
        TaskText.text = string.Join("\n", TaskTexts);
    }

    void OnButtonClick()
    {
        taskBoxAnimator.SetBool("boxTask", false);
    }
}
