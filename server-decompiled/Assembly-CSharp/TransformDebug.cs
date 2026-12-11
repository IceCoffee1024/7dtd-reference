using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020011C2 RID: 4546
public sealed class TransformDebug : MonoBehaviour
{
	// Token: 0x17001192 RID: 4498
	// (get) Token: 0x06009105 RID: 37125 RVA: 0x0036A0D6 File Offset: 0x003682D6
	public static bool IsEnabled
	{
		get
		{
			return TransformDebug.s_gameObject;
		}
	}

	// Token: 0x06009106 RID: 37126 RVA: 0x0036A0E4 File Offset: 0x003682E4
	public static void SetEnabled(bool enabled)
	{
		if (enabled == TransformDebug.IsEnabled)
		{
			return;
		}
		if (enabled)
		{
			Log.Out("Creating TransformDebug GameObject");
			TransformDebug.s_gameObject = new GameObject("TransformDebug");
			TransformDebug.s_gameObject.AddComponent<TransformDebug>();
			global::UnityEngine.Object.DontDestroyOnLoad(TransformDebug.s_gameObject);
			return;
		}
		Log.Out("Destroying TransformDebug GameObject");
		global::UnityEngine.Object.Destroy(TransformDebug.s_gameObject);
		TransformDebug.s_gameObject = null;
	}

	// Token: 0x06009107 RID: 37127 RVA: 0x0036A148 File Offset: 0x00368348
	public static void ApplyRemoteSetting(bool enabled)
	{
		bool? flag = TransformDebug.s_remoteEnabled;
		if ((flag.GetValueOrDefault() == enabled) & (flag != null))
		{
			return;
		}
		TransformDebug.s_remoteEnabled = new bool?(enabled);
		Log.Out("[TransformDebug] Remote setting: " + (enabled ? "enabled" : "disabled"));
		TransformDebug.SetEnabled(enabled);
	}

	// Token: 0x06009108 RID: 37128 RVA: 0x0036A1A4 File Offset: 0x003683A4
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		try
		{
			if (this.m_stack.Count <= 0)
			{
				GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
				for (int i = rootGameObjects.Length - 1; i >= 0; i--)
				{
					GameObject gameObject = rootGameObjects[i];
					if (gameObject)
					{
						this.PushTransform(gameObject.transform);
					}
				}
			}
			int num = 0;
			while (num < 256 && this.m_stack.Count > 0)
			{
				this.DoOperation();
				num++;
			}
		}
		finally
		{
		}
	}

	// Token: 0x06009109 RID: 37129 RVA: 0x0036A230 File Offset: 0x00368430
	[PublicizedFrom(EAccessModifier.Private)]
	public void PushTransform(Transform t)
	{
		if (!t)
		{
			return;
		}
		this.m_stack.Push(t);
	}

	// Token: 0x0600910A RID: 37130 RVA: 0x0036A248 File Offset: 0x00368448
	[PublicizedFrom(EAccessModifier.Private)]
	public void DoOperation()
	{
		Transform transform = this.m_stack.Pop();
		if (!transform)
		{
			return;
		}
		TransformDebug.TransformState orCreateValue = this.m_states.GetOrCreateValue(transform);
		orCreateValue.Update(transform);
		string text = null;
		if (transform.localPosition != orCreateValue.Position)
		{
			text = this.DescribeTransformHierarchy(transform);
			Log.Error(string.Format("[{0}] Invalid local position {1} correcting to {2}: {3}", new object[] { "TransformDebug", transform.localPosition, orCreateValue.Position, text }));
			transform.localPosition = orCreateValue.Position;
		}
		if (transform.localRotation != orCreateValue.Rotation)
		{
			if (text == null)
			{
				text = this.DescribeTransformHierarchy(transform);
			}
			Log.Error(string.Format("[{0}] Invalid local rotation {1} correcting to {2}: {3}", new object[] { "TransformDebug", transform.localRotation, orCreateValue.Rotation, text }));
			transform.localRotation = orCreateValue.Rotation;
		}
		if (transform.localScale != orCreateValue.Scale)
		{
			if (text == null)
			{
				text = this.DescribeTransformHierarchy(transform);
			}
			Log.Error(string.Format("[{0}] Invalid local scale {1} correcting to {2}: {3}", new object[] { "TransformDebug", transform.localScale, orCreateValue.Scale, text }));
			transform.localScale = orCreateValue.Scale;
		}
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			this.PushTransform(child);
		}
	}

	// Token: 0x0600910B RID: 37131 RVA: 0x0036A3DC File Offset: 0x003685DC
	[PublicizedFrom(EAccessModifier.Private)]
	public string DescribeTransformHierarchy(Transform t)
	{
		string text;
		try
		{
			this.m_describeStack.Push(t.name);
			Transform transform = t;
			while (transform.parent)
			{
				transform = transform.parent;
				this.m_describeStack.Push(transform.name);
			}
			while (this.m_describeStack.Count > 0)
			{
				if (this.m_describeBuilder.Length > 0)
				{
					this.m_describeBuilder.Append('/');
				}
				this.m_describeBuilder.Append(this.m_describeStack.Pop());
			}
			text = this.m_describeBuilder.ToString();
		}
		finally
		{
			this.m_describeStack.Clear();
			this.m_describeBuilder.Clear();
		}
		return text;
	}

	// Token: 0x0600910C RID: 37132 RVA: 0x0036A4A0 File Offset: 0x003686A0
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool IsValid(float f)
	{
		return float.IsFinite(f);
	}

	// Token: 0x0600910D RID: 37133 RVA: 0x0036A4A8 File Offset: 0x003686A8
	public static void Test()
	{
		Scene activeScene = SceneManager.GetActiveScene();
		Stack<Transform> stack = new Stack<Transform>();
		foreach (GameObject gameObject in activeScene.GetRootGameObjects())
		{
			if (gameObject && gameObject.name.EqualsCaseInsensitive("Entities"))
			{
				foreach (object obj in gameObject.transform)
				{
					Transform transform = (Transform)obj;
					stack.Push(transform);
				}
			}
		}
		if (stack.Count == 0)
		{
			Log.Error("No entities found (try testing while in-game).");
		}
		while (stack.Count > 0)
		{
			Transform transform2 = stack.Pop();
			if (transform2)
			{
				transform2.localPosition = new Vector3(TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localPosition.x), TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localPosition.y), TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localPosition.z));
				transform2.localRotation = new Quaternion(TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localRotation.x), TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localRotation.y), TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localRotation.z), TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localRotation.w));
				transform2.localScale = new Vector3(TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localScale.x), TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localScale.y), TransformDebug.<Test>g__MaybeCorruptFloat|16_0(transform2.localScale.z));
				foreach (object obj2 in transform2)
				{
					Transform transform3 = (Transform)obj2;
					stack.Push(transform3);
				}
			}
		}
	}

	// Token: 0x0600910F RID: 37135 RVA: 0x0036A6D8 File Offset: 0x003688D8
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static float <Test>g__MaybeCorruptFloat|16_0(float originalValue)
	{
		if (global::UnityEngine.Random.value >= 0.05f)
		{
			return originalValue;
		}
		float value = global::UnityEngine.Random.value;
		float num;
		if (value >= 0.33333334f)
		{
			if (value >= 0.6666667f)
			{
				num = float.NaN;
			}
			else
			{
				num = float.PositiveInfinity;
			}
		}
		else
		{
			num = float.NegativeInfinity;
		}
		return num;
	}

	// Token: 0x04006B2A RID: 27434
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int MAX_OPERATIONS_PER_FRAME = 256;

	// Token: 0x04006B2B RID: 27435
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static GameObject s_gameObject;

	// Token: 0x04006B2C RID: 27436
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static bool? s_remoteEnabled;

	// Token: 0x04006B2D RID: 27437
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly ConditionalWeakTable<Transform, TransformDebug.TransformState> m_states = new ConditionalWeakTable<Transform, TransformDebug.TransformState>();

	// Token: 0x04006B2E RID: 27438
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly Stack<Transform> m_stack = new Stack<Transform>();

	// Token: 0x04006B2F RID: 27439
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly Stack<string> m_describeStack = new Stack<string>();

	// Token: 0x04006B30 RID: 27440
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly StringBuilder m_describeBuilder = new StringBuilder();

	// Token: 0x020011C3 RID: 4547
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class TransformState
	{
		// Token: 0x06009110 RID: 37136 RVA: 0x0036A724 File Offset: 0x00368924
		public void Update(Transform t)
		{
			Vector3 localPosition = t.localPosition;
			this.Position = new Vector3(TransformDebug.IsValid(localPosition.x) ? localPosition.x : this.Position.x, TransformDebug.IsValid(localPosition.y) ? localPosition.y : this.Position.y, TransformDebug.IsValid(localPosition.z) ? localPosition.z : this.Position.z);
			Quaternion localRotation = t.localRotation;
			this.Rotation = new Quaternion(TransformDebug.IsValid(localRotation.x) ? localRotation.x : this.Rotation.x, TransformDebug.IsValid(localRotation.y) ? localRotation.y : this.Rotation.y, TransformDebug.IsValid(localRotation.z) ? localRotation.z : this.Rotation.z, TransformDebug.IsValid(localRotation.w) ? localRotation.w : this.Rotation.w);
			if (this.Rotation == TransformDebug.TransformState.zeroQuaternion)
			{
				this.Rotation = Quaternion.identity;
			}
			Vector3 localScale = t.localScale;
			this.Scale = new Vector3(TransformDebug.IsValid(localScale.x) ? localScale.x : this.Scale.x, TransformDebug.IsValid(localScale.y) ? localScale.y : this.Scale.y, TransformDebug.IsValid(localScale.z) ? localScale.z : this.Scale.z);
		}

		// Token: 0x04006B31 RID: 27441
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly Quaternion zeroQuaternion = new Quaternion(0f, 0f, 0f, 0f);

		// Token: 0x04006B32 RID: 27442
		public Vector3 Position = Vector3.zero;

		// Token: 0x04006B33 RID: 27443
		public Quaternion Rotation = Quaternion.identity;

		// Token: 0x04006B34 RID: 27444
		public Vector3 Scale = Vector3.one;
	}
}
