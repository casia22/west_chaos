using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    static InventoryManager instance;

    public Inventory Bag;
    public GameObject slotGrid;
    public Slot slotPrefab;
    public Text itemInformation;
    
    void Awake()
    {
        if (instance != null)
            Destroy(this);
        instance = this;
    }
    
    private void onEnable()
    {
        RefreshItem();
    }

    public static void CreateNewItem(Item item)
    {
        Slot newItem = Instantiate(instance.slotPrefab, instance.transform.position, Quaternion.identity);
        newItem.gameObject.transform.SetParent(instance.slotGrid.transform);
        newItem.slotItem = item;
        newItem.slotImage.sprite = item.itemImage;
        newItem.slotCount.text = item.itemHeld.ToString();
    }
    
    public static void RefreshItem()
    {
        for (int i = 0; i < instance.slotGrid.transform.childCount; i++)
        {
            if (instance.slotGrid.transform.childCount == 0)
                break;
            Destroy(instance.slotGrid.transform.GetChild(i).gameObject);
        }
        
        for (int i = 0; i < instance.Bag.itemList.Count; i++)
        {
            CreateNewItem(instance.Bag.itemList[i]);
        }
    }

}
