using System.Collections.Generic;
using UnityEngine;

public class SoundScript : MonoBehaviour
{
    public List<AudioClip> audioClips;
    public AudioSource audio_disparos;
    public AudioSource audio_explosiones;

    

    public void PlayAudioDisparo()
    {
        audio_disparos.PlayOneShot(audioClips[0]);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayAudioExplosion()
    {
        audio_disparos.PlayOneShot(audioClips[1]);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
