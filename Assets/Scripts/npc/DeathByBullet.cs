using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DeathByBullet : MonoBehaviour
{   
    // 获取DeathCount
    public GUIManager guiManager;
    // 如果没有初始化GUIManager则自动获取
    void Awake()
    {
        if (guiManager == null)
        {
            guiManager = GameObject.Find("GUIManager").GetComponent<GUIManager>();
        }
        // 获取总NPC数量
        guiManager.totalNPCCount++;
    }
    
    // 检测碰撞 如果遇到碰撞则自身Destroy
    private void OnTriggerEnter2D(Collider2D other)
    {   
        if (other.gameObject.tag == "bullet")
        {
            // Destroy the bullet
            Destroy(gameObject);
            // Destroy the enemy
            Destroy(other.gameObject);
            // Add death count
            guiManager.deathCount++;
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
