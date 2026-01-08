using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mysky.Http
{
    public class _RequestExample : _IHttpRequest
    {
        public override string getUrl()
        {
            return builder.ToString();
        }
        public override Dictionary<string, string> getDic()
        {
            return null;
        }
        public _RequestExample() {
            builder = new System.Text.StringBuilder("http://ups.youku.com");
        }
    }
}

