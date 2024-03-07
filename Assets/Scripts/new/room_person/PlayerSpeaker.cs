using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSpeaker : MonoBehaviour
{
    //检测附近可以[进入对话]的角色(其所处在的对话是什么？)让大模型/玩家来读
    //大模型选择哪个用户，玩家选择哪个对话，游戏端修改此地的从convID
    //加入对话：提供函数：修改convID与此地convID对应的godshand中对话实例的包含人物，没有的话则申请创建对话实例
    [DisplayOnly]
    public List<Speaker> speakersCanTalk;//保存目前可以交流的演讲者
    [DisplayOnly]
    public string convID;
    [DisplayOnly]
    public string currentWords;

    //private
    private GodsHand god;

    private void Awake() //不需要确保其他脚本初始化
    {
        god = FindObjectOfType<GodsHand>();
    }

    public int join_speaker_conv(Speaker targetSpeaker, string interrupt_speach="")
    {
        this.convID = targetSpeaker.convID;
        //Debug.Log(god);
        //temp
        foreach(ChatRoom room in god.rooms)
        {
            if (room.location == this.convID)
            {
                room.chatRequest = true;
                room.interruptSpeech = interrupt_speach;
                return 0;
            }
        }
        //【todo】如果找不到则创建

        //否则
        return -1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Speaker osp = other.gameObject.GetComponent<Speaker>();
        if (osp) speakersCanTalk.Add(osp);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Speaker osp = other.gameObject.GetComponent<Speaker>();
        if (osp) speakersCanTalk.Remove(osp);
    }
}
