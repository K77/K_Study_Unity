using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mysky.Http
{
	///getProjectStatus?imageId=logo_adidas
	public class HRequestGetStatusByImageId : _IHttpRequest
    {
        public override string getUrl()
        {
            return builder.ToString();
        }
        public override Dictionary<string, string> getDic()
        {
			Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
			keyValuePairs.Add("imageId", image);
            return keyValuePairs;
        }
		private string image;
        public HRequestGetStatusByImageId(string imageId) {
			image = imageId;
			builder = new System.Text.StringBuilder(HttpManager.UrlRoot);
			builder.Append("getProjectStatus");
		}
    }
}

