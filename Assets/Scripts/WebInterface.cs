using UnityEngine;
using System.Runtime.InteropServices;
using System.Linq;

public class WebInterface : MonoBehaviour
{
    public static WebInterface Instance { get; private set; }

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

    public void StartTraining(int index = -1)
    {
        if (index == -1)
            foreach (var sim in GameManager.Instance.Simulations) sim.Snake.SetTraining(true);
        else if (index >= 0 && index < GameManager.Instance.Simulations.Count)
            GameManager.Instance.Simulations[index].Snake.SetTraining(true);
        TickManager.Instance.SetPaused(false);
    }

    // FIXME: Transform in Reset instead of all
    public void ResetAll() => GameManager.Instance.ResetAllSimulations();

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

    public void NotifyEpisodesUpdated(int index = -1, int? episodes = null)
    {
        if (episodes == null)
        {
            var sims = GameManager.Instance.Simulations;
            episodes = sims.Count == 0 ? 0 : (int)sims.Average(s => s.Snake.Episodes);
        }

        Dispatch("neuralSnake:episodesUpdated", new EpisodePayload { index = index, episodes = episodes.Value });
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
