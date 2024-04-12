using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 定义一个聊天室类，用于处理游戏中的聊天室逻辑，包括成员管理、对话处理等。
public class ChatRoom : MonoBehaviour
{
    // 添加CircleCollider2D组件
    public CircleCollider2D roomCollider2D;
    // 聊天室的位置。
    public string location = "";

    // 进入聊天室所需的最少成员数。
    public int minimumNumber = 2;

    // 聊天室所在的场景名称。
    public string scene = "";

    // 聊天主题，使用TextArea属性以在Unity编辑器中提供一个更大的文本框。
    [TextArea(3, 10)] public string topic = "";

    // 允许的等待对话的最长时间，使用Range属性限制在30到180秒之间。
    [Range(30f, 180f)] public float allowedWaitingTimeForConv = 60f;

    // 以下字段主要用于显示目的，且被标记为临时（temp）。
    [DisplayOnly] public Dictionary<string, Speaker> members = new Dictionary<string, Speaker>();
    [DisplayOnly] public string interruptSpeech = "";
    [DisplayOnly] public bool isDynamic = false;
    [DisplayOnly] public List<string> membersName;
    [DisplayOnly] public bool chatRequest;
    [DisplayOnly] public bool isChatting;

    // 以下字段被隐藏，不在Unity编辑器中显示。
    [DisplayOnly] public bool getConv;
    [DisplayOnly] public ReceiveConvFormat receiveConv = new ReceiveConvFormat();
    [DisplayOnly] public List<SingleLineFormat> receiveLines = new List<SingleLineFormat>();
    private GodsHand godsHand;

    // 一个协程方法，用于逐字显示对话。
    private IEnumerator PrintWordsOneByOne()
    {
        // 等待0.4秒作为对话开始前的准备时间。
        yield return new WaitForSeconds(0.4f);
        Debug.Log($"房间{location}正在分配对话给的每个npc。");
        // 遍历接收到的对话行。
        for (int i = 0; i < receiveConv.lines.Count; i++)
        {
            var line = receiveConv.lines[i];
            string linestr = JsonUtility.ToJson(line);
            // 根据对话行的内容进行不同的处理。
            if (line.words == "" && line.action.type == null)
            {
                Debug.Log($"此行为空：{linestr}");
                continue;
            }
            else if (line.action.type == null)
            {
                Debug.Log($"此行有动作：{linestr}");
            }

            Speaker speaker = null;
            // 检查当前成员是否在聊天室中。
            if (members.ContainsKey(line.name))
            {
                speaker = members[line.name];
                Debug.Log($"{receiveConv.lines.Count}-{speaker.name}: {line.words}");
            }
            else
            {
                Debug.Log($"跳过一个人物：{linestr}");
                continue; // 跳过不在聊天室的成员。
            }

            Text tx = speaker.tx;
            tx.text = "";
            yield return new WaitForSeconds(0.1f); // 模拟思考时间。
            if (tx != null)
            {
                speaker.onSpeaking = true;
                // 逐字符显示对话内容。
                if (line.words.Length > 3 || !line.words.Contains("空"))
                {
                    foreach (char c in line.words)
                    {
                        tx.text += c;
                        yield return new WaitForSeconds(0.1f);
                    }
                }
                else
                {
                    Debug.Log($"{speaker.name}输出为空");
                }

                speaker.onSpeaking = false;
            }

            // 处理动作，如果有的话。
            if (!line.action.Equals(default(ActionFormat)))
            {
                speaker.action = line.action.type;
                speaker.actionObject = line.action.args;
            }

            // 确认对话已被处理。
            godsHand.scene.ConfirmConversation(receiveConv.id, i);
            yield return new WaitForSeconds(0.5f); // 对话保持时间。
        }

        Debug.Log("对话结束。");
        receiveConv = new ReceiveConvFormat(); // 重置接收到的对话。
    }

    // 另一个协程，用于处理逐行对话。
    private IEnumerator LineWordsOneByOne()
    {
        // 循环处理每一行对话，直到所有行都被处理。
        while (receiveLines.Count > 0)
        {
            SingleLineFormat single_line = receiveLines[0];
            receiveLines.RemoveAt(0);
            var line = single_line.one_line;
            string linestr = JsonUtility.ToJson(line);
            // 对每一行对话进行处理。
            if (line.words == "" && line.action.type == null)
            {
                Debug.Log($"此行为空：{linestr}");
                continue;
            }
            else if (line.action.type == null)
            {
                Debug.Log($"此行有动作：{linestr}");
            }

            Speaker speaker = null;
            // 检查成员是否在聊天室中。
            if (members.ContainsKey(line.name))
            {
                speaker = members[line.name];
                Debug.Log($"{speaker.name}: {line.words}");
            }
            else
            {
                Debug.Log($"跳过一个人物：{linestr}");
                continue; // 跳过不在聊天室的成员。
            }

            Text tx = speaker.tx;
            tx.text = "";
            if (tx != null)
            {
                speaker.onSpeaking = true;
                // 逐字符显示对话内容。
                if (line.words.Length > 3 || !line.words.Contains("空"))
                {
                    foreach (char c in line.words)
                    {
                        tx.text += c;
                        yield return new WaitForSeconds(0.1f);
                    }
                }
                else
                {
                    Debug.Log($"{speaker.name}输出为空");
                }

                speaker.onSpeaking = false;
            }

            // 处理动作，如果有的话。
            if (!line.action.Equals(default(ActionFormat)))
            {
                speaker.action = line.action.type;
                speaker.actionObject = line.action.args;
            }

            // 确认对话已被处理。
            godsHand.scene.ConfirmConversation(single_line.id, single_line.index);
            Debug.Log($"完成了一行对话。");
        }

        isChatting = false; // 更新聊天状态为非聊天状态。
    }

    // 改变成员的动作状态。
    void changeSpeakerAction(bool open = true)
    {
        if (open)
        {
            Debug.Log($"{this.location}恢复成员动作");
            foreach (Speaker sp in members.Values) sp.allowActDirectly = true;
        }
        else
        {
            Debug.Log($"{this.location}关闭了成员的动作");
            foreach (Speaker sp in members.Values) sp.allowActDirectly = false;
        }
    }

    // 打开成员的动作权限。
    void open_speaker_action()
    {
        changeSpeakerAction(open: true);
    }

    // 请求开始一次对话。
    void requireConversation()
    {
        if (members.Count >= minimumNumber)
        {
            chatRequest = true;
            changeSpeakerAction(open: false); // 请求对话后暂时关闭成员动作。
        }
    }

    // 获取聊天室所在的场景信息。
    void GetScene()
    {
        // 获取scene的方法
        GameObject[] scs = GameObject.FindGameObjectsWithTag("scene");
        float min_distance = -1f;
        foreach (GameObject sc in scs)
        {
            float distance = Vector3.Distance(sc.transform.position, transform.position);
            if (min_distance < 0f || min_distance > distance)
            {
                min_distance = distance;
                scene = sc.name;
            }
        }
    }

    // 延迟请求对话。
    public void delayed_request(float delay = 3f)
    {
        // 取消当前的对话请求调用，并在指定延迟后重新请求对话。
        CancelInvoke("requireConversation");
        Invoke("requireConversation", delay);
        CancelInvoke("open_speaker_action");
        // 在指定延迟加上允许的等待时间后，重新打开成员的动作权限。
        Invoke("open_speaker_action", delay + allowedWaitingTimeForConv);
    }

    // 每帧调用。
    void Update()
    {
        membersName = new List<string>(members.Keys);
        if (godsHand.useStream)
        {
            if (getConv && !isChatting) // 如果接收到新的有效对话行且当前未在聊天状态。
            {
                Debug.Log("对话房间收到单行对话。");
                getConv = false;
                isChatting = true;
                StartCoroutine("LineWordsOneByOne");
            }
        }
        else
        {
            if (getConv && receiveConv.lines != null) // 如果接收到新的有效对话。
            {
                StopCoroutine("PrintWordsOneByOne");
                Debug.Log("对话房间收到对话。");
                isChatting = true;
                getConv = false;
                StartCoroutine("PrintWordsOneByOne");
            }
        }
    }
    //
    // // 当一个对象进入该聊天室的触发器区域时调用。
    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     Speaker other_speaker = other.gameObject.GetComponent<Speaker>();
    //     // 如果是想要聊天的Speaker，并且之前未加入到聊天室，则加入该Speaker。
    //     if (other_speaker && other_speaker.wanaChat && !members.ContainsValue(other_speaker))
    //     {
    //         delayed_request();
    //         members.Add(other_speaker.name, other_speaker);
    //         other_speaker.npcState.position = location;
    //         other_speaker.inRoom = true;
    //         UnityEngine.Debug.Log($"{this.location}增加一个成员：{other_speaker.name}");
    //         other_speaker.room = this;
    //     }
    // }

    public void InitMembers(List<string> memberNames, List<Speaker> membersSpeakers)
    {
        for (int i = 0; i < memberNames.Count; i++)
        {
            members.Add(memberNames[i], membersSpeakers[i]);
            membersSpeakers[i].npcState.position = location;
            membersSpeakers[i].inRoom = true;
            membersSpeakers[i].room = this;
            Debug.Log($"{this.location}增加一个成员：{membersSpeakers[i].name}");
        }
    }

    public void InitRoom(Vector3 center, float distance, string location, string scene, string topic, bool isDynamic, Dictionary<string, Speaker> members, string starting)
    {
        
        godsHand = FindObjectOfType<GodsHand>();
        gameObject.layer = LayerMask.NameToLayer("convo"); // chatRoom必须跟soul在同一个层，也就是convo层。
        roomCollider2D = gameObject.AddComponent<CircleCollider2D>();
        roomCollider2D.isTrigger = true; // 设置CircleCollider2D为触发器
        transform.position = center;
        roomCollider2D.radius = distance + 0.5f;
        this.location = location;
        this.scene = scene;
        this.topic = topic;
        this.isDynamic = isDynamic;
        this.members = members;
        foreach (Speaker sp in members.Values)
        {
            sp.npcState.position = this.location;
            sp.inRoom = true;
            sp.room = this;
        }
        this.interruptSpeech = starting;
        chatRequest = true;
        if (location == "") this.location = gameObject.name;
        if (scene == "") GetScene();
        if (allowedWaitingTimeForConv < 30f) allowedWaitingTimeForConv = 90f;
        isChatting = false;
        // delayed_request(0.1f);
    }

    public void AddMember(Speaker speaker, string starting)
    {
        this.interruptSpeech = starting;
        members.Add(speaker.name, speaker);
        speaker.npcState.position = location;
        speaker.inRoom = true;
        speaker.room = this;
        isChatting = false;
        foreach (Speaker sp in members.Values)
        {
            sp.onSpeaking = false;
        }
        // todo, 有成员加入，将对话停下来，再重新生成对话
        if (godsHand.useStream)
        {
            StopCoroutine("LineWordsOneByOne");
        }
        else
        {
            StopCoroutine("PrintWordsOneByOne");
        }
        requireConversation();
        Debug.Log($"{this.location}增加一个成员：{speaker.name}");
    }

    // 当一个对象离开该聊天室的触发器区域时调用。
    private void OnTriggerExit2D(Collider2D other)
    {
        Speaker other_speaker = other.gameObject.GetComponent<Speaker>();
        // 如果是之前加入的Speaker，则从聊天室中移除。
        if (other_speaker && members.ContainsValue(other_speaker))
        {
            delayed_request();
            members.Remove(other_speaker.name);
            other_speaker.npcState.position = "";
            other_speaker.tx.text = "";
            other_speaker.inRoom = false;
            UnityEngine.Debug.Log($"{this.location}减少一个成员：{other_speaker.name}");
            other_speaker.allowActDirectly = true;
            if (other_speaker.room == this) other_speaker.room = null;
            // 如果聊天室设置为动态的，并且成员数降至1以下，则恢复成员动作权限，并销毁该聊天室对象。
            if (isDynamic && members.Count <= 1)
            {
                changeSpeakerAction(open: true);
                godsHand.rooms.Remove(this);
                Destroy(gameObject);
            }
        }
    }
}