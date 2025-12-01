using UnityEngine;

public class trashcan : MonoBehaviour
{
    public int trashDestroyed = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("trash"))
        {
            Debug.Log("Trash destroyed!");
            Destroy(collision.gameObject);
            trashDestroyed++;
        }
    }
}
