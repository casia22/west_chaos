using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mouse_test : MonoBehaviour
{
    LayerMask l_mask;
    
    public void Start()
    {
        l_mask = LayerMask.GetMask("region");
        Debug.Log($"l_mask{l_mask}");
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePoint.z = 0;
            Debug.Log($"鼠标点击{mousePoint}");
            Collider2D collider = Physics2D.OverlapPoint(mousePoint, l_mask);
            if (collider is not null)
            {
                Debug.Log("点击到碰撞体"); //获取对象 collider.gameObject
            }
        }
    }
    
}
