using UnityEngine;
using Unity.Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    public CinemachineCamera[] cameras;
    private int currentCam = 0;

    void Start()
    {
        for (int i = 0; i < cameras.Length; i++)
            cameras[i].gameObject.SetActive(i == 0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))//C button to change cameras
        {
            cameras[currentCam].gameObject.SetActive(false);
            currentCam = (currentCam + 1) % cameras.Length;
            cameras[currentCam].gameObject.SetActive(true);
        }
    }
}
