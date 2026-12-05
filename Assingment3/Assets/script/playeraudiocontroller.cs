using UnityEngine;

public class playeraudiocontroller : MonoBehaviour
{

    public AudioSource walkingaudio;
    public AudioSource attackaudio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playerwalkingaudio(bool walking)
    {
        if (walking && !walkingaudio.isPlaying)
        {
            walkingaudio.Play();
        }

        if (!walking)
        {
            walkingaudio.Stop();
        }
    }

    public void playattackaudio()
    {
        attackaudio.Play();
    }
}
