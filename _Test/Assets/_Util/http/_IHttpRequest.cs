using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
namespace Mysky.Http {
    public abstract class _IHttpRequest
    {
        protected StringBuilder builder;
        protected Dictionary<string, string> paraDic = new Dictionary<string, string>();
        public virtual string getUrl() {
            //addParam("gtk", HttpAPIManager.ComputeGtk(paraDic));//防止在外面赋值了该字段
            builder.Append("?");
            foreach (string key in paraDic.Keys)
            {
                addString(key, paraDic[key]);
            }
            string url = builder.ToString();
            //LogPro.d("httpReq", url);
            return url;
        }

        public virtual Dictionary<string, string> getDic()
        {
            //return null;
            return paraDic;
        }

        /////////////////////////////////////////////////////////////////////
        //static protected string TimeStamp() {
        //    return ((UInt32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).Ticks).ToString();
        //}
        protected void addParam(String name, String value)
        {
            if (paraDic.ContainsKey(name)) {
                paraDic.Remove(name);
            }
            if (string.IsNullOrEmpty(value))
                return;
            paraDic.Add(name, value);
        }
        private void addString(String name, String value) {
            if (builder == null)
                builder = new StringBuilder();
            if (!String.IsNullOrEmpty(name))
            {
                builder.Append(name);
                builder.Append("=");
                if (!String.IsNullOrEmpty(value))
                {
                    builder.Append(value);
                }
                builder.Append("&");
            }
        }
    }
    //public interface _IHttpRequest {
    //    string getUrl();
    //    Dictionary<string, string> getDic();
    //}
}
