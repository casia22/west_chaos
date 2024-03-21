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
    public GodsHand godsHand;
    [DisplayOnly] public string targetName; // 目标名字
    public ModeType mode; // 模式类型
    public PlayerKey playerKey;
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
            if (mode == ModeType.TalkMode)
            {
                // 发送消息给目标（NPC）
                textObject.text = inputField.text;
                showObject.SetActive(true);
                CancelInvoke("hide_dialog_frame");
                Invoke("hide_dialog_frame", 1f); // 设定时间后隐藏对话框
                string sceneName = GetSceneName();
                godsHand.Talk2Npc(playerSpeaker.gameObject.transform.parent.name, targetName, sceneName, inputField.text, playerSpeaker.npcState.backpack, playerSpeaker.currentState);
                CloseInput();
            }
            else if (mode == ModeType.ConversationMode)
            {
                // textObject.text = inputField.text;
                // showObject.SetActive(true);
                // CancelInvoke("hide_dialog_frame");
                // Invoke("hide_dialog_frame", 1f); // 设定时间后隐藏对话框
                //
                //
                // inputField.text = ""; // 发送消息后清空输入框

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

    public void SetTargetName(string tName)
    {
        targetName = tName;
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

