using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using TextMeshPro;
using TMPro;
public class GUIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public int deathCount;
    public int totalNPCCount;
    
    // Start is called before the first frame update
    void Start()
    {
        scoreText.text = "Death: 0 / " + totalNPCCount;
        scoreText.gameObject.SetActive(true);   
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Death: " + deathCount + " / " + totalNPCCount;
        
    }
}
