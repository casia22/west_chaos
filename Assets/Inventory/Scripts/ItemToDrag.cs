using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemToDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // Heirachy: ItemImage -> Item -> Slot -> Grid
    public Item thisItem;
    public Transform originalParent;
    public Inventory bag;
    private int currentItemID; // 当前物品的ID=Slot的ID

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent; // originalParent = Slot
        currentItemID = originalParent.GetComponent<Slot>().slotID;
        transform.SetParent(transform.parent.parent); // parent = Grid, 将物品的父对象设置为Grid，确保它显示在UI界面上。
        transform.position = eventData.position;
        GetComponent<CanvasGroup>().blocksRaycasts = false; // 如果blocksRaycasts==true，那么拖动的时候下面的物品就会被挡住
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
        Debug.Log("raycast " + eventData.pointerCurrentRaycast.gameObject.name);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        GameObject targetObject = eventData.pointerCurrentRaycast.gameObject;
        if (targetObject != null)
        {
            if (targetObject.name == "ItemImage" || targetObject.name == "ItemCount") // swap items

            {
                transform.SetParent(targetObject.transform.parent.parent); // Slot
                transform.position = targetObject.transform.parent.parent.position;

                // itemList的物品存储位置改变
                bag.SwapItem(currentItemID, targetObject.transform.parent.parent.GetComponent<Slot>().slotID);
                targetObject.transform.parent.position = originalParent.position;
                targetObject.transform.parent.SetParent(originalParent);
                Debug.Log("swap items " + targetObject.name);
            }
            else if (targetObject.name == "Slot(Clone)") // put item into empty slot
            {
                transform.SetParent(targetObject.transform); // 将当前物品的父对象设置为鼠标指针下的物品的父对象（Slot），确保它显示在UI界面上。
                transform.position = targetObject.transform.position;
                Debug.Log("put into empty slot " + targetObject.name);
                bag.SwapItem(currentItemID, targetObject.transform.GetComponent<Slot>().slotID);
            }
            else
            {
                transform.SetParent(originalParent); // 将当前物品的父对象设置为原来的父对象（Slot），确保它显示在UI界面上。
                transform.position = originalParent.position;
            }
        }
        else
        {
            transform.SetParent(originalParent); // 将当前物品的父对象设置为原来的父对象（Slot），确保它显示在UI界面上。
            transform.position = originalParent.position;
            // // 拖拽到了UI界面之外，考虑删除或丢弃物品
            // thisItem = bag.GetItemById(currentItemID);
            // bag.RemoveItem(thisItem);
            // Destroy(gameObject); // 销毁拖拽的物品GameObject

        }
        GetComponent<CanvasGroup>().blocksRaycasts = true;
    }
}