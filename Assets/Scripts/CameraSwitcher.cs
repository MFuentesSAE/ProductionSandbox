using UnityEngine;
using Unity.Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField]
    private CinemachineCamera[] cameraList;
    private int currentCamIndex = 0;

    [SerializeField]
    private KeyCode switchCameraKey;
    
    void Update()
    {
        if (Input.GetKeyDown(switchCameraKey))
        {
            currentCamIndex++;
            currentCamIndex = Mathf.Clamp(currentCamIndex, 0, cameraList.Length);
        }
    }
}
