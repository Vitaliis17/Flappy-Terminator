using UnityEngine;
using UnityEngine.UI;

public class GameOverView : MonoBehaviour
{
    [SerializeField] private Image _gameOver;
     
    public void Activate()
        => _gameOver.gameObject.SetActive(true);

    public void Deactivate()
        => _gameOver.gameObject.SetActive(false);
}