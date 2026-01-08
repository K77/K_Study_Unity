using System;
using System.Reflection;
using UnityEngine;

namespace UnityEditor.Internal
{

	public class SplitterState
	{

		public readonly object instance;

		public SplitterState(params float[] relativeSizes)
		{
			Type type = Type.GetType("UnityEditor.SplitterState,UnityEditor");
			instance = Activator.CreateInstance(type, relativeSizes);
		}

		public SplitterState(int[] realSizes, int[] minSizes, int[] maxSizes)
		{
			Type type = Type.GetType("UnityEditor.SplitterState,UnityEditor");
			instance = Activator.CreateInstance(type, realSizes, minSizes, maxSizes);
		}

		public SplitterState(float[] relativeSizes, int[] minSizes, int[] maxSizes)
		{
			Type type = Type.GetType("UnityEditor.SplitterState,UnityEditor");
			instance = Activator.CreateInstance(type, relativeSizes, minSizes, maxSizes);
		}

		public SplitterState(float[] relativeSizes, int[] minSizes, int[] maxSizes, int splitSize)
		{
			Type type = Type.GetType("UnityEditor.SplitterState,UnityEditor");
			instance = Activator.CreateInstance(type, relativeSizes, minSizes, maxSizes, splitSize);
		}

	}

	public class SplitterGUILayout
	{

		public static void BeginHorizontalSplit(SplitterState state, params GUILayoutOption[] options)
		{
			Type t = SplitterGUILayoutType;
			MethodInfo m = t.GetMethod("BeginHorizontalSplit", new Type[] { SplitterStateType, typeof(GUILayoutOption[]) });
			m.Invoke(null, new object[] { state.instance, options });
		}

		public static void BeginHorizontalSplit(SplitterState state, GUIStyle style, params GUILayoutOption[] options)
		{
			Type t = SplitterGUILayoutType;
			MethodInfo m = t.GetMethod("BeginHorizontalSplit", new Type[] { SplitterStateType, typeof(GUIStyle), typeof(GUILayoutOption[]) });
			m.Invoke(null, new object[] { state.instance, style, options });
		}

		public static void BeginVerticalSplit(SplitterState state, params GUILayoutOption[] options)
		{
			Type t = SplitterGUILayoutType;
			MethodInfo m = t.GetMethod("BeginVerticalSplit", new Type[] { SplitterStateType, typeof(GUILayoutOption[]) });
			m.Invoke(null, new object[] { state.instance, options });
		}

		public static void BeginVerticalSplit(SplitterState state, GUIStyle style, params GUILayoutOption[] options)
		{
			Type t = SplitterGUILayoutType;
			MethodInfo m = t.GetMethod("BeginVerticalSplit", new Type[] { SplitterStateType, typeof(GUIStyle), typeof(GUILayoutOption[]) });
			m.Invoke(null, new object[] { state.instance, style, options });
		}

		public static void EndHorizontalSplit()
		{
			Type t = SplitterGUILayoutType;
			MethodInfo m = t.GetMethod("EndHorizontalSplit", new Type[] { });
			m.Invoke(null, new object[] { });
		}

		public static void EndVerticalSplit()
		{
			Type t = SplitterGUILayoutType;
			MethodInfo m = t.GetMethod("EndVerticalSplit", new Type[] { });
			m.Invoke(null, new object[] { });
		}

		private static Type SplitterStateType
		{
			get
			{
				return Type.GetType("UnityEditor.SplitterState,UnityEditor");
			}
		}

		private static Type SplitterGUILayoutType
		{
			get
			{
				return Type.GetType("UnityEditor.SplitterGUILayout,UnityEditor");
			}
		}

	}

	public class InternalEditorGUIUtility
	{

		public static Texture2D LoadIcon(string name)
		{
			Type type = typeof(UnityEditor.EditorGUIUtility);
			MethodInfo m = type.GetMethod("LoadIcon",
				BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.NonPublic,
				Type.DefaultBinder, new Type[] { typeof(string) }, null);
			return m.Invoke(null, new object[] { name }) as Texture2D;
		}

	}

}