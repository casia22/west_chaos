using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class TalkModule : MonoBehaviour
{
    [DisplayOnly] public List<GameObject> nearbyNpcs = new List<GameObject>();
    [DisplayOnly] public GameObject closestNpc = null;
    [DisplayOnly] public GameObject currentNpc;
    public GameObject talkUI;
    public PlayerKey playerKey;

    private void UpdateEButton()
    {
        if (nearbyNpcs.Count > 0)
        {

            // 找到最近的NPC
            GameObject currentClosestNpc =
                nearbyNpcs.OrderBy(npc => (npc.transform.position - transform.position).sqrMagnitude).First();
            // Debug.Log(currentClosestNpc.name);

            // 如果最近的NPC发生了变化，就把上一个NPC的E键按钮隐藏
            if (currentClosestNpc != closestNpc)
            {
                if (closestNpc is not null)
                {
                    closestNpc.transform.Find("Canvas").Find("EButton").gameObject.SetActive(false);
                }

                closestNpc = currentClosestNpc;
            }

            // 把最近的NPC的E键按钮显示出来
            Transform eButton = closestNpc.transform.Find("Canvas").Find("EButton");
            if (eButton is not null)
            {
                eButton.gameObject.SetActive(true);
            }
        }
        else
        {
            if (closestNpc is not null)
            {
                closestNpc.transform.Find("Canvas").Find("EButton").gameObject.SetActive(false);
                closestNpc = null;
            }
        }
    }
    
    
    // 进入NPC范围
    private void OnTriggerEnter2D(Collider2D other)
    {
        currentNpc = other.transform.parent.parent.gameObject;
        // 将当前NPC添加到列表中
        if (!nearbyNpcs.Contains(currentNpc))
        {
            nearbyNpcs.Add(currentNpc);
        }
        UpdateEButton();
    }

    // 离开NPC范围
    private void OnTriggerExit2D(Collider2D other)
    {
        currentNpc = other.transform.parent.parent.gameObject;
        // 将当前NPC从列表中移除
        if (nearbyNpcs.Contains(currentNpc))
        {
            nearbyNpcs.Remove(currentNpc);
        }
        UpdateEButton();
    }

    void Update()
    {
        // 如果玩家在范围内并且按下了E键，则开始对话
        if (closestNpc is not null && Input.GetKeyDown(KeyCode.E) && !playerKey.isPaused)
        {
            playerKey.isPaused = true;
            playerKey.showInventory = false; // 禁用背包
            PlayerTextInput playerTextInput = talkUI.GetComponent<PlayerTextInput>();
            playerTextInput.SetTarget(closestNpc.GetComponentInChildren<Speaker>());
            playerTextInput.SetMode(PlayerTextInput.ModeType.TalkMode);
            talkUI.SetActive(true);
            closestNpc.transform.Find("Canvas").Find("EButton").gameObject.SetActive(false);
            // 目标停止移动
            Speaker sp = closestNpc.GetComponentInChildren<Speaker>();
            // get player position
            Vector3 playerPos = transform.position;
            sp.StopAndSpeak(playerPos);
        }

        // 如果玩家按下esc键，关闭聊天框
        if (Input.GetKeyDown(KeyCode.Escape) && talkUI.activeSelf)
        {
            playerKey.isPaused = false;
            playerKey.showInventory = true;
            talkUI.SetActive(false);
            closestNpc.transform.Find("Canvas").Find("EButton").gameObject.SetActive(true);
            // todo 发送结束对话的消息
            // 目标继续移动
            Speaker sp = closestNpc.GetComponentInChildren<Speaker>();
            sp.ContinueMove();
        }
        
        if (!talkUI.activeSelf)
        {
            UpdateEButton();
        }
    }
    
    void Start()
    {
        closestNpc = null;
        currentNpc = null;
    }
}