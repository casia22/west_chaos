using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSpeachInput : MonoBehaviour
{
    public GameObject showObject; // show
    public Text textObject; //show
    public Dropdown dropDown; //dropdown for choosing conv
    public InputField inputField; //player input text block
    public PlayerSpeaker playerSpeaker; //speaker of the player
    [DisplayOnly]
    public int pre_num_speakersCanTalk;
    
    private void hide_dialog_frame()
    {
        showObject.SetActive(false);
        playerSpeaker.currentWords = "";
    }
        
    private void Update()
    {
        //读取当前psp的允许对话房间号，建立字典，给下拉栏
        if(pre_num_speakersCanTalk!= playerSpeaker.speakersCanTalk.Count)//更新dropdown
        {
            dropDown.options.Clear();
            foreach (Speaker sp in playerSpeaker.speakersCanTalk)
            {
                Dropdown.OptionData opt = new Dropdown.OptionData();
                opt.text = sp.name; //这个可以改成speaker加对话名
                dropDown.options.Add(opt);
            }
            if (dropDown.options.Count > dropDown.value)
            {
                dropDown.captionText.text = dropDown.options[dropDown.value].text;
            }
            else
            {
                dropDown.captionText.text = "";
            }
        }
        pre_num_speakersCanTalk=playerSpeaker.speakersCanTalk.Count;
    }

    public void on_button_click()
    {
        playerSpeaker.currentWords = inputField.text;
        textObject.text = inputField.text;
        showObject.SetActive(true);
        CancelInvoke("hide_dialog_frame");
        Invoke("hide_dialog_frame", 1f);
        if (pre_num_speakersCanTalk > 0)
        {
            //Debug.Log("玩家输入对话");
            playerSpeaker.join_speaker_conv(targetSpeaker: playerSpeaker.speakersCanTalk[this.dropDown.value], interrupt_speach: inputField.text);
        }
    }
}
