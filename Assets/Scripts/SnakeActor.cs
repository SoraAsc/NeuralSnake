using NNW.Core.RL;
using UnityEngine;

public class SnakeActor : MonoBehaviour
{
    private QLearningAgent _agent;

    private void Start()
    {
        _agent = QLearningAgent.Create(
            GameManager.Instance.Env.GetNumStates(),
            GameManager.Instance.Env.GetNumActions()
        );
    }
}
