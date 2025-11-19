using UnityEngine;
using System;

public class ButtonClickHandler : MonoBehaviour
{
    [SerializeField] private KeyCode _keyCode;

    public Action Pressed;

    private void Update()
    {
        if(Input.GetKeyDown(_keyCode))
            Pressed?.Invoke();
    }
}