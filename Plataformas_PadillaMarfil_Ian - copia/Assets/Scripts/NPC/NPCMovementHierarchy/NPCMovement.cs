using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[System.Serializable]
public class NPCRayCastInfo
{
    public GameObject associatedGO;
    public LayerMask layer;
    public Vector2 rayDirection;
    public float rayLength = 1;
    public Color rayColor = Color.red;
}

public abstract class NPCMovement : MonoBehaviour
{
    [Header("NPCMovement Settings")]
    [SerializeField] protected float speed = 5;
    protected bool isBeingPushed;
    protected Vector3 direction;
    protected Rigidbody2D rb;

    protected void StartingActions()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void UpdateMovement()
    {
        
    }

    protected virtual void ChangeDirection()
    {

    }

    public virtual void BePushed(GameObject pusher, Vector2 pushForce)
    {
        isBeingPushed = true;
        float xDirection = transform.position.x > pusher.transform.position.x ? 1 : -1;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(pushForce.x * xDirection, pushForce.y), ForceMode2D.Impulse);
        StartCoroutine(WaitToStopBeingPushed());
    }

    IEnumerator WaitToStopBeingPushed()
    {
        while(rb.linearVelocity.magnitude >= 0.2f)
        {
            yield return null;
        }

        isBeingPushed = false;
    }

    protected bool IsTouchingLayer(NPCRayCastInfo rayInfo)
    {
        return Physics2D.Raycast(rayInfo.associatedGO.transform.position, 
            rayInfo.rayDirection, 
            rayInfo.rayLength, 
            rayInfo.layer);
    }

    protected void DrawRayGizmos(NPCRayCastInfo rayInfo)
    {
        Debug.DrawRay(rayInfo.associatedGO.transform.position,
            rayInfo.rayDirection * rayInfo.rayLength,
            rayInfo.rayColor);
    }

}
