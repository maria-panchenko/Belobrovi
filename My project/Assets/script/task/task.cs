using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class task : MonoBehaviour
{
    [SerializeField] private Animator taskAnimator;
    [SerializeField] private Animator taskBoxAnimator;
    [SerializeField] private Dialoge dialoge;
    [SerializeField] private Button myButton;


    private void Start()
    {
    } 


    private void Update()
    {
        myButton.onClick.AddListener(OnButtonClick);

        if (dialoge.flagTask == true)
        {
            taskAnimator.SetBool("taskOpen", true);
        }
    } 

    void OnButtonClick()
    {
        taskBoxAnimator.SetBool("boxTask", true);
    }


}
