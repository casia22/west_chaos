using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    public Item slotItem;
    public Image slotImage;
    public Text slotCount;
    
    public GameObject itemInSlot;
    
    public void ItemOnClicked()
    {
        if(slotItem)
        {
            InventoryManager.UpdateItemInfo(slotItem.itemInfo);
        }
    }
    
    public void SetupSlot(Item item)
    {
        if (item == null)
        {
            itemInSlot.SetActive(false);
            return;
        }
        slotItem = item;
        slotImage.sprite = item.itemImage;
        slotCount.text = item.itemHeld.ToString();
    }
}
