using UnityEngine;

public class slot : MonoBehaviour
{
    private inventary inventary;
    public int i;

    private void Start()
    {
        inventary = GameObject.FindGameObjectWithTag("Player").GetComponent<inventary>();
    }

    private void Update()
    {
        if (transform.childCount <= 0)
        {
            inventary.isFull[i] = false;
        }
    }

    public void DropItem()
    {
        foreach(Transform child in transform)
        {
            child.GetComponent<Spawn>().SpawnDroppedItem();
            GameObject.Destroy(child.gameObject);
        }
    }
}
