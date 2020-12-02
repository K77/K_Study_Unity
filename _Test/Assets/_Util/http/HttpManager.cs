using UnityEngine;
using System.Collections;
using System.Collections.Generic;
//using LitJson;
using System.Text;
using System;
using Mysky.Http;
#pragma warning disable 0162
public delegate void OnRequestBack(string param);
public class HttpManager : MonoBehaviour
{
    private static string m_UrlRoot = null;

    public static string UrlRoot {
        get {
            if(m_UrlRoot == null)
            {
                string ms_http_server = PlayerPrefs.GetString("ms_http_server");
                string ms_http_port = PlayerPrefs.GetString("ms_http_port");
                if (ms_http_server == null || ms_http_server.Equals(""))  {
                    m_UrlRoot = "http://101.200.140.202:6080/api1/mysky/operation/project/";
                } else {
                    m_UrlRoot = "http://" + ms_http_server + ":" + ms_http_port + "/api1/mysky/operation/project/";
                }
            }
            Debug.Log("RUL root:"+ m_UrlRoot);
            return m_UrlRoot;
        }
    }

	class PlatForm
    {
        public static string UNDEFINED = "0";
        public static string IOS = "1";
        public static string ANDROID = "2";
        public static string VIVE = "3";
        public static string GEARVR = "4";
    }

    private static HttpManager _Instance;

    public static HttpManager Instance
    {
        get
        {
            if (_Instance == null)
            {
                GameObject go = new GameObject();
                go.name = "HttpAPIManager";
                _Instance = go.AddComponent<HttpManager>();
				DontDestroyOnLoad(go);
            }
            return _Instance;
        }
    }
    public void sendRequest(_IHttpRequest request, OnRequestBack success, OnRequestBack error = null)
    {
        StartHttp(WWWHelper.Instance.POSTByTimeOut(request.getUrl(), request.getDic(), success, error));
    }
    public void sentUrl(string url, OnRequestBack success, OnRequestBack error)
    {
        StartHttp(WWWHelper.Instance.POSTByTimeOut(url, null, success, error));
    }
	public void sendJson(string json, OnRequestBack success, OnRequestBack error)
	{
		Dictionary<string,string> dic = JsonUtility.FromJson<Dictionary<string, string>>(json);
		StartHttp(WWWHelper.Instance.POSTByTimeOut(UrlRoot, dic, success, error));
	}

	private void StartHttp(IEnumerator task)
    {
        StartCoroutine(task);
    }


//    public static void GetVideoPreviewsByVideoID(string videoID, OnRequestDone success, OnRequestError error)

//    //public static void SearchByPinyin(string text, OnRequestDone success, OnRequestError error)
//    //{
//    //    Dictionary<string, string> ps = new Dictionary<string, string>();
//    //    ps["pinyin"] = text;
//    //    ps["pn"] = 1.ToString();
//    //    ps["pl"] = 10.ToString();
//    //    ps["platform"] = GetPlatform();
//    //    ps["clientverion"] = GetClientVersion();
//    //    ps["guid"] = GetGuid();
//    //    ps["timestamp"] = CommonUtils.currentUnixTime();        
//    //    ps["gtk"] = ComputeGtk(ps);
//    //    string url = "http://vrback.heyi.test/v1/pro/search/searchByPinyin";
//    //    Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    //}
//    public static void GetLastPlayTime(string videoID,OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["clientverion"] = GetClientVersion();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["videoID"] = videoID;
//        ps["gtk"] = ComputeGtk(ps);
//        string url = Constants.GetKooVRDomain() + Constants.URL_LASTQUIT_TIME;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    internal static void GetHomeTab(OnRequestDone callback,OnRequestError callbackError)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_TAB;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, callback, callbackError));
//    }
   

//    public static void GetCategoriesForTest(string accessToken, string userID,
//        OnRequestDone success, OnRequestError error)
//    {
//        //Dictionary<string, string> ps = new Dictionary<string, string>();
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = "1";
//        ps["clientverion"] = "1.1.0";
//        ps["channelId"] = "8";
//        ps["gtk"] = ComputeGtk(ps);
//        print("ps[gtk]" + ps["gtk"]);

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_CATEGORIES;
//        print(url);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void GetCategories(string userID, int channelId, bool withTotal, 
//        OnRequestDone success, OnRequestError error, int pn = 1, int pl = 20)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["clientverion"] = GetClientVersion();
//        ps["channelId"] = channelId.ToString();
//        ps["withTotal"] = withTotal.ToString();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["accessUserID"] = GetAcessUserID();
//        ps["pn"] = pn.ToString();
//        ps["pl"] = pl.ToString();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_CATEGORIES;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void GetVideosOfCategory(int categoryID,
//        OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["accessUserID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["categoryID"] = categoryID.ToString();
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_VEDEOS_OF_CATEGORY;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
//    //获取片库剧集播放视频
//    public static void GetVideosOfMovieLibrary(string showId,
//    OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["accessUserID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["showId"] = showId;
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_MOVIELIBRARY_VIDEO;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
//    public static void GetLockers(string userID,
//        OnRequestDone success, OnRequestError error, int pn = 1, int pl = 11, int drawout = 0) 
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["clientverion"] = GetClientVersion();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["pn"] = pn.ToString();
//        ps["pl"] = pl.ToString();
//        ps["drawout"] = drawout.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_LOCKERS | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }
//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_LOCKERS;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void GetLockerContents(int categoryID,
//        OnRequestDone success, OnRequestError error, int page = 1, int count = 4) {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["lockerID"] = categoryID.ToString();
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_LOCKER_CONTENT | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_LOCKER_CONTENT;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    //拉取历史列表
//    public static void GetHistoryList(int categoryID, OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            //string s = "Constants.URL_GET_LOCKER_CONTENT | ";
//            string s = "Constants.URL_GET_HISTORY_LIST | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        //string url = Constants.GetKooVRDomain() + Constants.URL_GET_LOCKER_CONTENT;
//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_HISTORY_LIST;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//	// 2.5版本拉去历史数据接口
//	public static void GetHistoryListNew(OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//	{
//		Dictionary<string, string> ps = new Dictionary<string, string>();
//		ps["guid"] = GetGuid();
//		ps["platform"] = GetPlatform();
//		ps["timestamp"] = CommonUtils.currentUnixTime();
//		ps["userID"] = GetAcessUserID();
//		ps["clientverion"] = GetClientVersion();
//		ps["pn"] = page.ToString();
//		ps["pl"] = count.ToString();
//		ps["gtk"] = ComputeGtk(ps);
//		if (GlobalConfig.SHOW_NET_LOG)
//		{
//			//string s = "Constants.URL_GET_LOCKER_CONTENT | ";
//			string s = "Constants.URL_GET_HISTORY_LIST | ";
//			foreach (var key in ps.Keys)
//			{
//				s += (key + "=" + ps[key] + "&");
//			}
//			Debug.Log(s);
//		}

//		string url = Constants.GetKooVRDomain() + Constants.URL_DOWNLOAD_VIEW_HISTORY;
//		Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//	}

//    //删除历史记录
//    public static void DeleteHistoryRecord(OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_DELETE_HISTORY_RECORD | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//		string url = Constants.GetKooVRDomain() + Constants.URL_DELETE_ALL_HISTORy_RECORD;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    //拉取BGM
//    public static void PullBGMResource(OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["clientverion"] = GetClientVersion();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_BGM_RESOURCE | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_BGM_RESOURCE;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    //拉取推荐列表-剧集
//    public static void GetRecommendListForSeries(int channelId, int moduleId, OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        //ps["userID"] = GetAcessUserID();
//        ps["channelId"] = channelId.ToString();
//        ps["moduleId"] = moduleId.ToString();
//        ps["clientverion"] = GetClientVersion();
//        //ps["pn"] = page.ToString();
//        //ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_RECOMMEND_LIST_FOR_SERIES | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_RECOMMEND_LIST_FOR_SERIES;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    //拉取推荐列表-普通
//    public static void GetRecommendListForCommonVideo(int channelId, string videoID, OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        //ps["userID"] = GetAcessUserID();
//        ps["channelId"] = channelId.ToString();
//        ps["videoID"] = videoID;
//        ps["clientverion"] = GetClientVersion();
//        //ps["pn"] = page.ToString();
//        //ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_RECOMMEND_LIST_FOR_COMMON | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_RECOMMEND_LIST_FOR_COMMON;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    //拉取推荐列表-片库
//    public static void GetRecommendListForMovieLibrary(int categoryID, string showId, OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        //ps["userID"] = GetAcessUserID();
//        //ps["channelId"] = categoryID.ToString();
//        ps["showId"] = showId;
//        ps["clientverion"] = GetClientVersion();
//        //ps["pn"] = page.ToString();
//        //ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_RECOMMEND_LIST_FOR_LIBRARY | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_RECOMMEND_LIST_FOR_LIBRARY;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//	//拉取直播回看花絮列表
//	public static void GetTidbitsListForSeries(int categoryID,
//		OnRequestDone success, OnRequestError error, int page = 1, int count = 4)
//	{
//		Dictionary<string, string> ps = new Dictionary<string, string>();
//		ps["guid"] = GetGuid();
//		ps["platform"] = GetPlatform();
//		ps["timestamp"] = CommonUtils.currentUnixTime();
//		ps["accessUserID"] = GetAcessUserID();
//		ps["clientverion"] = GetClientVersion();
//		ps["categoryID"] = categoryID.ToString();
//		ps["pn"] = page.ToString();
//		ps["pl"] = count.ToString();
//		ps["gtk"] = ComputeGtk(ps);

//		string url = Constants.GetKooVRDomain() + Constants.URL_GET_TIDBITS_LIST_FOR_LIVE;
//		Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//	}

//	public static void GetLiveListForNewHome(OnRequestDone success, OnRequestError error, int page = 1, int count = 6)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        //ps["pn"] = page.ToString();
//        //ps["pl"] = count.ToString();
//        ps["start"] = page.ToString();
//        ps["end"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_LIVE_LIST_FOR_NEW_HOME | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_LIVE_LIST_FOR_NEW_HOME;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
//    public static void GetLiveListPageHome(OnRequestDone success, OnRequestError error, int page = 1, int count = 6)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_LIVE_LIST_PAGE_HOME | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_LIVE_LIST_PAGE_HOME;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
    
//    public static void GetGiantScreenListForNewHome(OnRequestDone success, OnRequestError error, int page = 1, int count = 5)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_GIANTSCREENCAT_LIST_HOME | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_GIANTSCREENCAT_LIST_HOME;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
//    public static void GetMovieLibraryScreeningConditions(string category,OnRequestDone success, OnRequestError error, int page = 1, int count = 5)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["category"] = category;
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_MOVIELIBRARY_SCREENING_CONDITIONS | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }
        
//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_MOVIELIBRARY_SCREENING_CONDITIONS;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
//    public static void GetMovieLibraryScreeningData(string category,string area,string genre,string age,string pay,string orderBy,OnRequestDone success, OnRequestError error, int page = 1, int count = 10)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString(); 
//        ps["category"] = category;
//        ps["area"] = area;
//        ps["genre"] = genre;
//        ps["age"] = age;
//        ps["pay"] = pay;
//        ps["orderBy"] = orderBy;
//        ps["gtk"] = ComputeGtk(ps);
//        if (GlobalConfig.SHOW_NET_LOG)
//        {
//            string s = "Constants.URL_GET_MOVIELIBRARY_SCREENING_DATA | ";
//            foreach (var key in ps.Keys)
//            {
//                s += (key + "=" + ps[key] + "&");
//            }
//            Debug.Log(s);
//        }

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_MOVIELIBRARY_SCREENING_DATA;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
//    public static void ReportExposedVideo(string videoID)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["userID"] = GetAcessUserID();
//        ps["clientverion"] = GetClientVersion();
//        ps["vids"] = videoID;
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_REPORT_EXPOSEDVIDEO;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, null, null));
//    }

//    public static void GetVideosByVv(OnRequestDone success, OnRequestError error, int page = 1, int count = 20)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["accessUserID"] = GetAcessUserID();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["platform"] = GetPlatform();
//        ps["clientverion"] = GetClientVersion();
//        ps["pn"] = page.ToString();
//        ps["pl"] = count.ToString();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_VEDEOS_BY_VV;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void CancelSubscribe(string accessToken, string userID,
//        OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["accessToken"] = accessToken;
//        ps["userID"] = userID;

//        string url = Constants.GetKooVRDomain() + Constants.URL_CANCEL_SUBSCRIBE;
//        Instance.StartHttp(WWWHelper.Instance.POST(url, ps, success, error));
//    }

//    public static void Subscribe(string accessToken, string userID,
//        OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["accessToken"] = accessToken;
//        ps["userID"] = userID;

//        string url = Constants.GetKooVRDomain() + Constants.URL_SUBSCRIBE;
//        Instance.StartHttp(WWWHelper.Instance.POST(url, ps, success, error));
//    }

//    public static void PlayLog(string userID,
//        OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//#if UNITY_ANDROID && !UNITY_EDITOR
//        ps["gtk"] = getGtk();
//#endif
//        ps["platform"] = GetPlatform();
//        ps["clientverion"] = GetClientVersion();
//        ps["userID"] = userID;

//        string url = Constants.GetKooVRDomain() + Constants.URL_PLAY_LOG;
//        Instance.StartHttp(WWWHelper.Instance.GET(WWWHelper.getUrlWithParas(url, ps), success, error));
//    }

//    public static void PlayLogPro(string videoID, string videoTitle,
//        int transcodingType, string videoPath,string networkType,
//        int enterTime, int startTime, int quitTime, int quitPoint, string resolution,
//         OnRequestDone success, OnRequestError error
//        )
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GetPlatform();
//        ps["clientverion"] = GetClientVersion();
//        ps["device"] = GetDevice();
//        ps["videoID"]  = videoID;
//		ps["videoTitle"] = videoTitle;

//        ps["userID"]    = GetAcessUserID();
//        if(transcodingType != 0) ps["transcodingType"] = transcodingType.ToString();
//        if (videoPath != null)  ps["from"] = WWW.EscapeURL(videoPath);
//        ps["networkType"] = networkType;
//        ps["enterTime"] = enterTime.ToString();
//        ps["startTime"] = startTime.ToString();
//        ps["quitTime"]  = quitTime.ToString();
//        ps["quitPoint"] = quitPoint.ToString();
//        if (resolution != null) ps["resolution"] = resolution;

//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_PLAY_LOGPRO;
//#if UNITY_EDITOR
//        Instance.StartHttp(WWWHelper.Instance.GET(WWWHelper.getUrlWithParas(url, ps), delegate (string msg)
//        {
//            string result = HttpAPIManager.DesDecryptFromServer(msg);
//            Debug.LogWarning("result is ========>> " + result);
//            Debug.Log("resolution is =======>> " + resolution);
//        },null));
//#else
//        Instance.StartHttp(WWWHelper.Instance.GET(WWWHelper.getUrlWithParas(url, ps), null, null));
//#endif
//    }

//    public static void Followings(string userID,
//        OnRequestDone success, OnRequestError error)
//    {
//        string url;
//        if (!string.IsNullOrEmpty(userID))
//        {
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["userID"] = userID;

//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_FOLLOWINGS, ps);
//        }
//        else
//        {
//            url = Constants.GetKooVRDomain() + Constants.URL_RECOMMAND_USERS;
//        }
//        Instance.StartHttp(WWWHelper.Instance.GET(url, success, error));
//    }

//    public static void HomePageData(string userID,
//        OnRequestDone success, OnRequestError error)
//    {
//        string url;
//        if (!string.IsNullOrEmpty(userID))
//        {
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["rtype"] = "fr";
//            ps["userID"] = userID;

//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_ALL_VIDEOS, ps);
//        }
//        else
//        {
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["rtype"] = "fr";

//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_RECOMMAND_VIDEOS, ps);
//        }
//        if (GlobalConfig.SHOW_DEBUG_LOG)
//            Debug.Log("home page url:" + url + ",userid:" + userID);
//        Instance.StartHttp(WWWHelper.Instance.GET(url, success, error));
//    }

//    public static void HomePageDataPaging(string userID, int page, int count,
//       OnRequestDone success, OnRequestError error)
//    {
//        string url;
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["rtype"] = "fr";
//        ps["pn"] = page + "";
//        ps["pl"] = count + "";

//        if (!string.IsNullOrEmpty(userID))
//        {
//            ps["userID"] = userID;
//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_ALL_VIDEOS, ps);
//        }
//        else
//        {

//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_RECOMMAND_VIDEOS, ps);
//        }
//        if (GlobalConfig.SHOW_DEBUG_LOG)
//            Debug.Log("home page url:" + url + ",userid:" + userID);
//        Instance.StartHttp(WWWHelper.Instance.GETByTimeout(url, success, error));
//    }

//    public static void SubscribePageData(string userID,
//        OnRequestDone success, OnRequestError error)
//    {
//        string url;
//        if (!string.IsNullOrEmpty(userID))
//        {
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["rtype"] = "sr";
//            ps["userID"] = userID;

//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_ALL_VIDEOS, ps);
//        }
//        else
//        {
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["rtype"] = "sr";

//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_RECOMMAND_VIDEOS, ps);
//        }
//        Instance.StartHttp(WWWHelper.Instance.GET(url, success, error));
//    }

//    public static void SubscribePageDataPaging(string userID, int page, int count,
//        OnRequestDone success, OnRequestError error)
//    {
//        string url;
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["rtype"] = "sr";
//        ps["pn"] = page + "";
//        ps["pl"] = count + "";

//        if (!string.IsNullOrEmpty(userID))
//        {
//            ps["userID"] = userID;
//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_ALL_VIDEOS, ps);
//        }
//        else
//        {
//            url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_RECOMMAND_VIDEOS, ps);
//        }
//        Instance.StartHttp(WWWHelper.Instance.GET(url, success, error));
//    }


//    public static void RecommandPageData(OnRequestDone success, OnRequestError error, int pn = 1, int pl = 20)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["pn"] = pn + "";
//        ps["pl"] = pl + "";

//        string url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_RECOMMAND_VIDEOS, ps);
//        Instance.StartHttp(WWWHelper.Instance.GET(url, success, error));
//    }

//    public static void ChannelData(string userID, OnRequestDone success, OnRequestError error, int pn = 1, int pl = 20)
//    {
//        if (!string.IsNullOrEmpty(userID))
//        {
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["userID"] = userID;
//            ps["pn"] = pn + "";
//            ps["pl"] = pl + "";

//            string url = WWWHelper.getUrlWithParas(Constants.GetKooVRDomain() + Constants.URL_CHANNEL_VIDEOS, ps);
//            Instance.StartHttp(WWWHelper.Instance.GET(url, success, error));
//        }
//    }

//    public static void ReportPlayLogPlayVideoOldVersion(string videoID, int seconds, float percent, OnRequestDone success = null, OnRequestError error = null)
//	{
//		Dictionary<string, string> ps = new Dictionary<string, string>();
//		ps["guid"] = GetGuid();
//		ps["userID"] = GetAcessUserID();
//		ps["videoID"] = videoID;
//		ps["platform"] = GlobalConfig.Platform;
//		ps["seconds"] = seconds.ToString();
//		ps["quitPoint"] = seconds.ToString();
//		ps["percent"] = string.Format("{0:N2}", percent);
		   
//		ps["clientverion"] = GlobalConfig.ClientVersion;
//		ps["timestamp"] = CommonUtils.currentUnixTime();
//		ps["gtk"] = ComputeGtk(ps);

//		string url = Constants.GetKooVRDomain() + Constants.URL_PLAYLOG_PLAYVIDEO;
//		if(GlobalConfig.SHOW_DEBUG_LOG)Debug.Log("ReportPlayLogPlayVideo url:" + url + "|" + seconds + "|" + percent + "|" + GetGuid() + "|" + GetAcessUserID());
//		Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//	}

//	public static void ReportPlayLogPlayVideo(HistoryUploadVO info, OnRequestDone success = null, OnRequestError error = null)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["userID"] = GetAcessUserID();        
//        ps["platform"] = GlobalConfig.Platform;                
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();        

//		if (!string.IsNullOrEmpty (info.boxId)) {
//			ps["boxId"] = info.boxId.ToString();
//			ps["boxType"] = info.boxType.ToString();
//		}
//		ps["seq"] = info.seq.ToString();
//		ps["objType"] = info.objType.ToString();
//		ps["objId"] = info.objId;
//		ps["seconds"] = info.seconds.ToString();
//		ps["percent"] = string.Format("{0:N2}", info.percent);

//		ps["gtk"] = ComputeGtk(ps);

//		string url = Constants.GetKooVRDomain() + Constants.URL_UPLOAD_VIEW_HISTORY;

//		if (GlobalConfig.SHOW_DEBUG_LOG) 
//		{
//			if (string.IsNullOrEmpty (info.boxId)) {
//				Debug.Log("上报的是直播,没有盒子id和type.视频type,视频id分别是："+"  "+ps["objType"]+"  "+ps["objId"]);
//			} else {
//				Debug.Log("上报的盒子type,盒子id,视频type,视频id分别是："+"  "+ps["boxType"]+"  "+ps["boxId"]+"  "+ps["objType"]+"  "+ps["objId"]);
//			}
//		}

//		Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void GetAliPlayInfo(ContentItemVO video, OnRequestDone success, OnRequestError error)
//    {
//        if (video!=null)
//        {
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["vid"] = video.videoID;
//            ps["transcodingType"] = video.isParanoma.ToString();
//            ps["encodingType"] = video.encodingType.ToString();
//            ps["sharding"] = video.sharding.ToString();
//            ps["guid"] = GetGuid();
//            ps["platform"] = GlobalConfig.Platform;
//            ps["clientverion"] = GlobalConfig.ClientVersion;
//            ps["gtk"] = ComputeGtk(ps);

//            string url = Constants.GetKooVRDomain() + Constants.URL_ALI_PLAY;
//            if (GlobalConfig.SHOW_DEBUG_LOG) Debug.Log("ali url:"+url);
//            Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));

//        }
//    }

//    public static void GetNextVideo(int CategoryID, string videoID, string entryVideoID, OnRequestDone success, OnRequestError error = null)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["videoID"] = videoID;
//        if (CategoryID > 0 )
//        {
//            ps["categoryID"] = CategoryID.ToString();
//        }
//        if (!string.IsNullOrEmpty(entryVideoID))
//        {
//            ps["entryVideoID"] = entryVideoID;
//        }
//        ps["guid"] = GetGuid();
//        ps["accessUserID"] = GetAcessUserID();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_RECOMMEND_NEXT;
//        if (GlobalConfig.SHOW_DEBUG_LOG) Debug.Log("GetNextVideo url:" + url);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void GetPreviousVideo(int CategoryID, string videoID, string entryVideoID, OnRequestDone success, OnRequestError error = null)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["videoID"] = videoID;
//        if (CategoryID > 0)
//        {
//            ps["categoryID"] = CategoryID.ToString();
//        }
//        if (entryVideoID.Length > 0)
//        {
//            ps["entryVideoID"] = entryVideoID;
//        }
//        ps["guid"] = GetGuid();
//        ps["accessUserID"] = GetAcessUserID();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_RECOMMEND_PREVIOUS;
//        Debug.Log("GetPreviousVideo url:" + url + "|CategoryID:" + CategoryID + "|entryVideoID" + entryVideoID);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void GetPlayInfo(string vid, OnRequestDone success, OnRequestError error)
//    {
//        if (!string.IsNullOrEmpty(vid))
//        {
//            string _t = CommonUtils.currentUnixTime();
//            string _s = CommonUtils.ComputeMd5(Constants.METHOD_GET, Constants.URL_PLAY, _t, Constants.SECRET);
//            Dictionary<string, string> ps = new Dictionary<string, string>();
//            ps["id"] = vid;
//            ps["ctype"] = "21";
//            ps["encode"] = "1";
//            ps["ver"] = "1.0";
//            ps["format"] = "1,5,6,7";  //6==m3u8;1=mp4;5=flvhd;7=hd2
//            ps["did"] = "7066707c5bdc38af1621eaf94a6fe779";
//            ps["guid"] = "7066707c5bdc38af1621eaf94a6fe779";//9c553730ef5b6c8c542bfd31b5e25b69
//            ps["operator"] = "ios";
//            ps["network"] = "WIFI";
//            ps["pid"] = "bbf65b2c828cdedb";
//            ps["_t_"] = _t;
//            ps["_e_"] = "md5";
//            ps["_s_"] = _s;
//            string url = WWWHelper.getUrlWithParas(Constants.KOOVR_PLAY_DOMAIN + Constants.URL_PLAY, ps);
//            if (GlobalConfig.SHOW_DEBUG_LOG)
//                Debug.Log("url:" + url);

//            Instance.StartHttp(WWWHelper.Instance.GET(url,
//                delegate (string msg)
//                {
//                    if (GlobalConfig.SHOW_DEBUG_LOG)
//                    {
//                        Debug.Log(msg);
//                    }
//                    if (string.IsNullOrEmpty(msg))
//                    {
//                        Debug.LogError("url return is empty! url:" + url);
//                        error(msg);
//                    }
//                    Data data = JsonMapper.ToObject<Data>(msg);
//                    if (string.IsNullOrEmpty(data.data))
//                    {
//                        Debug.LogError("data.data is null:" + data.data + ",msg:" + msg);
//                        error(msg);
//                    }
//                    string _data = AESHelper.AESDecrypt(data.data);
//                    if (string.IsNullOrEmpty(_data))
//                    {
//                        Debug.LogError("data is null after AESDecypt");
//                        error(msg);
//                    }
//                    if (GlobalConfig.SHOW_DEBUG_LOG)
//                    {
//                        Debug.Log(_data);
//                    }
//                    success(_data);
//                },
//                delegate (string msg)
//                {
//                    error(msg);
//                }));


//        }
//    }



//    // 获取参数
//    //guid
//    public static string GetGuid()
//    {
//        return YoukuUserManager.Instance.guid;
//    }

//    //device
//    public static string GetDevice()
//    {
//        return SystemInfo.deviceModel;
//    }

//    // platform
//    public static string GetPlatform()
//    {
//        return GlobalConfig.Platform;
//    }

//    // clientverion
//    public static string GetClientVersion()
//    {
//        return GlobalConfig.ClientVersion;
//    }

//    public static int currentTime = 0;

//    public static string getGtk()
//    {
//        //OnRequestError errorcb = null;
//        //OnRequestDone success = null;
//        //GetSystemTime(success, errorcb);
//        System.DateTime baseTime = new System.DateTime(1970, 1, 1).ToLocalTime();
//        int time = (int) (System.DateTime.Now.ToLocalTime().Subtract(baseTime).TotalMilliseconds / 1000) + Constants.diffTime;
//        System.Random random = new System.Random();

//        string gtk_origin = random.Next(100, 999).ToString() + time.ToString() + random.Next(100, 999).ToString();

//        AndroidJavaClass jc = new AndroidJavaClass("utils.com.deshelper.DesHelper");
//        string gtk_str = jc.CallStatic<string>("encode", gtk_origin);
 
//        return gtk_str;
//    }

//    public static void GetSystemTime(OnRequestDone success, OnRequestError error)
//    {
//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_SYSTEM_TIME;

//        Instance.StartHttp(WWWHelper.Instance.GET(url,
//                delegate (string msg)
//                {
//                    if (string.IsNullOrEmpty(msg))
//                    {
//                        Debug.LogError("url return is empty! url:" + url);
//                        error(msg);
//                    }
//                    SystemTime systemTime = JsonMapper.ToObject<SystemTime>(msg);
//                    Debug.Log("CURRENT: "+ systemTime.seconds);
//                    System.DateTime baseTime = new System.DateTime(1970, 1, 1).ToLocalTime();
//                    int time = (int)(System.DateTime.Now.ToLocalTime().Subtract(baseTime).TotalMilliseconds / 1000);
//                    Debug.Log(time);
//                    Constants.diffTime = systemTime.seconds - time;
//                    Debug.Log(Constants.diffTime);
//                },
//                delegate (string msg)
//                {
//                    error(msg);
//                }));
//    }

//#region 直播 added by gaoshoubo
//    /// <summary>
//    /// Live获取直播流信息
//    /// <summary>
//    public static void GetLiveStream(string zid, OnRequestDone success, OnRequestError error) {
//        string url = Constants.GetKooVRDomain() + Constants.URL_LIVE_STREAM;

//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["zid"] = zid;
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        if (GlobalConfig.SHOW_DEBUG_LOG) Debug.Log("GetLiveStream url:" + url);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    /**
//     * 获取直播状态
//     **/
//    public static void GetLiveStatus(string zid, string status, string seconds,
//        OnRequestDone success, OnRequestError error)
//    {
//        string url = Constants.GetKooVRDomain() + Constants.URL_LIVE_WATCH_REPORT;

//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["userID"] = GetAcessUserID();
//        ps["zid"] = zid;
//        ps["status"] = status;
//        ps["seconds"] = seconds;
//        ps["appStartTime"] = YoukuApp.getAppStartTime().ToString();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        if (GlobalConfig.SHOW_DEBUG_LOG) Debug.Log("GetLiveStatus url:" + url);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    /// <summary>
//    /// 根据直播ID获取直播对象
//    /// </summary>
//    /// <param name="zid"></param>
//    /// <param name="success"></param>
//    /// <param name="error"></param>
//    public static void GetLiveVideoDetail(string zid, OnRequestDone success, OnRequestError error) {
//        string url = Constants.GetKooVRDomain() + Constants.URL_LIVE_detail;

//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["zid"] = zid;
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        if (GlobalConfig.SHOW_DEBUG_LOG) Debug.Log("GetLiveVideoDetail url:" + url);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error)); 
//    }
//#endregion

//#region LIVEHOUSE
//    /// <summary>
//    /// 获取最新LiveHouse演出信息
//    /// </summary>
//    /// <param name="success"></param>
//    /// <param name="error"></param>
//    public static void GetLiveHouseNewestDetail(OnRequestDone success, OnRequestError error)
//    {
//        string url = Constants.GetKooVRDomain() + Constants.URL_LIVEHOUSE_FINDNEWEST;

//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);
//        ps["userID"] = GetAcessUserID();

//        if (GlobalConfig.SHOW_DEBUG_LOG) Debug.Log("GetLiveHouseNewestDetail url:" + url);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    /// <summary>
//    /// 获取LiveHouse状态
//    /// </summary>
//    /// <param name="lhID">LiveHouse ID</param>
//    /// <param name="status"></param>
//    /// <param name="success"></param>
//    /// <param name="error"></param>
//    public static void GetLiveHouseStatus(string lhID, string status, 
//        OnRequestDone success, OnRequestError error)
//    {
//        string url = Constants.GetKooVRDomain() + Constants.URL_LIVEHOUSE_REPORT;

//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["userID"] = GetAcessUserID();
//        ps["lhID"] = lhID;
//        ps["status"] = status;
//        ps["seconds"] = "0";
//        ps["appStartTime"] = YoukuApp.getAppStartTime().ToString();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        if (GlobalConfig.SHOW_DEBUG_LOG) Debug.Log("GetLiveHouseStatus url:" + url);
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
//#endregion
	
//    public static void LoginByPwd(string passport, string pwd, string captchaCode, string captchaKey,
//        OnRequestWithHeadersDone success, OnRequestError error)
       
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["loginType"] = Constants.LOGIN_TYPE_PASSWORD;
//        ps["passport"] = DesEncrypt(passport);
//        ps["password"] = CommonUtils.MD5Encrypt(pwd);
//        if (!string.IsNullOrEmpty(captchaKey) && !string.IsNullOrEmpty(captchaCode))
//        {
//            ps["captchaKey"] = captchaKey;
//            ps["captchaCode"] = captchaCode;
//        }
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_USER_LOGIN;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOutWithHeaders(url, ps, success, error));
//    }

//    public static void RefreshCaptcha(OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_LOGIN_REFRESH_CAPTCHA;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void GetBullets(OnRequestDone success, OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_DISCOVER_GETBULLETS;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }


//    public static void GetUserIdentity(OnRequestDone success,OnRequestError error)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["ytid"] = GetYtid(); 
            
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_GET_USER_IDENTITY;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }

//    public static void RefreshUserState(OnRequestWithHeadersDone success, OnRequestError error)
//    {
//        string stoken = GetStoken();
//        string ptoken = GetPtoken();
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        if(!string.IsNullOrEmpty(stoken))
//        ps["stoken"] = GetStoken();
//        if (!string.IsNullOrEmpty(ptoken))
//        ps["ptoken"] = GetPtoken();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["guid"] = GetGuid();
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);
//        string url = Constants.GetKooVRDomain() + Constants.URL_REFRESH_USER_STATE;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOutWithHeaders(url, ps, success, error));
//    }

//	//根据videoId拉取详细信息
//	public static void GetVideoInfoById(string videoId, OnRequestDone success, OnRequestError error)
//	{
//		Dictionary<string, string> ps = new Dictionary<string, string>();
//		ps["vid"] = videoId;
//		ps["jsoncallback"] = "false";
//		ps["platform"] = GetPlatform();
//		ps["clientverion"] = GetClientVersion();
//		ps["guid"] = GetGuid();
//		ps["timestamp"] = CommonUtils.currentUnixTime();	
//		ps["gtk"] = ComputeGtk(ps);
//		if (GlobalConfig.SHOW_NET_LOG)
//		{
//			//string s = "Constants.URL_GET_LOCKER_CONTENT | ";
//			string s = "Constants.URL_GET_HISTORY_LIST | ";
//			foreach (var key in ps.Keys)
//			{
//				s += (key + "=" + ps[key] + "&");
//			}
//			Debug.Log(s);
//		}

//		string url = Constants.GetKooVRDomain() + Constants.URL_GET_VIDEO_BY_VID;
//		Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//	}


//    public static string GetYtid()
//    {
//        string ytid = CommonUtils.GetStringPlayerPrefs(ResultCookie.mYtid, "");
//        if (GlobalConfig.SHOW_NET_LOG) Debug.Log("============GetYtid()=====" + ytid);
//        return string.IsNullOrEmpty(ytid) ? "" : ytid;
//    }

//    public static string GetUidPlatform()
//    {
//        string uid = GetGuid();
//        string platform = GetPlatform();
//        return uid + platform;

//    }

//    public static string GetPtoken()
//    {
//        string pToken = CommonUtils.GetStringPlayerPrefs(ResultCookie.mTokenp, "");
//        if (GlobalConfig.SHOW_NET_LOG) Debug.Log("============GetPtoken()=====" + pToken);
//        return string.IsNullOrEmpty(pToken) ? "" : pToken; ;
//    }

//    public static string GetStoken()
//    {
//        string stoken = CommonUtils.GetStringPlayerPrefs(ResultCookie.mTokens, "");
       
//        if (GlobalConfig.SHOW_NET_LOG) Debug.Log("============GetStoken()=====" + stoken);
//        return string.IsNullOrEmpty(stoken) ?"": stoken;
//    }

//	public static void GetCategoryContentById(string categoryId, OnRequestDone success = null, OnRequestError error = null)
//	{
//		Dictionary<string, string> ps = new Dictionary<string, string>();
//		ps["categoryId"] = categoryId;
//		ps["guid"] = GetGuid();		    
//		ps["platform"] = GlobalConfig.Platform;                
//		ps["clientverion"] = GlobalConfig.ClientVersion;
//		ps["timestamp"] = CommonUtils.currentUnixTime();        
//		ps["gtk"] = ComputeGtk(ps);

//		string url = Constants.GetKooVRDomain() + Constants.URL_GET_CATEGORY_CONTENT;
//		Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//	}

//	public static void GetMovieLibraryContentById(string categoryId, OnRequestDone success = null, OnRequestError error = null)
//	{
//		Dictionary<string, string> ps = new Dictionary<string, string>();
//		ps["showId"] = categoryId;
//		ps["guid"] = GetGuid();		    
//		ps["platform"] = GlobalConfig.Platform;                
//		ps["clientverion"] = GlobalConfig.ClientVersion;
//		ps["timestamp"] = CommonUtils.currentUnixTime();        
//		ps["gtk"] = ComputeGtk(ps);

//		string url = Constants.GetKooVRDomain() + Constants.URL_GET_MOVIE_LIBRARY_CONTENT;
//		Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//	}
//    public static void GetJsonConfig(OnRequestDone success = null, OnRequestError error = null)
//    {
//        Dictionary<string, string> ps = new Dictionary<string, string>();
//        ps["guid"] = GetGuid();
//        ps["platform"] = GlobalConfig.Platform;
//        ps["clientverion"] = GlobalConfig.ClientVersion;
//        ps["timestamp"] = CommonUtils.currentUnixTime();
//        ps["gtk"] = ComputeGtk(ps);

//        string url = Constants.GetKooVRDomain() + Constants.URL_JSONCONFIG;
//        Instance.StartHttp(WWWHelper.Instance.POSTByTimeOut(url, ps, success, error));
//    }
}
