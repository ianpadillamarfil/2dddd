using UnityEngine;

public class PlayerEventRelay : MonoBehaviour
{
    Hitbox playerHitbox;
    void Start()
    {
        playerHitbox = GetComponentInChildren<Hitbox>();
    }

    public void EnableHitboxCollider()
    {
        EnableOrDisableHitboxCollider(true);
    }

    public void DisableHitboxCollider()
    {
        EnableOrDisableHitboxCollider(false);
    }

    public void EnableOrDisableHitboxCollider(bool value)
    {
        if (playerHitbox != null)
        {
            playerHitbox.EnableOrDisableCollider(value);
        }
    }
}
