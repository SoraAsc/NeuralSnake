using System.Collections.Generic;
using System.Linq;
using NNW.Core.RL;
using UnityEngine;

public class AgentSnake : SnakeActor
{
    private QLearningAgent _agent;
    [SerializeField] private int bestBodyLength;
    [SerializeField] private float reward, bestReward;
    [SerializeField] private double bodyAverage = 0f, rewardAverage = 0f;
    private List<int> bodyMeans;
    public QLearningAgent Agent => _agent;
    public int Episodes => (int)_agent.GetEpisodeCount();
    public int SimulationIndex { get; set; } = -1;

    protected override void Initialize()
    {
        base.Initialize();

        if (Env == null)
        {
            Debug.LogError("Environment is null during AgentSnake initialization!");
            return;
        }

        _agent = QLearningAgent.Create(
            Env.GetNumStates(),
            Env.GetNumActions(),
            0.01f,
            0.95f
        );
        reward = bestReward = 0f;
        bodyMeans = new();

        _agent.SetPolicy(PolicyType.EpsilonGreedy, 1f);
        _agent.SetEpsilonDecay(1.0, 0.01, 0.0005, EpsilonDecayType.Exponential, true);

        bestBodyLength = 0;
        rewardAverage = bodyAverage = 0f;
    }

    public void SetLearningRate(float lr) => _agent.SetLearningRate(lr);
    public void SetDiscountFactor(float df) => _agent.SetDiscountFactor(df);
    public void SetEpsilon(float eps) => _agent.SetPolicy(PolicyType.EpsilonGreedy, eps);
    public void SetEpsilonDecay(double start, double min, double rate, int type, bool perStep) 
    {
        _agent.SetEpsilonDecay(start, min, rate, (EpsilonDecayType)type, perStep);
    }
    public void SetTraining(bool training) => _agent.SetTraining(training);
    public double GetEpsilon() => _agent.GetEpsilon();
    
    public bool SaveAgent(string path) => _agent.Save(path);
    public void LoadAgent(string path) 
    {
        var newAgent = QLearningAgent.Load(path);
        if (newAgent != null)
        {
            _agent.Dispose();
            _agent = newAgent;
        }
    }

    public void ResetAgent()
    {
        _agent.Dispose();
        Initialize();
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
                
            WebInterface.Instance?.NotifyEpisodesUpdated(SimulationIndex, Episodes);
            WebInterface.Instance?.NotifyEpisodesUpdated(-1); // Update average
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
