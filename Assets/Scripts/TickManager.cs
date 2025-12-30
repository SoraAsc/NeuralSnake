using System;
using UnityEngine;

public class TickManager : MonoBehaviour
{
    [SerializeField] private float _ticksPerSecond = 10f;

    public static event Action OnTick;

    private float _timer = 0f;

    void Update()
    {
        _timer += Time.deltaTime;

        float interval = 1f / _ticksPerSecond;

        while(_timer >= interval)
        {
            _timer -= interval;
            OnTick?.Invoke();
        }
    }
}
