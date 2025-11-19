using UnityEngine;

public class PlayButtonPresenter : MonoBehaviour
{
    [SerializeField] private PlayButtonView _view;
    [SerializeField] private Bird _bird;

    private void OnEnable()
        => _bird.Died += _view.Activate;

    private void OnDisable()
        => _bird.Died -= _view.Activate;
}