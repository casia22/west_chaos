using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkModule : MonoBehaviour
{
    
    public Collider2D detectColider2D;
    public Speaker speaker;
    [Range(0f, 5f)]
    public float radiusIncrement = 0.5f;

    private Vector3 center;
    private Vector3 dist;
    private float detectRadius;
    public GodsHand godsHand;
    
    // Start is called before the first frame update
    void Start()
    {
        if (detectColider2D is CircleCollider2D)
        {
            CircleCollider2D detectColider = detectColider2D as CircleCollider2D;
            detectRadius = detectColider.radius;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        
    }
}
