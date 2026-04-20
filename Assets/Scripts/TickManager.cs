using System;
using UnityEngine;

public class TickManager : MonoBehaviour
{
    public static TickManager Instance { get; private set; }

    [SerializeField] private float _ticksPerSecond = 10f;
    [SerializeField] private bool _isPaused = true;

    public static event Action OnTick;

    private float _timer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (_isPaused) return;

        _timer += Time.deltaTime;

        float interval = 1f / _ticksPerSecond;

        while(_timer >= interval)
        {
            _timer -= interval;
            OnTick?.Invoke();
            
            UpdateEnvironments(); // Post-tick updates (like respawning food)
        }
    }

    private void UpdateEnvironments()
    {
        if (GameManager.Instance == null) return;
        
        var sims = GameManager.Instance.Simulations;
        if (sims == null) return;

        foreach (var sim in sims)
        {
            sim.Env?.UpdateFoodIfNeeded();
        }
    }

    public void SetPaused(bool paused)
    {
        _isPaused = paused;
    }

    public void SetTickRate(float rate)
    {
        _ticksPerSecond = rate;
    }

    public bool IsPaused() => _isPaused;
    public float GetTickRate() => _ticksPerSecond;
}
