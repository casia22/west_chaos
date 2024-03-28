using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 背包管理器类，用于控制游戏中的物品背包系统。
public class InventoryManager : MonoBehaviour
{
    public Inventory bag;
    public GameObject emptySlot;
    public Text itemInformation;
    public List<GameObject> slots = new List<GameObject>();
    public GameObject player;


    // OnEnable方法在对象变为可用或激活状态时调用。
    private void OnEnable()
    {
        // 获取玩家对象
        player = GameObject.FindWithTag("Player");
        RefreshItem();
    }
    
    // start is called before the first frame update
    private void Start()
    {
        // 获取玩家对象
        player = GameObject.FindWithTag("Player");
        RefreshItem();
    }
    
    private void InitializeSlotsList()
    {
        foreach (Transform child in transform)
        {
            slots.Add(child.gameObject);
        }
    }

    public void UpdateItemInfo(string itemDescription)
    {
        itemInformation.text = itemDescription;
    }

    public void RefreshItem()
    {
        InitializeSlotsList();
        
        // 先删除所有现有的物品槽。
        foreach (GameObject slot in slots)
        {
            Destroy(slot);
        }

        // 清除slots列表中所有的引用。
        slots.Clear();

        List<Item> items = bag.GetItems();
        List<int> counts = bag.GetCounts();
        // 遍历背包中的每个物品，并为每个物品创建新的物品槽。
        for (int i = 0; i < items.Count; i++)
        {
            GameObject newSlot = Instantiate(emptySlot, transform); // transform是当前对象的Transform组件, 用于指定父对象
            newSlot.GetComponent<Slot>().slotID = i;
            newSlot.GetComponent<Slot>().SetupSlot(items[i], counts[i]);
            slots.Add(newSlot);

            if (i == 0)
            {
                newSlot.GetComponent<Slot>().highlightSlot(true);
            }
        }
    }


    // 这个方法返回玩家的位置和旋转
    private (Vector3 position, Quaternion rotation) GetPlayerTransform()
    {
        if (player is not null)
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
        if (item is not null)
        {
            switch (item.itemType)
            {
                case Item.ItemType.Consumable:
                    bag.ReduceItemCount(item, 1);
                    break;
                case Item.ItemType.Equipment:
                    break;
                case Item.ItemType.Weapon:
                    List<Item> items = bag.GetItems();
                    for (int i = 0; i < items.Count; i++) // 检查是否存在名为bullet的物品在物品中，并减少子弹数量
                    {
                        if (items[i] is not null &&
                            items[i].itemName.Equals("bullet", StringComparison.OrdinalIgnoreCase))
                        {
                            // 获取鼠标位置（屏幕坐标）
                            Vector3 mouseScreenPosition = Input.mousePosition;

                            // 注意：这里的z坐标是从相机到物体的距离。根据你的游戏设置调整这个值。
                            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, Camera.main.nearClipPlane + 5f));

                            // 保证z坐标为0，如果你的游戏是2D或者是在一个平面上进行的话
                            mouseWorldPosition.z = 0;

                            // 计算子弹的发射方向：从玩家位置指向鼠标位置
                            Vector3 direction = (mouseWorldPosition - player.transform.position).normalized;

                            player.GetComponentInChildren<WeaponCtrl>().Attack(direction);
                            bag.ReduceItemCount(items[i], 1); // 减少一个子弹
                            Debug.Log("Used one bullet");
                            break; // 假设只需要使用一个子弹，找到并减少数量后即退出循环
                        }
                    }

                    Debug.Log("No bullet");
                    player.GetComponentInChildren<WeaponCtrl>().WeaponStuck();
                    break;
                case Item.ItemType.Material:
                    break;
            }
        }

        RefreshItem();
    }

    // 丢弃物品
    public void DropItem()
    {
        // 丢弃第一个物品
        Item item = bag.GetItemById(0);
        Debug.Log("Drop item " + item.itemName);
        (Vector3 playerPosition, Quaternion playerRotation) = GetPlayerTransform();

        // 物品成功生成后减少背包内的数量
        bag.ReduceItemCount(item, 1);

        // 在玩家位置生成物品
        bag.SpawnItemOnGround(item, 1, playerPosition, playerRotation,
            player.GetComponent<PlayerControl>().lookDirection);

        // todo 确保物品生成后有一个无法被立即拾取的时间窗口

        // 更新物品槽信息
        RefreshItem();
    }
}