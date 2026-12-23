using UnityEngine;

public class audio_manager : MonoBehaviour
{
    //private static audio_manager instance;
    private AudioSource audioSource;
    private static audio_manager instance;

    void Awake()
    
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        //else
        //{
        //    instance = this;
        //}

        instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
        //audioSource != null && !audioSource.isPlaying

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       if (audioSource != null)
        { Debug.Log("audio source is not null"); }
        if (!audioSource.isPlaying)

            {
               Debug.Log("music is playing");
                audioSource.Play();
            }
    }

    // Update is called once per frame
   
}
