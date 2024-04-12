using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjGenerator : MonoBehaviour
{
    public GameObject objToCreate;
    //创建一个可拖动的float变量，用于控制生成物体的时间间隔
    [Range(0.1f, 10f)]
    public float interval = 1f;
    //创建一个函数，用于生成物体
    void CreateObj()
    {
        //生成物体
        Instantiate(objToCreate, transform.position, Quaternion.identity);
    }

    private void Start()
    {
        //使用InvokeRepeating函数，每隔interval秒调用一次CreateObj函数
        InvokeRepeating("CreateObj", 5f, interval);
    }
}
