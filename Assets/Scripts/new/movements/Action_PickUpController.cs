using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Action_PickUpController : MonoBehaviour
{
    public Speaker speaker;
    public SeekerCtrl seekctrl;
    
    private void Update()
    {
        //custom寻找物体
        if (speaker.flag_GetAction)
        {
            if (speaker.action == "pick" && speaker.actionObject != "") //后一个条件是为了防止空字符串，因为空字符串会在Contains处匹配到所有的物体
            {
                GameObject[] items = GameObject.FindGameObjectsWithTag("item"); //"item"为自定义的item标签
                foreach (GameObject anchor in items)//寻找move动作的目标
                {
                    if (anchor != null && anchor.name.Contains(speaker.actionObject))
                    {
                        seekctrl.start_moving(speaker.actionObject, anchor.transform);
                        seekctrl.aiPath.endReachedDistance = 0f;
                        break;
                    }
                }
            }
        }
        
        //custom接收
        if (speaker.action == "pick")
        {
            if (seekctrl.isStatusUpdated)
            {
                if (seekctrl.moveStatus == "done")
                {
                    //添加捡的逻辑
                    //*********
                    speaker.actionFeedback = $"成功捡起了{speaker.actionObject}，已放入背包。";
                    speaker.flag_GetAction = true;
                    seekctrl.isStatusUpdated = false;
                }else if (seekctrl.moveStatus == "fail")
                {
                    if(seekctrl.moveFeedback.Contains("卡住"))
                    {
                        speaker.actionFeedback = $"捡{speaker.actionObject}失败了，因为被路上的障碍物挡住了。";
                        speaker.flag_GetAction = true;
                        seekctrl.isStatusUpdated = false;
                    }
                    if(seekctrl.moveFeedback.Contains("好久"))
                    {
                        speaker.actionFeedback = $"捡{speaker.actionObject}东西失败了，因为走了太久，放弃了。";
                        speaker.flag_GetAction = true;
                        seekctrl.isStatusUpdated = false;
                    }
                }
            }
        }
    }
}
