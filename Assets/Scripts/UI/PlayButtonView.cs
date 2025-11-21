using UnityEngine;
using UnityEngine.UI;

public class PlayButtonView : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TimeSwitcher _timeSwitcher;
    [SerializeField] private GameOverView _gameOverView;
    [SerializeField] private Bird _bird;

    private void Awake()
        => _button.gameObject.SetActive(true);

    private void OnEnable()
    {
        _button.onClick.AddListener(_bird.Activate);
        _button.onClick.AddListener(_timeSwitcher.TurnOn);
        _button.onClick.AddListener(_gameOverView.Deactivate);
        _button.onClick.AddListener(Deactivate);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(_bird.Activate);
        _button.onClick.RemoveListener(_timeSwitcher.TurnOn);
        _button.onClick.RemoveListener(_gameOverView.Deactivate);
        _button.onClick.RemoveListener(Deactivate);
    }

    public void Activate()
        => _button.gameObject.SetActive(true);

    public void Deactivate()
        => _button.gameObject.SetActive(false);
}