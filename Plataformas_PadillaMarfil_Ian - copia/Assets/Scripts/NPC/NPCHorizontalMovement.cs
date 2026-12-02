using UnityEngine;
public class NPCHorizontalMove : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    [SerializeField] private float speed = 2f; // Speed of the NPC movement
    Vector3 direction;
    [SerializeField] private bool shouldStartFacingLeft;

    [SerializeField] private GameObject changeDetector;
    float changeDetectorX;

    [Header("Raycast settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundRayLenght = 1;
    [SerializeField] private float wallRayLenght = 1;
    private Vector2 currentWallRayDirection = Vector2.right;

    [Header("Time settings")]
    [SerializeField] private float maxDirectionTime = 2f;
    private float currentDirectionTime = 0;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        direction = new Vector3(1, 0, 0);
        changeDetectorX = changeDetector.transform.localPosition.x;

        if (shouldStartFacingLeft)
        {
            ChangeDirection();
        }

        currentDirectionTime = 0;
    }

    private void Update()
    {
        currentDirectionTime += Time.deltaTime;

        if (!IsGrounded() || IsInFrontOfWall() || currentDirectionTime >= maxDirectionTime)
        {
            ChangeDirection();
        }
        
        UpdateMovement();
    }

    private void OnDrawGizmos()
    {
        Debug.DrawRay(changeDetector.transform.position, Vector2.down * groundRayLenght, Color.red);
        Debug.DrawRay(changeDetector.transform.position, currentWallRayDirection * wallRayLenght, Color.blue);
    }

    private void ChangeDirection()
    {
        speed = -speed; // Reverse the direction of movement   
        spriteRenderer.flipX = speed < 0;
        changeDetectorX = -changeDetectorX;
        changeDetector.transform.localPosition = new Vector3(changeDetectorX, changeDetector.transform.localPosition.y, 0);
        currentWallRayDirection *= -1;
        currentDirectionTime = 0;
    }
    private void UpdateMovement()
    {
        transform.Translate((direction * speed * Time.deltaTime));
    }

    private bool IsGrounded()
    {
        return Physics2D.Raycast(changeDetector.transform.position, Vector2.down, groundRayLenght, groundLayer);
    }

    private bool IsInFrontOfWall()
    {
        return Physics2D.Raycast(changeDetector.transform.position, currentWallRayDirection, wallRayLenght, groundLayer);
    }

}