using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraChanger : MonoBehaviour
{
    Collider2D thisCollider;
    private HitboxTags playerTag;

    [SerializeField] CinemachineCamera associatedCamera;
    [SerializeField] float timeToChangeToPreviousCamera;
    [SerializeField] CinemachineCamera previousCamera;

    private void Start()
    {
        thisCollider = GetComponent<Collider2D>();
        playerTag = HitboxTags.Player; //"Player"
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag.ToString()))
        {
            LevelManager.Instance.SetAllCamerasPriorityTo0();
            associatedCamera.Priority = 1;

            StartCoroutine(ChangeBackToPrevCamera());
            thisCollider.enabled = false;
        }
    }

    IEnumerator ChangeBackToPrevCamera()
    {
        yield return new WaitForSeconds(timeToChangeToPreviousCamera);
        LevelManager.Instance.SetAllCamerasPriorityTo0();
        previousCamera.Priority = 1;
    }

}
