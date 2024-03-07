using System.Collections.Generic;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    // Public变量可以在Unity编辑器中配置
    public Transform obj; // 目标传送点
    public List<string> tagList; // 需要传送的物体的标签列表

    // 当其他物体进入这个物体的触发器时触发
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 如果tagList为空，或者碰撞到的物体的标签在tagList中，执行传送
        if (tagList.Count == 0 || tagList.Contains(other.gameObject.tag))
        {
            // 将碰撞到的物体的位置设置为目标传送点的位置
            other.gameObject.transform.position = obj.position;
        }
    }
}