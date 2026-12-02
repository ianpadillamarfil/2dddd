using System.Runtime.CompilerServices;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private float healthQuantity = 20;
    private HitboxTags playerTag = HitboxTags.Player; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag.ToString())) //"Player"
        {
            ChangePlayersHealthAndDestroy(collision);
        }
    }

    private void ChangePlayersHealthAndDestroy(Collider2D collision)
    {
        Health playerHealth = collision.GetComponent<Health>();

        if (playerHealth != null)
        {
            if(playerHealth.CurrentHealth < playerHealth.MaxHealth)
            {
                playerHealth.IncreaseHealth(healthQuantity);
                Destroy(gameObject);
            }
        }
    }
}
