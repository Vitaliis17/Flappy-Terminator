using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField] private TimeSwitcher _timeSwitcher;
    [SerializeField] private Bird _bird;

    private void OnEnable()
        => _bird.Died += _timeSwitcher.TurnOff;

    private void OnDisable()
        => _bird.Died -= _timeSwitcher.TurnOff;
}