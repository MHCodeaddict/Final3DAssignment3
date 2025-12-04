using UnityEngine;
using Unity.Cinemachine;

public class S2CamSwitcher : MonoBehaviour
{
    public CinemachineCamera[] cams;
    int index = 0;

    void Start()
    {
        SetActiveCam(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            index = (index + 1) % cams.Length;
            SetActiveCam(index);
        }
    }

    void SetActiveCam(int i)
    {
        for (int c = 0; c < cams.Length; c++)
            cams[c].Priority = (c == i) ? 10 : 0;
    }
}
