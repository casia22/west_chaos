using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory", menuName = "Inventory/New Inventory")]
public class Inventory : ScriptableObject
{
    [SerializeField] private List<Item> items = new List<Item>();
    [SerializeField] private List<int> counts = new List<int>();
    public GameObject itemPrefab;

    
    // 获取物品列表
    public List<Item> GetItems()
    {
        return items;
    }

    // 获取物品数量列表
    public List<int> GetCounts()
    {
        return counts;
    }
    
    // 获取物品
    public Item GetItemById(int index)
    {
        if (index >= 0 && index < items.Count)
        {
            return items[index];
        }

        return null; // 不存在时返回null
    }
    
    // 获取物品的数量
    public int GetItemCount(Item item)
    {
        int index = items.IndexOf(item);
        if (index != -1)
        {
            return counts[index];
        }

        return 0; // 不存在时返回0
    }
    
    // 添加物品
    public void AddItem(Item item, int count = 1)
    {
        int index = items.IndexOf(item);
        if (index != -1)
        {
            // 物品已存在，增加数量
            counts[index] += count;
        }
        else
        {
            // 新物品，在背包中找到一个空的位置，将物品放入
            for(int i = 0; i < items.Count; i++)
            {
                if (items[i] == null)
                {
                    items[i] = item;
                    counts[i] = count;
                    return;
                }
            } 
        }
    }

    // 设置物品数量
    public void SetItemCount(Item item, int count)
    {
        int index = items.IndexOf(item);
        if (index != -1)
        {
            counts[index] = count;
        }
    }
    
    // 交换物品
    public void SwapItem(int index1, int index2)
    {
        if (index1 < 0 || index1 >= items.Count || index2 < 0 || index2 >= items.Count)
        {
            return;
        }
        
        Item tempItem = items[index1];
        int tempCount = counts[index1];
        items[index1] = items[index2];
        counts[index1] = counts[index2];
        items[index2] = tempItem;
        counts[index2] = tempCount;
    }
    
    // 设置物品
    public void SetItem(int index, Item item, int count)
    {
        if (index < 0 || index >= items.Count)
        {
            return;
        }
        
        items[index] = item;
        counts[index] = count;
    }
    
    // 减少物品数量
    public void ReduceItemCount(Item item, int count)
    {
        int index = items.IndexOf(item);
        if (index != -1)
        {
            counts[index] -= count;
            if (counts[index] <= 0)
            {
                counts[index] = 0;
                items[index] = null;
            }
        }
    }
    
    // 在地上生成物品的方法
    public void SpawnItemOnGround(Item item, int count, Vector3 playerPosition, Quaternion playerRotation)
    {
        if (item != null && count > 0)
        {
            // 获取水平和垂直输入值（WASD或箭头键）
            float horizontalInput = Input.GetAxisRaw("Horizontal");
            float verticalInput = Input.GetAxisRaw("Vertical");
            Vector2 playerDirection = new Vector2(horizontalInput, verticalInput).normalized;
            Debug.Log("playerDirection " + playerDirection);
            Vector2 forceDirection = playerDirection * 5f; // 根据玩家方向计算力的方向和大小
            
            // 生成物品的实例
            // playerPosition + Vector3.right * 2 + Vector3.up * 2
            GameObject itemObject = Instantiate(itemPrefab, playerPosition + Vector3.right * horizontalInput * 2 + Vector3.up * verticalInput, playerRotation);
            itemObject.GetComponent<ItemOnWorld>().SetupItem(item);
            
            Rigidbody2D rb = itemObject.GetComponent<Rigidbody2D>();
            rb.AddForce(forceDirection, ForceMode2D.Impulse); // 使用冲力模式应用力
            float angle = Mathf.Atan2(playerDirection.y, playerDirection.x) * Mathf.Rad2Deg;
            rb.rotation = angle - 90f;

        }
    }
    
    // 丢弃物品
    public void DropItem(Item item, int count, Vector3 spawnPosition, Quaternion spawnRotation)
    {
        // 确保传入的物品和数量有效
        if (item != null && count > 0)
        {
            // 生成物品的实例
            SpawnItemOnGround(item, count, spawnPosition, spawnRotation);
            // 减少物品数量
            ReduceItemCount(item, count);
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
                    ReduceItemCount(item, 1);
                    break;
                case Item.ItemType.Equipment:
                    break;
                case Item.ItemType.Weapon:
                    // todo if bullet in items, then reduce bullet
                    ReduceItemCount(item, 1);
                    break;
                case Item.ItemType.Material:
                    break;
            }
        }
    }
}