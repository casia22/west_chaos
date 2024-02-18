using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerKey : MonoBehaviour
{
    [DisplayOnly]
    public bool isPaused = false;
    public GameObject dialogObj;

    void Update()
    {
        // 如果已经按下E键，暂停输入
        if (Input.GetKeyDown(KeyCode.E) && !isPaused)
        {
            isPaused = true;
            // 在这里可以执行暂停输入的逻辑
            Debug.Log("Input paused.");
            dialogObj.SetActive(true);
        }
        // 如果已经按下E键，恢复输入
        else if (Input.GetKeyDown(KeyCode.E) && isPaused)
        {
            isPaused = false;
            // 在这里可以执行恢复输入的逻辑
            Debug.Log("Input resumed.");
            dialogObj.SetActive(false);
        }
    }
}
