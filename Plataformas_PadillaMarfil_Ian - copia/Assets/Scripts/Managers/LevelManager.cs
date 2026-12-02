
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public GameObject playerGO;
    [SerializeField] private Transform camerasParent;
    public List<CinemachineCamera> cameraList = new List<CinemachineCamera>();
    public CinemachineBrain cinemachineBrain;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this);
        }
    }

    private void Start()
    {
        foreach (Transform child in camerasParent)
        {
            CinemachineCamera childCamera = child.GetComponent<CinemachineCamera>();
            if (childCamera != null)
            {
                cameraList.Add(childCamera);
            }
        }
    }

    public void SetAllCamerasPriorityTo0()
    {
        foreach(CinemachineCamera camera in cameraList)
        {
            camera.Priority = 0;
        }
    }
}
