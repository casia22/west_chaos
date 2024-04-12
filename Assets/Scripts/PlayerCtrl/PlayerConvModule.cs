using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PlayerConvModule : MonoBehaviour
{
    [DisplayOnly] public ChatRoom chatRoom = null;
    public GameObject talkUI;
    public PlayerKey playerKey;
    public GameObject tButton; // Global TButton defined here
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject otherGameObject = other.gameObject;
        if (otherGameObject.GetComponent<ChatRoom>() is not null)
        {
            chatRoom = otherGameObject.GetComponent<ChatRoom>();
            tButton.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        GameObject otherGameObject = other.gameObject;
        if (otherGameObject.name.StartsWith("chatRoom"))
        {
            chatRoom = null;
            tButton.SetActive(false);
        }
    }

    void Update()
    {
        if (chatRoom == null && tButton.activeSelf)
        {
            // 如果外部导致chatRoom为null，隐藏TButton
            Debug.Log("chatRoom is null");
            tButton.SetActive(false);
        }
        
        // If the player presses the 'T' key within range of an NPC, start the conversation
        if (chatRoom is not null && Input.GetKeyDown(KeyCode.T) && !playerKey.isPaused)
        {
            playerKey.isPaused = true;
            playerKey.showInventory = false; // Disable the inventory

            PlayerTextInput playerTextInput = talkUI.GetComponent<PlayerTextInput>();
            playerTextInput.SetRoom(chatRoom); // Assuming SetRoom can accept a GameObject as a parameter
            playerTextInput.SetMode(PlayerTextInput.ModeType.ConversationMode);
            talkUI.SetActive(true);
            tButton.SetActive(false); // Optionally hide TButton after activating the conversation
        }

        // Close the talk UI when the escape key is pressed
        if (Input.GetKeyDown(KeyCode.Escape) && talkUI.activeSelf)
        {
            playerKey.isPaused = false;
            playerKey.showInventory = true; // Re-enable the inventory
            talkUI.SetActive(false);
        }
    }

    void Start()
    {
        tButton.SetActive(false); // Initially, the TButton is hidden
    }
}
