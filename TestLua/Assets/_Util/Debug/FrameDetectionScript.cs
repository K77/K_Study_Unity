using UnityEngine;
using UnityEngine.UI;
public class FrameDetectionScript : MonoBehaviour
{
	public bool Show = false;
	public Text txt;
    private float m_LastUpdateShowTime = 0f;    //上一次更新帧率的时间;

    private float m_UpdateShowDeltaTime = 0.01f;//更新帧率的时间间隔;

    private int m_FrameUpdate = 0;//帧数;

    private float m_FPS = 0;

    private GUIStyle gUIStyle;

    void Awake()
    {
        gUIStyle = new GUIStyle();
        gUIStyle.fontSize = 30;
		//txt.enabled = Show;
    }

    // Use this for initialization
    void Start()
    {
        m_LastUpdateShowTime = Time.realtimeSinceStartup;
    }

    // Update is called once per frame
    void Update()
    {
		if (!Show)
		{
			return;
		}
        m_FrameUpdate++;
        if (Time.realtimeSinceStartup - m_LastUpdateShowTime >= m_UpdateShowDeltaTime)
        {
            m_FPS = m_FrameUpdate / (Time.realtimeSinceStartup - m_LastUpdateShowTime);
            m_FrameUpdate = 0;
            m_LastUpdateShowTime = Time.realtimeSinceStartup;
        }
		//txt.text = ("FPS:" + m_FPS).Substring(0,6);
	}

	void OnGUI()
	{
		GUI.Label(new Rect(0, 0, 100, 100), "FPS: " + m_FPS, gUIStyle);
	}
}
