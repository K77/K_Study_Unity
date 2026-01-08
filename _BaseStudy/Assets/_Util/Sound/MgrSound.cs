using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MgrSound : SingleMono<MgrSound>
{
    AudioSource backMusic;
    Dictionary<string, AudioSource> dicAS = new Dictionary<string, AudioSource>();
    Dictionary<AudioSource, float> dicClipTimer = new Dictionary<AudioSource, float>();
    bool _muteMusic;
    bool _muteSound;
    public bool muteMusic { get { return _muteMusic; } set {
			_muteMusic = value;
            backMusic.mute = value;
        } }
    public bool muteSound { get; set; }

    public override void Init(Action initComplete = null)
    {
        base.Init(initComplete);
        backMusic = gameObject.AddComponent<AudioSource>();
        //PlayMusic("Sound/bgm");
        //PlaySound("Sound/water-drop-9",false);
        //PlaySound("Sound/fertilizer", false);
        //PlaySound("Sound/levelUp", false);
        //      PlaySound("Sound/upgrade", false);
        //      PlaySound("Sound/unlockFloor", false);
        //      PlaySound("Sound/collect", false);
        inited = true;
    }

    public void PlayMusic(string url) {
        if (backMusic == null)
        {
            backMusic = gameObject.AddComponent<AudioSource>();
        }
        backMusic.SetClipAndPlay(url).SetLoop(true);
    }

	//public bool isPlaying(string url) {
	//	AudioSource au = dicAS.TryGet(url, null);
	//	if (au != null && au.isPlaying)
	//		return true;
	//	return false;
	//}
	
    public AudioSource PlaySound(string url,bool play = true,bool cancle = false) {
        //if (ModelConfs.soundMute)
        //    return;
        //AudioSource au = dicAS.TryGet(url, null);
        ////gameObject.AddComponent<AudioSource>();
        //if (au == null)
        //{
        //    au = gameObject.AddComponent<AudioSource>();
        //    dicAS.TryAdd(url, au);
        //    AudioClip targetClip = Resources.Load<AudioClip>(url);
        //    au.clip = targetClip;
        //}
        //if (!play)
        //    return;
        //if (cancle && au.isPlaying)
        //{
        //    Debug.Log("gggggggggggggggg: f");
        //}
        //else
        //    au.PlayOneShot(au.clip);

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        if (muteSound)
            return null;

        AudioSource au = dicAS.TryGet(url, null);//gameObject.AddComponent<AudioSource>();
        if (au == null)
        {
            au = gameObject.AddComponent<AudioSource>();
            dicAS.TryAdd(url, au);
            AudioClip targetClip = Resources.Load<AudioClip>(url);
            au.clip = targetClip;
        }
        if (!play)
            return null;
        if (cancle)
        {
            if (!dicClipTimer.ContainsKey(au))
            {
                au.PlayOneShot(au.clip);
                dicClipTimer.TryAdd(au, Time.time);
            }
            else
            {
                float timer = ((Time.time - dicClipTimer.TryGet(au, Time.time)) / Time.timeScale) - au.clip.length;
                if (timer >= 0)
                {
                    au.PlayOneShot(au.clip);
                    dicClipTimer.AddOrReplace(au, Time.time);
                }
            }
        }
        else
            au.PlayOneShot(au.clip);
		return au;
	}

	public void PlayOneOfList(string[] urls,bool cancle = false)
	{
		int rand = UnityEngine.Random.Range(0, urls.Length);
		PlaySound(urls[rand], true, true);
	}

	public void PlayList(string[] urls, bool cancle = false)
	{
		StartCoroutine(EPlayList(urls));
	}

	IEnumerator EPlayList(string[] urls)
	{
		int i = 0;
		AudioSource au = null;
		while (i<urls.Length)
		{
			au = PlaySound(urls[i]);
			while (au.isPlaying)
			{
				yield return null;
			}
			i++;
		}
		yield return null;
	}

	//AudioSource GetFreeAS() {
	//    foreach (var audio in listAS)
	//    {
	//        if (!audio.isPlaying)
	//            return audio;
	//    }
	//    AudioSource au = gameObject.AddComponent<AudioSource>();
	//    listAS.Add(au);
	//    return au;
	//}
}