using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioLooper : MonoBehaviour
{
    public AudioClip SoundForLoop;
    public AudioClip SoundFull;

    private AudioSource audio1;
    private AudioSource audio2;
    private bool changed = false;
    private float current = 0;
    private void Awake()
    {
        if (audio1 == null || audio2 == null)
            throw new ArgumentException("Nebyla zavoalana metoda Init()");
    }

    public void Init(float maxDistance)
    {
        var audios = GetComponents<AudioSource>();        

        if (audios.Length < 2) throw new ArgumentException(GetType() + " vyzaduje 2 audio source pro sparvny chod.");


        audio1 = audios[0];
        audio2 = audios[1];

        audio1.clip = SoundForLoop;
        audio1.loop = true;

        audio2.clip = SoundFull;
        audio2.loop = false;

        audio1.playOnAwake = false;
        audio2.playOnAwake = false;

        InitAudio(audio1, maxDistance);
        InitAudio(audio2, maxDistance);
    }

    private void InitAudio(AudioSource audio, float maxDistance)
    {
        audio.rolloffMode = AudioRolloffMode.Custom;
        audio.spatialBlend = 1;//3d - dynamicke snizovani volume pri vzdalovani se
        audio.maxDistance = maxDistance;
        //audio.ignoreListenerVolume = true;        
    }

    public void Play(float length)
    {
        if (length > SoundFull.length)
        {
            StartCoroutine(LoopCoroutine(length));            
        }
        else
        {
            PlayLastSeconds(length);
        }
    }

    private void PlayLastSeconds(float length)
    {
        var startPosition = SoundFull.length - length;
        
        audio2.time = startPosition;
        audio2.Play();        
    }

    private IEnumerator LoopCoroutine(float length)
    {
        var durationOfLoop = length - SoundFull.length;

        if (durationOfLoop > 0)
        {
            audio1.Play();

            print(audio1.clip);

            while (durationOfLoop > 0)
            {
                yield return new WaitForEndOfFrame();
                durationOfLoop -= Time.deltaTime;
            }
            audio1.Stop();
        }
        PlayLastSeconds(SoundFull.length + durationOfLoop);
    }
}
