//计时器相关的管理器
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
	 


public class TimerMgr : SingleMono<TimerMgr>
{
#region private
    private class Repeater : MonoBehaviour
    {
        public int id;
        public float interval;
        public System.Action callback;
        public int times;
        public float beginTime = 0;

        public IEnumerator Start()
        {
            if (beginTime > 0)
            {
                yield return new WaitForSeconds(beginTime);
            }

			while (times-- > 0)
            {
				if (callback != null) callback();
				yield return new WaitForSeconds(interval);
            }
            TimerMgr.StopRepeat(id);
        }
    }

    private static Dictionary<int, GameObject> m_repeaters = new Dictionary<int, GameObject>();
    static int _times = 0;
    static int m_id = 0;
    private static IEnumerator _Delay(float time, System.Action callback)
    {
        yield return new WaitForSeconds(time);
        callback.Invoke();
    }
#endregion

    #region public
    public static void Delay(float time, System.Action callback)
	{
		instance.StartCoroutine(_Delay(time, callback));
	}
    
    /// <summary>
    /// 重复触发事件
    /// </summary>
    /// <param name="interval">每隔多久触发一次</param>
    /// <param name="callback">触发事件</param>
    /// <param name="times">总共触发多少次</param>
    /// <param name="beginTime">多长时间后开始</param>
    /// <returns></returns>
	public static int Repeat(float interval, System.Action callback,int times = int.MaxValue, float beginTime = 0)
	{
		m_id = (m_id >= int.MaxValue ? 0 : m_id+1);

        GameObject g = new GameObject(""+m_id);
        g.transform.SetParent(TimerMgr.instance.gameObject.transform);
        
        Repeater r = g.AddComponent<Repeater>();
        r.id = m_id;
        r.interval = Mathf.Abs(interval);
        r.callback = callback;
        r.times = Mathf.Abs(times);
        r.beginTime = Mathf.Abs(beginTime) ; 
        
        m_repeaters.Add(m_id, g);
        return m_id;
	}
    
	public static void StopRepeat(int id = -1)
	{
        if (id == -1)
        {
            foreach (var r in m_repeaters)
            {
                Destroy(r.Value);
            }
            m_repeaters.Clear();
        }
        else if(m_repeaters.ContainsKey(id))
        {
            Destroy(m_repeaters[id]);
            m_repeaters.Remove(id);
        }
	}
    #endregion
}
public class DateTimeConvert
{
    static DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(2000, 1, 1)); // 当地时区
    public static double ConvertDateTimeInt(DateTime time)
	{
		double span = (time - startTime).TotalSeconds;
		return span;
	}

	public static DateTime ConverTimeStampInt(long timeStamp)
	{
		DateTime dt = startTime.AddSeconds(timeStamp);
		return dt;
	}
	public static double ConvertDateTimeMS(DateTime time)
	{
		double span = (time - startTime).TotalMilliseconds;
		return span;
	}

    public static string ConverDoubleToTime(double seconds)
    {
        if (seconds > TimeSpan.MaxValue.TotalSeconds)
        {
            return "";
        }
        TimeSpan time = TimeSpan.FromSeconds(seconds);

        //here backslash is must to tell that colon is
        //not the part of format, it just a character that we want in output
        return time.ToString(@"hh\:mm\:ss");
    }
}