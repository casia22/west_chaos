using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Observer : MonoBehaviour
{
    [Tooltip("The speaker component. Auto search if it is empty.")] // 提示信息，用于Unity编辑器中显示
    public Speaker speaker; // Speaker组件的引用，用于处理观察到的数据
    [Tooltip("The observation will get the scene nearest")] // 提示信息
    public string sceneTag = "scene"; // 用于识别场景对象的标签
    [Tooltip("Observer can only see objects with these tags.")] // 提示信息
    public List<string> agentTags; // 观察者可以观察的代理对象标签列表
    public List<string> objectTags; // 观察者可以观察的物体标签列表
    public List<string> itemTags; // 观察者可以观察的物品(可捡起)标签列表
    public List<string> locationTags; // 观察者可以观察的位置标签列表
    private Transform topParentTrans; // 顶级父对象的Transform组件引用
    public ConeVision coneVision; // 视野范围组件的引用
    [Tooltip("The inventory of the bag.")]
    public Inventory bag;
    
    
    // 按照tag对观察列表进行分类
    // 将观察列表分为人物、物品、位置三个部分
    [DisplayOnly] public List<string> personInSight = new List<string>();
    [DisplayOnly] public List<string> itemInSight = new List<string>();
    [DisplayOnly] public List<string> itemInBag = new List<string>();
    [DisplayOnly] public List<string> objectInSight = new List<string>();
    [DisplayOnly] public List<string> locationInSight = new List<string>();
    
    private void Start()
    {   // 获取本NPC的名字
        topParentTrans = transform.root; // 获取当前对象的最顶层父对象
        if (speaker == null)
        {
            // 如果没有手动指定speaker组件，自动在顶层父对象中查找
            speaker = General.SearchChildComponent<Speaker>(topParentTrans);
        }
        GetCurrentScene(); // 调用方法获取当前最近的场景对象
        
        
    }

    void GetCurrentScene()
    {
        GameObject[] scs = GameObject.FindGameObjectsWithTag(sceneTag); // 根据sceneTag查找所有场景对象
        float min_distance = -1f; // 初始化最小距离
        foreach (GameObject sc in scs) // 遍历所有找到的场景对象
        {
            float distance = Vector3.Distance(sc.transform.position, transform.position); // 计算当前Observer与场景对象的距离
            if (min_distance < 0f || min_distance > distance) // 如果是第一个对象或找到了更近的对象
            {
                min_distance = distance; // 更新最小距离
                speaker.scene = sc.name; // 将最近的场景对象名称赋给speaker的scene属性
                speaker.scene_obj = sc; // 将最近的场景对象赋给speaker的scene_obj属性
            }
        }
    }

    void GetCurrentBagInfo()
    {
        List<Item> items = bag.GetItems();
        List<int> couts = bag.GetCounts();
        itemInBag.Clear();
        for(int i = 0; i < items.Count; i++)
        {
            // item的名字+'*'+item.count的字符串
            // c#整数变字符串:
            if (items[i] is null) continue;
            string itemInfo = items[i].name + "*"+couts[i].ToString();
            itemInBag.Add(itemInfo);
        }
        speaker.npcState.backpack = itemInBag;
    }
    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     // 当其他Collider2D对象进入这个触发器
    //     if (!other.transform.IsChildOf(topParentTrans)) // 如果进入的对象不是顶级父对象的子对象
    //     {
    //         // 根据对象的标签分类处理，并添加到相应的观察列表中
    //         if (agentTags.Contains(other.gameObject.tag)) speaker.observation.people.Add(other.gameObject.name);
    //         else if (itemTags.Contains(other.gameObject.tag)) speaker.observation.items.Add(other.gameObject.name);
    //         else if (locationTags.Contains(other.gameObject.tag)) speaker.observation.locations.Add(other.gameObject.name);
    //     }
    //     
    // }
    // private void OnTriggerExit2D(Collider2D other)
    // {
    //     // 当其他Collider2D对象离开这个触发器
    //     // 根据对象的标签分类处理，并从相应的观察列表中移除
    //     if (agentTags.Contains(other.gameObject.tag)) speaker.observation.people.Remove(other.gameObject.name);
    //     else if (itemTags.Contains(other.gameObject.tag)) speaker.observation.items.Remove(other.gameObject.name);
    //     else if (locationTags.Contains(other.gameObject.tag)) speaker.observation.locations.Remove(other.gameObject.name);
    // }
    // 每隔一段时间调用一次
    private void FixedUpdate()
    {
        // 根据射线观察周围的物体，获得观察列表(包含自身tag)
        List<string> targetsInSight = new List<string>(coneVision.targetsInSight);
        //清空躲类观察列表
        personInSight.Clear();
        itemInSight.Clear();
        objectInSight.Clear();
        locationInSight.Clear();
        
        // 遍历观察列表
        foreach (string targetName in targetsInSight)
        {
            // 根据tag分类
            if (agentTags.Contains(targetName.Split(':')[0]) && speaker.name != targetName.Split(':')[1])
                personInSight.Add(targetName.Split(':')[1]);
            else if (itemTags.Contains(targetName.Split(':')[0])) objectInSight.Add(targetName);
            else if (itemTags.Contains(targetName.Split(':')[0])) itemInSight.Add(targetName);
            else if (locationTags.Contains(targetName.Split(':')[0])) locationInSight.Add(targetName.Split(':')[1]);
        }
        // 去重
        personInSight = new List<string>(new HashSet<string>(personInSight));
        itemInSight = new List<string>(new HashSet<string>(itemInSight));
        objectInSight = new List<string>(new HashSet<string>(objectInSight));
        locationInSight = new List<string>(new HashSet<string>(locationInSight));
        //如果personInSight仅仅长度为1，那么清空
        // if (personInSight.Count == 1)
        // {
        //     personInSight.Clear();
        // }
        
        // 更新观察列表
        speaker.npcState.observation.people = personInSight;
        // 使用Concat()方法拼接两个列表
        speaker.npcState.observation.items = itemInSight.Concat(objectInSight).ToList();
        //speaker.observation.
        speaker.npcState.observation.locations = locationInSight;
        // 更新当前地点，每隔1秒更新一次
        if (Time.frameCount % 60 == 0)
        {
            GetCurrentScene();
            GetCurrentBagInfo();
        }
    }
}
