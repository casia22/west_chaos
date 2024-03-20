using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CountDownTimer : MonoBehaviour
{
    public TextMeshProUGUI countdownText; // 倒计时文本UI的引用
    public float timeLeft = 20 * 60.0f; // 倒计时时间，以秒为单位
    private bool countdownStarted = false;

    void Update()
    {
        if (countdownStarted)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;
                // 倒计时时间20分钟，用mm:ss格式显示
                int minutes = Mathf.FloorToInt(timeLeft / 60F);
                int seconds = Mathf.FloorToInt(timeLeft - minutes * 60);
                string niceTime = string.Format("{0:0}:{1:00}", minutes, seconds);
                countdownText.text = "Time Left: " + niceTime;
            }
            else
            {
                // 倒计时结束时的操作
                countdownText.text = "Time's Up!";
                countdownStarted = false;
                // 这里可以添加更多的逻辑，比如结束游戏等
            }
        }
    }

    // 公开方法，用于从其他脚本触发倒计时开始
    public void StartCountdown()
    {
        Debug.Log("Countdown started!");
        countdownStarted = true;
    }
}