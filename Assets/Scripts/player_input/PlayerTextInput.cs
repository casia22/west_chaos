// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
//
// public class PlayerTextInput : MonoBehaviour
// {
//     public GameObject showObject; // 显示对象
//     public Text textObject; // 显示文本对象
//     public InputField inputField; // 玩家输入文本框
//     public PlayerSpeaker playerSpeaker; // 玩家发言者
//     [DisplayOnly]
//     public int pre_num_speakersCanTalk; // 之前可以说话的发言者数量
//     
//     private void hide_dialog_frame()
//     {
//         showObject.SetActive(false);
//         playerSpeaker.currentWords = "";
//     }
//     
//     private void Update()
//     {
//         // 更新下拉菜单选项
//         if(pre_num_speakersCanTalk != playerSpeaker.speakersCanTalk.Count)
//         {
//             dropDown.options.Clear();
//             foreach (Speaker sp in playerSpeaker.speakersCanTalk)
//             {
//                 Dropdown.OptionData opt = new Dropdown.OptionData();
//                 opt.text = sp.name;
//                 dropDown.options.Add(opt);
//             }
//             if (dropDown.options.Count > dropDown.value)
//             {
//                 dropDown.captionText.text = dropDown.options[dropDown.value].text;
//             }
//             else
//             {
//                 dropDown.captionText.text = "";
//             }
//             pre_num_speakersCanTalk = playerSpeaker.speakersCanTalk.Count;
//         }
//
//         // 检测回车键，发送消息
//         if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
//         {
//             SendMessage();
//         }
//     }
//
//     public void on_button_click()
//     {
//         SendMessage();
//     }
//
//     // 发送消息的逻辑
//     private void SendMessage()
//     {
//         if (!string.IsNullOrEmpty(inputField.text)) // 确保输入不为空
//         {
//             playerSpeaker.currentWords = inputField.text;
//             textObject.text = inputField.text;
//             showObject.SetActive(true);
//             CancelInvoke("hide_dialog_frame");
//             Invoke("hide_dialog_frame", 1f); // 设定时间后隐藏对话框
//
//             if (pre_num_speakersCanTalk > 0)
//             {
//                 playerSpeaker.join_speaker_conv(targetSpeaker: playerSpeaker.speakersCanTalk[this.dropDown.value], interrupt_speach: inputField.text);
//             }
//
//             inputField.text = ""; // 发送消息后清空输入框
//         }
//     }
// }
