using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory", menuName = "Inventory/New Inventory")]
public class Inventory : ScriptableObject
{
    [SerializeField] private List<Item> items = new List<Item>();
    [SerializeField] private List<int> counts = new List<int>();
    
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
    
    // 移除物品
    public void RemoveItem(Item item)
    {
        int index = items.IndexOf(item);
        if (index != -1)
        {
            counts[index] = 0;
            items[index] = null;
        }
    }
    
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
    

    // 其他可能的方法，比如移除物品等
}