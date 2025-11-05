using System.Collections;
using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private ClickController clickController;

    private bool _isCounting = true;
    private int _currentCount = 0;
    private int _counterStep = 1;

    private void Start()
    {
        _text.text = "";
        StartCoroutine(Count());
    }
    private void OnEnable()
    {
        clickController.OnClick += ToggleCounting;
    }

    private void OnDisable()
    {
        clickController.OnClick -= ToggleCounting;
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
                DisplayCount(_currentCount);
            }

            yield return wait;
        }
    }

    private void DisplayCount(int count)
    {
        _text.text = count.ToString();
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