using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 背包管理器类，用于控制游戏中的物品背包系统。
public class InventoryManager : MonoBehaviour
{
    // 单例模式的实例变量，确保游戏中只有一个InventoryManager实例。
    static InventoryManager instance;

    // 存储玩家背包数据的Inventory对象。
    public Inventory Bag;
    // 用于存放物品槽的GameObject，通常是一个UI面板。
    public GameObject slotGrid;
    // 物品槽的预制体，用于动态生成物品槽。
    // public Slot slotPrefab;
    public GameObject emptySlot;
    // 用于显示选中物品信息的Text组件。
    public Text itemInformation;
    
    public List<GameObject> slots = new List<GameObject>();
    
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
        
    // 创建一个新的物品槽并初始化其内容。
    public static void CreateNewItem(Item item)
    {
        // // 实例化一个新的物品槽对象。
        // Slot newItem = Instantiate(instance.slotPrefab, instance.transform.position, Quaternion.identity);
        // // 将新物品槽的父对象设置为slotGrid，确保它显示在UI界面上。
        // newItem.gameObject.transform.SetParent(instance.slotGrid.transform);
        //
        // // 设置物品的scale
        // newItem.transform.localScale = new Vector3(1.100f, 2.5874f, 1);
        // // 将传入的Item对象赋值给新物品槽，使其能够显示相应的物品信息。
        // newItem.slotItem = item;
        // // 设置物品槽中的图像为Item对象中定义的图像。
        // newItem.slotImage.sprite = item.itemImage;
        // // 设置物品槽显示的物品数量为Item对象的数量。
        // newItem.slotCount.text = item.itemHeld.ToString();
    }
    
    // 刷新背包界面上的物品槽，显示最新的物品信息。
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
        
        // 遍历背包中的每个物品，并为每个物品创建新的物品槽。
        for (int i = 0; i < instance.Bag.itemList.Count; i++)
        {
            // CreateNewItem(instance.Bag.itemList[i]);
            instance.slots.Add(Instantiate(instance.emptySlot, instance.slotGrid.transform));
            instance.slots[i].GetComponent<Slot>().SetupSlot(instance.Bag.itemList[i]);
        }
    }

}