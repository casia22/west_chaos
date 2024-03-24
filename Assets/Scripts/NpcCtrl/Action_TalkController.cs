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
            switch (speaker.action)
            {
                case "对话":
                case "chat":
                case "talk":
                    targetName = speaker.actionObject;
                    talkContent = speaker.actionArgs[0];
                    HandleMoveAction();
                    break;
                case "移动":
                case "move":
                case "mov":
                    HandleMoveAction();
                    break;
                default:
                    seekctrl.stop();
                    break;
            }
        }

        // if (talkContent is not null && targetName is not null) // For Dubug
        // {
        //     Debug.Log($"talkContent: {talkContent}, targetName: {targetName}");
        //     HandleMoveAction();
        // }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Action_TalkController>() is not null)
        {
            if (talkContent != "" && other.transform.parent.parent.name == targetName)
            {
                // Debug.Log($"{speaker.name} make a talk with {other.gameObject.name} of {other.GetComponent<Action_TalkController>().speaker.name}");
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
            chatRoomPrefab = Instantiate(chatRoomPrefab, center, Quaternion.identity);
            chatRoomPrefab.name = $"{speaker.name}创建的对话房间";
            ChatRoom chatRoom = chatRoomPrefab.GetComponent<ChatRoom>();
            chatRoom.InitRoom(center, distance, "", speaker.scene, "", true, new Dictionary<string, Speaker> { { speaker.name, speaker }, { otherSpeaker.name, otherSpeaker } }); 
            godsHand.rooms.Add(chatRoom); // 将ChatRoom添加到GodsHand的rooms列表中
        }
    }

    void HandleMoveAction()
    {
        foreach (Anchor anchor in anchors) // Find target for move action.
        {
            if (anchor is not null && anchor.name == targetName)
            {
                List<GameObject> path = sceneLanguagePathFinder.FindPath(speaker.scene_obj, anchor.realPoint);
                seekctrl.start_moving_one_by_one(path);
                break;
            }
        }
    }
}