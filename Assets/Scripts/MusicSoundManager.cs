using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSoundManager : MonoBehaviour
{
    private static MusicSoundManager _instance;
    private AudioSource _audioSource;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(this.gameObject);
        
        _audioSource = GetComponent<AudioSource>();
        if (!_audioSource.isPlaying)
        {
            _audioSource.loop = true;
            _audioSource.Play();            
        }
    }
}
