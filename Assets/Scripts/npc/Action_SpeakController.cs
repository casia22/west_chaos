using System.Collections;
using UnityEngine;
using UnityEngine.UI; // 确保导入此命名空间以访问UI组件

public class Action_SpeakController : MonoBehaviour
{
    [SerializeField] private Text dialogueText; // 用于显示对话的UI文本组件
    private Coroutine speakCoroutine; // 存储当前说话协程的引用
    public GameObject talkUI; // 对话UI
    public Speaker speaker = null;
    public Canvas canvas;
    bool showing;

    // 公共方法，用于开始显示对话
    public void StartSpeaking(string dialogue)
    {
        // 如果当前有协程在运行，则先停止它
        if (speakCoroutine != null)
        {
            StopCoroutine(speakCoroutine);
        }
        // 启动新的说话协程
        speakCoroutine = StartCoroutine(Speak(dialogue));
    }

    // 公共方法，用于停止当前的说话协程
    public void StopSpeaking()
    {
        if (speakCoroutine != null)
        {
            StopCoroutine(speakCoroutine);
            speakCoroutine = null;
            dialogueText.text = ""; // 清空对话文本
        }
    }

    // 协程方法，用于逐字显示对话内容
    private IEnumerator Speak(string dialogue)
    {
        dialogueText.text = ""; // 开始前清空文本
        foreach (char letter in dialogue)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.1f); // 等待时间可以调整，以匹配打字速度
        }
    }

    void close_ui()
    {
        talkUI.SetActive(false);
    }

    private void Update()
    {
        if (speaker.onSpeaking)
        {
            talkUI.SetActive(true);
            showing = true;
            canvas.sortingOrder = 10;
        }
        else if (showing)
        {
            showing = false;
            canvas.sortingOrder = 2;
            CancelInvoke("close_ui");
            Invoke("close_ui", 2f);
        }
    }

    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (speaker.onSpeaking) talkUI.SetActive(true);
    //
    // }
    //
    // private void OnTriggerExit2D(Collider2D other)
    // {
    //     if (!speaker.onSpeaking) talkUI.SetActive(false);
    //
    // }
    
    // // 示例：在Start()中启动一个对话，仅作为演示
    // void Start()
    // {
    //     StartSpeaking("Hello, world!"); // 开始时自动说话，用于测试
    //     showing = false;
    // }
}