using UnityEngine;
using UnityEditor;
using UnityEditor.Internal;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.IO;
using System.Text.RegularExpressions;
using System.Text;
using System.Security.Cryptography;
using System;

namespace KKK.Common.Logs
{

	public class LogConsole : EditorWindow
	{

		[MenuItem("KKK/Log/Log Console %#L")]
		static void OpenLogConsole()
		{
			LogConsole win = GetWindow<LogConsole>("LogConsole", true, System.Type.GetType("UnityEditor.ProjectBrowser,UnityEditor"));
#if UNITY_5
			System.Type tc = System.Type.GetType("UnityEditor.ConsoleWindow,UnityEditor");
			win.titleContent = new GUIContent(GetWindow(tc).titleContent);
			win.titleContent.text = "LogConsole";
#else
			win.title = "LogConsole";
#endif
			win.Show();
			win.Focus();
			win.autoRepaintOnSceneChange = true;
		}

		private static string GetPrefKey(string key)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(Application.dataPath + "::" + key);
			MD5 md5 = new MD5CryptoServiceProvider();
			bytes = md5.ComputeHash(bytes);
			return BitConverter.ToString(bytes).Replace("-", "");
		}

		private static int current_filter_index
		{
			set { EditorPrefs.SetInt(GetPrefKey("log_current_filter_index"), value); }
			get { return EditorPrefs.GetInt(GetPrefKey("log_current_filter_index"), -1); }
		}

		private static FilterDatas GetSavedFilters()
		{
			FilterDatas filters = null;
			string content = EditorPrefs.GetString(GetPrefKey("log_filters"), "");
			if (!string.IsNullOrEmpty(content))
			{
				try
				{
					XmlSerializer xs = new XmlSerializer(typeof(FilterDatas));
					StringReader sr = new StringReader(content);
					filters = xs.Deserialize(sr) as FilterDatas;
					sr.Close();
				}
				catch { }
			}
			if (filters == null)
			{
				filters = new FilterDatas();
				filters.filters = new List<FilterData>();
			}
			return filters;
		}

		private static void SaveFilters(FilterDatas filters)
		{
			if (filters == null) { return; }
			try
			{
				XmlSerializer xs = new XmlSerializer(typeof(FilterDatas));
				StringWriter sw = new StringWriter();
				xs.Serialize(sw, filters);
				EditorPrefs.SetString(GetPrefKey("log_filters"), sw.GetStringBuilder().ToString());
				sw.Close();
			}
			catch { }
		}

		static bool gui_inited = false;
		static GUIStyle style_box;
		static GUIStyle style_toolbar;
		static GUIStyle style_toolbarbutton;
		static GUIStyle style_minibutton;
		static GUIStyle style_bgeven;
		static GUIStyle style_bgodd;
		static GUIStyle style_log;
		static GUIStyle style_warning;
		static GUIStyle style_error;
		static GUIStyle style_message;

		static Texture2D icon_info_mono;
		static Texture2D icon_info_small;
		static Texture2D icon_warn_mono;
		static Texture2D icon_warn_small;
		static Texture2D icon_error_mono;
		static Texture2D icon_error_small;

		private static void InitGUI()
		{
			if (gui_inited) { return; }
			gui_inited = true;
			style_box = "CN Box";
			style_toolbar = "Toolbar";
			style_toolbarbutton = "ToolbarButton";
			style_minibutton = "minibutton";
			style_bgeven = "CN EntryBackEven";
			style_bgodd = "CN EntryBackodd";
			style_log = "CN EntryInfo";
			style_warning = "CN EntryWarn";
			style_error = "CN EntryError";
			style_message = "CN Message";

			icon_info_small = InternalEditorGUIUtility.LoadIcon("console.infoicon.sml");
			icon_warn_small = InternalEditorGUIUtility.LoadIcon("console.warnicon.sml");
			icon_error_small = InternalEditorGUIUtility.LoadIcon("console.erroricon.sml");
			icon_info_mono = InternalEditorGUIUtility.LoadIcon("console.infoicon.sml");
			icon_warn_mono = InternalEditorGUIUtility.LoadIcon("console.warnicon.inactive.sml");
			icon_error_mono = InternalEditorGUIUtility.LoadIcon("console.erroricon.inactive.sml");
		}

		private SplitterState mSplitWindow = new SplitterState(new float[] { 20f, 80f }, new int[] { 128, 128 }, null);
		private SplitterState mSplitFilter = new SplitterState(new float[] { 60f, 40f }, new int[] { 64, 64 }, null);
		private SplitterState mSplitContent = new SplitterState(new float[] { 70f, 30f }, new int[] { 64, 64 }, null);

		private Vector2 mScrollFilterList;
		private Vector2 mScrollFilterTags;
		private Vector2 mScrollLogs;
		private Vector2 mScrollDetail;

		private FilterDatas mAllFilters;
		private string[] mRecentTags;

		private int mSelectedFilterIndex = -1;
		private bool mSelectedFilterModifing = false;
		private int mModifingTagIndex = -1;

		private bool mSelectedFilterNameChanged = false;
		private bool mSelectedTagChanged = false;

		private bool mUseRecentTag = true;

		private string mLastTag = null;
		private int mLastTagIndex = -1;

		private bool mClearOnPlay = true;
		private bool mErrorPause = false;

		private bool mLevelLog = true;
		private bool mLevelWarning = true;
		private bool mLevelError = true;

		private GUIContent mContentNumLog = new GUIContent();
		private GUIContent mContentNumWarning = new GUIContent();
		private GUIContent mContentNumError = new GUIContent();

		private LogItem mSelectedLogItem = new LogItem();
		private GUIContent mCurrentLogContent = new GUIContent();
		private float mCurrentLogPosition = 0f;
		private bool mFocusInLogList = false;
		private LogItem mPrevLogItem = new LogItem();
		private LogItem mNextLogItem = new LogItem();
		private bool mRecalcPrevNext = false;

		private bool mKeepLogBottom = false;
		private float mPrevContentHeight = 0f;
		private float mPrevRegionHeight = 0f;

		void Awake()
		{
			ClearSelected();
		}

		private void ApplyCurrentFilter()
		{
			int index = mSelectedFilterIndex;
			FilterData filter = index < 0 || index >= mAllFilters.filters.Count ? null : mAllFilters.filters[index];
			eLogLevel levels = eLogLevel.None;
			if (mLevelLog) { levels |= eLogLevel.Log; }
			if (mLevelWarning) { levels |= eLogLevel.Warning; }
			if (mLevelError) { levels |= eLogLevel.Error; }
			if (filter != null)
			{
				switch (filter.filterType)
				{
					case FilterData.eFilterType.Show:
						LogEntries.instance.SetFilters(levels, true, filter.tags);
						break;
					case FilterData.eFilterType.Hide:
						LogEntries.instance.SetFilters(levels, false, filter.tags);
						break;
				}
				//Debug.LogWarning(filter.filterType + "   " + string.Join(",", filter.tags.ToArray()));
			}
			else
			{
				LogEntries.instance.SetFilters(levels, true, new List<string>());
			}
			mRecalcPrevNext = true;
			Repaint();
		}

		void OnFocus()
		{
			mAllFilters = GetSavedFilters();
			mSelectedFilterIndex = current_filter_index;
			ApplyCurrentFilter();
			LogEntries.instance.clearOnPlay = mClearOnPlay;
			LogEntries.instance.errorPause = mErrorPause;
		}

		void OnGUI()
		{
			InitGUI();
			LogEntries.instance.onChanged = OnLogsChanged;
			string jumpToCodePath = null;
			int jumpToLineNum = -1;

			int cachedSelectedFilterIndex = mSelectedFilterIndex;
			bool isDirty = false;
			SplitterGUILayout.BeginHorizontalSplit(mSplitWindow);
			SplitterGUILayout.BeginVerticalSplit(mSplitFilter);
			GUILayout.BeginVertical();
			if (DrawFilterList()) { isDirty = true; }
			GUILayout.EndVertical();
			GUILayout.BeginVertical();
			bool filterDataChanged = false;
			if (DrawSelectedFilter())
			{
				isDirty = true;
				filterDataChanged = true;
			}
			GUILayout.EndVertical();
			SplitterGUILayout.EndVerticalSplit();

			SplitterGUILayout.BeginVerticalSplit(mSplitContent);
			GUILayout.BeginVertical(style_box);
			if (DrawLogs()) { filterDataChanged = true; }
			GUILayout.EndVertical();
			mScrollDetail = GUILayout.BeginScrollView(mScrollDetail, style_box);
			string logContent = mCurrentLogContent.text;
			Rect rect = GUILayoutUtility.GetRect(mCurrentLogContent, style_message);
			Event e = Event.current;
			if (e.type == EventType.MouseDown 
			    && (e.control || e.command )
			    && !string.IsNullOrEmpty(logContent))
			{
				StringReader sr = new StringReader(logContent);
				GUIContent testContent = null;
				string selectedLine = null;
				while (true)
				{
					string line = sr.ReadLine();
					if (line == null) { break; }
					if (testContent == null)
					{
						testContent = new GUIContent();
						testContent.text = line;
					}
					else
					{
						testContent.text = testContent.text + "\n" + line;
					}
					float testHeight = style_message.CalcHeight(testContent, rect.width);
					if (testHeight > e.mousePosition.y)
					{
						selectedLine = line;
						break;
					}
				}
				sr.Close();
				if (string.IsNullOrEmpty(selectedLine) || !GetCodePathAndLine(selectedLine, out jumpToCodePath, out jumpToLineNum))
				{
					jumpToCodePath = null;
				}
				e.Use();
			}
			EditorGUI.SelectableLabel(rect, logContent, style_message);
			GUILayout.EndScrollView();
			SplitterGUILayout.EndVerticalSplit();
			SplitterGUILayout.EndHorizontalSplit();

			if (!string.IsNullOrEmpty(jumpToCodePath))
			{
				TextAsset code = AssetDatabase.LoadAssetAtPath(jumpToCodePath, typeof(TextAsset)) as TextAsset;
				if (code != null) { AssetDatabase.OpenAsset(code, jumpToLineNum); }
			}

			if (isDirty) { SaveFilters(mAllFilters); }
			if (cachedSelectedFilterIndex != mSelectedFilterIndex)
			{
				current_filter_index = mSelectedFilterIndex;
				ApplyCurrentFilter();
			}
			if (filterDataChanged)
			{
				ApplyCurrentFilter();
			}
		}

		private bool DrawFilterList()
		{
			bool isDirty = false;
			EditorGUILayout.BeginHorizontal(style_toolbar);
			GUILayout.Label("Filters", style_toolbarbutton);
			if (GUILayout.Button("+", style_toolbarbutton, GUILayout.Width(24f)))
			{
				FilterData filter = new FilterData();
				filter.name = "New Filter";
				filter.tags = new List<string>();
				mAllFilters.filters.Add(filter);
				mSelectedFilterIndex = mAllFilters.filters.Count - 1;
				mSelectedFilterModifing = true;
				mSelectedFilterNameChanged = true;
				mScrollFilterList = new Vector2(0f, 20f * mAllFilters.filters.Count);
				isDirty = true;
			}
			EditorGUI.BeginDisabledGroup(mSelectedFilterIndex < 0);
			if (GUILayout.Button("-", style_toolbarbutton, GUILayout.Width(24f), GUILayout.Height(18f)))
			{
				mAllFilters.filters.RemoveAt(mSelectedFilterIndex);
				mSelectedFilterIndex = -1;
				mSelectedFilterModifing = false;
				mSelectedFilterNameChanged = false;
				isDirty = true;
			}
			EditorGUI.EndDisabledGroup();
			EditorGUILayout.EndHorizontal();
			mScrollFilterList = EditorGUILayout.BeginScrollView(mScrollFilterList, false, false);
			for (int i = 0, imax = mAllFilters.filters.Count; i < imax; i++)
			{
				FilterData filter = mAllFilters.filters[i];
				if (mSelectedFilterIndex == i)
				{
					Color cachedBgColor = GUI.backgroundColor;
					GUI.backgroundColor = Color.gray;
					if (mSelectedFilterModifing)
					{
						string fName = GUILayout.TextField(filter.name);
						if (fName != filter.name)
						{
							filter.name = fName;
							mSelectedFilterNameChanged = true;
							isDirty = true;
						}
						if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.None)
						{
							mSelectedFilterModifing = false;
						}
					}
					else
					{
						if (GUILayout.Button(filter.name, (GUIStyle)"TextField"))
						{
							mSelectedFilterModifing = true;
						}
					}
					GUI.backgroundColor = cachedBgColor;
				}
				else if (GUILayout.Button(filter.name, (GUIStyle)"ControlLabel"))
				{
					mSelectedFilterIndex = i;
					mSelectedFilterModifing = false;
					mModifingTagIndex = -1;
				}
			}
			EditorGUILayout.EndScrollView();
			if (Event.current.isMouse)
			{
				mSelectedFilterModifing = false;
			}
			if (mSelectedFilterNameChanged && !mSelectedFilterModifing)
			{
				FilterData selected = mAllFilters.filters[mSelectedFilterIndex];
				mAllFilters.filters.Sort((FilterData d1, FilterData d2) =>
				{
					return string.Compare(d1.name, d2.name);
				});
				mSelectedFilterIndex = mAllFilters.filters.IndexOf(selected);
				mSelectedFilterNameChanged = false;
			}
			return isDirty;
		}

		private bool DrawSelectedFilter()
		{
			FilterData filter = mSelectedFilterIndex < 0 ? null : mAllFilters.filters[mSelectedFilterIndex];
			string name = filter == null ? "No Selected Filter" : filter.name;
			GUILayout.Label(name, style_toolbarbutton);
			if (filter == null) { return false; }
			bool isDirty = false;
			GUILayout.Label("Log filter type");
			bool flag = filter.filterType == FilterData.eFilterType.Hide;
			EditorGUILayout.BeginHorizontal();
			GUILayout.Space(16f);
			if (GUILayout.Toggle(!flag, "Show", GUILayout.Width(64f)) == flag && flag)
			{
				filter.filterType = FilterData.eFilterType.Show;
				isDirty = true;
			}
			if (GUILayout.Toggle(flag, "Hide", GUILayout.Width(64f)) != flag && !flag)
			{
				filter.filterType = FilterData.eFilterType.Hide;
				isDirty = true;
			}
			EditorGUILayout.EndHorizontal();
			GUILayout.Space(4f);
			EditorGUILayout.BeginHorizontal();
			GUILayout.Label("Tags");
			Color cachedBgColor = GUI.backgroundColor;
			GUI.backgroundColor = Color.green;
			if (GUILayout.Button("Add New Tag", style_minibutton, GUILayout.Width(80f)))
			{
				filter.tags.Add("NewTag");
				mModifingTagIndex = filter.tags.Count - 1;
				mSelectedTagChanged = true;
				mScrollFilterTags = new Vector2(0f, 20f * filter.tags.Count);
			}
			GUI.backgroundColor = cachedBgColor;
			EditorGUILayout.EndHorizontal();
			cachedBgColor = GUI.backgroundColor;
			GUI.backgroundColor = new Color(0.72f, 0.72f, 0.72f);
			EditorGUILayout.BeginVertical((GUIStyle)"AS TextArea");
			GUI.backgroundColor = cachedBgColor;
			mScrollFilterTags = EditorGUILayout.BeginScrollView(mScrollFilterTags, false, false);
			int removeAt = -1;
			for (int i = 0, imax = filter.tags.Count; i < imax; i++)
			{
				string tag = filter.tags[i];
				if (i == mModifingTagIndex)
				{
					EditorGUILayout.BeginHorizontal();
					if (mUseRecentTag)
					{
						if (mLastTag != tag)
						{
							mLastTag = tag;
							mLastTagIndex = -1;
							for (int j = 0, jmax = mRecentTags.Length; j < jmax; j++)
							{
								if (mRecentTags[j] != tag) { continue; }
								mLastTagIndex = j;
								break;
							}
						}
						int idx = EditorGUILayout.Popup(mLastTagIndex, mRecentTags);
						if (idx != mLastTagIndex)
						{
							mLastTagIndex = idx;
							filter.tags[i] = mRecentTags[idx];
							mSelectedTagChanged = true;
							isDirty = true;
						}
						if (GUILayout.Button("Manually", style_minibutton, GUILayout.Width(56f)))
						{
							mUseRecentTag = false;
						}
					}
					else
					{
						string tag1 = GUILayout.TextField(tag);
						if (tag1 != tag)
						{
							filter.tags[i] = tag1;
							mSelectedTagChanged = true;
							isDirty = true;
						}
						if (GUILayout.Button("Recent", style_minibutton, GUILayout.Width(56f)))
						{
							mUseRecentTag = true;
						}
					}
					if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.None)
					{
						mModifingTagIndex = -1;
					}
					cachedBgColor = GUI.backgroundColor;
					GUI.backgroundColor = Color.red;
					if (GUILayout.Button("Delete", style_minibutton, GUILayout.Width(48f)))
					{
						removeAt = i;
						mModifingTagIndex = -1;
					}
					GUI.backgroundColor = cachedBgColor;
					EditorGUILayout.EndHorizontal();
				}
				else if (GUILayout.Button(tag, (GUIStyle)"ControlLabel"))
				{
					mModifingTagIndex = i;
					mRecentTags = LogEntries.instance.tags;
				}
			}
			if (removeAt >= 0)
			{
				filter.tags.RemoveAt(removeAt);
				isDirty = true;
			}
			EditorGUILayout.EndScrollView();
			EditorGUILayout.EndVertical();
			if (Event.current.isMouse)
			{
				mModifingTagIndex = -1;
			}
			if (mSelectedTagChanged && mModifingTagIndex < 0)
			{
				filter.tags.Sort();
				mSelectedTagChanged = false;
			}
			return isDirty;
		}

		private bool DrawLogs()
		{
			LogEntries logEntries = LogEntries.instance;
			if (mSelectedLogItem.level != eLogLevel.None)
			{
				if (!logEntries.Check(mSelectedLogItem))
				{
					ClearSelected();
					mCurrentLogContent.text = string.Empty;
					GUIUtility.keyboardControl = 0;
				}
			}
			int controlID = GUIUtility.GetControlID(FocusType.Passive);
			bool filterChanged = false;
			GUILayout.BeginHorizontal(style_toolbar);
			if (GUILayout.Button("Clear", style_toolbarbutton))
			{
				logEntries.Clear();
				ClearSelected();
				mCurrentLogContent.text = string.Empty;
				GUIUtility.keyboardControl = 0;
			}
			if (GUILayout.Button("Clear Tag Colors", style_toolbarbutton))
			{
				logEntries.ClearTagColors();
			}
			EditorGUILayout.Space();
			bool clearOnPlay = GUILayout.Toggle(mClearOnPlay, "Clear on Play", style_toolbarbutton);
			if (clearOnPlay != mClearOnPlay)
			{
				logEntries.clearOnPlay = clearOnPlay;
				mClearOnPlay = clearOnPlay;
			}
			bool errorPause = GUILayout.Toggle(mErrorPause, "Error Pause", style_toolbarbutton);
			if (errorPause != mErrorPause)
			{
				logEntries.errorPause = errorPause;
				mErrorPause = errorPause;
			}
			EditorGUILayout.Space();
			GUILayout.FlexibleSpace();
			int numD = logEntries.logCount;
			int numW = logEntries.warningCount;
			int numE = logEntries.errorCount;
			mContentNumLog.image = numD <= 0 ? icon_info_mono : icon_info_small;
			mContentNumLog.text = numD > 999 ? "999+" : numD.ToString();
			mContentNumWarning.image = numW <= 0 ? icon_warn_mono : icon_warn_small;
			mContentNumWarning.text = numW > 999 ? "999+" : numW.ToString();
			mContentNumError.image = numE <= 0 ? icon_error_mono : icon_error_small;
			mContentNumError.text = numE > 999 ? "999+" : numE.ToString();
			EditorGUI.BeginChangeCheck();
			mLevelLog = GUILayout.Toggle(mLevelLog, mContentNumLog, style_toolbarbutton);
			mLevelWarning = GUILayout.Toggle(mLevelWarning, mContentNumWarning, style_toolbarbutton);
			mLevelError = GUILayout.Toggle(mLevelError, mContentNumError, style_toolbarbutton);
			if (EditorGUI.EndChangeCheck())
			{
				filterChanged = true;
			}
			GUILayout.EndHorizontal();

			Event current = Event.current;
			bool repaint = current.type == EventType.Repaint;
			if (current.type == EventType.MouseDown)
			{
				mFocusInLogList = false;
			}
			float contentHeight = 32f * logEntries.count;
			if (mKeepLogBottom && contentHeight > mPrevContentHeight) { mScrollLogs.y = Mathf.Max(contentHeight - mPrevRegionHeight, 0f); }
			mScrollLogs = GUILayout.BeginScrollView(mScrollLogs);
			LogItem prevLog = new LogItem();
			prevLog.uid = int.MinValue;
			if (mRecalcPrevNext) { mPrevLogItem.uid = int.MinValue; }
			bool nextLog = false;
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(32f));
			rect.x += 1f;
			rect.width -= 1f;
			int from = Mathf.FloorToInt(mScrollLogs.y / 32f) - 1;
			int to = Mathf.CeilToInt((mScrollLogs.y + position.height) / 32f);
			if (from < 0) { from = 0; }
			if (to > logEntries.count) { to = logEntries.count; }
			rect.y += from * 32f;
			GUIContent content = new GUIContent();
			for (int i = from; i < to; i++)
			{
				//Debug.LogWarning(logEntries.count + "  " + i);
				LogItem logItem = logEntries[i];
				if (nextLog)
				{
					mNextLogItem = logItem;
					nextLog = false;
				}
				bool on = logItem.uid == mSelectedLogItem.uid;
				if (on)
				{
					mCurrentLogPosition = rect.y;
					if (mRecalcPrevNext)
					{
						mPrevLogItem = prevLog;
						nextLog = true;
						mRecalcPrevNext = false;
					}
				}
				if (repaint)
				{
					(((i & 1) == 0 ? style_bgodd : style_bgeven)).Draw(rect, false, false, on, false);
					content.text = logItem.brief;
					GUIStyle contentStyle = style_log;
					switch (logItem.level)
					{
						case eLogLevel.Warning: contentStyle = style_warning; break;
						case eLogLevel.Error: contentStyle = style_error; break;
					}
					contentStyle.Draw(rect, content, controlID, on);
				}
				else if (current.type == EventType.MouseDown && current.button == 0 && rect.Contains(current.mousePosition))
				{
					if (!on)
					{
						mSelectedLogItem = logItem;
						mCurrentLogContent.text = logItem.detail;
						GUIUtility.keyboardControl = 0;
						if (logItem.instanceId != 0) { EditorGUIUtility.PingObject(logItem.instanceId); }
						mPrevLogItem = prevLog;
						nextLog = true;
					}
					if (current.clickCount == 2)
					{
						string codePath;
						int lineNum;
						if (GetCodePathAndLine(logItem.stack, out codePath, out lineNum))
						{
							TextAsset code = AssetDatabase.LoadAssetAtPath(codePath, typeof(TextAsset)) as TextAsset;
							if (code != null) { AssetDatabase.OpenAsset(code, lineNum); }
						}
					}
					mFocusInLogList = true;
					current.Use();
				}
				prevLog = logItem;
				rect.y += 32f;
			}
			if (nextLog) { mNextLogItem.uid = int.MinValue; }
			GUILayout.Space(Mathf.Max(32f * (logEntries.count - 1), 0f));
			if (current.type == EventType.KeyDown)
			{
				if (mFocusInLogList)
				{
					LogItem newItem = new LogItem();
					newItem.uid = int.MinValue;
					float pos = 0f;
					switch (current.keyCode)
					{
						case KeyCode.UpArrow:
							newItem = mPrevLogItem;
							pos = mCurrentLogPosition - 32f;
							break;
						case KeyCode.DownArrow:
							newItem = mNextLogItem;
							pos = mCurrentLogPosition + 32f;
							break;
					}
					if (newItem.uid != int.MinValue)
					{
						current.Use();
						mSelectedLogItem = newItem;
						mCurrentLogContent.text = newItem.detail;
						GUIUtility.keyboardControl = 0;
						if (newItem.instanceId != 0) { EditorGUIUtility.PingObject(newItem.instanceId); }
						mRecalcPrevNext = true;
						if (pos < mScrollLogs.y) { mScrollLogs.y = pos; }
						if (pos + 32f > mScrollLogs.y + mPrevRegionHeight) { mScrollLogs.y = pos + 32f - mPrevRegionHeight; }
						mKeepLogBottom = false;
					}
				}
			}
			else if (current.type == EventType.MouseDown)
			{
				mFocusInLogList = true;
			}
			GUILayout.EndScrollView();
			if (repaint)
			{
				mPrevRegionHeight = GUILayoutUtility.GetLastRect().height;
				if (contentHeight > mPrevRegionHeight + 32f)
				{
					mKeepLogBottom = contentHeight - mScrollLogs.y - mPrevRegionHeight < 2f;
				}
			}
			mPrevContentHeight = contentHeight;
			return filterChanged;
		}

		private bool GetCodePathAndLine(string trace, out string codePath, out int lineNum)
		{
			codePath = null;
			lineNum = -1;
			Match match = Regex.Match(trace, @"\(at (.*):(\d+)\)");
			if (match == null || !match.Success) { return false; }
			GroupCollection groups = match.Groups;
			if (groups == null || groups.Count != 3) { return false; }
			codePath = groups[1].Value;
			if (string.IsNullOrEmpty(codePath)) { return false; }
			string codeLine = groups[2].Value;
			if (string.IsNullOrEmpty(codeLine)) { return false; }
			if (!int.TryParse(codeLine, out lineNum)) { return false; }
			return true;
		}

		private void OnLogsChanged()
		{
			mRecalcPrevNext = mPrevLogItem.uid != int.MinValue && mNextLogItem.uid == int.MinValue;
			Repaint();
		}

		private void ClearSelected()
		{
			mSelectedLogItem.uid = int.MinValue;
			mPrevLogItem.uid = int.MinValue;
			mNextLogItem.uid = int.MinValue;
		}

		[XmlType(@"FilterDatas")]
		public class FilterDatas
		{
			public List<FilterData> filters;
		}

		[XmlType(@"FilterData")]
		public class FilterData
		{
			[XmlType("eFilterType")]
			public enum eFilterType
			{
				[XmlEnum("Show")]
				Show,
				[XmlEnum("Hide")]
				Hide
			}
			[XmlAttribute("name")]
			public string name;
			[XmlAttribute("filterType")]
			public eFilterType filterType = eFilterType.Show;
			[XmlElement("tags")]
			public List<string> tags;
		}

	}

}