using TMPro;
using UnityEngine;

public class CounterDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        _counter.CountChanged += UpdateDisplay;
    }

    private void OnDisable()
    {
        _counter.CountChanged -= UpdateDisplay;
    }

    private void UpdateDisplay(int count)
    {
        _text.text = count.ToString();
    }
}
