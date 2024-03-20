using UnityEngine;

public class TimerTrigger : MonoBehaviour
{
    public CountDownTimer countdownTimer;

    private void OnTriggerEnter2D(Collider2D other) // 对于2D游戏，请使用 OnTriggerEnter2D
    {
        if (other.gameObject.CompareTag("Player")) // 确保玩家的GameObject有一个"Player"的Tag
        {
            countdownTimer.gameObject.SetActive(true);
            countdownTimer.StartCountdown();
        }
    }
}