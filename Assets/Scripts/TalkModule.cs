using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class TalkModule : MonoBehaviour
{
    public Speaker speaker;
    public GameObject eIconPrefab;
    private GameObject eIconInstance;
    private List<Transform> nearbyNPCs = new List<Transform>();
    public GameObject talkUI;
    public GodsHand godsHand;

    private void UpdateEIconPosition()
    {
        if (nearbyNPCs.Count > 0)
        {
            // 找到距离玩家最近的NPC
            Transform closestNPC = nearbyNPCs.OrderBy(npc => (npc.position - transform.position).sqrMagnitude).First();
            
            // 更新E图标的位置到最近的NPC头上
            if (eIconInstance != null)
            {
                eIconInstance.transform.position = closestNPC.position + new Vector3(0, 1, 0); // 假设NPC的“头”是在其位置向上1单位
            }
            else
            {
                eIconInstance = Instantiate(eIconPrefab, closestNPC.position + new Vector3(0, 1, 0), Quaternion.identity);
                eIconInstance.SetActive(true);
            }
        }
        else if (eIconInstance != null)
        {
            // 如果没有NPC附近，隐藏E图标
            Destroy(eIconInstance);
            eIconInstance = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!nearbyNPCs.Contains(other.transform))
        {
            nearbyNPCs.Add(other.transform);
        }
        UpdateEIconPosition();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        nearbyNPCs.Remove(other.transform);
        UpdateEIconPosition();
    }

    void Update()
    {
        // 如果玩家在范围内并且按下了E键，则开始对话
        if (nearbyNPCs.Count > 0 && Input.GetKeyDown(KeyCode.E))
        {
            StartTalking();
        }
    }

    void StartTalking()
    {
        // 对话逻辑
        Debug.Log("Starting conversation with " + speaker.name);
        talkUI.SetActive(true);
        // 这里可以实现更详细的对话逻辑
    }
}
