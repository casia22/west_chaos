using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour
{
    // Public变量可以在Unity编辑器中配置
    public Transform obj; // 目标传送点
    public string targetSceneTag = "scene";
    public List<string> tagList; // 需要传送的物体的标签列表
    [Range(0f, 5f)]
    public float randomBias=0.1f;
    [DisplayOnly]
    public string target_scene;
    [DisplayOnly]
    public List<string> scene_distance;
    System.Random random = new System.Random();
    void GetTargetScene()
    {
        if (!obj) return;
        GameObject[] scs = GameObject.FindGameObjectsWithTag(targetSceneTag);
        float min_distance = -1f;
        foreach (GameObject sc in scs)
        {
            float distance = Vector3.Distance(sc.transform.position, obj.position);
            scene_distance.Add($"{sc.ToString()} to {distance.ToString()}");
            //Debug.Log($"{targetName}, {sc.name}, {distance}");
            if (min_distance < 0f || min_distance > distance)
            {
                min_distance = distance;
                target_scene = sc.name;
            }
        }
    }
    
    void Start()
    {
        GetTargetScene(); // 调用方法获取当前最近的场景对象, 仅计算一次。
        // tagList = new List<string> { "human", "item", "Player", "bullet"};
        tagList = new List<string> { "human", "bullet", "item", "Player"};
    }
    
    // 当其他物体进入这个物体的触发器时触发
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 如果tagList为空，或者碰撞到的物体的标签在tagList中，执行传送
        if (tagList.Count == 0 || tagList.Contains(other.gameObject.tag))
        {   
            
            GameObject pc = other.gameObject; //NPC对象
            other.gameObject.transform.position = obj.position;
            
            // 如果是human标签，那么充值NPC的寻路目标为空，然后计算出当前scenario名字给当前NPC的speaker对象
            if (other.gameObject.tag == "human")
            {
                
                Speaker sp = General.SearchChildComponent<Speaker>(pc.transform);
                SeekerCtrl sc = General.SearchChildComponent<SeekerCtrl>(pc.transform);
                
                // 如果human对象的sc中最近的一个node包含teleporter，那么就移除这个node，视为到达
                GameObject node = sc.npc_path_nodes_left[0];
                if (node.GetComponent<Teleporter>()!=null)
                {
                    sc.npc_path_nodes_left.RemoveAt(0);
                    sc.moveNext();
                }
                    
                
                // 终止npc的移动动作,在npc是非连续行为的时候
                if (sp) {
                    if((sp.action=="move" || sp.action == "mov") && !sc.isContinueMove)
                    {
                        sp.action = "";
                        
                    }
                
                }
            }
        }
    }
}