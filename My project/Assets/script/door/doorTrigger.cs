using UnityEngine;

public class doorTrigger : MonoBehaviour
{
    [SerializeField] private Animator targetAnimator; // Animator с анимацией
    
    void Start()
    {
        // Убеждаемся, что анимация выключена при старте
        if (targetAnimator != null)
        {
            targetAnimator.SetBool("strelkaOn", false);
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что в триггер вошёл игрок
        if (other.CompareTag("Player"))
        {
            if (targetAnimator != null)
            {
                // Включаем анимацию
                targetAnimator.SetBool("strelkaOn", true);
            }
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        // Опционально: выключаем анимацию, когда игрок уходит
        if (other.CompareTag("Player"))
        {
            if (targetAnimator != null)
            {
                targetAnimator.SetBool("strelkaOn", false);
            }
        }
    }
}
