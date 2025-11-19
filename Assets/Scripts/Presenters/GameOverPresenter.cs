using UnityEngine;

public class GameOverPresenter : MonoBehaviour
{
    [SerializeField] private GameOverView _view;
    [SerializeField] private Bird _bird;

    private void OnEnable()
        => _bird.Died += _view.Activate;

    private void OnDisable()
        => _bird.Died -= _view.Activate;
}
