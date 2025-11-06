using System;
using UnityEngine;

public class ClickController : MonoBehaviour
{
    public event Action Clicked;

    void Update()
    {
        CheckMouseClick();
    }

    private void CheckMouseClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Clicked?.Invoke();
        }
    }
}
