using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkButton : MonoBehaviour
{

    public GameObject talkUI;
    public Speaker speaker = null;
    public Canvas canvas;
    bool showing;

    void close_ui()
    {
        talkUI.SetActive(false);
    }

    private void Start()
    {
        if (speaker == null)
        {
            speaker = transform.parent.GetComponent<Speaker>();
        }
        showing = false;
    }

    private void Update()
    {
        if (speaker.onSpeaking)
        {
            talkUI.SetActive(true);
            showing = true;
            canvas.sortingOrder = 10;
        }
        else if (showing)
        {
            showing = false;
            canvas.sortingOrder = 2;
            CancelInvoke("close_ui");
            Invoke("close_ui", 2f);
        }
        //if (!speaker.onSpeaking) talkUI.SetActive(false); //注释掉，防止其他的不能显示对话
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        /*        if (other.gameObject.layer == LayerMask.NameToLayer("NPC"))
                    Debug.Log("111");
                    talkUI.SetActive(true);
                if (other.gameObject.layer == LayerMask.NameToLayer("Player"))*/
        if (speaker.onSpeaking) talkUI.SetActive(true);

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        /*        if (other.gameObject.layer == LayerMask.NameToLayer("NPC"))
                    talkUI.SetActive(false);
                    Debug.Log("222");
                if (other.gameObject.layer == LayerMask.NameToLayer("Player"))*/
        if (!speaker.onSpeaking) talkUI.SetActive(false);

    }


}
