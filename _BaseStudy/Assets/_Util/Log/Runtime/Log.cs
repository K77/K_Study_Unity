using System;
#if UNITY_EDITOR
using System.Reflection;
#endif

namespace UnityEngine
{
	public static class Log
	{

		public enum LogType
		{
			Log,
			Warning,
			Error,
			Exception
		}

		public static bool enable_buildin = true;

		public delegate void LogCallBack(DateTime time, int frame, LogType type, string tag, string message, string stack);
		public static event LogCallBack logCallBackEvent;

#if UNITY_EDITOR
		private static object log_entries_instance;
		private static MethodInfo log_entries_add;
		private static object[] log_entries_add_params;
		private static object log_level_log;
		private static object log_level_warning;
		private static object log_level_error;
#endif

		//Log.d
		public static void d(UnityEngine.Object context, string tag, object message)
		{
			log(context, LogType.Log, tag, message);
		}
		public static void d(UnityEngine.Object context, object message)
		{
			log(context, LogType.Log, null, message);
		}
		public static void d(string tag, object message)
		{
			log(null, LogType.Log, tag, message);
		}
		public static void d(object message)
		{
			log(null, LogType.Log, null, message);
		}
		public static void dt(UnityEngine.Object context, string tag, object message)
		{
			log(context, LogType.Log, tag, message);
		}
		public static void dt(string tag, object message)
		{
			log(null, LogType.Log, tag, message);
		}
		//Log.df
		public static void dtf(UnityEngine.Object context, string tag, string format, params object[] args)
		{
			log(context, LogType.Log, tag, string.Format(format, args));
		}
		public static void dtf(string tag, string format, params object[] args)
		{
			log(null, LogType.Log, tag, string.Format(format, args));
		}
		public static void df(UnityEngine.Object context, string format, params object[] args)
		{
			log(context, LogType.Log, null, string.Format(format, args));
		}
		public static void df(string format, params object[] args)
		{
			log(null, LogType.Log, null, string.Format(format, args));
		}

		//Log.w
		public static void w(UnityEngine.Object context, string tag, object message)
		{
			log(context, LogType.Warning, tag, message);
		}
		public static void w(UnityEngine.Object context, object message)
		{
			log(context, LogType.Warning, null, message);
		}
		public static void w(string tag, object message)
		{
			log(null, LogType.Warning, tag, message);
		}
		public static void w(object message)
		{
			log(null, LogType.Warning, null, message);
		}
		public static void wt(UnityEngine.Object context, string tag, object message)
		{
			log(context, LogType.Warning, tag, message);
		}
		public static void wt(string tag, object message)
		{
			log(null, LogType.Warning, tag, message);
		}
		//Log.wf
		public static void wtf(UnityEngine.Object context, string tag, string format, params object[] args)
		{
			log(context, LogType.Warning, tag, string.Format(format, args));
		}
		public static void wtf(string tag, string format, params object[] args)
		{
			log(null, LogType.Warning, tag, string.Format(format, args));
		}
		public static void wf(UnityEngine.Object context, string format, params object[] args)
		{
			log(context, LogType.Warning, null, string.Format(format, args));
		}
		public static void wf(string format, params object[] args)
		{
			log(null, LogType.Warning, null, string.Format(format, args));
		}

		//Log.err
		public static void err(UnityEngine.Object context, string tag, object message)
		{
			log(context, LogType.Error, tag, message);
		}
		public static void err(UnityEngine.Object context, object message)
		{
			log(context, LogType.Error, null, message);
		}
		public static void err(string tag, object message)
		{
			log(null, LogType.Error, tag, message);
		}
		public static void err(object message)
		{
			log(null, LogType.Error, null, message);
		}
		public static void errt(UnityEngine.Object context, string tag, object message)
		{
			log(context, LogType.Error, tag, message);
		}
		public static void errt(string tag, object message)
		{
			log(null, LogType.Error, tag, message);
		}
		//Log.errf
		public static void errtf(UnityEngine.Object context, string tag, string format, params object[] args)
		{
			log(context, LogType.Error, tag, string.Format(format, args));
		}
		public static void errtf(string tag, string format, params object[] args)
		{
			log(null, LogType.Error, tag, string.Format(format, args));
		}
		public static void errf(UnityEngine.Object context, string format, params object[] args)
		{
			log(context, LogType.Error, null, string.Format(format, args));
		}
		public static void errf(string format, params object[] args)
		{
			log(null, LogType.Error, null, string.Format(format, args));
		}

		//Log.e
		public static void e(UnityEngine.Object context, Exception exception)
		{
			log(context, LogType.Exception, "Exception", exception);
		}
		public static void e(Exception exception)
		{
			log(null, LogType.Exception, "Exception", exception);
		}

		private static void log(UnityEngine.Object context, LogType type, string tag, object message)
		{
			DateTime now = DateTime.Now;
			int frame = Time.frameCount;
			Exception e = message as Exception;
			string msg = null;
			string stack = null;
			if (e == null)
			{
				msg = string.Format("{0}", message);
				stack = StackTraceUtility.ExtractStackTrace();
				stack = stack.Substring(stack.IndexOf('\n', stack.IndexOf('\n') + 1) + 1);
			}
			else
			{
				msg = e.Message;
				stack = StackTraceUtility.ExtractStringFromException(e);
			}
#if UNITY_EDITOR
			if (log_entries_instance == null)
			{
				Type t = Type.GetType("KKK.Common.Logs.LogEntries,Assembly-CSharp-Editor");
				if (t != null)
				{
					PropertyInfo pInstance = t.GetProperty("instance", BindingFlags.Static | BindingFlags.Public);
					log_entries_instance = pInstance.GetValue(null, null);
					log_entries_add = t.GetMethod("Add", BindingFlags.Instance | BindingFlags.Public);
					log_entries_add_params = new object[7];
				}
				t = Type.GetType("KKK.Common.Logs.eLogLevel,Assembly-CSharp-Editor");
				if (t != null)
				{
					log_level_log = Enum.Parse(t, "Log");
					log_level_warning = Enum.Parse(t, "Warning");
					log_level_error = Enum.Parse(t, "Error");
				}
			}
			if (log_entries_add != null)
			{
				object lv = log_level_log;
				switch (type)
				{
					case LogType.Warning:
						lv = log_level_warning;
						break;
					case LogType.Error:
					case LogType.Exception:
						lv = log_level_error;
						break;
				}
				log_entries_add_params[0] = now;
				log_entries_add_params[1] = frame;
				log_entries_add_params[2] = context;
				log_entries_add_params[3] = lv;
				log_entries_add_params[4] = tag;
				log_entries_add_params[5] = msg;
				log_entries_add_params[6] = stack;
				log_entries_add.Invoke(log_entries_instance, log_entries_add_params);
			}
#else
			if (enable_buildin)
			{
				if (type == LogType.Exception)
				{
					Debug.LogException(e, context);
				}
				else
				{
					string content = string.Format("{0:HH:mm:ss.fff} @{1} [{2}] {3}",
						now, frame, tag, msg);
					switch (type)
					{
						case LogType.Log:
							Debug.Log(content, context);
							break;
						case LogType.Warning:
							Debug.LogWarning(content, context);
							break;
						case LogType.Error:
							Debug.LogError(content, context);
							break;
					}
				}
			}
#endif
			if (logCallBackEvent != null)
			{
				try
				{
					logCallBackEvent(now, frame, type, tag, msg, stack);
				}
				catch { }
			}

		}

	}
}

