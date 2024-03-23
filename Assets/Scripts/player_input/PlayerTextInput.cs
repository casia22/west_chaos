using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerTextInput : MonoBehaviour
{
    public GameObject showObject; // 玩家游戏对话框对象
    public Text textObject; // 显示文本对象
    public InputField inputField; // 玩家输入文本框
    public Speaker playerSpeaker; // 玩家发言者
    public Speaker targetSpeaker;
    public GodsHand godsHand;
    [DisplayOnly] public string targetName; // 目标名字
    public ChatRoom chatRoom;
    public ModeType mode; // 模式类型
    public PlayerKey playerKey;
    public bool useStream = true;
    public enum ModeType
    {
        TalkMode,
        ConversationMode
    }
        
    private void hide_dialog_frame()
    {
        showObject.SetActive(false);
    }
    
    private void Update()
    {
        // 检测回车键，发送消息
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            SendMessage();
        }
    }

    public void on_button_click()
    {
        SendMessage();
    }

    // 发送消息的逻辑
    private void SendMessage()
    {
        if (!string.IsNullOrEmpty(inputField.text)) // 确保输入不为空
        {
            textObject.text = inputField.text;
            showObject.SetActive(true);
            CancelInvoke("hide_dialog_frame");
            Invoke("hide_dialog_frame", 1f); // 设定时间后隐藏对话框
            string sceneName = GetSceneName();
            
            if (mode == ModeType.TalkMode) // 如果是单独对话模式
            {
                if (targetSpeaker.inRoom) // 如果目标在房间内
                {
                    // 对于room中每一个角色，inRoom都要设置为false
                    foreach (KeyValuePair<String, Speaker> member in targetSpeaker.room.members)
                    {
                        member.Value.inRoom = false;
                    }
                    DestroyImmediate(targetSpeaker.room); // 删除room
                }
                godsHand.Talk2Npc(playerSpeaker.gameObject.transform.parent.name, targetName, sceneName, inputField.text, playerSpeaker.npcState.backpack, playerSpeaker.currentState);
                CloseInput();
            }
            
            else if (mode == ModeType.ConversationMode) //  如果是群体对话模式
            {
                if (chatRoom.chatRequest)
                { 
                    godsHand.scene.GenerateConversation(use_stream: useStream, npc: chatRoom.members, chatRoom.scene, chatRoom.location,
                        chatRoom.topic, starting: inputField.text);
                    chatRoom.chatRequest = false;
                }
                CloseInput();
            }
        }
    }
    
    public void CloseInput()
    {
        inputField.text = ""; // 发送消息后清空输入框
        gameObject.SetActive(false);
        playerKey.showInventory = true;
        playerKey.isPaused = false;
    }

    public void SetTarget(Speaker target)
    {
        targetSpeaker = target;
        targetName = targetSpeaker.gameObject.transform.parent.name;
    }
    
    public void SetRoom(ChatRoom room)
    {
        chatRoom = room;
    }
    
    public void SetMode(ModeType m)
    {
        mode = m;
    }
    
    public string GetSceneName()
    {
        // 获取scene的方法
        GameObject[] scs = GameObject.FindGameObjectsWithTag("scene");
        float minDistance = -1f;
        string sceneName = "not found";
        foreach (GameObject sc in scs)
        {
            float distance = Vector3.Distance(sc.transform.position, transform.position);
            if (minDistance < 0f || minDistance > distance)
            {
                minDistance = distance;
                sceneName = sc.name;
            }
        }
        return sceneName;
    }

}

