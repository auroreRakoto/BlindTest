using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public float timer = 20f;
    public TMP_Text timerText;

    private bool isRunning = false;

    void Update()
    {
        if (!isRunning) return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;
            timerText.text = Mathf.Ceil(timer).ToString();
        }
        else
        {
            timer = 0;
            timerText.text = "0";
            isRunning = false;
        }
    }

    public void RunTimer()
    {
        isRunning = true;
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    public void ResetTimer(float value)
    {
        timer = value;
        timerText.text = Mathf.Ceil(timer).ToString();
        Debug.Log(timer);
    }
}