using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    public int slotID; // 用于标识物品槽的ID
    public Item slotItem;
    public Image slotImage;
    public Text slotCount;

    public GameObject itemInSlot;

    public void ItemOnClicked()
    {
        // if (slotItem)
        // {
        //     InventoryManager.UpdateItemInfo(slotItem.itemInfo);
        // }
    }

    public void highlightSlot(bool highlight)
    {
        if (highlight)
        {
            GetComponent<Image>().color = Color.yellow;
        }
        else
        {
            GetComponent<Image>().color = Color.white;
        }
    }

    public void SetupSlot(Item item, int count = 0)
    {
        if (item == null)
        {
            itemInSlot.SetActive(false);
            return;
        }
        itemInSlot.SetActive(true);
        slotItem = item;
        slotImage.sprite = item.itemImage;
        slotImage.SetNativeSize();
        slotCount.text = count.ToString();
    }
}