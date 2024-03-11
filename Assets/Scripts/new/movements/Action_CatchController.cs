using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Action_CatchController : MonoBehaviour
{
    public Speaker speaker;
    public SeekerCtrl seekctrl;
    public GameObject catchHand;
    public PlayerControl topScript;
    public Transform transportTarget;
    public Transform jailTarget;
    public Transform outOfJailTarget_option;
    
    private uint status_num = 0;
    [SerializeField] private string status = "";
    private CatchDetector catchDetector;

    public void Start()
    {
        catchDetector = catchHand.GetComponent<CatchDetector>();
        catchDetector.jailObjName = jailTarget.name;
    }

    private void Update()
    {
        catchHand.transform.localPosition = -5f * topScript.lookDirection;
        
        //custom寻找物体
        if (speaker.flag_GetAction)
        {
            if (speaker.action == "catch" && speaker.actionObject != "") //后一个条件是为了防止空字符串，因为空字符串会在Contains处匹配到所有的物体
            {
                GameObject[] items = GameObject.FindGameObjectsWithTag("human"); //"item"为自定义的item标签
                foreach (GameObject anchor in items)//寻找move动作的目标
                {
                    if (anchor != null && anchor.name.Contains(speaker.actionObject))
                    {
                        seekctrl.start_moving(speaker.actionObject, anchor.transform);
                        status_num = 1;
                        seekctrl.aiPath.endReachedDistance = 0f;//与pick逻辑相同，不要留有余量
                        seekctrl.keepUpAfterArrive = true;
                        catchDetector.catchTargetName = anchor.name;
                        //将catchHand的子物体脱离其控制
                        catchDetector.release_all();
                        //seekctrl重置
                        seekctrl.aiPath.endReachedDistance = 0f;
                        seekctrl.aiPath.maxSpeed = 6f;
                        break;
                    }
                }
            }
        }
        
        //custom接收
        if (speaker.action == "catch")
        {
            if (catchDetector.captured && status_num<2)//这是一个中间成功信号
            {
                seekctrl.start_moving(transportTarget.name, transportTarget);
                seekctrl.aiPath.endReachedDistance = 0f;//不要留有余量
                status_num = 2;
            }
            if (seekctrl.isStatusUpdated && seekctrl.moveStatus == "done" && status_num == 2)
            {
                seekctrl.start_moving(jailTarget.name, jailTarget);
                seekctrl.aiPath.endReachedDistance = 0f;//不要留有余量
                status_num = 3;
                seekctrl.isStatusUpdated = false;
            }
            if (catchDetector.captured2Jail)
            {
                speaker.actionStatus = "done";
                speaker.actionFeedback = $"成功抓获{speaker.actionObject}并送到了监狱。";
                speaker.flag_GetAction = true;
                seekctrl.isStatusUpdated = false;
                status_num = 4;
                if (outOfJailTarget_option)
                {
                    seekctrl.start_moving(outOfJailTarget_option.name, outOfJailTarget_option);
                    seekctrl.aiPath.endReachedDistance = 0f;//不要留有余量
                }
            }
            
            
            
            
            
            if (seekctrl.isStatusUpdated && seekctrl.moveStatus == "fail" && status_num != 4)
            {
                if (seekctrl.moveFeedback.Contains("卡住"))
                {
                    speaker.actionStatus = "fail";
                    speaker.actionFeedback = $"抓{speaker.actionObject}失败了，因为被路上的障碍物挡住了。";
                    speaker.flag_GetAction = true;
                    seekctrl.isStatusUpdated = false;
                }

                if (seekctrl.moveFeedback.Contains("好久"))
                {
                    speaker.actionStatus = "fail";
                    speaker.actionFeedback = $"抓{speaker.actionObject}东西失败了，因为抓了太久没有结果，放弃了。";
                    speaker.flag_GetAction = true;
                    seekctrl.isStatusUpdated = false;
                }
                status = "";
            }

            if (seekctrl.isStatusUpdated && seekctrl.moveStatus == "done" && status_num == 4)
            {
                status_num = 0;
            }
            
            //对status_num的各个值，赋予status不同名字
            switch (status_num)
            {
                case 0: //idle
                    status = "";
                    break;
                case 1: //catching
                    status = "抓捕中";
                    break;
                case 2: //transporting
                    status = "运送中";
                    break;
                case 3: //jailing
                    status = "关押中";
                    break;
                case 4: //outOfJail
                    status = "离开中";
                    break;
            }
        }
    }
}
