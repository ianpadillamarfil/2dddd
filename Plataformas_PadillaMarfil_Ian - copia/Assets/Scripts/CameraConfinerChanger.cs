using Unity.Cinemachine;
using UnityEngine;

public class CameraConfinerChanger : MonoBehaviour
{
    Collider2D confinerCollider;
    private HitboxTags playerTag;

    [SerializeField] CinemachineCamera associatedCamera;

    private void Start()
    {
        confinerCollider = GetComponent<Collider2D>();
        confinerCollider.isTrigger = true;
        playerTag = HitboxTags.Player;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag.ToString()))
        {
            ChangeConfiner();
        }
    }

    private void ChangeConfiner()
    {
        LevelManager.Instance.SetAllCamerasPriorityTo0();
        associatedCamera.Priority = 1;
    }
}
