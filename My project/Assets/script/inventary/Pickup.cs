using UnityEngine;

public class Pickup : MonoBehaviour
{
    private inventary inventary;
    public GameObject slotButton;

    private void Start()
    {
        inventary = GameObject.FindGameObjectWithTag("Player").GetComponent<inventary>();
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Player"))
        {
            for (int i = 0; i < inventary.slots.Length; i++)
            {
                if (inventary.isFull[i] == false)
                {
                    inventary.isFull[i] = true;
                    Instantiate(slotButton, inventary.slots[i].transform);
                    Destroy(gameObject);
                    break;
                }
            }
        }
    }
}
