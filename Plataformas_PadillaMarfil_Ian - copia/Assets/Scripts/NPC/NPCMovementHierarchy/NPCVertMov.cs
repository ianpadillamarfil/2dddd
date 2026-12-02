using UnityEngine;

public class NPCVertMov : NPCMovement
{
    [Header("NPCVertMov Settings")]
    [SerializeField][Range(-1, 1)] private float startingDirection;

    [Header("Detection Settings")]
    [SerializeField] private GameObject detectorGO;
    private float detectorGOStartingYPosition;
    [SerializeField] private NPCRayCastInfo groundRayInfo;

    [Header("Time settings")]
    [SerializeField] private float maxDirectionTime = 2f;
    private float currentDirectionTime = 0;

    private void Start()
    {
        direction = Vector3.up;
        currentDirectionTime = 0;

        StartingActions();
        detectorGOStartingYPosition = detectorGO.transform.localPosition.y;

        if (startingDirection < 0)
        {
            ChangeDirection();
        }
    }

    private void Update()
    {
        if (isBeingPushed) return;
        UpdateMovement();

        currentDirectionTime += Time.deltaTime;

        if (IsGrounded() || currentDirectionTime >= maxDirectionTime)
        {
            ChangeDirection();
        }
    }

    protected override void UpdateMovement()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, speed * direction.y);
    }

    protected override void ChangeDirection()
    {
        currentDirectionTime = 0;
        speed *= -1;
        detectorGOStartingYPosition *= -1;
        detectorGO.transform.localPosition = new Vector3(detectorGO.transform.localPosition.x,
            detectorGOStartingYPosition,
            0);
        groundRayInfo.rayLength *= -1;
    }

    private void OnDrawGizmos()
    {
        DrawRayGizmos(groundRayInfo);
    }

    private bool IsGrounded()
    {
        return IsTouchingLayer(groundRayInfo);
    }
}
