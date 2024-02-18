using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class EndingManager : MonoBehaviour
{
    public GUIManager guiManager;
    public SwitchScene switchScene;
    //public Ending[] endings;
    // ending dictionary with names
    public Dictionary<string, Ending> endings = new Dictionary<string, Ending>();
    
    // Update is called once per frame
    void Update()
    {
        // 结局： 杀手结局
        if (guiManager.deathCount == guiManager.totalNPCCount)
        {
            Debug.Log("杀手结局");
            // 播放杀手结局幻灯片
            //StartCoroutine(endings["killer_ending"].PPTSequence());
            switchScene.SwitchToStart();
        }
        
        
    }
}
