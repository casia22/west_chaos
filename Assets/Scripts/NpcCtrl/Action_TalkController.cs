using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Action_TalkController : MonoBehaviour
{
    public Speaker speaker;
    public String talkContent;
    public String targetName;
    public SeekerCtrl seekctrl;
    public SceneGraphManager sceneLanguagePathFinder;
    [DisplayOnly] public List<Anchor> anchors;
    public GodsHand godsHand;
    public GameObject chatRoomPrefab;

    void Start()
    {
        Anchor[] components = FindObjectsOfType<Anchor>();
        foreach (Anchor cp in components)
        {
            anchors.Add(cp);
        }

        sceneLanguagePathFinder = FindObjectOfType<SceneGraphManager>();
    }

    void Update()
    {
        if (speaker.flag_GetAction)
        {
            if (speaker.action == "talk" && speaker.actionObject != "" && speaker.actionArgs.Count > 0)
            {
                    Debug.Log($"{speaker.name} want to talk to {targetName}: {talkContent}");
                    targetName = speaker.actionObject;
                    
                    
                    talkContent = speaker.actionArgs[0];
                    MoveToPerson(targetName);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Action_TalkController>() is not null)
        {
            Debug.Log("make a talk");
            if (talkContent != "" && other.transform.parent.parent.name == targetName)
            {
                seekctrl.stop();
                HandleTalkAction();
            }
        }
    }
    
    // 如果已经在碰撞中
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<Action_TalkController>() is not null)
        {
            Debug.Log("make a talk");
            if (talkContent != "" && other.transform.parent.parent.name == targetName)
            {
                seekctrl.stop();
                HandleTalkAction();
            }
        }
    }
    
    void HandleTalkAction()
    {
        GameObject actionObject = GameObject.Find(targetName);
        Speaker otherSpeaker = actionObject.GetComponentInChildren<Speaker>();
        if (otherSpeaker.inRoom)
        {
            Debug.Log("join the room");
            // todo join the room
        }
        else
        {
            // Activate a chatroom if within the specified distance.
            Vector3 this_pos = gameObject.transform.position; // 获取当前Speaker的位置
            Vector3 other_pos = actionObject.gameObject.transform.position; // 获取对话对象的位置
            float distance = Vector3.Distance(this_pos, other_pos); // 计算当前Speaker与对话对象的距禂
            Vector3 center = (this_pos + other_pos) / 2f; // 计算对话室的中心位置
            // 实例化prefab ChatRoom
            GameObject chatRoomObj = Instantiate(chatRoomPrefab, center, Quaternion.identity);
            chatRoomObj.name = $"{speaker.name}创建的对话房间";
            ChatRoom chatRoom = chatRoomObj.GetComponent<ChatRoom>();
            // engine还不能支持npc starting
            // talkContent
            chatRoom.InitRoom(center, distance, "", speaker.scene, "", true, new Dictionary<string, Speaker> { { speaker.name, speaker }, { otherSpeaker.name, otherSpeaker } }, ""); 
            godsHand.rooms.Add(chatRoom); // 将ChatRoom添加到GodsHand的rooms列表中
        }
    }

    void MoveToPerson(string targetName)
    {
        // 根据targetName，找到object
        GameObject person = GameObject.Find(targetName);

        seekctrl.start_moving(targetName, person.transform);
        Debug.Log($"Move to {targetName}");
        
        // foreach (Anchor anchor in anchors) // Find name for move action.
        // {
        //     if (anchor is not null && anchor.name == name)
        //     {
        //         // List<GameObject> path = sceneLanguagePathFinder.FindPath(speaker.scene_obj, anchor.realPoint);
        //         // seekctrl.start_moving_one_by_one(path);
        //         // 向人移动不需要路径规划
        //         break;
        //     }
        // }
    }
}