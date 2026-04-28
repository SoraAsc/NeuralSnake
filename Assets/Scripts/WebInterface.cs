using UnityEngine;
using System.Runtime.InteropServices;
using System.Linq;

public class WebInterface : MonoBehaviour
{
    public static WebInterface Instance { get; private set; }
    private Camera _mainCamera;

    [System.Serializable]
    private struct SimulationPayload
    {
        public int index;
    }

    [System.Serializable]
    private struct EpisodePayload
    {
        public int index;
        public int episodes;
    }

    [System.Serializable]
    private struct StatsPayload
    {
        public int index;
        public float reward;
        public int bodySize;
        public float bestReward;
        public int bestBodySize;
        public double realTimeTrained;
        public double acceleratedTimeTrained;
        public string status;
    }

    [DllImport("__Internal")]
    private static extern void NeuralSnake_DispatchEvent(string eventName, string jsonPayload);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _mainCamera = Camera.main;
    }

    #region JS to Unity
    public void CreateSimulation()
    {
        GameManager.Instance.CreateSimulation();
    }

    public void RemoveSimulation(int index)
    {
        GameManager.Instance.RemoveSimulation(index);
    }

    public void FocusSimulation(int index)
    {
        // FIXME: Some simulations are being placed in the same position as others
        GameManager.Instance.FocusSimulation(index);
    }

    public void SetBackgroundColorHex(string hex)
    {
        if (_mainCamera == null) return;
        if (ColorUtility.TryParseHtmlString(hex, out Color color)) _mainCamera.backgroundColor = color;
    }

    public void StartTraining(int index)
    {
        GameManager.Instance.SetSimulationMode(index, true);
        GameManager.Instance.SetSimulationPaused(index, false);
        TickManager.Instance.SetPaused(false);
        NotifyStatsUpdated(index);
    }

    public void StartTesting(int index)
    {
        GameManager.Instance.SetSimulationMode(index, false);
        GameManager.Instance.SetSimulationPaused(index, false);
        TickManager.Instance.SetPaused(false);
        NotifyStatsUpdated(index);
    }

    public void PauseSimulation(int index)
    {
        GameManager.Instance.SetSimulationPaused(index, true);
        NotifyStatsUpdated(index);
    }

    public void ResetSim(int index) 
    {
        GameManager.Instance.ResetSimulation(index);
        NotifyStatsUpdated(index);
    }

    public void SetSimulationTickRate(float tickRate)
    {
        TickManager.Instance.SetTickRate(tickRate);
    }
    #endregion

    #region Unity to JS
    public void NotifySimulationCreated(int index)
    {
        Dispatch("neuralSnake:simulationCreated", new SimulationPayload { index = index });
    }

    public void NotifySimulationRemoved(int index)
    {
        Dispatch("neuralSnake:simulationRemoved", new SimulationPayload { index = index });
    }

    public void NotifyEpisodesUpdated(int index, int? episodes = null)
    {
        if (episodes == null)
        {
            var sims = GameManager.Instance.Simulations;
            episodes = sims.Count == 0 ? 0 : (int)sims.Average(s => s.Snake.Episodes);
        }

        Dispatch("neuralSnake:episodesUpdated", new EpisodePayload { index = index, episodes = episodes.Value });
    }

    public void NotifyStatsUpdated(int index)
    {
        if (index == -1)
        {
            for (int i = 0; i < GameManager.Instance.Simulations.Count; i++) NotifyStatsUpdated(i);
            return;
        }

        if (index >= 0 && index < GameManager.Instance.Simulations.Count)
        {
            var snake = GameManager.Instance.Simulations[index].Snake;
            bool isStopped = snake.IsPaused || TickManager.Instance.IsPaused();
            string status = isStopped ? "stopped" : (snake.IsTesting ? "testing" : "training");

            Dispatch("neuralSnake:statsUpdated", new StatsPayload
            {
                index = index,
                reward = snake.CurrentReward,
                bodySize = snake.CurrentBodyLength,
                bestReward = snake.BestReward,
                bestBodySize = snake.BestBodySize,
                realTimeTrained = snake.RealTimeTrained,
                acceleratedTimeTrained = snake.AcceleratedTimeTrained,
                status = status
            });
        }
    }

    private void Dispatch<T>(string eventName, T payload)
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
            string json = JsonUtility.ToJson(payload);
            NeuralSnake_DispatchEvent(eventName, json);
        #endif
    }
    #endregion
}
