
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BulletTimeAdvanced : MonoBehaviour
{
    public static BulletTimeAdvanced Instance;
    [Range(0.01f,1f)] public float slowScale = 0.22f;
    public float maxEnergy = 5f; // seconds of bullet time
    public float rechargeRate = 0.5f; // energy per second when not used
    public float drainRate = 1f; // energy drained per real second while active
    public float cooldownAfterEmpty = 2f;
    public float transitionSpeed = 10f;

    float energy;
    bool active;
    bool cooling;
    float targetScale = 1f;
    AudioSource audioSource;
    float originalPitch = 1f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        energy = maxEnergy;
        audioSource = GetComponent<AudioSource>();
        originalPitch = audioSource ? audioSource.pitch : 1f;
    }

    void Update()
    {
        // Input checking via InputHelper
        bool want = InputHelper.GetButton("BulletTime");

        if (want && !cooling && energy > 0f)
        {
            if (!active) StartBulletTime();
        }
        else
        {
            if (active && (!want || energy <= 0f)) StopBulletTime();
        }

        if (active)
        {
            // drain based on unscaled time so energy drains in real-time not affected by timeScale
            energy -= drainRate * Time.unscaledDeltaTime;
            if (energy <= 0f) { energy = 0f; cooling = true; StopBulletTime(); StartCoroutine(CooldownCoroutine()); }
        }
        else
        {
            if (!cooling)
            {
                energy = Mathf.Min(maxEnergy, energy + rechargeRate * Time.unscaledDeltaTime);
            }
        }

        // lerp timeScale for smooth transitions
        if (Mathf.Abs(Time.timeScale - targetScale) > 0.001f)
        {
            Time.timeScale = Mathf.Lerp(Time.timeScale, targetScale, Time.unscaledDeltaTime * transitionSpeed);
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            if (audioSource) audioSource.pitch = Mathf.Lerp(audioSource.pitch, targetScale, Time.unscaledDeltaTime * transitionSpeed);
        }
    }

    void StartBulletTime()
    {
        active = true;
        targetScale = slowScale;
        // optionally trigger post-processing or vignette via events
    }

    void StopBulletTime()
    {
        active = false;
        targetScale = 1f;
    }

    IEnumerator CooldownCoroutine()
    {
        yield return new WaitForSecondsRealtime(cooldownAfterEmpty);
        cooling = false;
    }

    public float GetEnergy01() { return Mathf.Clamp01(energy / maxEnergy); }
    public bool IsActive() { return active; }
}
