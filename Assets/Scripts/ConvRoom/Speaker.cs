using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Speaker : MonoBehaviour
{
    public bool isPlayer = false;
    public string name = "";
    public Text tx = null;
    public Action_SpeakController action_SpeakController;

    [Tooltip("[optional] The sound of speaking.")]
    public AudioSource bubbleSound; // 气泡声音的AudioSource组件引用

    public Action_RandomMove randomMove;

    [DisplayOnly] public string preWords;
    [DisplayOnly] public string scene;
    [DisplayOnly] public GameObject scene_obj;
    [DisplayOnly] public string convID;
    [DisplayOnly] public string currentState = "";
    [DisplayOnly] public float speakPriority;
    [DisplayOnly] public float stuckTime = 0f;

    [DisplayOnly] public NPCStateFormat npcState = new NPCStateFormat
    {
        observation = new ObservationFormat
        {
            people = new List<string>(),
            items = new List<string>(),
            locations = new List<string>(),
        },
        backpack = new List<string>(),
        position = "",
    };

    //信号变量(状态变量)
    [DisplayOnly] public bool wanaChat = true; //控制是否可以碰撞生成动态房间
    [DisplayOnly] public bool allowActDirectly = true; //控制是否接收action方面传来的动作
    [DisplayOnly] public bool inRoom;
    [DisplayOnly] public ChatRoom room = null;
    [DisplayOnly] public bool onSpeaking;


    //动作
    public bool needWakeUp = false;


    [DisplayOnly] public bool flag_GetAction = false;

    //[DisplayOnly]
    public string action = "";

    //[DisplayOnly]
    public string actionObject; //作用的目标(单一)
    public List<string> actionArgs; //动作的参数
    [DisplayOnly] public string actionStatus; //动作完成状态: nothing to do, acting, fail, done
    [DisplayOnly] public string actionFeedback; //动作完成反馈(原因)

    private bool pre_wanaChat;
    private string pre_action;
    private string pre_object;
    private List<string> pre_args;

    // Start is called before the first frame update
    void Start()
    {
        speakPriority = (float)(General.random.NextDouble());
        if (name == "") name = transform.root.gameObject.name;
        pre_action = action;
        pre_object = actionObject;
        pre_args = actionArgs;
        preWords = tx.text;
        //test
        // onSpeaking = true;
        // FullActionFormat actionTemp = new FullActionFormat{
        //     npc_name = "土匪Red",
        //     action = "move",
        //     @object = "银行入口",
        //     parameters = new List<string>{}
        // };
        // flag_GetAction = true;
        // action = actionTemp.action;
        // actionObject = actionTemp.@object;
        // actionArgs = actionTemp.parameters;
        // Speak("我要去找牛仔John");
        // preWords = tx.text;

        needWakeUp = false;
    }

    void close_speaking_state()
    {
        onSpeaking = false;
    }

    void PlayBubbleSound()
    {
        if (bubbleSound != null)
        {
            bubbleSound.Play(); // 播放绑定的气泡声音
        }
    }

    public void Speak(string words)
    {
        onSpeaking = true;
        tx.text = words;
        action_SpeakController.StartSpeaking(words);
    }

    private void Update()
    {
        this.convID = this.npcState.position; //temp
        if (action == "" || action == null) actionStatus = "nothing to do";
        if ((pre_action != action) || (pre_object != actionObject))
        {
            ChangeAction();
        }
        else flag_GetAction = false;

        //if (wanaChat && pre_wanaChat != wanaChat && room) room.delayed_request(0f); //向房间发送一个启动对话包//先不考虑这个旁听后又插话的情况。可能后面专门放一个函数
        if (tx.text != preWords) // 当文字发生修改的时候
        {
            PlayBubbleSound(); // 播放气泡声音
            CancelInvoke("close_speaking_state");
            Invoke("close_speaking_state", 2f);
        }


        pre_action = action;
        pre_object = actionObject;
        pre_args = actionArgs;
        pre_wanaChat = wanaChat;
        preWords = tx.text;
    }

    private void ChangeAction()
    {
        pre_action = action;
        pre_object = actionObject;
        pre_args = actionArgs;

        Debug.Log($"{name} action: {action}, object: {actionObject}, args: {string.Join(",", actionArgs)}");
        flag_GetAction = true; //手工修改时
        if (action != "")
        {
            randomMove.Stop();
        }
        else
        {
            randomMove.Start();
        }
    }

    // 定义一个列表存储中文开场白
    private List<string> greetings = new List<string>
    {
        "你好，欢迎来到我们的世界！",
        "你好，请问你是谁？",
        "嗨！准备好开始冒险了吗？",
        "一个人类！",
        "啊，一个新面孔！很高兴见到你。"
    };

    public void StopAndSpeak(Vector3 position)
    {
        // 随机选择一个开场白
        string words = greetings[Random.Range(0, greetings.Count)];

        // 停止移动
        randomMove.Stop();
        
        // 发言
        Speak(words);

        // 使角色朝向指定位置
        // 确保角色不会改变其垂直方向的朝向
        Vector3 lookDirection = new Vector3(position.x, transform.position.y, position.z);
        // dodo 实现各个方向静止动画，朝向目标
        // transform.LookAt(lookDirection);
    }
    
    public void ContinueMove()
    {
        randomMove.Start();
    }
    
}