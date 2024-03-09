using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 背包管理器类，用于控制游戏中的物品背包系统。
public class InventoryManager : MonoBehaviour
{
    // 单例模式的实例变量，确保游戏中只有一个InventoryManager实例。
    static InventoryManager instance;

    // 存储玩家背包数据的Inventory对象。
    public Inventory bag;

    // 用于存放物品槽的GameObject，通常是一个UI面板。
    public GameObject slotGrid;

    // 物品槽的预制体，用于动态生成物品槽。
    // public Slot slotPrefab;
    public GameObject emptySlot;

    // 用于显示选中物品信息的Text组件。
    public Text itemInformation;

    public List<GameObject> slots = new List<GameObject>();
    
    public GameObject player;

    

    // Awake方法在脚本实例被加载时调用。
    void Awake()
    {
        // 如果已经存在一个instance，则销毁这个新创建的组件，保证只有一个实例。
        if (instance != null)
            Destroy(this);
        // 将当前的实例赋值给instance，实现单例模式。
        instance = this;
    }

    // OnEnable方法在对象变为可用或激活状态时调用。
    private void OnEnable()
    {
        // 每次激活物品界面时，刷新物品显示。
        RefreshItem();
    }

    public static void UpdateItemInfo(string itemDescription)
    {
        instance.itemInformation.text = itemDescription;
    }
    
    public static void RefreshItem()
    {
        // 先删除所有现有的物品槽。
        for (int i = 0; i < instance.slotGrid.transform.childCount; i++)
        {
            if (instance.slotGrid.transform.childCount == 0)
                break;
            Destroy(instance.slotGrid.transform.GetChild(i).gameObject);
            instance.slots.Clear();
        }

        List<Item> items = instance.bag.GetItems();
        List<int> counts = instance.bag.GetCounts();
        // 遍历背包中的每个物品，并为每个物品创建新的物品槽。
        for (int i = 0; i < items.Count; i++)
        {
            instance.slots.Add(Instantiate(instance.emptySlot, instance.slotGrid.transform));
            instance.slots[i].GetComponent<Slot>().slotID = i;
            instance.slots[i].GetComponent<Slot>().SetupSlot(items[i], counts[i]);
            if (i == 0)
            {
                instance.slots[i].GetComponent<Slot>().highlightSlot(true);
            }
        }
    }

    void Update()
    {
        // 监听鼠标左键点击事件
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject() &&
            instance.bag.GetItems().Count > 0)
        {
            // 使用第一个物品
            UseItem(instance.bag.GetItemById(0));
            RefreshItem();
            Debug.Log("click");
        }
        // 监听键盘G键，用于丢弃物品
        if (Input.GetKeyDown(KeyCode.G))
        {
            // 丢弃第一个物品
            Item item = instance.bag.GetItemById(0);
            Debug.Log("Drop item " + item.itemName);
            (Vector3 playerPosition, Quaternion playerRotation) = GetPlayerTransform();
            Debug.Log("playerPosition " + playerPosition);
            Debug.Log("playerRotation " + playerRotation);

            // 物品成功生成后减少背包内的数量
            instance.bag.ReduceItemCount(item, 1);
            instance.bag.SpawnItemOnGround(item, 1, playerPosition, playerRotation);

            // todo 确保物品生成后有一个无法被立即拾取的时间窗口

            // 更新物品槽信息
            RefreshItem();
        }
    }
    

    
    // 这个方法返回玩家的位置和旋转
    private static (Vector3 position, Quaternion rotation) GetPlayerTransform()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            return (player.transform.position, player.transform.rotation);
        }
        else
        {
            // 如果找不到玩家，返回默认值
            return (Vector3.zero, Quaternion.identity);
        }
    }
    
    // 使用物品
    public void UseItem(Item item)
    {
        if (item != null)
        {
            switch (item.itemType)
            {
                case Item.ItemType.Consumable:
                    instance.bag.ReduceItemCount(item, 1);
                    break;
                case Item.ItemType.Equipment:
                    break;
                case Item.ItemType.Weapon:
                    // todo if bullet in items, then reduce bullet
                    // 检查是否存在名为bullet的物品在物品中，并减少子弹数量
                    List<Item> items = instance.bag.GetItems();
                    for (int i = 0; i < items.Count; i++)
                    {
                        if (items[i] != null && items[i].itemName.Equals("bullet", StringComparison.OrdinalIgnoreCase))
                        {
                            // 获取鼠标位置
                            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                            mousePosition.z = 0f;
        
                            // 计算子弹方向
                            Vector3 direction = (mousePosition - player.transform.position).normalized;
                            player.GetComponentInChildren<WeaponCtrl>().Attack(direction);
                            instance.bag.ReduceItemCount(items[i], 1); // 减少一个子弹
                            Debug.Log("Used one bullet");
                            break; // 假设只需要使用一个子弹，找到并减少数量后即退出循环
                        }
                    }
                    break;
                case Item.ItemType.Material:
                    break;
            }
        }
    }
}