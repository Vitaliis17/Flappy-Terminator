using UnityEngine;
using UnityEngine.UI;

public class PlayButtonView : MonoBehaviour
{
    [SerializeField] private Button _button;

    public void Activate()
        => _button.gameObject.SetActive(true);

    public void Deactivate()
        => _button.gameObject.SetActive(false);
}