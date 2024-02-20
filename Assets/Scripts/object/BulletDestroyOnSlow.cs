using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDestroyOnSlow : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // destroy self if velocity is zero or collision is detected
        if (GetComponent<Rigidbody2D>().velocity == Vector2.zero)
        {
            Destroy(gameObject);
        }
    }
    // this bullet will destroy itself if it hits anything
    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     Destroy(gameObject);
    // }
    
    
    
}
