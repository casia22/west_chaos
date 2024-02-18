using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ending : MonoBehaviour
{
    public Sprite[] slides; // Your slides 
    // 从endingManager获取
    public Image fadePanel; // Your fade to black panel
    public float fadeDuration = 2f; // Duration of each fade
    public float slideDuration = 3f; // Duration each slide stays on screen
    
    // public IEnumerator PPTSequence()
    // {
    //     // Fade out to black
    //     yield return StartCoroutine(FadeToBlack());
    //
    //     // Play slides
    //     foreach (var slide in slides)
    //     {
    //         fadePanel.sprite = slide; // Set the slide
    //         fadePanel.color = Color.clear;
    //         yield return new WaitForSeconds(slideDuration); // Wait for the duration of the slide
    //         yield return StartCoroutine(FadeToBlack()); // Fade to black between slides
    //     }
    //
    //     // Load start menu with fade
    //     yield return StartCoroutine(LoadSceneWithFade("start"));
    // }
    //
    // IEnumerator FadeToBlack()
    // {
    //     
    //     float elapsedTime = 0f;
    //     while (elapsedTime < fadeDuration)
    //     {
    //         elapsedTime += Time.deltaTime;
    //         float alpha = Mathf.Clamp01(elapsedTime / fadeDuration);
    //         fadePanel.color = new Color(0, 0, 0, alpha);
    //         yield return null;
    //     }
    // }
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

}
