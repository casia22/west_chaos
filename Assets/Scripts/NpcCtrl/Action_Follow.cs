using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Action_Follow : MonoBehaviour
{
    public Speaker speaker;
    public SeekerCtrl seekctrl;
    
    void Update()
    {
        //如果没有seekerctrl，就不执行
        if (seekctrl is null) return;
        //发送
        if (speaker.flag_GetAction)
        {
            if ((speaker.action == "follow" || speaker.action == "跟随") && !string.IsNullOrEmpty(speaker.actionObject))
            {
                // 通过名称找到场景中的目标对象
                GameObject target = GameObject.Find(speaker.actionObject);
                // 确保找到目标对象
                if(target is not null)
                {
                    // 调用seekctrl的Follow方法，传入目标的Transform
                    seekctrl.start_moving(speaker.actionObject, target.transform);
                }
                else
                {
                    // 如果找不到目标对象，可能需要处理这种情况，例如打印一条警告信息
                    Debug.LogWarning("Cannot find the target object: " + speaker.actionObject);
                }
            }
            else if (speaker.action=="")
            {
                seekctrl.stop();
            }
        }
    }
}
