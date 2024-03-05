using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class ChatRoom : MonoBehaviour
{
    public string location="";
    public int minimumNumber=2;
    public string scene="";
    [TextArea(3, 10)] // 设置文本框的初始行数和最大行数
    public string topic="";
    [Range(30f, 180f)]
    public float allowedWaitingTimeForConv=60f;

    //show only, temp
    [DisplayOnly]
    public Dictionary<string, Speaker> members = new Dictionary<string, Speaker>();
    [DisplayOnly]
    public string interruptSpeech = "";
    [DisplayOnly]
    public bool isDynamic = false;
    [DisplayOnly]
    public List<string> membersName;
    [DisplayOnly]
    public bool chatRequest;
    [DisplayOnly]
    public bool isChatting;
    //[DisplayOnly]
    //public string words;

    //can't see
    [DisplayOnly]
    public bool getConv;
    [DisplayOnly]
    public ReceiveConvFormat receiveConv = new ReceiveConvFormat();
    [DisplayOnly]
    public List<SingleLineFormat> receiveLines = new List<SingleLineFormat>();
    private GodsHand godsHand;
    
    private IEnumerator PrintWordsOneByOne()//用async无法改变外部变量，使用这个协程可以
    {
        yield return new WaitForSeconds(0.4f); // 对话开始准备时间
        Debug.Log($"房间{location}正在分配对话给的每个npc。");
        for (int i = 0; i < receiveConv.lines.Count; i++)
        {
            var line = receiveConv.lines[i];
            string linestr = JsonUtility.ToJson(line);
            if (line.words == "" && line.action.type==null) { Debug.Log($"此行为空：{linestr}"); continue; }
            else if(line.action.type == null) Debug.Log($"此行有动作：{linestr}");
            Speaker speaker = null;
            if (members.ContainsKey(line.name)) // 若房间的人物字典members包含接收到的对话中的人物
            {
                speaker = members[line.name];
                Debug.Log($"{receiveConv.lines.Count}-{speaker.name}: {line.words}");
            } 
            else
            {
                Debug.Log($"跳过一个人物：{linestr}");
                continue; // 防止人物乱入 or break
            }
            Text tx = speaker.tx;
            tx.text = "";
            yield return new WaitForSeconds(0.1f); // 思考(空白时间)
            if (tx != null)
            {
                speaker.onSpeaking = true;
                if (line.words.Length>3 || !line.words.Contains("空"))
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
            if (!line.action.Equals(default(ActionFormat)))
            {
                speaker.action = line.action.type;
                speaker.actionObject = line.action.args;
            }
            godsHand.scene.ConfirmConversation(receiveConv.id, i);
            yield return new WaitForSeconds(0.5f); // 保持时间
        }
        Debug.Log("对话结束。");
        receiveConv = new ReceiveConvFormat();
    }
    private IEnumerator LineWordsOneByOne()//用async无法改变外部变量，使用这个协程可以
    {
        while (receiveLines.Count > 0) {
            SingleLineFormat single_line = receiveLines[0];
            receiveLines.RemoveAt(0);
            var line = single_line.one_line;
            string linestr = JsonUtility.ToJson(line);
            if (line.words == "" && line.action.type == null) { Debug.Log($"此行为空：{linestr}"); continue; }
            else if (line.action.type == null) Debug.Log($"此行有动作：{linestr}");//【有错】
            Speaker speaker = null;
            if (members.ContainsKey(line.name)) // 若房间的人物字典members包含接收到的对话中的人物
            {
                speaker = members[line.name];
                Debug.Log($"{speaker.name}: {line.words}");
            }
            else
            {
                Debug.Log($"跳过一个人物：{linestr}");
                continue; // 防止人物乱入 or break
            }
            Text tx = speaker.tx;
            tx.text = "";
            if (tx != null)
            {
                speaker.onSpeaking = true;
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
            if (!line.action.Equals(default(ActionFormat)))
            {
                speaker.action = line.action.type;
                speaker.actionObject = line.action.args;
            }
            godsHand.scene.ConfirmConversation(single_line.id, single_line.index);
            Debug.Log($"完成了一行对话。");
        }
        isChatting = false;
    }

    void changeSpeakerAction(bool open=true)
    {
        if (open)
        {
            Debug.Log($"{this.location}恢复成员动作");
            foreach (Speaker sp in members.Values) sp.allowActDirectly = true;
        }
        else
        {
            Debug.Log($"{this.location}关闭了成员的动作");
            foreach (Speaker sp in members.Values) sp.allowActDirectly = false;//【代办】
        }
    }
    void open_speaker_action()
    {
        changeSpeakerAction(open: true);
    }
    void requireConversation()
    {
        if (members.Count >= minimumNumber)
        {
            chatRequest = true;
            changeSpeakerAction(open: false);//请求对话后一段时间先关闭
        }
    }
    void GetScene()
    {
        GameObject[] scs = GameObject.FindGameObjectsWithTag("scene");
        float min_distance = -1f;
        foreach (GameObject sc in scs)
        {
            float distance = Vector3.Distance(sc.transform.position, transform.position);
            //Debug.Log($"{targetName}, {sc.name}, {distance}");
            if (min_distance < 0f || min_distance > distance)
            {
                min_distance = distance;
                scene = sc.name;
            }
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        godsHand = FindObjectOfType<GodsHand>();
        // 在游戏开始后的200秒后开始调用名为"requireConversation"的方法，然后每隔200秒重复调用一次该方法
        InvokeRepeating("requireConversation", 200f,200f);//不断创建对话，防止所有角色都不移动
        if (location == "") location = gameObject.name;
        if (scene == "") GetScene();
        if (allowedWaitingTimeForConv < 30f) allowedWaitingTimeForConv = 90f;
        isChatting = false;
    }

    public void delayed_request(float delay=3f)
    {
        CancelInvoke("requireConversation");
        Invoke("requireConversation", delay);//稳定三秒再确定
        CancelInvoke("open_speaker_action");
        Invoke("open_speaker_action", delay + allowedWaitingTimeForConv);//请求对话后一段时间后再打开，不能invoke带参数的
    }

    // Update is called once per frame
    void Update()
    {
        membersName = new List<string>(members.Keys);
        if (godsHand.useStream)
        {
            if (getConv && !isChatting) //新的有效对话行
            {
                Debug.Log("对话房间收到单行对话。");
                getConv = false;
                isChatting = true;
                StartCoroutine("LineWordsOneByOne");
            }
        }
        else
        {
            if (getConv && receiveConv.lines != null)//新的有效对话
            {
                StopCoroutine("PrintWordsOneByOne");
                Debug.Log("对话房间收到对话。");
                //words = receiveConv.lines[0].words;
                isChatting = true;
                getConv = false;
                StartCoroutine("PrintWordsOneByOne");
            }
        }
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        Speaker other_speaker = other.gameObject.GetComponent<Speaker>();
        if (other_speaker && other_speaker.wanaChat && !members.ContainsValue(other_speaker))//只记录新加入的speaker
        {
            delayed_request();
            members.Add(other_speaker.name, other_speaker);
            other_speaker.location = location; other_speaker.inRoom = true;
            UnityEngine.Debug.Log($"{this.location}增加一个成员：{other_speaker.name}");
            other_speaker.room = this;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        Speaker other_speaker = other.gameObject.GetComponent<Speaker>();

        if (other_speaker && members.ContainsValue(other_speaker))
        {
            delayed_request();
            members.Remove(other_speaker.name);
            other_speaker.location = ""; other_speaker.tx.text = ""; other_speaker.inRoom = false;//anno: bugs might accur when chatRooms overlap
            UnityEngine.Debug.Log($"{this.location}减少一个成员：{other_speaker.name}");
            other_speaker.allowActDirectly = true;
            if (other_speaker.room == this) other_speaker.room = null;
            if (isDynamic && members.Count <= 1)
            {
                changeSpeakerAction(open: true);
                godsHand.rooms.Remove(this);
                Destroy(gameObject);
            }
        }
    }

}
