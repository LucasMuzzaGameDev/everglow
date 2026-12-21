using System;
using UnityConsole;
using UnityEngine;

[ConsoleContainer("runSystem")]
public class RunSystem : MonoBehaviour, ISceneManager
{
    public int InitializationOrder => 0;

    [SerializeField] private RunState runState = RunState.NONE;

    public event Action<RunState> OnStateChanged;

    public void OnSceneInitialize(SceneContext context) { }

    public void OnSceneShutdown() { }


    [ConsoleCommand("set_state")]
    public void SetState(RunState state)
    {
        runState = state;
        UpdateState();

        OnStateChanged?.Invoke(runState);
    }

    private void UpdateState()
    {
        switch (runState)
        {
            case RunState.STARTED:
                SetState(RunState.RUNNING);
                break;

            case RunState.RUNNING:
                break;

            case RunState.COMPLETED:
                //TODO: show progress report, with options to go upgrade or try again go to the menu
                break;

            default: break;
        }
    }
}
