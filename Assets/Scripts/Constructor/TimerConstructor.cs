using System;
using UnityEngine;
using UnityEngine.UI;

public class TimerConstructor : MonoBehaviour
{
    private bool _isTick = false;
    [SerializeField] private float _timer;
    private float _limit;
    private int _lastSecond = -1;
    private Text _timerText;

    public bool IsTick
    {
        get => _isTick;
        private set => _isTick = value;
    }
    
    public static Func<int> OnFinished;

    void Start()
    {
        _timerText = GetComponent<Text>();
        OnFinished = () => Mathf.FloorToInt(_limit - _timer);
    }

    public void StartTimer(int seconds)
    {
        _isTick = true;
        _timer = seconds;
        _limit = seconds;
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
        }

        if (currentSecond <= 0)
        {
            IsTick = false;
        }
    }
}
