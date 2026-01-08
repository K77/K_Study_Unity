using UnityEngine;
using System.Collections;

public static class ClassExtension {
	public static string addStr(this string str,string toAdd){
		return str+toAdd;
	}
}
