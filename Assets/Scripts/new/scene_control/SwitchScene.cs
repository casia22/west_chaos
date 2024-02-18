using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SwitchScene : MonoBehaviour
{
    
    public Image fadePanel; // Your fade to black panel
    public float fadeDuration = 2f; // Duration of each fade
    public float slideDuration = 3f; // Duration each slide stays on screen
    public Sprite[] slidesStart; // Your slides
    
    // 包含的场景： start west_town
    void Start()
    {
        // 注册场景
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SwitchToTown()
    {
        //StartCoroutine(StartSequencePPT());
        SceneManager.LoadScene("west_town");
    }
    public void SwitchToStart()
    {
        //LoadSceneWithFade("start");
        SceneManager.LoadScene("start");
    }
    // exit game
    public void ExitGame()
    {
        Application.Quit();
    }
    
    // IEnumerator StartSequencePPT()
    // {
    //     // Fade out to black
    //     yield return StartCoroutine(FadeToBlack());
    //
    //     // Play slides
    //     foreach (var slide in slidesStart)
    //     {
    //         fadePanel.sprite = slide; // Set the slide
    //         fadePanel.color = Color.clear;
    //         yield return new WaitForSeconds(slideDuration); // Wait for the duration of the slide
    //         yield return StartCoroutine(FadeToBlack()); // Fade to black between slides
    //     }
    //
    //     // Load start menu with fade
    //     yield return StartCoroutine(LoadSceneWithFade("west_town"));
    // }
    //
    //
    // IEnumerator LoadSceneWithFade(string sceneName)
    // {
    //     yield return StartCoroutine(FadeToBlack()); // Ensure we are at full black
    //     SceneManager.LoadScene(sceneName); // Load the start menu scene
    //     // Fade in from black
    //     float elapsedTime = 0f;
    //     while (elapsedTime < fadeDuration)
    //     {
    //         elapsedTime += Time.deltaTime;
    //         float alpha = 1f - Mathf.Clamp01(elapsedTime / fadeDuration);
    //         fadePanel.color = new Color(0, 0, 0, alpha);
    //         yield return null;
    //     }
    // }
    // IEnumerator FadeToBlack()
    // {
    //     float elapsedTime = 0f;
    //     while (elapsedTime < fadeDuration)
    //     {
    //         elapsedTime += Time.deltaTime;
    //         float alpha = Mathf.Clamp01(elapsedTime / fadeDuration);
    //         fadePanel.color = new Color(0, 0, 0, alpha);
    //         yield return null;
    //     }
    // }
}
