using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class TalkModule : MonoBehaviour
{
    public GameObject eIconPrefab;
    private GameObject eIconInstance;
    [DisplayOnly]
    public List<GameObject> nearbyNpcs = new List<GameObject>();
    [DisplayOnly]
    public GameObject closestNpc; 
    public GameObject talkUI;
    public PlayerTextInput playerTextInput;
    public PlayerKey playerKey;

    private void UpdateEIconPosition()
    {
        if (nearbyNpcs.Count > 0)
        {
            // 找到距离玩家最近的NPC
            closestNpc = nearbyNpcs.OrderBy(npc => (npc.transform.position - transform.position).sqrMagnitude).First();
            
            // 更新E图标的位置到最近的NPC头上
            if (eIconInstance != null)
            {
                eIconInstance.transform.position = closestNpc.transform.position + new Vector3(0, 1, 0); // 假设NPC的“头”是在其位置向上1单位
            }
            else
            {
                eIconInstance = Instantiate(eIconPrefab, closestNpc.transform.position + new Vector3(0, 1, 0), Quaternion.identity);
                eIconInstance.SetActive(true);
            }
        }
        else if (eIconInstance != null)
        {
            // 如果没有NPC附近，隐藏E图标
            closestNpc = null;
            Destroy(eIconInstance);
            eIconInstance = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!nearbyNpcs.Contains(other.transform.parent.parent.gameObject))
        {
            nearbyNpcs.Add(other.transform.parent.parent.gameObject);
        }
        UpdateEIconPosition();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        nearbyNpcs.Remove(other.transform.parent.parent.gameObject);
        UpdateEIconPosition();
    }

    void Update()
    {
        // 如果玩家在范围内并且按下了E键，则开始对话
        if (closestNpc is not null && Input.GetKeyDown(KeyCode.E) && !playerKey.isPaused)
        {
            playerKey.isPaused = true;
            playerTextInput.SetTargetName(closestNpc.name);
            playerTextInput.SetMode(PlayerTextInput.ModeType.TalkMode);
            talkUI.SetActive(true);
        }
        // 如果玩家按下esc键，关闭聊天框
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            playerKey.isPaused = false;
            talkUI.SetActive(false);
        }
    }
}
