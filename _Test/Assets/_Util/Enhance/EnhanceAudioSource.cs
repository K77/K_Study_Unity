using UnityEngine;
using System.Collections.Generic;

public static class AudioSourceExtend
{
    static Dictionary<string, AudioClip> dicAudio = new Dictionary<string, AudioClip>();
    //设置片段并播放
    public static AudioSource SetClipAndPlay(this AudioSource audioSource, string clipName,bool play = true)
    {
        //todo by k
        AudioClip targetClip = null;
		if (dicAudio.ContainsKey(clipName)) {
			targetClip = dicAudio.TryGet(clipName, null);
		}
        else{
            targetClip = Resources.Load<AudioClip>(clipName);
            dicAudio.TryAdd(clipName, targetClip);
        }
        audioSource.clip = targetClip;
		if (play) {
			audioSource.Play();
		}
            
        return audioSource;
    }
    //设置音量
    public static AudioSource SetVolume(this AudioSource audioSource, float Volume)
    {
        audioSource.volume = Volume;
        return audioSource;
    }
    //设置循环播放
    public static AudioSource SetLoop(this AudioSource audioSource, bool isLoop)
    {
        audioSource.loop = isLoop;
        return audioSource;
    }
    //debug
    public static AudioSource DebugAudioSource(this AudioSource audioSource)
    {
        return audioSource;
    }
}