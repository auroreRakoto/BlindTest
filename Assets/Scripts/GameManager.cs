using UnityEngine;

public class GameManager : MonoBehaviour
{
    public UIManager uiManager;

    void Start()
    {
        uiManager.ResetTimer(20f);
        uiManager.RunTimer();
    }
}
