using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemOnWorld : MonoBehaviour
{
    public Item thisItem;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("human"))
        {
            // PlayerControl是挂载在NPC或玩家上的脚本，用于引用Inventory ScriptableObject
            PlayerControl playerScript = other.GetComponent<PlayerControl>();
        
            if (playerScript != null)
            {
                Inventory bag = playerScript.bag; // 或playerInventory，取决于你的命名和设计
            
                if (bag != null)
                {
                    AddNewItem(bag);
                    Destroy(gameObject);
                }
            }
        }
    }

    
    public void AddNewItem(Inventory bag)
    {
        if(!bag.itemList.Contains(thisItem))
        {
            // playerInventory.itemList.Add(thisItem);
            for (int i = 0; i < bag.itemList.Count; i++)
            {
                if (bag.itemList[i] == null)
                {
                    bag.itemList[i] = thisItem;
                    break;
                }
            }
        }
        else
        {
            thisItem.itemHeld += 1;
        }
        
        InventoryManager.RefreshItem();
    }
}
