using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Action_MoveController : MonoBehaviour
{
    public Speaker speaker;
    public SeekerCtrl seekctrl;
    public bool timeoutWakeUpEnable = false;
    public SceneGraphManager sceneLanguagePathFinder;
    [DisplayOnly] public List<Anchor> anchors;
    
    void Start()
    {
        Anchor[] components = FindObjectsOfType<Anchor>();
        foreach(Anchor cp in components)
        {
            anchors.Add(cp);
        }
        // 获取全局唯一的SceneGraphManager
        sceneLanguagePathFinder = FindObjectOfType<SceneGraphManager>();
    }
    
    void Update()
    {
        //如果没有seekerctrl，就不执行
        if (seekctrl is null) return;
        //发送
        if (speaker.flag_GetAction)
        {
            if (speaker.isPlayer || speaker.action == "对话" || speaker.action == "chat") seekctrl.wanaMove = false;
            else if (speaker.action == "移动" || speaker.action == "move" || speaker.action == "mov")
            {
                foreach (Anchor anchor in anchors)//寻找move动作的目标
                {
                    if (anchor is not null && anchor.name == speaker.actionObject)
                    {
                        // todo 寻路算法问题
                        List<GameObject> path = sceneLanguagePathFinder.FindPath(speaker.scene_obj, anchor.realPoint);
                        
                        Debug.Log($"Start moving one by one. Path: {path}");
                        seekctrl.start_moving_one_by_one(path);
                        break;
                    }
                }
            }
            else if (speaker.action=="")
            {
                seekctrl.stop();
                // seekctrl.reset();
            }
        }
        
        //custom接收
        if (speaker.action == "移动" || speaker.action == "move" || speaker.action == "mov")
        {
            if (seekctrl.isStatusUpdated)
            {
                speaker.actionStatus = seekctrl.moveStatus;
                speaker.actionFeedback = seekctrl.moveFeedback;
                seekctrl.isStatusUpdated = false;
                speaker.flag_GetAction = true;
            }
        }
        
        //卡住控制
        if (seekctrl.stuckTime > 5f)
        {
            speaker.wanaChat = true;//希望在房间哪里停下来就触发对话
        }
        if (seekctrl.stuckTime >= seekctrl.maxToleranceTime)//留给动作控制
        {
            if(timeoutWakeUpEnable) speaker.needWakeUp = true;//大于500就触发对话
            seekctrl.stuckTime = 0f;
        }
    }
}
