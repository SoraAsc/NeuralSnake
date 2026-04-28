using NNW.Core.RL;
using UnityEngine;

public class AgentSnake : SnakeActor
{
    private QLearningAgent _agent;
    private double _realTimeTrained = 0;
    private long _totalTicks = 0;

    public int Episodes => (int)_agent.GetEpisodeCount();
    public int SimulationIndex { get; set; } = -1;
    public bool IsTesting { get; private set; } = false;

    public float CurrentReward => (float)_agent.GetLastEpisodeReward();
    public int CurrentBodyLength => _body?.Count ?? 0;
    public float BestReward { get; private set; } = 0f;
    public int BestBodySize { get; private set; } = 0;
    public double RealTimeTrained => _realTimeTrained; // seconds
    public double AcceleratedTimeTrained => _totalTicks * 0.1;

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
        _agent.SetPolicy(PolicyType.EpsilonGreedy, 1f);
        _agent.SetEpsilonDecay(1.0, 0.01, 0.0005, EpsilonDecayType.Exponential, true);

        IsTesting = false;
        _realTimeTrained = 0;
        _totalTicks = 0;
    }

    private void Update()
    {
        if (!IsPaused && !IsTesting && TickManager.Instance != null && !TickManager.Instance.IsPaused())
        {
            _realTimeTrained += Time.deltaTime;
        }
    }

    public void SetTraining(bool training) 
    {
        _agent.SetTraining(training);
        IsTesting = !training;
    }

    public void ResetBestStats()
    {
        BestReward = 0f;
        BestBodySize = 0;
        _realTimeTrained = 0;
        _totalTicks = 0;
    }

    // public void SetLearningRate(float lr) => _agent.SetLearningRate(lr);
    // public void SetDiscountFactor(float df) => _agent.SetDiscountFactor(df);
    // public void SetEpsilon(float eps) => _agent.SetPolicy(PolicyType.EpsilonGreedy, eps);
    // public void SetEpsilonDecay(double start, double min, double rate, int type, bool perStep) 
    // {
    //     _agent.SetEpsilonDecay(start, min, rate, (EpsilonDecayType)type, perStep);
    // }

    // public double GetEpsilon() => _agent.GetEpsilon();
    
    // public bool SaveAgent(string path) => _agent.Save(path);
    // public void LoadAgent(string path) 
    // {
    //     var newAgent = QLearningAgent.Load(path);
    //     if (newAgent != null)
    //     {
    //         _agent.Dispose();
    //         _agent = newAgent;
    //     }
    // }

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
        if (IsPaused) return;

        if (!IsTesting) _totalTicks++;

        var env = Env;

        uint state = env.GetState(this);
        uint action = _agent.ChooseAction(state);

        env.Step(this, action);

        uint nextState = env.GetState(this);
        float reward = env.GetReward(this);
        bool done = env.IsDone(this);

        if (!IsTesting) // ONLY update the agent and epsilon if we are in training mode
        {
            _agent.Update(state, action, reward, nextState, done);
            _agent.UpdateEpsilonStep();
        }
        
        if (CurrentBodyLength > BestBodySize) BestBodySize = CurrentBodyLength;

        if (done)
        {
            if(!IsTesting) _agent.NotifyEpisodeEnd();
            if (CurrentReward > BestReward) BestReward = CurrentReward;
            Env.Reset(this);
                
            WebInterface.Instance?.NotifyEpisodesUpdated(SimulationIndex, Episodes);
            WebInterface.Instance?.NotifyEpisodesUpdated(-1);
        }

        WebInterface.Instance?.NotifyStatsUpdated(SimulationIndex);
    }

    public void ApplyAction(uint action)
    {
        Vector2Int dir = _moveDir == Vector2Int.zero ? Vector2Int.right : _moveDir;

        if (action == 0) dir = new Vector2Int(-dir.y, dir.x); // left
        else if (action == 2) dir = new Vector2Int(dir.y, -dir.x); // right

        _tempMoveDir = dir;
    }
}
