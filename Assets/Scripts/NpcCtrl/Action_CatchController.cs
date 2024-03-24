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
    public AnimationCtrl animationCtrl;
    public GameObject jailScene;
    public Transform jailTarget;
    public List<GameObject> inoutOfJailTargets;
    //场景manager
    public SceneGraphManager sceneLanguagePathFinder;

    private Transform catchTarget;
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
        catchHand.transform.localPosition = -5f * animationCtrl.lookDirection;
        
        //custom寻找物体
        if (speaker.flag_GetAction)
        {
            if (speaker.action == "catch" && speaker.actionObject != "") //后一个条件是为了防止空字符串，因为空字符串会在Contains处匹配到所有的物体
            {
                GameObject[] humans = GameObject.FindGameObjectsWithTag("human"); //"item"为自定义的item标签
                foreach (GameObject guy in humans)//寻找move动作的目标
                {
                    if (guy is not null && guy.name.Contains(speaker.actionObject)) //找到了目标人物
                    {
                        catchTarget = guy.transform;
                        List<GameObject> path = sceneLanguagePathFinder.FindPath(speaker.scene_obj, guy.transform.Find("soul").GetComponent<Speaker>().scene_obj);
                        seekctrl.start_moving_one_by_one(path,set_to_default:false); //开始移动
                        status_num = 1;
                        seekctrl.aiPath.endReachedDistance = 0f;//与pick逻辑相同，不要留有余量
                        seekctrl.aiPath.slowdownDistance = 0f;
                        seekctrl.aiPath.maxSpeed = 6f;
                        seekctrl.keepUpAfterArrive = true;
                        catchDetector.catchTargetName = guy.name;
                        //将catchHand的子物体脱离其控制
                        catchDetector.release_all();
                        break;
                    }
                }
            }
        }

        

        
        //custom接收
        if (speaker.action == "catch")
        {
            if (status_num == 1 && !seekctrl.isContinueMove)//正式去抓
            {
                seekctrl.start_moving(catchTarget.name, catchTarget, set_to_default: false);
                seekctrl.isStatusUpdated = false;
                status_num = 2;
            }
            if (catchDetector.captured && status_num<3)//这是一个中间成功信号
            {
                List<GameObject> path = sceneLanguagePathFinder.FindPath(speaker.scene_obj, jailScene);
                seekctrl.start_moving_one_by_one(path); //开始移动
                status_num = 3;
            }
            if (status_num == 3 && !seekctrl.isContinueMove)
            {
                seekctrl.start_moving_one_by_one(inoutOfJailTargets); //开始移动
                status_num = 4;
            }
            if (catchDetector.captured2Jail)
            {
                speaker.actionStatus = "done";
                speaker.actionFeedback = $"成功抓获{speaker.actionObject}并送到了监狱。";
                speaker.flag_GetAction = true;
                seekctrl.isStatusUpdated = false;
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
                case 2: //catching2
                    status = "疯狂追捕中";
                    break;
                case 3: //transporting
                    status = "运送中";
                    break;
                case 4: //jailing
                    status = "关押中";
                    break;
            }
        }
    }
}
