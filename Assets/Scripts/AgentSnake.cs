using NNW.Core.RL;

public class AgentSnake : SnakeActor
{
    private QLearningAgent _agent;

    protected override void Initialize()
    {
        base.Initialize();
        _agent = QLearningAgent.Create(
            GameManager.Instance.Env.GetNumStates(),
            GameManager.Instance.Env.GetNumActions()
        );
    }
}
