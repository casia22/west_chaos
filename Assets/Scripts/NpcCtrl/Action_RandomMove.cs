using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class Action_RandomMove : MonoBehaviour
{
    public SeekerCtrl seekctrl;
    public Transform[] anchors;
    public string region="";
    public float intervalSeconds = 5f;
    [DisplayOnly] public bool enable = true;

    private LayerMask layer_mask;
    private GameObject generated_goal_obj;
    public void Start()
    {
        // // 获取所有图层的名称
        // string[] layerNames = GetLayerNames();
        // // 获取当前选中的图层
        // int selectedLayerIndex = EditorGUILayout.Popup("Select Layer", 0, layerNames);
        if(region != "") layer_mask = LayerMask.GetMask(region);
        float init_time = UnityEngine.Random.Range(0f, 10f);
        InvokeRepeating("goNextPoit", init_time, intervalSeconds);
    }

    private void goNextPoit()
    {
        Destroy(generated_goal_obj);
        bool anchors_or_vector = (UnityEngine.Random.Range(0f, 10f) > 20f);
        if (anchors_or_vector)
        {
            int index = UnityEngine.Random.Range(0, anchors.Length);
            seekctrl.start_moving("",anchors[index].transform);
        }
        else
        {
            Vector3 delta = new Vector3(UnityEngine.Random.Range(-10f, 10f), UnityEngine.Random.Range(-10f, 10f), 0);
            Vector3 dest = transform.position + delta;
            if (region != "")
            {
                Collider2D collider = Physics2D.OverlapPoint(dest, layer_mask);
                if (collider is null) return;
            }
            // 创建一个新的 GameObject
            GameObject newObj = new GameObject("NewObject");
            generated_goal_obj=newObj;
            newObj.transform.position = dest;
            
            // 获取新 GameObject 的 Transform
            seekctrl.start_moving("",newObj.transform);
        }
    }

    public void closeRandom()
    {
        CancelInvoke("goNextPoit");
    }

    public void openRandom()
    {
        InvokeRepeating("goNextPoit",0f,intervalSeconds);
    }

    // 获取所有图层的名称
    private string[] GetLayerNames()
    {
        string[] layerNames = new string[32]; // Unity 最多支持 32 个图层
        for (int i = 0; i < 32; i++)
        {
            layerNames[i] = LayerMask.LayerToName(i);
        }
        return layerNames;
    }
}
