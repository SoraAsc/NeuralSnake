using NNW.Core.RL;
public class GridEnvironment : IEnvironment
{
    public GridEnvironment()
    {
        Reset();
    }

    public float GetReward()
    {
        // Eat Food +1
        // Death -10
        // -0.01 for each step
        // +0.1 Approach Food
        // -0.1 Run of the food
        throw new System.NotImplementedException();
    }

    public uint GetState()
    {
        throw new System.NotImplementedException();
    }

    public bool IsDone()
    {
        throw new System.NotImplementedException();
    }

    public uint Reset()
    {
        return 0;
    }

    public bool Step(uint action)
    {
        return false;
    }

    // 0 -> Turn Left, 1 -> Continue, 2 -> Turn Right (relative to current movement)
    public uint GetNumActions() => 3;

    // Danger Left/Right/Front
    // Food Left/Right/Front
    public uint GetNumStates() => 2^6;
}
