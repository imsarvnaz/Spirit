using UnityEngine;
public class PlayerCollider : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("stone") || other.CompareTag("directional"))
        {
            gameManager.ChangeHealth(-1);
        }
    }
}