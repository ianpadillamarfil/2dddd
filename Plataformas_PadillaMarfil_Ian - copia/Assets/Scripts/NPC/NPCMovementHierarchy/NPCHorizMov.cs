using UnityEngine;

public class NPCHorizMov : NPCMovement
{ 
    [Header("NPCHorizMov Settings")]
    [SerializeField][Range(-1,1)] private float startingDirection;

    [Header("Detection Settings")]
    [SerializeField] private GameObject detectorGO;
    private float detectorGOStartingPositionX;
    [SerializeField] private NPCRayCastInfo groundRayInfo;
    [SerializeField] private NPCRayCastInfo wallRayInfo;

    [Header("Time settings")]
    [SerializeField] private float maxDirectionTime = 2f;
    private float currentDirectionTime = 0;

    private void Start()
    {
        direction = Vector3.right;
        currentDirectionTime = 0;

        StartingActions();
        detectorGOStartingPositionX = detectorGO.transform.localPosition.x;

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
        if (ShouldTurnAccordingToRayCasts() || currentDirectionTime >= maxDirectionTime)
        {
            ChangeDirection();
        }
    }

    protected override void ChangeDirection()
    {
        currentDirectionTime = 0;
        speed *= -1;
        detectorGOStartingPositionX *= -1;
        detectorGO.transform.localPosition = new Vector3(detectorGOStartingPositionX, 
            detectorGO.transform.localPosition.y, 
            0);
        wallRayInfo.rayLength *= -1;
    }

    protected override void UpdateMovement()
    {
        rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);
    }

    private void OnDrawGizmos()
    {
        DrawRayGizmos(groundRayInfo);
        DrawRayGizmos(wallRayInfo);
    }

    private bool IsGrounded()
    {
        return IsTouchingLayer(groundRayInfo);
    }

    private bool IsTouchingWall()
    {
        return IsTouchingLayer(wallRayInfo);
    }

    private bool ShouldTurnAccordingToRayCasts()
    {
        return !IsGrounded() || IsTouchingWall();
    }
}
