using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System;
using System.Net;
#pragma warning disable 0162
public class WWWHelper
{
    private static WWWHelper instance = null;

    public static WWWHelper Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new WWWHelper();
            }
            return instance;
        }
    }

    public IEnumerator GET(string url, OnRequestBack success, OnRequestBack error)
    {
        //Debug.Log("url:" + url);
        WWW www = new WWW(url);
        yield return www;
        //if (GlobalConfig.SIMULATE_NETWORK_FAIL)
        //{
        //    error("youku simulate net work error");
        //}
        //else
        {
            if (string.IsNullOrEmpty(www.error))
            {
                //foreach (KeyValuePair<string, string> post_arg in www.responseHeaders)
                //{
                //   if(GlobalConfig.SHOW_NET_LOG) Debug.Log("header:========GET===========" + post_arg.Key + ":" + post_arg.Value);
                //}
                //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("url:========GET===========" + www.url);
                if (success != null)
                {
                    success(www.text);
                }
            }
            else
            {
                if (error != null)
                {
                    error(www.error);
                }
            }
        }
        www.Dispose();
        www = null;
    }

    public IEnumerator GETByTimeout(string url, OnRequestBack success, OnRequestBack error, int retrytimes = 3)
    {
#if UNITY_EDITOR
        //if (GlobalConfig.SHOW_DEBUG_LOG)
        //{
        //    Debug.Log("url:" + url);
        //}
#endif
        yield return null;
        string errormsg = string.Empty;
        do
        {
            WWW www = new WWW(url);
            float timer = 0;
            bool failed = false;
            float timeOut = 5.0f;
            while (!www.isDone)
            {
                if (timer > timeOut) { failed = true; break; }
                timer += Time.deltaTime;
                yield return null;
            }

            if (string.IsNullOrEmpty(www.error) && !failed)
            {
                //foreach (KeyValuePair<string, string> post_arg in www.responseHeaders)
                //{
                //   if(GlobalConfig.SHOW_NET_LOG) Debug.Log("header:========GETByTimeout===========" + post_arg.Key + ":" + post_arg.Value);
                //}
                //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("url:========GETByTimeout===========" + www.url);
                success(www.text);
                www.Dispose();
                www = null;
                yield break;
            }
            else
            {
                errormsg = (www.error);
#if UNITY_EDITOR
                Debug.Log("retry : " + retrytimes);
#endif
            }
            www.Dispose();
            www = null;
            yield return null;
        } while (--retrytimes > 0);
        error(errormsg);
    }

    public IEnumerator POST(string url, IDictionary<string, string> post, OnRequestBack Success, OnRequestBack Error)
    {
        WWWForm form = new WWWForm();

        foreach (KeyValuePair<string, string> post_arg in post)
        {
            form.AddField(post_arg.Key, post_arg.Value);
        }
        WWW www = new WWW(url, form);

        yield return www;

        //if (GlobalConfig.SIMULATE_NETWORK_FAIL)
        //{
        //    Error("youku simulate network fail");
        //}
        //else
        {
            if (string.IsNullOrEmpty(www.error))
            {
                //foreach (KeyValuePair<string, string> post_arg in www.responseHeaders)
                //{
                //    if (GlobalConfig.SHOW_NET_LOG) Debug.Log("header:========POST===========" + post_arg.Key + ":" + post_arg.Value);
                //}
                //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("url:========POST===========" + www.url);
                Success(www.text);
            }
            else
            {
                Error(www.error);
            }
        }
        www.Dispose();
        www = null;
    }
    //List<string> workingUrl = new List<string>();
    public IEnumerator POSTByTimeOut(string url, IDictionary<string, string> post, OnRequestBack Success, OnRequestBack Error, int retrytimes = 3)
    {
        //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("POSTByTimeOut url: " + url);
		//if (workingUrl.Contains(url) && Error != null)
  //          Error("in working!!!");
  //      workingUrl.Add(url);
        yield return null;
        string errormsg = string.Empty;
        WWWForm form = new WWWForm();
        if (post != null)
        {
            foreach (KeyValuePair<string, string> post_arg in post)
            {
                form.AddField(post_arg.Key, post_arg.Value);
                //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("header:========POSTByTimeOut request===========" + post_arg.Key + ":" + post_arg.Value);
                yield return null;
            }
        }

        do
        {
            WWW www;
            if (post != null)
                www = new WWW(url, form);
            else
                www = new WWW(url);

            float timer = 0;
            bool failed = false;
            float timeOut = 8.0f;
            while (!www.isDone)
            {
                if (timer > timeOut) { failed = true; break; }
                timer += Time.deltaTime;
                yield return null;
            }
            //if (GlobalConfig.SIMULATE_NETWORK_FAIL)
            //{
            //    errormsg = "youku simulate network fail";
            //}
            //else
            {
                if (string.IsNullOrEmpty(www.error) && !failed)
                {

                    //foreach (KeyValuePair<string, string> post_arg in www.responseHeaders)
                    //{

                    //        if (GlobalConfig.SHOW_NET_LOG) Debug.Log("header:===login=====POSTByTimeOut response===========" + post_arg.Key + ":" + post_arg.Value);
                    //}
                    //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("url:========POSTByTimeOut response===========" + www.url);
                    if (Success != null)
                        Success(www.text);
                    www.Dispose();
                    www = null;
					//workingUrl.Remove(url);
                    yield break;
                }
                else
                {
                    errormsg = (www.error);
#if UNITY_EDITOR
                    Debug.Log("retry : " + retrytimes);
#endif
                }
            }
            www.Dispose();
            www = null;
            yield return null;
        } while (--retrytimes > 0);
        //workingUrl.Remove(url);
        if (Error != null)
        {
            Error(errormsg);
        }
    }

    /// <summary>
    /// 本方法用于取header数据，比如cookie
    /// </summary>
    /// <param name="url"></param>
    /// <param name="post"></param>
    /// <param name="Success"></param>
    /// <param name="Error"></param>
    /// <param name="retrytimes"></param>
    /// <returns></returns>
//    public IEnumerator POSTByTimeOutWithHeaders(string url, IDictionary<string, string> post, OnRequestWithHeadersDone Success, OnRequestError Error, int retrytimes = 3)
//    {
//        //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("POSTByTimeOut url: " + url);

//        yield return null;
//        string errormsg = string.Empty;
//        WWWForm form = new WWWForm();

//        foreach (KeyValuePair<string, string> post_arg in post)
//        {
//            form.AddField(post_arg.Key, post_arg.Value);
//            //if (GlobalConfig.SHOW_NET_LOG) Debug.Log("header:========POSTByTimeOut request===========" + post_arg.Key + ":" + post_arg.Value);
//            yield return null;
//        }
//        do
//        {
//            WWW www = new WWW(url, form);

//            float timer = 0;
//            bool failed = false;
//            float timeOut = 8.0f;
//            while (!www.isDone)
//            {
//                if (timer > timeOut) { failed = true; break; }
//                timer += Time.deltaTime;
//                yield return null;
//            }
//            //if (GlobalConfig.SIMULATE_NETWORK_FAIL)
//            //{
//            //    errormsg = "youku simulate network fail";
//            //}
//            //else
//            {
//                if (string.IsNullOrEmpty(www.error) && !failed)
//                {
//                    if (Success != null)
//                        Success(www.text, www.responseHeaders);
//                    www.Dispose();
//                    www = null;
//                    yield break;
//                }
//                else
//                {
//                    errormsg = (www.error);
//#if UNITY_EDITOR
//                    Debug.Log("retry : " + retrytimes);
//#endif
//                }
//            }
//            www.Dispose();
//            www = null;
//            yield return null;
//        } while (--retrytimes > 0);
//        if (Error != null)
//        {
//            Error(errormsg);
//        }
//    }

    public IEnumerator LoadImage(string url, Image image)
    {
        WWW www = new WWW(url);
        //Debug.Log("load image " + url);
        yield return www;
        if (string.IsNullOrEmpty(www.error))
        {
            //Texture2D texture = new Texture2D(1, 1);
            //www.LoadImageIntoTexture(texture);
            DateTime a = DateTime.Now;
            int aa = a.Millisecond + a.Second * 1000;
            Texture2D texture = www.texture;
            Debug.Log(texture.width + "|||" + texture.height);
            DateTime b = DateTime.Now;
            int bb = b.Millisecond + b.Second * 1000;
            Debug.Log("bb" + (bb - aa));
            yield return null;
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            DateTime c = DateTime.Now;
            int cc = c.Millisecond + c.Second * 1000;
            Debug.Log("cc" + (cc - bb));
            image.sprite = sprite;
        }
        yield return null;
        yield return null;
        www.Dispose();
        www = null;
    }


    public static string getUrlWithParas(string url, Dictionary<string, string> parasMap)
    {
        StringBuilder urlWithParas = new StringBuilder(isEmpty(url) ? "" : url);
        string paras = getParas(parasMap);
        if (!isEmpty(paras))
        {
            if (url != null)
            {
                if (!url.Contains("?"))
                {
                    urlWithParas.Append("?");
                }
                else
                {
                    urlWithParas.Append("&");
                }
            }
            urlWithParas.Append(paras);
        }
        return urlWithParas.ToString();
    }

    public static string getParas(Dictionary<string, string> parasMap)
    {
        if (parasMap == null || parasMap.Count == 0)
        {
            return null;
        }

        StringBuilder paras = new StringBuilder();
        foreach (KeyValuePair<string, string> kv in parasMap)
        {
            if (paras.Length > 0)
            {
                paras.Append("&");
            }
            paras.Append(kv.Key).Append("=").Append(WWW.EscapeURL(kv.Value));
        }
        return paras.ToString();
    }

    public static bool isEmpty(string str)
    {
        return (str == null || str.Length == 0);
    }
}
