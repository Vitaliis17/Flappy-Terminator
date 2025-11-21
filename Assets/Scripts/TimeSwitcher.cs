using UnityEngine;

public class TimeSwitcher : MonoBehaviour
{
    private float _gameTime;

    private void Awake()
        => _gameTime = Time.timeScale;

    public void TurnOff()
        => Time.timeScale = 0;

    public void TurnOn()
        => Time.timeScale = _gameTime;
}