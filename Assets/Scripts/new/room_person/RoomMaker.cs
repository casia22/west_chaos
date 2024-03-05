using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomMaker : MonoBehaviour
{

    public Collider2D detectColider2D;
    public Speaker speaker;
    [Range(0f, 5f)]
    public float radiusIncrement = 0.5f;

    private Vector3 center;
    private Vector3 dist;
    private bool roomGenerated;
    private float detectRadius;
    private GodsHand godsHand;
    int room_has_made;
    // Start is called before the first frame update
    void Start()
    {
        godsHand = FindObjectOfType<GodsHand>();
        if (detectColider2D is CircleCollider2D)
        {
            CircleCollider2D detectColider = detectColider2D as CircleCollider2D;
            detectRadius = detectColider.radius;
        }
        room_has_made = 0;
    }

    private void ChangeRoomColider2D()
    {
        GameObject newRoom = new GameObject($"Room{room_has_made}_by{speaker.name}");
        newRoom.transform.position = center;
        // 设置GameObject的层为"convo"
        newRoom.layer = LayerMask.NameToLayer("convo"); // chatRoom必须跟soul在同一个层，也就是convo层。
        CircleCollider2D RoomCC2D = newRoom.AddComponent<CircleCollider2D>();
        RoomCC2D.isTrigger = true;
        RoomCC2D.radius = detectRadius / 2f + 0.1f + radiusIncrement;
        ChatRoom chatRoom = newRoom.AddComponent<ChatRoom>();
        chatRoom.isDynamic = true;
        chatRoom.location = $"{speaker.name}发起的对话{room_has_made}";
        chatRoom.topic = $"各个角色间的对话。";
        godsHand.rooms.Add(chatRoom);
        room_has_made += 1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (speaker.wanaChat == true && !speaker.inRoom)
        {
            Speaker other_speaker = other.gameObject.GetComponent<Speaker>();
            if (other_speaker)
            {
                Debug.Log($"{speaker.name} want to chat with {other_speaker.name}.");
                if (other_speaker.wanaChat && !other_speaker.inRoom)
                {
                    if (speaker.speakPriority > other_speaker.speakPriority)
                    {
                        Vector3 this_pos = this.gameObject.transform.position; Vector3 other_pos = other_speaker.gameObject.transform.position;
                        center = (this_pos + other_pos) / 2f; center.z = this_pos.z;
                        dist = new Vector3(Mathf.Abs(this_pos.x - other_pos.x), Mathf.Abs(this_pos.y - other_pos.y), 0);

                        ChangeRoomColider2D();
                        roomGenerated = true;
                    }
                }
                else
                {
                    Debug.Log($"{other_speaker.name} reject {speaker.name}'s chat demand.");
                }
            }
        }
    }


    }
