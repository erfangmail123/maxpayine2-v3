using UnityEngine;
using System.Collections;

public class BulletTime : MonoBehaviour
{
    public static BulletTime Instance;
    [Range(0.01f,1f)] public float slowScale = 0.25f;
    public float duration = 3f;
    public float transitionSpeed = 8f;
    private float targetScale = 1f;
    private Coroutine active;

    private void Awake() {
        Instance = this;
    }

    private void Update() {
        if (Mathf.Abs(Time.timeScale - targetScale) > 0.001f)
        {
            Time.timeScale = Mathf.Lerp(Time.timeScale, targetScale, Time.unscaledDeltaTime * transitionSpeed);
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            AudioListener.volume = Mathf.Lerp(AudioListener.volume, targetScale, Time.unscaledDeltaTime * transitionSpeed);
        }
    }

    public void TriggerBulletTime(float dur = -1f) {
        if (dur > 0) duration = dur;
        if (active != null) StopCoroutine(active);
        active = StartCoroutine(BulletTimeCoroutine());
    }

    private IEnumerator BulletTimeCoroutine() {
        targetScale = slowScale;
        float t = 0f;
        while (t < duration) {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        targetScale = 1f;
        while (Mathf.Abs(Time.timeScale - 1f) > 0.01f) yield return null;
        active = null;
    }
}
