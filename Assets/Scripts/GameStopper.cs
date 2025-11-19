using UnityEngine;

public class GameStopper : MonoBehaviour
{
    public void Stop()
        => Time.timeScale = 0;
}