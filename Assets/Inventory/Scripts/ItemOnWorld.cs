using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemOnWorld : MonoBehaviour
{
    public Item thisItem;
    public SpriteRenderer spriteRenderer;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("human") || other.gameObject.CompareTag("Player"))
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
        bag.AddItem(thisItem);
        InventoryManager.RefreshItem();
    }
    
    public void SetupItem(Item newItem)
    {
        thisItem = newItem;
        spriteRenderer.sprite = newItem.itemImage;
    }
}
