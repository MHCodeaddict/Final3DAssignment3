using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class CutsceneStateMachine : MonoBehaviour
{
    public enum CutsceneState
    {
        Idle,
        Cutscene1,
        Cutscene2,
        Finished
    }

    [Header("Cameras")]
    public CinemachineCamera gameplayCamera;
    public CinemachineCamera cutscene1Camera;
    public CinemachineCamera cutscene2Camera;

    [Header("Durations")]
    public float cutscene1Duration = 5f;
    public float cutscene2Duration = 5f;

    private CutsceneState currentState = CutsceneState.Idle;

    private void Start()
    {
        currentState = CutsceneState.Cutscene1;
        StartCoroutine(StateMachine());
    }

    private IEnumerator StateMachine()
    {
        while (currentState != CutsceneState.Finished)
        {
            switch (currentState)
            {
                case CutsceneState.Cutscene1:
                    ActivateCamera(cutscene1Camera);
                    yield return new WaitForSeconds(cutscene1Duration);
                    currentState = CutsceneState.Cutscene2;
                    break;

                case CutsceneState.Cutscene2:
                    ActivateCamera(cutscene2Camera);
                    yield return new WaitForSeconds(cutscene2Duration);
                    currentState = CutsceneState.Finished;
                    break;
            }
        }

        ActivateCamera(gameplayCamera);
    }

    private void ActivateCamera(CinemachineCamera cam)
    {
        cutscene1Camera.Priority = 0;
        cutscene2Camera.Priority = 0;
        gameplayCamera.Priority = 0;

        cam.Priority = 10;
    }
}
