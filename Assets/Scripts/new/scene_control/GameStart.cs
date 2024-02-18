using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStart : MonoBehaviour
{
    public CanvasGroup cg;
    public float rate = 1f;

    bool showed;
    private void Start()
    {
        cg.alpha = 0f;
        showed = false;
    }

    private void Update()
    {
        if (!showed)
        {
            cg.alpha += rate * Time.deltaTime;
            if (cg.alpha >= 1)
            {
                showed = true;
            }
        }
    }
}
