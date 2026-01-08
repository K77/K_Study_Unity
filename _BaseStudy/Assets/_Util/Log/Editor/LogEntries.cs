using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace KKK.Common.Logs
{

	[Serializable]
	public class LogEntries
	{

		private static LogEntries s_instance;
		public static LogEntries instance
		{
			get
			{
				if (s_instance == null)
				{
					s_instance = new LogEntries();
				}
				return s_instance;
			}
		}

		private static string[] TAG_COLORS = new string[] { "ffffff",
			"ff0000", "00ff00", "0000ff", "ffff00", "00ffff", "ff00ff",
			"ff8000", "80ff00", "00ff80", "0080ff", "8000ff", "ff0080",
			"a00000", "00a000", "0000a0", "a0a000", "00a0a0", "a000a0",
			"a04000", "40a000", "00a040", "0040a0", "4000a0", "a00040"
		};

		private const string DEFAULT_TAG = "default_tag";

		public Action onChanged;

		private int mUID = int.MinValue;

		private string mPrefKey;
		private Dictionary<string, string> mTagColors = new Dictionary<string, string>();

		private string mTempFile;

		private List<LogItem> mLogs = new List<LogItem>(1024);
		private List<LogItem> mCurrentLogs = new List<LogItem>(1024);

		private bool mFilterShowTags = false;
		private Dictionary<string, byte> mFilterTags = new Dictionary<string, byte>();
		private eLogLevel mFilterLevels = eLogLevel.Log | eLogLevel.Warning | eLogLevel.Error;

		private int mNumLog = 0;
		private int mNumWarning = 0;
		private int mNumError = 0;

		private LogEntries()
		{
			byte[] bytes = Encoding.UTF8.GetBytes(Application.dataPath + "::log_tag_colors");
			MD5 md5 = new MD5CryptoServiceProvider();
			bytes = md5.ComputeHash(bytes);
			mPrefKey = BitConverter.ToString(bytes).Replace("-", "");

			mTempFile = Application.temporaryCachePath + "/cached_logs.txt";
			if (File.Exists(mTempFile))
			{
				FileStream stream = null;
				try
				{
					stream = File.OpenRead(mTempFile);
					bytes = new byte[4];
					stream.Read(bytes, 0, 4);
					mUID = BitConverter.ToInt32(bytes, 0);
					stream.Read(bytes, 0, 1);
					clearOnPlay = BitConverter.ToBoolean(bytes, 0);
					if (!clearOnPlay || !EditorApplication.isPlayingOrWillChangePlaymode)
					{
						BinaryFormatter bf = new BinaryFormatter();
						mLogs = bf.Deserialize(stream) as List<LogItem>;
					}
					stream.Close();
				}
				catch { }
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
				File.Delete(mTempFile);
			}
			ResetTagColors();
		}

		~LogEntries()
		{
			if (mLogs.Count <= 0) { return; }
			try
			{
				FileStream stream = File.OpenWrite(mTempFile);
				byte[] bytes = BitConverter.GetBytes(mUID);
				stream.Write(bytes, 0, bytes.Length);
				bytes = BitConverter.GetBytes(clearOnPlay);
				stream.Write(bytes, 0, bytes.Length);
				BinaryFormatter bf = new BinaryFormatter();
				bf.Serialize(stream, mLogs);
				stream.Flush();
				stream.Close();
			}
			catch { }
		}

		public void Add(DateTime time, int frame, UnityEngine.Object context, eLogLevel level, string tag, string content, string stack)
		{
			if (string.IsNullOrEmpty(tag)) { tag = DEFAULT_TAG; }
			string color;
			if (!mTagColors.TryGetValue(tag, out color))
			{
				color = mTagColors.Count < TAG_COLORS.Length ?
					TAG_COLORS[mTagColors.Count] : UnityEngine.Random.Range(0, 0x1000000).ToString("x6");
				mTagColors.Add(tag, color);
				string[] tagAndColors = new string[mTagColors.Count];
				int index = 0;
				foreach (KeyValuePair<string, string> kv in mTagColors)
				{
					tagAndColors[index++] = string.Concat(kv.Key, ":|:", kv.Value);
				}
				EditorPrefs.SetString(mPrefKey, string.Join("#|#", tagAndColors));
				//EditorPrefs.Save();
			}
			int instanceId = context == null ? 0 : context.GetInstanceID();
			LogItem item = new LogItem(++mUID, time, frame, instanceId, level, color, tag, content, stack);
			mLogs.Add(item);
			if (TryFilterAdd(item))
			{
				if (onChanged != null) { onChanged(); }
				if (errorPause && item.level == eLogLevel.Error) { Debug.Break(); }
			}
		}

		public void SetFilters(eLogLevel level, bool showTags, List<string> tags)
		{
			mCurrentLogs.Clear();
			mFilterTags.Clear();
			mFilterLevels = level;
			mFilterShowTags = showTags;
			mNumLog = 0;
			mNumWarning = 0;
			mNumError = 0;
			for (int i = 0, imax = tags.Count; i < imax; i++)
			{
				mFilterTags.Add(tags[i], 0);
			}
			for (int i = 0, imax = mLogs.Count; i < imax; i++)
			{
				TryFilterAdd(mLogs[i]);
			}
		}

		public bool Check(LogItem item)
		{
			if (mFilterTags.Count > 0 && (mFilterTags.ContainsKey(item.tag) ^ mFilterShowTags)) { return false; }
			if ((int)(item.level & mFilterLevels) == 0) { return false; }
			return true;
		}

		public void Clear()
		{
			mLogs.Clear();
			mCurrentLogs.Clear();
			mNumLog = 0;
			mNumWarning = 0;
			mNumError = 0;
		}

		public void ClearTagColors()
		{
			EditorPrefs.DeleteKey(mPrefKey);
			ResetTagColors();
		}

		public bool clearOnPlay { get; set; }

		public bool errorPause { get; set; }

		public int count { get { return mCurrentLogs.Count; } }

		public int logCount { get { return mNumLog; } }
		public int warningCount { get { return mNumWarning; } }
		public int errorCount { get { return mNumError; } }

		public LogItem this[int index] { get { return mCurrentLogs[index]; } }

		public string[] tags
		{
			get
			{
				List<string> ts = new List<string>(mTagColors.Keys);
				ts.Sort();
				return ts.ToArray();
			}
		}

		private void ResetTagColors()
		{
			mTagColors.Clear();
			string[] kvs = EditorPrefs.GetString(mPrefKey, "").Split(new string[] { "#|#" }, StringSplitOptions.RemoveEmptyEntries);
			string[] kvSeperator = new string[] { ":|:" };
			for (int i = 0, imax = kvs.Length; i < imax; i++)
			{
				string[] kv = kvs[i].Split(kvSeperator, StringSplitOptions.RemoveEmptyEntries);
				if (kv.Length != 2)
				{
					continue;
				}
				mTagColors.Add(kv[0], kv[1]);
			}
			if (!mTagColors.ContainsKey(DEFAULT_TAG)) { mTagColors.Add(DEFAULT_TAG, TAG_COLORS[0]); }
			if (!mTagColors.ContainsKey("Exception")) { mTagColors.Add("Exception", TAG_COLORS[1]); }
		}

		private bool TryFilterAdd(LogItem item)
		{
			if (mFilterTags.Count > 0 && (mFilterTags.ContainsKey(item.tag) ^ mFilterShowTags)) { return false; }
			switch (item.level)
			{
				case eLogLevel.Log: mNumLog++; break;
				case eLogLevel.Warning: mNumWarning++; break;
				case eLogLevel.Error: mNumError++; break;
				default: return false;
			}
			if ((int)(item.level & mFilterLevels) == 0) { return true; }
			mCurrentLogs.Add(item);
			return true;
		}

	}

	public enum eLogLevel
	{
		None = 0, Log = 1, Warning = 2, Error = 4
	}

	[Serializable]
	public struct LogItem
	{

		public int uid;
		public DateTime time;
		public int frame;
		public int instanceId;
		public eLogLevel level;
		public string tag;
		public string content;
		public string stack;

		public string brief;
		public string detail;

		public LogItem(int uid, DateTime time, int frame, int instanceId, eLogLevel level, string color, string tag, string content, string stack)
		{
			this.uid = uid;
			this.time = time;
			this.frame = frame;
			this.instanceId = instanceId;
			this.level = level;
			this.tag = tag;
			this.content = content;
			this.stack = stack;

			string contentFirst = content;
			int i1 = contentFirst.IndexOf('\n');
			if (i1 >= 0) { contentFirst = contentFirst.Substring(0, i1); }
			string stackFirst = stack;
			int i2 = stackFirst.IndexOf('\n');
			if (i2 >= 0) { stackFirst = stackFirst.Substring(0, i2); }
			brief = string.Format("{0:HH:mm:ss.fff} @{1} <color=#{2}ff>[{3}]</color> {4}\n{5}",
				time, frame, color, tag, contentFirst, stackFirst);
			detail = string.Format("{0:HH:mm:ss.fff} @{1} <color=#{2}ff>[{3}]</color>\n{4}\n\n{5}",
				time, frame, color, tag, content, stack);
		}

	}

}