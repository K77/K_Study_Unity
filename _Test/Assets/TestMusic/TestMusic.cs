//windows不支持mp3格式的音频文件播放


using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestMusic : MonoBehaviour {

	
	// Update is called once per frame
	void Update () {
		
	}
	// Use this for initialization  
	public void Start()
	{
		//fileStream = new FileStream(Application.dataPath +"/Resources/YouKuVR.wav", FileMode.Create);
		{
			string audioUrl = "http://www.170mv.com/kw/other.web.nf01.sycdn.kuwo.cn/resource/n2/8/37/1989317801.mp3";
			//DownloadMusicAsyn(audioUrl);
			StartCoroutine(loadasset(audioUrl.Replace("https", "http")));
		}
	}
	private AudioSource m_audio;// = new AudioSource();
	IEnumerator loadasset(string url)
	{
		m_audio = GetComponent<AudioSource>();
		WWW w = new WWW(url);
		yield return w;
		if (w.isDone)
		{
			m_audio.clip = w.GetAudioClip();
			m_audio.Play();
		}
	}
}
