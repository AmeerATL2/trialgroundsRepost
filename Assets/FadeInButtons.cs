using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeInButtons : MonoBehaviour
{
    public CanvasGroup[] buttons;
    public float fadeDuration = 1f;
    public float delayBetween = 0.2f;

    void Start()
    {
        StartCoroutine(FadeButtonsIn());
    }

    IEnumerator FadeButtonsIn()
    {
        foreach (CanvasGroup cg in buttons)
        {
            float t = 0;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
                yield return null;
            }
            cg.alpha = 1;
            yield return new WaitForSeconds(delayBetween);
        }
    }
}
