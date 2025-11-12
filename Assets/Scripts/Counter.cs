using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private ClickHandler clickHandler;

    private bool _isCounting = true;
    private int _currentCount = 0;
    private int _counterStep = 1;
    private Coroutine _coroutine;

    public event Action<int> CountChanged;

    private void Start()
    {
        _coroutine = StartCoroutine(Count());
    }
    private void OnEnable()
    {
        clickHandler.Clicked += ToggleCounting;
    }

    private void OnDisable()
    {
        clickHandler.Clicked -= ToggleCounting;
    }

    private IEnumerator Count(float delay = 0.5f)
    {
        bool isWork = true;
        var wait = new WaitForSeconds(delay);

        while (isWork)
        {
            if (_isCounting == true)
            {
                _currentCount += _counterStep;
                CountChanged?.Invoke(_currentCount);
            }

            yield return wait;
        }
    }

    private void StartCounter()
    {
        _coroutine = StartCoroutine(Count());
        _isCounting = true;
    }

    private void StopCounter()
    {
        StopCoroutine(_coroutine);
        _isCounting = false;
    }

    private void ToggleCounting()
    {
        if (_isCounting == false)
        {
            StartCounter();
        }
        else
        {
            StopCounter();
        }
    }
}