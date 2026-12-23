using UnityEngine;

public class PinSound : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip pinHitClip;
    public float minImpactSpeed = 0.75f;
    private float lastPlayTime = -1f;
    private void OnCollisionEnter(Collision collision)

    {
        if (collision.relativeVelocity.magnitude < minImpactSpeed) return;
        if (Time.time - lastPlayTime < 0.1f) return; // Prevents multiple sounds from playing in quick succession
        audioSource.pitch = Random.Range(0.8f, 1.2f); // Randomize pitch for variety
        audioSource.PlayOneShot(pinHitClip);
        lastPlayTime = Time.time;
    }

}