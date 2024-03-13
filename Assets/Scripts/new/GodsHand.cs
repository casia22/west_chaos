using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Collections;
using System;
using System.Threading.Tasks;
using Debug = UnityEngine.Debug;

//NPC包
[Serializable]
public struct NPCStateFormat
{
    public string position;
    public ObservationFormat observation;
    public List<string> backpack;
}

//初始化指令格式
[Serializable]
public struct NPCData
{
    public string name;
    public string desc;
    public NPCStateFormat npc_state;
}

public struct InitFormat
{
    public string func;
    public string scene_name;
    public string language;
    public List<NPCData> npc;
}

//请求对话指令格式
[Serializable]
public struct GenConvFormat
{
    public string func;
    public bool stream;
    public List<string> npc;
    public string scenario_name;
    public string location;
    public string topic;

    public List<NPCStateFormat> npc_states;

    //玩家
    public string starting;
    public string player_desc;
    public int memory_k;
    public string length;
}

//接收包格式
[Serializable]
public struct ActionFormat
{
    public string type;
    public string args;
}

[Serializable]
public struct LinesFormat
{
    public string type;
    public string state;
    public string name;
    public string mood;
    public string words;
    public ActionFormat action;
}

public struct ReceiveConvFormat
{
    public string name;
    public string location;
    public string id;
    public int length;
    public List<LinesFormat> lines;
}

public struct SingleLineFormat
{
    public string name;
    public string mode;
    public string id;
    public string location;
    public int index;
    public LinesFormat one_line;
}

//re_create_conversation游戏端发给引擎的包
public struct reGenConversation
{
    public string func; //"re_create_conversation"
    public bool stream;
    public string id; //"123456789",  # conversation对象的索引号
    public string character; // "警长",  # 新加入角色的名称
    public string interruption; //"大家好呀，你们刚刚在说什么",  # 玩家插入的说话内容
    public string player_desc; // "玩家是一个疯狂的冒险者，喜欢吃圆圆的东西",  # 玩家的描述，可选留空
    public string length; // "M"  # 可以选择的剧本长度，S M L X 可选。 
}

//游戏端传给引擎端的确认收到对话格式
public struct ConfirmFormat
{
    public string func;
    public string conversation_id;
    public int index;
}

[Serializable]
public struct ObservationFormat
{
    public List<string> people;
    public List<string> items;
    public List<string> locations;
}

//启动动作包格式
public struct WakeUpFormat
{
    public string func; //"wake_up",
    public string npc_name;
    public string scenario_name;
    public NPCStateFormat npc_state;
    public string time; //"2021-01-01 12:00:00", # 游戏世界的时间戳
}

//动作执行完成包格式
public struct ActionDone
{
    public string func; //"action_done"
    public string npc_name; //"李大妈",
    public string status; //"success/fail",
    public string time; //"2021-01-01 12:00:00", # 游戏世界的时间戳
    public string scenario_name;
    public NPCStateFormat npc_state;
    public string action; //"mov",
    public string @object; //"李大爷家",
    public List<string> parameters; //[],
    public string reason; //"", # "王大妈在去往‘警察局’的路上被李大爷打断"
}


//接收到的动作格式
[Serializable]
public struct FullActionFormat
{
    public string name; //"action",
    public string npc_name; //"王大妈",
    public string action; //"chat",
    public string @object; // 李大爷",
    public List<string> parameters; //["你吃饭了没？"],
}


// Talk Module 20240312
// Player to NPC 对话包格式
[Serializable]
public struct TalkFormat
{
    public string func; // talk2npc
    public string npc_name;
    public string time; //"2021-01-01 12:00:00", # 游戏世界的时间戳
    public string scenario_name;
    public NPCStateFormat npc_state;
    public string player_name;
    public string speech_content;
    public List<string> items_visible;
    public string state;
}

// 收到的对话结果
[Serializable]
public struct TalkResultFormat
{
    public string name;
    public string npc_name;
    public string answer;
    public List<FullActionFormat> actions;
}


//the dialog ctrl class for every scene
public class DialogScene
{
    private string targetUrl;
    private int targetPort;
    private int listenPort;
    public UdpClient sock;
    private string language;
    private string time;
    private Thread listenThread;
    private bool thread_stop;

    public int num_initialized;
    public bool flag_ConvReceived;
    public bool flag_ActReceived;
    public List<ReceiveConvFormat> receivedConvs = new List<ReceiveConvFormat>();
    public List<SingleLineFormat> receivedLines = new List<SingleLineFormat>();
    public List<FullActionFormat> receivedActions = new List<FullActionFormat>();
    public List<TalkResultFormat> receivedTalkResults = new List<TalkResultFormat>();

    public DialogScene(string targetUrl = "::1", int targetPort = 8199, int listenPort = 8084, string lang = "e",
        string time = "")
    {
        this.targetUrl = targetUrl;
        this.targetPort = targetPort;
        this.listenPort = listenPort;
        this.language = lang;
        this.time = time;
        this.sock = new UdpClient(AddressFamily.InterNetworkV6);
        //this.sock.Client.ReceiveTimeout = 5000;
        this.listenThread = new Thread(Listen);
        this.listenThread.Start();
        this.thread_stop = false;
        this.num_initialized = 0;
    }

    public void Listen()
    {
        //接收包
        IPEndPoint localEndPoint = new IPEndPoint(IPAddress.IPv6Loopback, this.listenPort);
        this.sock.Client.Bind(localEndPoint);

        string receivedData = "";
        while (!this.thread_stop)
        {
            Debug.Log("listening");
            byte[] data = this.sock.Receive(ref localEndPoint);
            string packet = Encoding.UTF8.GetString(data); //Debug.LogFormat("get packet: {0}", packet);
            string[] parts = packet.Split('@');
            string lastPart = parts[parts.Length - 1];
            receivedData += lastPart;
            if (receivedData.EndsWith("}")) //多包机制下，此为收到最后一个包
            {
                Debug.LogFormat("get contents: {0}", receivedData);
                // 解析收到的包
                if (receivedData.Contains("{\"name\": \"inited\"")) // 初始化成功
                {
                    Debug.Log("Successful initialization.");
                    num_initialized += 1;
                    Debug.Log($"Successful initialization. {num_initialized}");
                }
                else if (receivedData.Contains("{\"name\": \"conversation\"")) // 收到对话
                {
                    Debug.Log("Get Conversation.");
                    if (receivedData.Contains("one_line"))
                    {
                        SingleLineFormat json_data = JsonUtility.FromJson<SingleLineFormat>(receivedData);
                        Debug.Log($"Get Conversation.{JsonUtility.ToJson(json_data)}");
                        receivedLines.Add(json_data);
                    }
                    else
                    {
                        ReceiveConvFormat json_data = JsonUtility.FromJson<ReceiveConvFormat>(receivedData);
                        Debug.Log($"Get Conversation.{JsonUtility.ToJson(json_data)}");
                        receivedConvs.Add(json_data);
                    }

                    flag_ConvReceived = true;
                }
                else if (receivedData.Contains("{\"name\": \"action\"")) // 收到动作
                {
                    Debug.Log("Get Action.");
                    FullActionFormat json_data = JsonUtility.FromJson<FullActionFormat>(receivedData);
                    Debug.Log($"Get Action. {JsonUtility.ToJson(json_data)}");
                    receivedActions.Add(json_data);
                    flag_ActReceived = true;
                }
                else if (receivedData.Contains("{\"name\": \"talk_result\"")) // 收到对话结果
                {
                    Debug.Log("Get Talk Result.");
                    TalkResultFormat jsonData = JsonUtility.FromJson<TalkResultFormat>(receivedData);
                    Debug.Log($"Get Talk Result. {JsonUtility.ToJson(jsonData)}");
                    receivedTalkResults.Add(jsonData);
                }
                receivedData = ""; // 收到最后一个包，重置收到的内容
            }
        }
        //Debug.Log(this.thread_stop);
    }

    public void InitEngine(string scene_name, List<NPCData> npc = null)
    {
        //创建并发送场景启动包(to npc_engine)
        InitFormat init_data = new InitFormat
        {
            func = "init",
            language = language,
            scene_name = scene_name,
            npc = npc,
        };

        SendData(init_data);
    }

    public GenConvFormat GenerateConversation(bool use_stream, Dictionary<string, Speaker> npc, string scenario_name,
        string location, string topic, string starting = "", string player_desc = "", int memory_k = 3,
        string length = "S")
    {
        //创建并发送请求对话包
        List<NPCStateFormat> temp_tates = new List<NPCStateFormat>();
        foreach (Speaker sp in npc.Values)
        {
            temp_tates.Add(new NPCStateFormat()
            {
                position = sp.location,
                observation = sp.observation,
                backpack = new List<string>()
            });
        }

        GenConvFormat conversation_data = new GenConvFormat
        {
            func = "create_conversation",
            stream = use_stream,
            npc = new List<string>(npc.Keys),
            scenario_name = scenario_name,
            location = location,
            topic = topic,
            npc_states = temp_tates,
            starting = starting,
            player_desc = player_desc,
            memory_k = memory_k,
            length = length
        };
        //Debug.Log(JsonUtility.ToJson(conversation_data));
        SendData(conversation_data);
        return conversation_data;
    }

    public void ConfirmConversation(string conversationId, int index)
    {
        //创建并发送“确认收到对话”包
        ConfirmFormat confirm_data = new ConfirmFormat
        {
            func = "confirm_conversation_line",
            conversation_id = conversationId,
            index = index
        };

        SendData(confirm_data);
    }

    // 创建并发送Talk包
    public void Talk2Npc(string npcName, string scenarioName, NPCStateFormat npcState, string playerName,
        string speechContent, List<string> itemsVisible, string state)
    {
        TalkFormat talkData = new TalkFormat
        {
            func = "talk2npc",
            npc_name = npcName,
            time = time,
            scenario_name = scenarioName,
            npc_state = npcState,
            player_name = playerName,
            speech_content = speechContent,
            items_visible = itemsVisible,
            state = state
        };
        SendData(talkData);
    }


    public void WakeNpcUp(string npc_name, string scenario_name, ObservationFormat obsv, string pos = "")
    {
        //创建并发送启动动作包
        WakeUpFormat wkup = new WakeUpFormat
        {
            func = "wake_up",
            npc_name = npc_name,
            scenario_name = scenario_name,
            npc_state = new NPCStateFormat
            {
                position = pos,
                observation = obsv,
                backpack = new List<string>(),
            },
            time = time,
        };
        SendData(wkup);
    }

    public void ConfirmActionDone(string npc_name, string scenario_name, string action, string obj,
        List<string> parameters, ObservationFormat obsv, string status = "success", string pos = "", string reason = "")
    {
        //创建并发送动作完成包
        ActionDone actionDone = new ActionDone
        {
            func = "action_done",
            npc_name = npc_name,
            status = status, //"success/fail",
            time = time, //"2021-01-01 12:00:00", # 游戏世界的时间戳
            scenario_name = scenario_name,
            npc_state = new NPCStateFormat
            {
                position = pos,
                observation = obsv,
                backpack = new List<string>(),
            },
            action = action, //"mov",
            @object = obj, //"李大爷家",
            parameters = parameters, //[],
            reason = reason, //"", # "王大妈在去往‘警察局’的路上被李大爷打断"
        };
        SendData(actionDone);
    }

    //发送包
    private void SendData(object data)
    {
        string json = JsonUtility.ToJson(data);
        Debug.Log($"Packet sent: {json}");
        json = $"@1@1@{json}";
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        //add seperator
        /*
        byte[] separator = Encoding.UTF8.GetBytes("@@@");
        byte[] dataWithSeparator = new byte[bytes.Length + separator.Length];
        bytes.CopyTo(dataWithSeparator, 0);
        separator.CopyTo(dataWithSeparator, bytes.Length);*/

        this.sock.Send(bytes, bytes.Length, this.targetUrl, this.targetPort);
    }

    //退出
    public void Dispose()
    {
        this.sock.Close();
        this.thread_stop = true;
        this.listenThread.Join();
    }
}

//the scene and npc ctrl class for every scene
public class GodsHand : MonoBehaviour
{
    // 程序
    Process process;
    public List<string> scene_names;

    public enum Language
    {
        English,
        Chinese
    }

    public Language language;
    public bool useStream;

    [DisplayOnly] public string time = "";
    [DisplayOnly] public List<ChatRoom> rooms;
    [DisplayOnly] public List<Speaker> speakers;

    [HideInInspector] public DialogScene scene;

    private bool all_start = false;
    private string[] language_choice = { "e", "c" };
    private string language_str;

    void runProcess()
    {
        // 设置Python脚本路径和参数
        string scriptPath = Application.dataPath + "/" + "Scripts/NPCEngine.py";
        string arguments = ""; // 传递给Python脚本的参数，以空格分隔

        // 创建一个进程启动信息
        ProcessStartInfo startInfo = new ProcessStartInfo();
        startInfo.FileName = "python"; // Python解释器的路径，如果已经设置了环境变量，可以直接使用"python"
        startInfo.Arguments = $"\"{scriptPath}\" {arguments}";
        ; // 构造命令行参数
        startInfo.UseShellExecute = false; // 不使用操作系统的shell启动进程
        startInfo.CreateNoWindow = true; // 不创建新窗口

        // 启动Python进程
        process = Process.Start(startInfo);
        Debug.Log("运行外部程序成功！");
    }

    void genConversations()
    {
        // foreach (ChatRoom room in rooms)
        // {
        //     if (room.chatRequest)
        //     { scene.GenerateConversation(use_stream: useStream, npc: room.members, room.scene, room.location,
        //             room.topic, starting: room.interruptSpeech);
        //         room.chatRequest = false;
        //     }
        // }
    }

    public void Talk2Npc(string playerName, string npcName, string scenarioName, string speechContent,
        List<string> itemsVisible, string state)
    {
        scene.Talk2Npc(npcName, scenarioName, new NPCStateFormat(), playerName, speechContent, itemsVisible, state);
    }

    void genAction_WakeUp_Done()
    {
        foreach (Speaker sp in speakers)
        {
            if (sp.needWakeUp)
            {
                scene.WakeNpcUp(npc_name: sp.name, scenario_name: sp.scene, obsv: sp.observation, sp.location);
                sp.needWakeUp = false;
            }

            if (sp.actionStatus == "done")
            {
                scene.ConfirmActionDone(sp.name, sp.scene, sp.action, sp.actionObject, sp.actionArgs, sp.observation,
                    "success", sp.location, sp.actionFeedback);
                sp.actionStatus = "has successed";
            }
            else if (sp.actionStatus == "fail")
            {
                scene.ConfirmActionDone(sp.name, sp.scene, sp.action, sp.actionObject, sp.actionArgs, sp.observation,
                    "fail", sp.location, sp.actionFeedback);
                sp.actionStatus = "has failed";
            }
        }
    }

    void not_start()
    {
        Debug.Log("engine not start yet");
    }

    IEnumerator DelayedStart(float delayInSeconds)
    {
        yield return new WaitForSeconds(delayInSeconds); // 等待指定的秒数
        //runProcess();//在非debug时启动这句话
        //Task.Delay(2000).Wait();


        // 发送初始化包
        foreach (string sc in scene_names)
        {
            scene.InitEngine(sc, null);
        }

        speakers = new List<Speaker>();
        rooms = new List<ChatRoom>();
        speakers.AddRange(FindObjectsOfType<Speaker>());
        rooms.AddRange(FindObjectsOfType<ChatRoom>());
        InvokeRepeating("not_start", 10f, 10f);
    }

    private void Start()
    {
        language_str = language_choice[(int)language];
        if (time == "") time = General.getTime(language_str);
        scene = new DialogScene(lang: language_str, time: time);
        StartCoroutine(DelayedStart(1)); // 游戏在启动后等待1秒后再开始请求NPC行为
    }

    private void Update()
    {
        if (scene.num_initialized >= scene_names.Count)
        {
            all_start = true;
            CancelInvoke("not_start");
            Debug.Log($"initialization Done: {scene.num_initialized}");
            scene.num_initialized = -1;
        }

        if (all_start) //调试时用true
        {
            genConversations(); //扫描每一个room，符合者为其申请Conversation
            if (scene.flag_ConvReceived) //收到npc_engine的Conv包
            {
                if (useStream)
                {
                    rooms.RemoveAll(item => item == null); // 清空丢失的元素
                    Debug.Log("分配到房间");
                    if (scene.receivedLines.Count > 0)
                    {
                        SingleLineFormat line = scene.receivedLines[0];
                        foreach (ChatRoom room in rooms)
                        {
                            if (line.location == room.location)
                            {
                                Debug.Log($"分配对话到{room.location}");
                                room.receiveLines.Add(line);
                                room.getConv = true;
                            }
                        }

                        scene.receivedLines.RemoveAt(0);
                    }
                }
                else
                {
                    List<ReceiveConvFormat> t = new List<ReceiveConvFormat>();
                    rooms.RemoveAll(item => item == null); //清空丢失的元素
                    foreach (ReceiveConvFormat conv in scene.receivedConvs) //分配Conversation
                    {
                        foreach (ChatRoom room in rooms)
                        {
                            if (conv.location == room.location)
                            {
                                Debug.Log($"分配对话到{room.location}");
                                room.receiveConv = conv;
                                room.getConv = true;
                                t.Add(conv);
                            }
                        }
                    }

                    foreach (ReceiveConvFormat conv in t) //删除已经分配好的Conversation
                    {
                        scene.receivedConvs.Remove(conv);
                    }
                }

                scene.flag_ConvReceived = false;
            }

            genAction_WakeUp_Done(); //生成动作结束的包
            if (scene.flag_ActReceived)
            {
                List<FullActionFormat> actions = new List<FullActionFormat>();
                speakers.RemoveAll(item => item == null); //安全起见，清空丢失的元素
                foreach (FullActionFormat act in scene.receivedActions) //分配Action
                {
                    foreach (Speaker sp in speakers)
                    {
                        if (act.npc_name == sp.name)
                        {
                            if (sp.allowActDirectly)
                            {
                                Debug.Log($"分配动作到{sp.name}。");
                                sp.action = act.action;
                                sp.actionObject = act.@object;
                                sp.actionArgs = act.parameters;
                                sp.flag_GetAction = true; //用于speaker中判断收到动作
                                actions.Add(act);
                            }
                            else
                            {
                                Debug.Log($"{sp.name}正在等待对话，动作分配失败。");
                            }
                        }
                    }
                }

                foreach (FullActionFormat act in actions) //删除已经分配好的Actions
                {
                    scene.receivedActions.Remove(act);
                }

                scene.flag_ActReceived = false;
            }
            
            if (scene.receivedTalkResults.Count > 0)
            {
                TalkResultFormat talkResult = scene.receivedTalkResults[0];
                foreach (Speaker sp in speakers)
                {
                    if (sp.name == talkResult.npc_name)
                    {
                        sp.onSpeaking = true;
                        var actionTemp = talkResult.actions[0];
                        sp.flag_GetAction = true;
                        sp.action = actionTemp.action;
                        sp.actionObject = actionTemp.@object;
                        sp.actionArgs = actionTemp.parameters;
                        sp.Speak(talkResult.answer);
                        sp.preWords = talkResult.answer;
                        break;

                    }
                }
                scene.receivedTalkResults.RemoveAt(0);
            }
        }
    }

    private void OnDestroy()
    {
        Debug.Log("OnDestroy");
        scene.Dispose();
        //scene.sock.Close();
        process.Close();
    }

    private void OnApplicationQuit()
    {
        Debug.Log("OnApplicationQuit");
        scene.Dispose();
        //scene.sock.Close();
        process.Close();
    }
}