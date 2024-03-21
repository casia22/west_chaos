using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerKey : MonoBehaviour
{
    public GameObject dialogObj; // 聊天框对象
    public bool isPaused = false; // 聊天框是否激活的标志
    private bool isPressing = false; // 是否正在按下E键
    private float timePressedStart = 0; // 开始按下E键的时间
    public float longPressDuration = 1.0f; // 定义长按的时间阈值，可以根据需要调整
    public bool showInventory = true;
    public GameObject inventoryUI;

    void Update()
    {
        // if (showInventory)
        // {
        //     inventoryUI.SetActive(true);
        // }
        // else
        // {
        //     inventoryUI.SetActive(false);
        // }
        // // 如果E键被按下且当前未在计时（即未按下E键）
        // if (Input.GetKeyDown(KeyCode.E))
        // {
        //     // 如果聊天框未打开，则打开聊天框
        //     if (!isPaused)
        //     {
        //         isPaused = true;
        //         dialogObj.SetActive(true);
        //         Debug.Log("Chat opened.");
        //     }
        //     // 开始计时
        //     isPressing = true;
        //     timePressedStart = Time.time;
        // }
        //
        // // 如果正在按下E键，并且已经按下了足够长的时间
        // if (isPressing && Time.time - timePressedStart > longPressDuration)
        // {
        //     // 检查是否仍然按着E键
        //     if (Input.GetKey(KeyCode.E))
        //     {
        //         // 满足长按条件，关闭聊天框
        //         isPaused = false;
        //         dialogObj.SetActive(false);
        //         Debug.Log("Chat closed after long press.");
        //         isPressing = false; // 重置按键状态
        //     }
        // }
        //
        // // 如果E键被释放，重置按键状态
        // if (Input.GetKeyUp(KeyCode.E))
        // {
        //     isPressing = false;
        // }
        // // 如果玩家按下esc键，关闭聊天框
        // if (Input.GetKeyDown(KeyCode.Escape))
        // {
        //     isPaused = false;
        //     dialogObj.SetActive(false);
        //     Debug.Log("Chat closed by esc.");
        // }
    }
}