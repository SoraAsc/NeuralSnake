using System.Collections.Generic;
using System.Linq;
using NNW.Core.RL;
using UnityEngine;

public class AgentSnake : SnakeActor
{
    private QLearningAgent _agent;
    [SerializeField] private int episodes = 0, bestBodyLength;
    [SerializeField] private float reward, bestReward;
    [SerializeField] private double bodyAverage = 0f, rewardAverage = 0f;
    private List<int> bodyMeans;
    protected override void Initialize()
    {
        base.Initialize();

        _agent = QLearningAgent.Create(
            GameManager.Instance.Env.GetNumStates(),
            GameManager.Instance.Env.GetNumActions(),
            0.01f,
            0.95f
        );
        reward = bestReward = 0f;
        bodyMeans = new();

        _agent.SetPolicy(PolicyType.EpsilonGreedy, 1f);
        _agent.SetEpsilonDecay(1.0, 0.01, 0.0005, EpsilonDecayType.Exponential, true);

        episodes = bestBodyLength = 0;
        rewardAverage = bodyAverage = 0f;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        TickManager.OnTick += HandleDirection;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        TickManager.OnTick -= HandleDirection;
    }

    private void HandleDirection()
    {
        var env = GameManager.Instance.Env;

        uint state = env.GetState(this);
        uint action = _agent.ChooseAction(state);

        env.Step(this, action);

        uint nextState = env.GetState(this);
        float reward = env.GetReward(this);
        bool done = env.IsDone(this);

        // this.reward += reward;

        _agent.Update(state, action, reward, nextState, done);
        _agent.UpdateEpsilonStep();
        
        if (done)
        {
            if (bestReward < this.reward) bestReward = this.reward;
            if (_body.Count > bestBodyLength) bestBodyLength = _body.Count;
            bodyMeans.Add(_body.Count);
            bodyAverage = bodyMeans.Average();
            rewardAverage = _agent.GetAverageReward();
            GameManager.Instance.Env.Reset(this);
            this.reward = (float)_agent.GetLastEpisodeReward();
            // this.reward = 0f;
            episodes = (int)_agent.GetEpisodeCount();
        }
    }

    public void ApplyAction(uint action)
    {
        Vector2Int dir = _moveDir == Vector2Int.zero ? Vector2Int.right : _moveDir;

        if (action == 0) dir = new Vector2Int(-dir.y, dir.x); // left
        else if (action == 2) dir = new Vector2Int(dir.y, -dir.x); // right

        _tempMoveDir = dir;
    }
}
