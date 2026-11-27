using System;
using System.Collections;
using UnityEngine;

public class Round : MonoBehaviour
{
    [SerializeField] private CrystalCollector _collector;
    [SerializeField] private int _roundDurationSeconds = 60;

    public event Action RoundEnded;

    private int _score;
    private Coroutine _timerRoutine;

    private void OnEnable()
    {
        _collector.CrystalCollected += AddScore;
        _timerRoutine = StartCoroutine(RunTimer());
    }

    private void OnDisable()
    {
        _collector.CrystalCollected -= AddScore;

        if (_timerRoutine != null)
        {
            StopCoroutine(_timerRoutine);
            _timerRoutine = null;
        }
    }

    private IEnumerator RunTimer()
    {
        WaitForSeconds oneSecondDelay = new WaitForSeconds(1f);

        for (int remainingSeconds = _roundDurationSeconds; remainingSeconds > 0; remainingSeconds--)
        {
            Debug.Log("Осталось времени: " + remainingSeconds);
            yield return oneSecondDelay;
        }

        Debug.Log("Время вышло! Итоговый счёт: " + _score);
        _timerRoutine = null;
        RoundEnded?.Invoke();
    }

    private void AddScore(int points)
    {
        _score += points;
        Debug.Log("Текущий счёт: " + _score);
    }
}
