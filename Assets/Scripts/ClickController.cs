using System;
using UnityEngine;

public class ClickController : MonoBehaviour
{
    public event Action OnClick;

    void Update()
    {
        CheckMouseClick();
    }

    private void CheckMouseClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            OnClick?.Invoke();
        }
    }
}
