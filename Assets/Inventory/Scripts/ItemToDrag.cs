using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemToDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // Heirachy: ItemImage -> Item -> Slot -> Grid
    public Transform originalParent;
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;  // originalParent = Slot
        transform.SetParent(transform.parent.parent); // parent = Grid, 将物品的父对象设置为Grid，确保它显示在UI界面上。
        transform.position  = eventData.position;
        GetComponent<CanvasGroup>().blocksRaycasts = false;  // 如果blocksRaycasts==true，那么拖动的时候下面的物品就会被挡住

    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
        Debug.Log("raycast " + eventData.pointerCurrentRaycast.gameObject.name);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject != null && eventData.pointerCurrentRaycast.gameObject.name == "ItemImage")
        {
            // swap items
            transform.SetParent(eventData.pointerCurrentRaycast.gameObject.transform.parent.parent); // 将当前物品的父对象设置为鼠标指针下的物品的父对象的父对象（Slot），确保它显示在UI界面上。
            transform.position = eventData.pointerCurrentRaycast.gameObject.transform.parent.parent.position;
            eventData.pointerCurrentRaycast.gameObject.transform.parent.position = originalParent.position;
            eventData.pointerCurrentRaycast.gameObject.transform.parent.SetParent(originalParent);
            Debug.Log("swap items " + eventData.pointerCurrentRaycast.gameObject.name);
        }
        else if (eventData.pointerCurrentRaycast.gameObject != null && eventData.pointerCurrentRaycast.gameObject.name == "Slot(Clone)")
        {
            transform.SetParent(eventData.pointerCurrentRaycast.gameObject.transform); // 将当前物品的父对象设置为鼠标指针下的物品的父对象（Slot），确保它显示在UI界面上。
            transform.position = eventData.pointerCurrentRaycast.gameObject.transform.position;
            Debug.Log("put into empty slot " + eventData.pointerCurrentRaycast.gameObject.name);
        }
        else
        {
            transform.SetParent(originalParent); // 将当前物品的父对象设置为原来的父对象（Slot），确保它显示在UI界面上。
            transform.position = originalParent.position;
        }
        GetComponent<CanvasGroup>().blocksRaycasts = true;
    }
}