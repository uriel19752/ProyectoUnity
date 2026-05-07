using UnityEngine;

public class Destruir : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
       if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
