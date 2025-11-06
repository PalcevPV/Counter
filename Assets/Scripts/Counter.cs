using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    public event Action<int> CountChanged;

    [SerializeField] private ClickController clickController;

    private bool _isCounting = true;
    private int _currentCount = 0;
    private int _counterStep = 1;

    private void Start()
    {
        StartCoroutine(Count());
    }
    private void OnEnable()
    {
        clickController.Clicked += ToggleCounting;
    }

    private void OnDisable()
    {
        clickController.Clicked -= ToggleCounting;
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
        _isCounting = true;
    }

    private void StopCounter()
    {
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