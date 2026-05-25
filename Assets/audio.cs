using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class AudioTriggerZoneFade : MonoBehaviour
{
    public string playerTag = "Player";
    public float fadeDuration = 1f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.volume = 0f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            StopAllCoroutines();
            audioSource.Play();
            StartCoroutine(FadeVolume(0f, 1f));
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            StopAllCoroutines();
            StartCoroutine(FadeVolume(1f, 0f));
        }
    }

    IEnumerator FadeVolume(float from, float to)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            audioSource.volume = Mathf.Lerp(from, to, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        audioSource.volume = to;
        if (to == 0f) audioSource.Stop();
    }
}