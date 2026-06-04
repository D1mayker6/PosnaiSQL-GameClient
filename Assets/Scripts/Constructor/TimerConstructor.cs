using System;
using UnityEngine;
using UnityEngine.UI;

public class TimerConstructor : MonoBehaviour
{
    private bool _isTick = false;
    private bool _isTimeout = false; // ← новый флаг
    [SerializeField] private float _timer;
    private float _limit;
    private int _lastSecond = -1;
    private Text _timerText;

    public bool IsTick => _isTick;
    public bool IsTimeout => _isTimeout; // ← новое свойство

    void Start()
    {
        _timerText = GetComponent<Text>();
    }

    public void StartTimer(int seconds)
    {
        _isTick = true;
        _isTimeout = false;
        _timer = seconds;
        _limit = seconds;
    }

    public void StopTimer()
    {
        _isTick = false;
        _isTimeout = false; // ← сбрасываем флаг timeout
    }

    public void ResumeTimer()
    {
        _isTick = true;
    }

    public int GetElapsedTime()
    {
        return Mathf.FloorToInt(_limit - _timer);
    }

    void Update()
    {
        if (!_isTick)
            return;

        _timer -= Time.deltaTime;
        var currentSecond = Mathf.FloorToInt(_timer);

        if (currentSecond != _lastSecond)
        {
            var min = currentSecond / 60;
            var sec = currentSecond % 60;
            _timerText.text = $"{min:D2}:{sec:D2}";
            _lastSecond = currentSecond;
        }

        if (currentSecond <= 0)
        {
            _isTick = false;
            _isTimeout = true; // ← флаг timeout
        }
    }
}