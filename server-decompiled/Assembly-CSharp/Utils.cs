using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Platform;
using Unity.Collections;
using UnityEngine;

// Token: 0x02001524 RID: 5412
public static class Utils
{
	// Token: 0x17001406 RID: 5126
	// (get) Token: 0x0600A934 RID: 43316 RVA: 0x003F0F08 File Offset: 0x003EF108
	public static CultureInfo StandardCulture
	{
		get
		{
			return Utils.ci;
		}
	}

	// Token: 0x0600A935 RID: 43317 RVA: 0x003F0F10 File Offset: 0x003EF110
	public static void InitStatic()
	{
		Utils.ci = (CultureInfo)CultureInfo.CurrentCulture.Clone();
		Utils.ci = (CultureInfo)CultureInfo.InvariantCulture.Clone();
		Utils.ci.NumberFormat.CurrencyDecimalSeparator = ".";
		Utils.ci.NumberFormat.NumberDecimalSeparator = ".";
		Utils.ci.NumberFormat.NumberGroupSeparator = ",";
		Utils.ci.DateTimeFormat.ShortDatePattern = "yyyy-MM-dd";
		Utils.ci.DateTimeFormat.LongDatePattern = "yyyy-MM-dd";
		Utils.ci.DateTimeFormat.ShortTimePattern = "HH:mm:ss";
		Utils.ci.DateTimeFormat.LongTimePattern = "HH:mm:ss";
		if (!GlobalCultureInfo.SetDefaultCulture(Utils.ci))
		{
			Log.Warning("Setting global culture failed!");
		}
		DynamicMethod dynamicMethod = new DynamicMethod("Memset", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Static, CallingConventions.Standard, null, new Type[]
		{
			typeof(IntPtr),
			typeof(byte),
			typeof(int)
		}, typeof(Utils), true);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		ilgenerator.Emit(OpCodes.Ldarg_0);
		ilgenerator.Emit(OpCodes.Ldarg_1);
		ilgenerator.Emit(OpCodes.Ldarg_2);
		ilgenerator.Emit(OpCodes.Initblk);
		ilgenerator.Emit(OpCodes.Ret);
		Utils.MemsetDelegate = (Action<IntPtr, byte, int>)dynamicMethod.CreateDelegate(typeof(Action<IntPtr, byte, int>));
	}

	// Token: 0x0600A936 RID: 43318 RVA: 0x003F1084 File Offset: 0x003EF284
	public static string GetChildPath(this Transform t, Transform child)
	{
		string text = child.name;
		Transform transform = child.parent;
		while (transform != null && transform != t)
		{
			text = transform.name + "/" + text;
			transform = transform.parent;
		}
		if (transform == null)
		{
			throw new Exception(t.name + " does not have a child " + child.name);
		}
		return text;
	}

	// Token: 0x0600A937 RID: 43319 RVA: 0x003F10F4 File Offset: 0x003EF2F4
	public static void SetTagsRecursively(Transform t, string tag)
	{
		t.gameObject.tag = tag;
		for (int i = t.childCount - 1; i >= 0; i--)
		{
			Utils.SetTagsRecursively(t.GetChild(i), tag);
		}
	}

	// Token: 0x0600A938 RID: 43320 RVA: 0x003F1130 File Offset: 0x003EF330
	public static void SetTagsIfNoneRecursively(Transform t, string tag)
	{
		if (t.gameObject.CompareTag("Untagged"))
		{
			t.gameObject.tag = tag;
		}
		for (int i = t.childCount - 1; i >= 0; i--)
		{
			Utils.SetTagsIfNoneRecursively(t.GetChild(i), tag);
		}
	}

	// Token: 0x0600A939 RID: 43321 RVA: 0x003F117C File Offset: 0x003EF37C
	public static void SetTagsIfMatchRecursively(Transform t, string matchTag, string tag)
	{
		if (t.gameObject.CompareTag(matchTag))
		{
			t.gameObject.tag = tag;
		}
		for (int i = t.childCount - 1; i >= 0; i--)
		{
			Utils.SetTagsIfMatchRecursively(t.GetChild(i), matchTag, tag);
		}
	}

	// Token: 0x0600A93A RID: 43322 RVA: 0x003F11C4 File Offset: 0x003EF3C4
	public static void DestroyWithTagRecursively(Transform t, string tag)
	{
		for (int i = t.childCount - 1; i >= 0; i--)
		{
			Utils.DestroyWithTagRecursively(t.GetChild(i), tag);
		}
		if (t.gameObject.CompareTag(tag))
		{
			global::UnityEngine.Object.Destroy(t.gameObject);
		}
	}

	// Token: 0x0600A93B RID: 43323 RVA: 0x003F120C File Offset: 0x003EF40C
	public static void SetLayerRecursively(GameObject go, int newLayer)
	{
		go.GetComponentsInChildren<Transform>(true, Utils.setLayerRecursivelyList);
		List<Transform> list = Utils.setLayerRecursivelyList;
		if (newLayer == 2)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				list[i].gameObject.layer = newLayer;
			}
		}
		else
		{
			for (int j = list.Count - 1; j >= 0; j--)
			{
				Transform transform = list[j];
				if (transform.CompareTag("LargeEntityBlocker"))
				{
					transform.gameObject.layer = 19;
				}
				else
				{
					transform.gameObject.layer = newLayer;
				}
			}
		}
		Utils.setLayerRecursivelyList.Clear();
	}

	// Token: 0x0600A93C RID: 43324 RVA: 0x003F12A4 File Offset: 0x003EF4A4
	public static void SetLayerRecursively(GameObject go, int newLayer, string[] excludeTags)
	{
		go.GetComponentsInChildren<Transform>(true, Utils.setLayerRecursivelyList);
		List<Transform> list = Utils.setLayerRecursivelyList;
		if (newLayer == 2)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				Utils.SetLayerWithExclusionList(list[i].gameObject, newLayer, excludeTags);
			}
		}
		else
		{
			for (int j = list.Count - 1; j >= 0; j--)
			{
				Transform transform = list[j];
				if (transform.CompareTag("LargeEntityBlocker"))
				{
					Utils.SetLayerWithExclusionList(transform.gameObject, 19, excludeTags);
				}
				else
				{
					Utils.SetLayerWithExclusionList(transform.gameObject, newLayer, excludeTags);
				}
			}
		}
		Utils.setLayerRecursivelyList.Clear();
	}

	// Token: 0x0600A93D RID: 43325 RVA: 0x003F1340 File Offset: 0x003EF540
	public static void SetLayerWithExclusionList(GameObject go, int layer, string[] excludeTags)
	{
		if (excludeTags != null)
		{
			foreach (string text in excludeTags)
			{
				if (go.CompareTag(text))
				{
					return;
				}
			}
		}
		go.layer = layer;
	}

	// Token: 0x0600A93E RID: 43326 RVA: 0x003F1378 File Offset: 0x003EF578
	public static void SetColliderLayerRecursively(GameObject go, int newLayer)
	{
		go.GetComponentsInChildren<Collider>(true, Utils.setColliderLayerRecursivelyList);
		for (int i = Utils.setColliderLayerRecursivelyList.Count - 1; i >= 0; i--)
		{
			Utils.setColliderLayerRecursivelyList[i].gameObject.layer = newLayer;
		}
	}

	// Token: 0x0600A93F RID: 43327 RVA: 0x003F13C0 File Offset: 0x003EF5C0
	public static void MoveTaggedToLayer(GameObject go, string tag, int newLayer)
	{
		go.GetComponentsInChildren<Transform>(true, Utils.setLayerRecursivelyList);
		List<Transform> list = Utils.setLayerRecursivelyList;
		for (int i = list.Count - 1; i >= 0; i--)
		{
			Transform transform = list[i];
			if (transform.CompareTag(tag))
			{
				transform.gameObject.layer = newLayer;
			}
		}
		Utils.setLayerRecursivelyList.Clear();
	}

	// Token: 0x0600A940 RID: 43328 RVA: 0x003F141C File Offset: 0x003EF61C
	public static void DrawBlockBounds(BoundsInt _bounds, Color _color, float _duration)
	{
		Bounds bounds = default(Bounds);
		bounds.SetMinMax(World.blockToTransformPos(_bounds.min), World.blockToTransformPos(_bounds.max) + new Vector3(0f, 1f, 0f));
		bounds.Expand(new Vector3(0.5f, 0f, 0.5f));
		Utils.DrawBounds(bounds, _color, _duration);
	}

	// Token: 0x0600A941 RID: 43329 RVA: 0x003F1498 File Offset: 0x003EF698
	public static void DrawBounds(Bounds _bounds, Color _color, float _duration)
	{
		Vector3 center = _bounds.center;
		Vector3 extents = _bounds.extents;
		Vector3 vector = new Vector3(center.x - extents.x, center.y + extents.y, center.z - extents.z);
		Vector3 vector2 = new Vector3(center.x + extents.x, center.y + extents.y, center.z - extents.z);
		Vector3 vector3 = new Vector3(center.x - extents.x, center.y - extents.y, center.z - extents.z);
		Vector3 vector4 = new Vector3(center.x + extents.x, center.y - extents.y, center.z - extents.z);
		Vector3 vector5 = new Vector3(center.x - extents.x, center.y + extents.y, center.z + extents.z);
		Vector3 vector6 = new Vector3(center.x + extents.x, center.y + extents.y, center.z + extents.z);
		Vector3 vector7 = new Vector3(center.x - extents.x, center.y - extents.y, center.z + extents.z);
		Vector3 vector8 = new Vector3(center.x + extents.x, center.y - extents.y, center.z + extents.z);
		global::UnityEngine.Debug.DrawLine(vector, vector2, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector2, vector4, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector4, vector3, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector3, vector, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector5, vector6, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector6, vector8, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector8, vector7, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector7, vector5, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector, vector5, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector2, vector6, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector4, vector8, _color, _duration);
		global::UnityEngine.Debug.DrawLine(vector3, vector7, _color, _duration);
	}

	// Token: 0x0600A942 RID: 43330 RVA: 0x003F16A4 File Offset: 0x003EF8A4
	public static void DrawAxisLines(Vector3 centerPos, float radius, Color color, float duration)
	{
		Vector3 vector = centerPos;
		Vector3 vector2 = centerPos;
		vector.x -= radius;
		vector2.x += radius;
		global::UnityEngine.Debug.DrawLine(vector, vector2, color, duration);
		vector.x = centerPos.x;
		vector2.x = centerPos.x;
		vector.z -= radius;
		vector2.z += radius;
		global::UnityEngine.Debug.DrawLine(vector, vector2, color, duration);
		vector.z = centerPos.z;
		vector2.z = centerPos.z;
		vector.y -= radius;
		vector2.y += radius;
		global::UnityEngine.Debug.DrawLine(vector, vector2, color, duration);
	}

	// Token: 0x0600A943 RID: 43331 RVA: 0x003F174C File Offset: 0x003EF94C
	public static void DrawBoxLines(Vector3 minPos, Vector3 maxPos, Color color, float duration)
	{
		Utils.DrawBoxLinesHorizontal(minPos, maxPos, color, duration);
		Utils.DrawBoxLinesVerticle(minPos, maxPos, color, duration);
	}

	// Token: 0x0600A944 RID: 43332 RVA: 0x003F1760 File Offset: 0x003EF960
	public static void DrawBoxLinesHorizontal(Vector3 minPos, Vector3 maxPos, Color color, float duration)
	{
		Vector3 vector = new Vector3(maxPos.x, minPos.y, maxPos.z);
		Vector3 vector2 = new Vector3(minPos.x, maxPos.y, minPos.z);
		Utils.DrawRectLinesHorzontal(minPos, vector, color, duration);
		Utils.DrawRectLinesHorzontal(vector2, maxPos, color, duration);
	}

	// Token: 0x0600A945 RID: 43333 RVA: 0x003F17B0 File Offset: 0x003EF9B0
	public static void DrawBoxLinesVerticle(Vector3 minPos, Vector3 maxPos, Color color, float duration)
	{
		Vector3 vector = new Vector3(0f, maxPos.y - minPos.y);
		global::UnityEngine.Debug.DrawRay(minPos, vector, color, duration);
		global::UnityEngine.Debug.DrawRay(new Vector3(minPos.x, minPos.y, maxPos.z), vector, color, duration);
		global::UnityEngine.Debug.DrawRay(maxPos, -vector, color, duration);
		global::UnityEngine.Debug.DrawRay(new Vector3(maxPos.x, minPos.y, minPos.z), vector, color, duration);
	}

	// Token: 0x0600A946 RID: 43334 RVA: 0x003F182C File Offset: 0x003EFA2C
	public static void DrawCubeLines(Vector3 minPos, float size, Color color, float duration)
	{
		Vector3 vector = minPos;
		vector.x += size;
		vector.y += size;
		vector.z += size;
		Utils.DrawBoxLines(minPos, vector, color, duration);
	}

	// Token: 0x0600A947 RID: 43335 RVA: 0x003F1868 File Offset: 0x003EFA68
	public static void DrawCubeLinesCenter(Vector3 centerPos, float radius, Color color, float duration)
	{
		Vector3 vector = centerPos;
		vector.x -= radius;
		vector.y -= radius;
		vector.z -= radius;
		Vector3 vector2 = centerPos;
		vector2.x += radius;
		vector2.y += radius;
		vector2.z += radius;
		Utils.DrawBoxLines(vector, vector2, color, duration);
	}

	// Token: 0x0600A948 RID: 43336 RVA: 0x003F18CC File Offset: 0x003EFACC
	public static void DrawRectLinesHorzontal(Vector3 minPos, Vector3 maxPos, Color color, float duration)
	{
		Vector3 vector = new Vector3(maxPos.x, minPos.y, minPos.z);
		Vector3 vector2 = new Vector3(minPos.x, minPos.y, maxPos.z);
		global::UnityEngine.Debug.DrawLine(minPos, vector2, color, duration);
		global::UnityEngine.Debug.DrawLine(vector2, maxPos, color, duration);
		global::UnityEngine.Debug.DrawLine(maxPos, vector, color, duration);
		global::UnityEngine.Debug.DrawLine(vector, minPos, color, duration);
	}

	// Token: 0x0600A949 RID: 43337 RVA: 0x003F192F File Offset: 0x003EFB2F
	public static void DrawCylinderLinesHorzontal(Vector3 centerPos, float radius, float height, Color startColor, Color endColor, int segments, float duration)
	{
		Utils.DrawCircleLinesHorzontal(centerPos, radius, startColor, endColor, segments, duration);
		centerPos.y += height;
		Utils.DrawCircleLinesHorzontal(centerPos, radius, startColor, endColor, segments, duration);
	}

	// Token: 0x0600A94A RID: 43338 RVA: 0x003F195C File Offset: 0x003EFB5C
	public static void DrawCircleLinesHorzontal(Vector3 centerPos, float radius, Color startColor, Color endColor, int segments, float duration)
	{
		if (segments < 3)
		{
			segments = 3;
		}
		float num = -6.2831855f / (float)segments;
		float num2 = 1.5707964f;
		float num3 = 0f;
		float num4 = 1f / (float)(segments - 1);
		Vector3 vector;
		vector.y = centerPos.y;
		vector.x = centerPos.x + Mathf.Cos(num2) * radius;
		vector.z = centerPos.z + Mathf.Sin(num2) * radius;
		Vector3 vector2;
		vector2.y = centerPos.y;
		for (int i = 0; i < segments; i++)
		{
			num2 += num;
			vector2.x = centerPos.x + Mathf.Cos(num2) * radius;
			vector2.z = centerPos.z + Mathf.Sin(num2) * radius;
			Color color = Color.Lerp(startColor, endColor, num3);
			global::UnityEngine.Debug.DrawLine(vector, vector2, color, duration);
			vector.x = vector2.x;
			vector.z = vector2.z;
			num3 += num4;
		}
	}

	// Token: 0x0600A94B RID: 43339 RVA: 0x003F1A54 File Offset: 0x003EFC54
	public static void DrawLine(Vector3 startPos, Vector3 endPos, Color startColor, Color endColor, int segments, float duration = 0f)
	{
		if (segments <= 1)
		{
			global::UnityEngine.Debug.DrawLine(startPos, endPos, startColor, duration);
			return;
		}
		Vector3 vector = (endPos - startPos) * (1f / (float)segments);
		float num = 0f;
		float num2 = 1f / (float)(segments - 1);
		for (int i = 0; i < segments; i++)
		{
			Color color = Color.Lerp(startColor, endColor, num);
			global::UnityEngine.Debug.DrawRay(startPos, vector, color, duration);
			startPos += vector;
			num += num2;
		}
	}

	// Token: 0x0600A94C RID: 43340 RVA: 0x003F1AC8 File Offset: 0x003EFCC8
	public static void DrawRay(Vector3 startPos, Vector3 dir, Color startColor, Color endColor, int segments, float duration = 0f)
	{
		Utils.DrawLine(startPos, startPos + dir, startColor, endColor, segments, duration);
	}

	// Token: 0x0600A94D RID: 43341 RVA: 0x003F1AE0 File Offset: 0x003EFCE0
	public static void DrawOutline(Rect position, string text, GUIStyle style, Color outColor, Color inColor)
	{
		style.normal.textColor = outColor;
		float num = position.x;
		position.x = num - 1f;
		GUI.Label(position, text, style);
		position.x += 2f;
		GUI.Label(position, text, style);
		num = position.x;
		position.x = num - 1f;
		num = position.y;
		position.y = num - 1f;
		GUI.Label(position, text, style);
		position.y += 2f;
		GUI.Label(position, text, style);
		num = position.y;
		position.y = num - 1f;
		style.normal.textColor = inColor;
		GUI.Label(position, text, style);
	}

	// Token: 0x0600A94E RID: 43342 RVA: 0x003F1BA8 File Offset: 0x003EFDA8
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FastAbsInt(int _x)
	{
		if (_x >= 0)
		{
			return _x;
		}
		if (_x == -2147483648)
		{
			return int.MaxValue;
		}
		return -_x;
	}

	// Token: 0x0600A94F RID: 43343 RVA: 0x003F1BC0 File Offset: 0x003EFDC0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastAbs(float _x)
	{
		if (_x < 0f)
		{
			return -_x;
		}
		return _x;
	}

	// Token: 0x0600A950 RID: 43344 RVA: 0x003F1BCE File Offset: 0x003EFDCE
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Fastfloor(float x)
	{
		if (x < 0f)
		{
			return (int)(x - 0.9999999f);
		}
		return (int)x;
	}

	// Token: 0x0600A951 RID: 43345 RVA: 0x003F1BE3 File Offset: 0x003EFDE3
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Fastfloor(double x)
	{
		if (x < 0.0)
		{
			return (int)(x - 0.9999998807907104);
		}
		return (int)x;
	}

	// Token: 0x0600A952 RID: 43346 RVA: 0x003F1C00 File Offset: 0x003EFE00
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FastMax(int v1, int v2)
	{
		if (v1 < v2)
		{
			return v2;
		}
		return v1;
	}

	// Token: 0x0600A953 RID: 43347 RVA: 0x003F1C00 File Offset: 0x003EFE00
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastMax(float v1, float v2)
	{
		if (v1 < v2)
		{
			return v2;
		}
		return v1;
	}

	// Token: 0x0600A954 RID: 43348 RVA: 0x003F1C00 File Offset: 0x003EFE00
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static byte FastMax(byte v1, byte v2)
	{
		if (v1 < v2)
		{
			return v2;
		}
		return v1;
	}

	// Token: 0x0600A955 RID: 43349 RVA: 0x003F1C09 File Offset: 0x003EFE09
	public static float FastMax(float v1, float v2, float v3, float v4)
	{
		if (v1 >= v2 && v1 >= v3 && v1 >= v4)
		{
			return v1;
		}
		if (v2 >= v1 && v2 >= v3 && v2 >= v4)
		{
			return v2;
		}
		if (v3 >= v1 && v3 >= v2 && v3 >= v4)
		{
			return v3;
		}
		return v4;
	}

	// Token: 0x0600A956 RID: 43350 RVA: 0x003F1C36 File Offset: 0x003EFE36
	public static int FastMax(int v1, int v2, int v3, int v4)
	{
		if (v1 >= v2 && v1 >= v3 && v1 >= v4)
		{
			return v1;
		}
		if (v2 >= v1 && v2 >= v3 && v2 >= v4)
		{
			return v2;
		}
		if (v3 >= v1 && v3 >= v2 && v3 >= v4)
		{
			return v3;
		}
		return v4;
	}

	// Token: 0x0600A957 RID: 43351 RVA: 0x003F1C63 File Offset: 0x003EFE63
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastMin(float v1, float v2)
	{
		if (v1 >= v2)
		{
			return v2;
		}
		return v1;
	}

	// Token: 0x0600A958 RID: 43352 RVA: 0x003F1C63 File Offset: 0x003EFE63
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FastMin(int v1, int v2)
	{
		if (v1 >= v2)
		{
			return v2;
		}
		return v1;
	}

	// Token: 0x0600A959 RID: 43353 RVA: 0x003F1C6C File Offset: 0x003EFE6C
	public static int FastMin(int v1, int v2, int v3, int v4)
	{
		if (v1 <= v2 && v1 <= v3 && v1 <= v4)
		{
			return v1;
		}
		if (v2 <= v1 && v2 <= v3 && v2 <= v4)
		{
			return v2;
		}
		if (v3 <= v1 && v3 <= v2 && v3 <= v4)
		{
			return v3;
		}
		return v4;
	}

	// Token: 0x0600A95A RID: 43354 RVA: 0x003F1C99 File Offset: 0x003EFE99
	public static float FastMin(float v1, float v2, float v3, float v4)
	{
		if (v1 <= v2 && v1 <= v3 && v1 <= v4)
		{
			return v1;
		}
		if (v2 <= v1 && v2 <= v3 && v2 <= v4)
		{
			return v2;
		}
		if (v3 <= v1 && v3 <= v2 && v3 <= v4)
		{
			return v3;
		}
		return v4;
	}

	// Token: 0x0600A95B RID: 43355 RVA: 0x003F1CC6 File Offset: 0x003EFEC6
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastClamp(float _v, float _min, float _max)
	{
		if (_v <= _min)
		{
			return _min;
		}
		if (_v >= _max)
		{
			return _max;
		}
		return _v;
	}

	// Token: 0x0600A95C RID: 43356 RVA: 0x003F1CD5 File Offset: 0x003EFED5
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FastClamp(int _v, int _min, int _max)
	{
		if (_v <= _min)
		{
			return _min;
		}
		if (_v >= _max)
		{
			return _max;
		}
		return _v;
	}

	// Token: 0x0600A95D RID: 43357 RVA: 0x003F1CE4 File Offset: 0x003EFEE4
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastClamp01(float _v)
	{
		if (_v <= 0f)
		{
			return 0f;
		}
		if (_v >= 1f)
		{
			return 1f;
		}
		return _v;
	}

	// Token: 0x0600A95E RID: 43358 RVA: 0x003F1D03 File Offset: 0x003EFF03
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double FastClamp01(double _v)
	{
		if (_v <= 0.0)
		{
			return 0.0;
		}
		if (_v >= 1.0)
		{
			return 1.0;
		}
		return _v;
	}

	// Token: 0x0600A95F RID: 43359 RVA: 0x003F1D32 File Offset: 0x003EFF32
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastLerp(float a, float b, float t)
	{
		return a + (b - a) * Utils.FastClamp01(t);
	}

	// Token: 0x0600A960 RID: 43360 RVA: 0x003D79E4 File Offset: 0x003D5BE4
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastLerpUnclamped(float a, float b, float t)
	{
		return a + (b - a) * t;
	}

	// Token: 0x0600A961 RID: 43361 RVA: 0x003F1D40 File Offset: 0x003EFF40
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FastMoveTowards(float current, float target, float maxDelta)
	{
		if (Utils.FastAbs(target - current) <= maxDelta)
		{
			return target;
		}
		return current + Mathf.Sign(target - current) * maxDelta;
	}

	// Token: 0x0600A962 RID: 43362 RVA: 0x003F1D5B File Offset: 0x003EFF5B
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FastRoundToInt(float f)
	{
		return (int)Math.Round((double)f);
	}

	// Token: 0x0600A963 RID: 43363 RVA: 0x003F1D65 File Offset: 0x003EFF65
	public static int FastRoundToIntAndMod(float _f, int _mod)
	{
		if (_mod == 0)
		{
			return 0;
		}
		if (_f <= 0f)
		{
			return (_mod + (int)(_f - 0.5f) % _mod) % _mod;
		}
		return (int)(_f + 0.5f) % _mod;
	}

	// Token: 0x0600A964 RID: 43364 RVA: 0x003F1D90 File Offset: 0x003EFF90
	public static Texture2D LoadRawStampFile(string _filepath)
	{
		Texture2D texture2D2;
		using (Stream stream = SdFile.OpenRead(_filepath))
		{
			using (BinaryReader binaryReader = new BinaryReader(stream))
			{
				binaryReader.BaseStream.Seek(0L, SeekOrigin.Begin);
				int num = (int)Mathf.Sqrt((float)(binaryReader.BaseStream.Length / 6L));
				Texture2D texture2D = new Texture2D(num, num, TextureFormat.RGBAFloat, false, false);
				Color[] array = new Color[num * num];
				for (int i = 0; i < array.Length; i++)
				{
					float num2 = (float)binaryReader.ReadUInt16() / 65535f;
					float num3 = (float)binaryReader.ReadUInt16() / 65535f;
					float num4 = (float)binaryReader.ReadUInt16() / 65535f;
					array[i] = new Color(num2, num2, num4, num3);
				}
				texture2D.SetPixels(array);
				texture2D.Apply();
				texture2D2 = texture2D;
			}
		}
		return texture2D2;
	}

	// Token: 0x0600A965 RID: 43365 RVA: 0x003F1E7C File Offset: 0x003F007C
	public static Color[] LoadRawStampFileArray(string _filepath)
	{
		Color[] array3;
		using (Stream stream = SdFile.OpenRead(_filepath))
		{
			using (BinaryReader binaryReader = new BinaryReader(stream))
			{
				binaryReader.BaseStream.Seek(0L, SeekOrigin.Begin);
				byte[] array = new byte[binaryReader.BaseStream.Length];
				binaryReader.Read(array, 0, array.Length);
				int num = (int)(binaryReader.BaseStream.Length / 6L);
				Color[] array2 = new Color[num];
				Color black = Color.black;
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					black.r = (float)((int)array[num2] | ((int)array[num2 + 1] << 8)) / 65535f;
					black.a = (float)((int)array[num2 + 2] | ((int)array[num2 + 3] << 8)) / 65535f;
					black.b = (float)((int)array[num2 + 4] | ((int)array[num2 + 5] << 8)) / 65535f;
					array2[i] = black;
					num2 += 6;
				}
				array3 = array2;
			}
		}
		return array3;
	}

	// Token: 0x0600A966 RID: 43366 RVA: 0x003F1F94 File Offset: 0x003F0194
	public static void SaveRawStampFile(string _filepath, Texture2D _image)
	{
		using (Stream stream = SdFile.Open(_filepath, FileMode.CreateNew))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(stream))
			{
				binaryWriter.BaseStream.Seek(0L, SeekOrigin.Begin);
				Color[] pixels = _image.GetPixels();
				for (int i = 0; i < pixels.Length; i++)
				{
					binaryWriter.Write((ushort)(pixels[i].r * 65535f));
					binaryWriter.Write((ushort)(pixels[i].g * 65535f));
					binaryWriter.Write((ushort)(pixels[i].b * 65535f));
				}
			}
		}
	}

	// Token: 0x0600A967 RID: 43367 RVA: 0x003F2054 File Offset: 0x003F0254
	public static void SaveRawStampFile(string _filepath, Color[] _image)
	{
		using (Stream stream = SdFile.Open(_filepath, FileMode.CreateNew))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(stream))
			{
				binaryWriter.BaseStream.Seek(0L, SeekOrigin.Begin);
				for (int i = 0; i < _image.Length; i++)
				{
					binaryWriter.Write((ushort)(_image[i].r * 65535f));
					binaryWriter.Write((ushort)(_image[i].g * 65535f));
					binaryWriter.Write((ushort)(_image[i].b * 65535f));
				}
			}
		}
	}

	// Token: 0x0600A968 RID: 43368 RVA: 0x003F210C File Offset: 0x003F030C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Repeat(float _value, float _length)
	{
		return Utils.FastClamp(_value - (float)Utils.Fastfloor(_value / _length) * _length, 0f, _length);
	}

	// Token: 0x0600A969 RID: 43369 RVA: 0x003F2128 File Offset: 0x003F0328
	public static float DeltaAngle(float _angle1, float _angle2)
	{
		float num = Utils.Repeat(_angle2 - _angle1, 360f);
		if (num > 180f)
		{
			num -= 360f;
		}
		return num;
	}

	// Token: 0x0600A96A RID: 43370 RVA: 0x003F2154 File Offset: 0x003F0354
	public static float GetAngleBetween(Vector3 _dir1, Vector3 _dir2)
	{
		float num = Mathf.Atan2(_dir1.z, _dir1.x) * 57.29578f;
		float num2 = Mathf.Atan2(_dir2.z, _dir2.x) * 57.29578f;
		float num3 = num - num2;
		if (num3 > 180f)
		{
			num3 -= 360f;
		}
		if (num3 < -180f)
		{
			num3 += 360f;
		}
		return num3;
	}

	// Token: 0x0600A96B RID: 43371 RVA: 0x003F21B4 File Offset: 0x003F03B4
	public static int Get4HitDirectionAsInt(Vector3 _direction, Vector3 _myLook)
	{
		float angleBetween = Utils.GetAngleBetween(_direction, _myLook);
		if (angleBetween > -45f && angleBetween <= 45f)
		{
			return 1;
		}
		if (angleBetween < -45f && angleBetween >= -135f)
		{
			return 3;
		}
		if (angleBetween > 45f && angleBetween <= 135f)
		{
			return 2;
		}
		return 0;
	}

	// Token: 0x0600A96C RID: 43372 RVA: 0x003F2200 File Offset: 0x003F0400
	public static int Get6HitDirectionAsInt(Vector3 _direction, Vector3 _myLook)
	{
		float angleBetween = Utils.GetAngleBetween(_direction, _myLook);
		if (angleBetween > -45f && angleBetween <= 45f)
		{
			return 1;
		}
		if (angleBetween < -45f && angleBetween >= -120f)
		{
			return 3;
		}
		if (angleBetween > 45f && angleBetween <= 120f)
		{
			return 2;
		}
		if (angleBetween > 120f && angleBetween < 160f)
		{
			return 4;
		}
		if (angleBetween < -120f && angleBetween > -160f)
		{
			return 5;
		}
		return 0;
	}

	// Token: 0x0600A96D RID: 43373 RVA: 0x003F2270 File Offset: 0x003F0470
	public static Utils.EnumHitDirection GetHitDirection4Sides(Vector3 fwd, Vector3 targetDir, Vector3 up)
	{
		targetDir = targetDir.normalized;
		float num = Vector3.Dot(Vector3.Cross(fwd, targetDir), up);
		if (num > 0.75f)
		{
			return Utils.EnumHitDirection.Left;
		}
		if (num < -0.75f)
		{
			return Utils.EnumHitDirection.Right;
		}
		if ((double)Mathf.Abs(targetDir.y) > 0.05 && (double)Mathf.Abs(targetDir.x / targetDir.y) < 0.1 && (double)Mathf.Abs(targetDir.z / targetDir.y) < 0.1)
		{
			return Utils.EnumHitDirection.Back;
		}
		if (Mathf.Abs(Mathf.Atan2(targetDir.z, targetDir.x) - Mathf.Atan2(fwd.z, fwd.x)) > 1f)
		{
			return Utils.EnumHitDirection.Front;
		}
		return Utils.EnumHitDirection.Back;
	}

	// Token: 0x0600A96E RID: 43374 RVA: 0x003F2330 File Offset: 0x003F0530
	public static Quaternion BlockFaceToRotation(BlockFace _blockFace)
	{
		switch (_blockFace)
		{
		case BlockFace.Top:
			return Quaternion.identity;
		case BlockFace.Bottom:
			return Quaternion.AngleAxis(180f, Vector3.forward);
		case BlockFace.North:
			return Quaternion.AngleAxis(90f, Vector3.right);
		case BlockFace.West:
			return Quaternion.AngleAxis(90f, Vector3.forward);
		case BlockFace.South:
			return Quaternion.AngleAxis(-90f, Vector3.right);
		case BlockFace.East:
			return Quaternion.AngleAxis(-90f, Vector3.forward);
		default:
			return Quaternion.identity;
		}
	}

	// Token: 0x0600A96F RID: 43375 RVA: 0x003F23B8 File Offset: 0x003F05B8
	public static Vector3 BlockFaceToVector(BlockFace _face)
	{
		switch (_face)
		{
		case BlockFace.Top:
			return new Vector3(0f, 1f, 0f);
		case BlockFace.Bottom:
			return new Vector3(0f, -1f, 0f);
		case BlockFace.North:
			return new Vector3(0f, 0f, 1f);
		case BlockFace.West:
			return new Vector3(-1f, 0f, 0f);
		case BlockFace.South:
			return new Vector3(0f, 0f, -1f);
		case BlockFace.East:
			return new Vector3(1f, 0f, 0f);
		default:
			return Vector3.zero;
		}
	}

	// Token: 0x0600A970 RID: 43376 RVA: 0x003F2468 File Offset: 0x003F0668
	public static void MoveInBlockFaceDirection(Vector3[] _vertices, BlockFace _face, float d)
	{
		Vector3 zero = Vector3.zero;
		switch (_face)
		{
		case BlockFace.Top:
			zero = new Vector3(0f, d, 0f);
			break;
		case BlockFace.Bottom:
			zero = new Vector3(0f, -d, 0f);
			break;
		case BlockFace.North:
			zero = new Vector3(0f, 0f, d);
			break;
		case BlockFace.West:
			zero = new Vector3(-d, 0f, 0f);
			break;
		case BlockFace.South:
			zero = new Vector3(0f, 0f, -d);
			break;
		case BlockFace.East:
			zero = new Vector3(d, 0f, 0f);
			break;
		}
		for (int i = 0; i < _vertices.Length; i++)
		{
			_vertices[i] += zero;
		}
	}

	// Token: 0x0600A971 RID: 43377 RVA: 0x003F253C File Offset: 0x003F073C
	public static string EncryptOrDecrypt(string text, string key)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			stringBuilder.Append(text[i] ^ key[i % key.Length]);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600A972 RID: 43378 RVA: 0x003F2584 File Offset: 0x003F0784
	public static string Crypt(string text)
	{
		return Utils.EncryptOrDecrypt(text, "X");
	}

	// Token: 0x0600A973 RID: 43379 RVA: 0x003F2591 File Offset: 0x003F0791
	public static string UnCryptFromBase64(char[] text)
	{
		return Utils.Crypt(Utils.FromBase64(text));
	}

	// Token: 0x0600A974 RID: 43380 RVA: 0x003F259E File Offset: 0x003F079E
	public static string ToBase64(string _str)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(_str));
	}

	// Token: 0x0600A975 RID: 43381 RVA: 0x003F25B0 File Offset: 0x003F07B0
	public static string FromBase64(string _encodedStr)
	{
		string text;
		try
		{
			byte[] array = Convert.FromBase64String(_encodedStr);
			text = Encoding.UTF8.GetString(array);
		}
		catch (FormatException ex)
		{
			Log.Exception(ex, "FBase64 Exception", "Misc.Utils", new SdtdErrorCodes?(SdtdErrorCodes.DecodingError));
			text = string.Empty;
		}
		return text;
	}

	// Token: 0x0600A976 RID: 43382 RVA: 0x003F2604 File Offset: 0x003F0804
	public static string FromBase64(char[] _bytes)
	{
		string text;
		try
		{
			byte[] array = Convert.FromBase64CharArray(_bytes, 0, _bytes.Length);
			text = Encoding.UTF8.GetString(array);
		}
		catch (FormatException ex)
		{
			Log.Exception(ex, "FBase64A Exception", "Misc.Utils", new SdtdErrorCodes?(SdtdErrorCodes.DecodingError));
			text = string.Empty;
		}
		return text;
	}

	// Token: 0x0600A977 RID: 43383 RVA: 0x003F265C File Offset: 0x003F085C
	public static string HashString(string password)
	{
		if (password.Length == 0)
		{
			return password;
		}
		return password.GetHashCode().ToString();
	}

	// Token: 0x0600A978 RID: 43384 RVA: 0x003F2681 File Offset: 0x003F0881
	public static string ColorToHex(Color32 color)
	{
		return color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
	}

	// Token: 0x0600A979 RID: 43385 RVA: 0x003F26BC File Offset: 0x003F08BC
	public static Color Saturate(Color _c)
	{
		if (_c.r < 0f)
		{
			_c.r = 0f;
		}
		if (_c.r > 1f)
		{
			_c.r = 1f;
		}
		if (_c.g < 0f)
		{
			_c.g = 0f;
		}
		if (_c.g > 1f)
		{
			_c.g = 1f;
		}
		if (_c.b < 0f)
		{
			_c.b = 0f;
		}
		if (_c.b > 1f)
		{
			_c.b = 1f;
		}
		return _c;
	}

	// Token: 0x0600A97A RID: 43386 RVA: 0x003F2760 File Offset: 0x003F0960
	public static ushort ToColor5(Color col)
	{
		return (ushort)(((int)(col.r * 31f + 0.5f) << 10) | ((int)(col.g * 31f + 0.5f) << 5) | (int)(col.b * 31f + 0.5f));
	}

	// Token: 0x0600A97B RID: 43387 RVA: 0x003F27AE File Offset: 0x003F09AE
	public static Color FromColor5(ushort col)
	{
		return new Color((float)((col >> 10) & 31) / 31f, (float)((col >> 5) & 31) / 31f, (float)(col & 31) / 31f);
	}

	// Token: 0x0600A97C RID: 43388 RVA: 0x003F27DC File Offset: 0x003F09DC
	public static Color32 FromColor5To32(ushort col)
	{
		return new Color32((byte)((float)((col >> 10) & 31) / 31f * 255f), (byte)((float)((col >> 5) & 31) / 31f * 255f), (byte)((float)(col & 31) / 31f * 255f), byte.MaxValue);
	}

	// Token: 0x0600A97D RID: 43389 RVA: 0x003F2830 File Offset: 0x003F0A30
	public static GameRandom RandomFromSeedOnPos(int x, int y, int seed)
	{
		GameRandom gameRandom = GameRandomManager.Instance.CreateGameRandom(seed);
		long num = (long)gameRandom.RandomInt / 2L * 2L + 1L;
		long num2 = (long)gameRandom.RandomInt / 2L * 2L + 1L;
		int num3 = (int)(((long)((long)x << 4) * num + (long)((long)y << 4) * num2) ^ (long)seed);
		gameRandom.SetSeed(num3);
		return gameRandom;
	}

	// Token: 0x0600A97E RID: 43390 RVA: 0x003F2884 File Offset: 0x003F0A84
	public static GameRandom RandomFromSeedOnPos(int _x, int _y, int _z, int _seed)
	{
		int num = _seed + _x + (_z << 14) + (_y << 24);
		return GameRandomManager.Instance.CreateGameRandom(num);
	}

	// Token: 0x0600A97F RID: 43391 RVA: 0x003F28AC File Offset: 0x003F0AAC
	public static string DescribeTimeSince(DateTime _newer, DateTime _older)
	{
		TimeSpan timeSpan = _newer - _older;
		if (timeSpan.TotalMinutes < 1.0)
		{
			return Localization.Get("xuiLastSeenNow", false, null);
		}
		if (timeSpan.TotalMinutes < 60.0)
		{
			int num = (int)timeSpan.TotalMinutes;
			if (num != 1)
			{
				return string.Format(Localization.Get("xuiLastSeenMinutes", false, null), num);
			}
			return Localization.Get("xuiLastSeen1Minute", false, null);
		}
		else if (timeSpan.TotalHours < 24.0)
		{
			int num2 = (int)timeSpan.TotalHours;
			if (num2 != 1)
			{
				return string.Format(Localization.Get("xuiLastSeenHours", false, null), num2);
			}
			return Localization.Get("xuiLastSeen1Hour", false, null);
		}
		else
		{
			int num3 = (int)timeSpan.TotalDays;
			if (num3 != 1)
			{
				return string.Format(Localization.Get("xuiLastSeenDays", false, null), num3);
			}
			return Localization.Get("xuiLastSeen1Day", false, null);
		}
	}

	// Token: 0x0600A980 RID: 43392 RVA: 0x003F2999 File Offset: 0x003F0B99
	public static float ToCelsius(float fromFahrenheit)
	{
		return (fromFahrenheit - 32f) * 0.5555556f;
	}

	// Token: 0x0600A981 RID: 43393 RVA: 0x003F29A8 File Offset: 0x003F0BA8
	public static float ToRelativeCelsius(float fromFahrenheit)
	{
		return fromFahrenheit * 0.5555556f;
	}

	// Token: 0x0600A982 RID: 43394 RVA: 0x003F29B4 File Offset: 0x003F0BB4
	public static string EscapeBbCodes(string _input, bool _removeInstead = false, bool _allowUrls = false)
	{
		if (string.IsNullOrEmpty(_input))
		{
			return _input;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int i = 0;
		int num = 0;
		while (i < _input.Length)
		{
			ValueTuple<int, int, bool> valueTuple = Utils.FindNextBbCode(_input, i, _allowUrls);
			int item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			if (item == -1)
			{
				stringBuilder.Append(_input.Substring(num));
				break;
			}
			stringBuilder.Append(_input.Substring(num, item - num));
			if (!_removeInstead)
			{
				int num2 = 0;
				while (_input[item + num2] == '[')
				{
					num2++;
					stringBuilder.Append("[");
				}
				stringBuilder.Append("[/c]");
				stringBuilder.Append(_input.Substring(item + num2, item2 - num2));
			}
			i = item + item2;
			num = i;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600A983 RID: 43395 RVA: 0x003F2A78 File Offset: 0x003F0C78
	public static ValueTuple<int, int, bool> FindNextBbCode(string _input, int _startIndex, bool _allowUrls = false)
	{
		int i = _startIndex;
		int length = _input.Length;
		while (i < length)
		{
			if (_input[i] != '[')
			{
				i++;
			}
			else
			{
				Match match = Utils.nestedEscapePattern.Match(_input.Substring(i, length - i));
				if (match.Success)
				{
					int index = match.Index;
					if (index == 0)
					{
						return new ValueTuple<int, int, bool>(i, match.Length, true);
					}
					if (index == 1)
					{
						int num = _input.IndexOf(']', i + match.Length);
						if (num == i + match.Length)
						{
							return new ValueTuple<int, int, bool>(i, num + 1 - i, true);
						}
						if (num == -1)
						{
							i += 4;
							continue;
						}
						string text = "[" + _input.Substring(i + match.Length, num - (i + match.Length)) + "]";
						ValueTuple<int, int, bool> valueTuple = Utils.FindNextBbCode(text, 0, false);
						int item = valueTuple.Item1;
						int item2 = valueTuple.Item2;
						if (item == 0 && item2 == text.Length)
						{
							return new ValueTuple<int, int, bool>(i, num + 1 - i, true);
						}
					}
				}
				if (i + 3 > length || _input[i] != '[')
				{
					i++;
				}
				else
				{
					if (_input[i + 2] == ']')
					{
						char c = _input[i + 1];
						if (c <= 'I')
						{
							if (c <= 'B')
							{
								if (c != '-' && c != 'B')
								{
									goto IL_01A8;
								}
							}
							else if (c != 'C' && c != 'I')
							{
								goto IL_01A8;
							}
						}
						else if (c <= 'b')
						{
							switch (c)
							{
							case 'S':
							case 'T':
							case 'U':
								break;
							default:
								if (c != 'b')
								{
									goto IL_01A8;
								}
								break;
							}
						}
						else if (c != 'c' && c != 'i')
						{
							switch (c)
							{
							case 's':
							case 't':
							case 'u':
								break;
							default:
								goto IL_01A8;
							}
						}
						return new ValueTuple<int, int, bool>(i, 3, false);
					}
					IL_01A8:
					if (i + 4 <= length && _input[i + 1] == '/' && _input[i + 3] == ']')
					{
						char c = _input[i + 2];
						if (c <= 'I')
						{
							if (c <= 'B')
							{
								if (c != '-' && c != 'B')
								{
									goto IL_0255;
								}
							}
							else if (c != 'C' && c != 'I')
							{
								goto IL_0255;
							}
						}
						else if (c <= 'b')
						{
							switch (c)
							{
							case 'S':
							case 'T':
							case 'U':
								break;
							default:
								if (c != 'b')
								{
									goto IL_0255;
								}
								break;
							}
						}
						else if (c != 'c' && c != 'i')
						{
							switch (c)
							{
							case 's':
							case 't':
							case 'u':
								break;
							default:
								goto IL_0255;
							}
						}
						return new ValueTuple<int, int, bool>(i, 4, false);
					}
					IL_0255:
					if (i + 4 <= length && _input[i + 3] == ']' && Utils.hexAlphaMatcher.IsMatch(_input.Substring(i + 1, 2)))
					{
						return new ValueTuple<int, int, bool>(i, 4, false);
					}
					if (i + 5 <= length && _input[i + 4] == ']' && _input[i + 1] == 's' && _input[i + 2] == 'u' && (_input[i + 3] == 'b' || _input[i + 3] == 'p'))
					{
						return new ValueTuple<int, int, bool>(i, 5, false);
					}
					if (i + 6 <= length && _input[i + 5] == ']')
					{
						string text2 = _input.Substring(i, 6);
						if (text2.EqualsCaseInsensitive("[/sub]") || text2.EqualsCaseInsensitive("[/sup]"))
						{
							return new ValueTuple<int, int, bool>(i, 6, false);
						}
					}
					if (i + 5 < length && _input.Substring(i, 5).EqualsCaseInsensitive("[url="))
					{
						int num2 = _input.IndexOf(']', i + 5);
						if (num2 != -1)
						{
							if (_allowUrls)
							{
								i = num2;
								continue;
							}
							return new ValueTuple<int, int, bool>(i, num2 - i + 1, false);
						}
					}
					if (!_allowUrls && i + 6 <= length && _input.Substring(i, 6).EqualsCaseInsensitive("[/url]"))
					{
						return new ValueTuple<int, int, bool>(i, 6, false);
					}
					if (i + 8 <= length && _input[i + 7] == ']' && Utils.hexRgbMatcher.IsMatch(_input.Substring(i + 1, 6)))
					{
						return new ValueTuple<int, int, bool>(i, 8, false);
					}
					if (i + 10 <= length && _input[i + 9] == ']' && Utils.hexRgbaMatcher.IsMatch(_input.Substring(i + 1, 8)))
					{
						return new ValueTuple<int, int, bool>(i, 10, false);
					}
					i++;
				}
			}
		}
		return new ValueTuple<int, int, bool>(-1, 0, false);
	}

	// Token: 0x0600A984 RID: 43396 RVA: 0x003F2E84 File Offset: 0x003F1084
	public static string GetVisibileTextWithBbCodes(string _input)
	{
		int i = 0;
		StringBuilder stringBuilder = new StringBuilder();
		while (i < _input.Length)
		{
			ValueTuple<int, int, bool> valueTuple = Utils.FindNextBbCode(_input, i, false);
			int item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			bool item3 = valueTuple.Item3;
			if (item == -1)
			{
				stringBuilder.Append(_input, i, _input.Length - i);
				break;
			}
			stringBuilder.Append(_input, i, item - i);
			if (item3)
			{
				string value = Utils.nestedEscapePattern.Match(_input.Substring(i)).Value;
				value.Replace("[/c]", "");
				stringBuilder.Append(value);
				stringBuilder.Append(_input, value.Length, item2 - value.Length);
			}
			i = item + item2;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600A985 RID: 43397 RVA: 0x003F2F43 File Offset: 0x003F1143
	public static string CreateGameMessage(string _senderName, string _message)
	{
		if (string.IsNullOrEmpty(_senderName))
		{
			return _message;
		}
		return _senderName + ": " + _message;
	}

	// Token: 0x0600A986 RID: 43398 RVA: 0x003F2F5C File Offset: 0x003F115C
	public static string GetCancellationMessage()
	{
		if (PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard)
		{
			return Localization.Get("msgConnectingToServerCancel", false, null);
		}
		return string.Format(Localization.Get("msgConnectingToServerCancelTemplate", false, null), LocalPlayerUI.primaryUI.playerInput.PermanentActions.Cancel.GetBindingString(true, PlatformManager.NativePlatform.Input.CurrentControllerInputStyle, XUiUtils.EmptyBindingStyle.LocalizedNone, XUiUtils.DisplayStyle.Plain, false, null));
	}

	// Token: 0x0600A987 RID: 43399 RVA: 0x003F2FC8 File Offset: 0x003F11C8
	public static void Fill<T>(this T[] array, T value)
	{
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			array[i] = value;
		}
	}

	// Token: 0x0600A988 RID: 43400 RVA: 0x003F2FF0 File Offset: 0x003F11F0
	public static void Memset(byte[] array, byte what, int length)
	{
		GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		Utils.MemsetDelegate(gchandle.AddrOfPinnedObject(), what, length);
		gchandle.Free();
	}

	// Token: 0x0600A989 RID: 43401 RVA: 0x003F3020 File Offset: 0x003F1220
	public static void CalculateMeshTangents(List<Vector3> _vertices, List<int> _indices, List<Vector3> _normals, List<Vector2> _uvs, List<Vector4> _tangents, Mesh mesh, bool _bIgnoreUvs = false)
	{
		int count = _vertices.Count;
		if (count > 786432)
		{
			return;
		}
		Array.Clear(Utils.tan1Temp, 0, count);
		Array.Clear(Utils.tan2Temp, 0, count);
		int count2 = _indices.Count;
		for (int i = 0; i < count2; i += 3)
		{
			int num = _indices[i];
			int num2 = _indices[i + 1];
			int num3 = _indices[i + 2];
			Vector3 vector = _vertices[num];
			Vector3 vector2 = _vertices[num2];
			Vector3 vector3 = _vertices[num3];
			Vector2 vector4;
			Vector2 vector5;
			Vector2 vector6;
			if (_bIgnoreUvs)
			{
				vector4 = Vector2.zero;
				vector5 = Vector2.zero;
				vector6 = Vector2.zero;
			}
			else
			{
				vector4 = _uvs[num];
				vector5 = _uvs[num2];
				vector6 = _uvs[num3];
			}
			float num4 = vector2.x - vector.x;
			float num5 = vector3.x - vector.x;
			float num6 = vector2.y - vector.y;
			float num7 = vector3.y - vector.y;
			float num8 = vector2.z - vector.z;
			float num9 = vector3.z - vector.z;
			float num10 = vector5.x - vector4.x;
			float num11 = vector6.x - vector4.x;
			float num12 = vector5.y - vector4.y;
			float num13 = vector6.y - vector4.y;
			float num14 = num10 * num13 - num11 * num12;
			float num15 = ((num14 == 0f) ? 0f : (1f / num14));
			float num16 = (num13 * num4 - num12 * num5) * num15;
			float num17 = (num13 * num6 - num12 * num7) * num15;
			float num18 = (num13 * num8 - num12 * num9) * num15;
			float num19 = (num10 * num5 - num11 * num4) * num15;
			float num20 = (num10 * num7 - num11 * num6) * num15;
			float num21 = (num10 * num9 - num11 * num8) * num15;
			Vector3[] array = Utils.tan1Temp;
			int num22 = num;
			array[num22].x = array[num22].x + num16;
			Vector3[] array2 = Utils.tan1Temp;
			int num23 = num;
			array2[num23].y = array2[num23].y + num17;
			Vector3[] array3 = Utils.tan1Temp;
			int num24 = num;
			array3[num24].z = array3[num24].z + num18;
			Vector3[] array4 = Utils.tan1Temp;
			int num25 = num2;
			array4[num25].x = array4[num25].x + num16;
			Vector3[] array5 = Utils.tan1Temp;
			int num26 = num2;
			array5[num26].y = array5[num26].y + num17;
			Vector3[] array6 = Utils.tan1Temp;
			int num27 = num2;
			array6[num27].z = array6[num27].z + num18;
			Vector3[] array7 = Utils.tan1Temp;
			int num28 = num3;
			array7[num28].x = array7[num28].x + num16;
			Vector3[] array8 = Utils.tan1Temp;
			int num29 = num3;
			array8[num29].y = array8[num29].y + num17;
			Vector3[] array9 = Utils.tan1Temp;
			int num30 = num3;
			array9[num30].z = array9[num30].z + num18;
			Vector3[] array10 = Utils.tan2Temp;
			int num31 = num;
			array10[num31].x = array10[num31].x + num19;
			Vector3[] array11 = Utils.tan2Temp;
			int num32 = num;
			array11[num32].y = array11[num32].y + num20;
			Vector3[] array12 = Utils.tan2Temp;
			int num33 = num;
			array12[num33].z = array12[num33].z + num21;
			Vector3[] array13 = Utils.tan2Temp;
			int num34 = num2;
			array13[num34].x = array13[num34].x + num19;
			Vector3[] array14 = Utils.tan2Temp;
			int num35 = num2;
			array14[num35].y = array14[num35].y + num20;
			Vector3[] array15 = Utils.tan2Temp;
			int num36 = num2;
			array15[num36].z = array15[num36].z + num21;
			Vector3[] array16 = Utils.tan2Temp;
			int num37 = num3;
			array16[num37].x = array16[num37].x + num19;
			Vector3[] array17 = Utils.tan2Temp;
			int num38 = num3;
			array17[num38].y = array17[num38].y + num20;
			Vector3[] array18 = Utils.tan2Temp;
			int num39 = num3;
			array18[num39].z = array18[num39].z + num21;
		}
		if (_normals.Count == 0)
		{
			Utils.tempNormals.Clear();
			mesh.GetNormals(Utils.tempNormals);
		}
		for (int j = 0; j < count; j++)
		{
			Vector3 vector7 = ((_normals.Count > 0) ? _normals[j] : Utils.tempNormals[j]);
			Vector3 vector8 = Utils.tan1Temp[j];
			Vector3.OrthoNormalize(ref vector7, ref vector8);
			Vector4 vector9 = new Vector4(vector8.x, vector8.y, vector8.z, (Vector3.Dot(Vector3.Cross(vector7, vector8), Utils.tan2Temp[j]) < 0f) ? (-1f) : 1f);
			_tangents.Add(vector9);
		}
	}

	// Token: 0x0600A98A RID: 43402 RVA: 0x003F3464 File Offset: 0x003F1664
	public static void CalculateMeshTangents(ArrayListMP<Vector3> _vertices, ArrayListMP<int> _indices, ArrayListMP<Vector3> _normals, ArrayListMP<Vector2> _uvs, ArrayListMP<Vector4> _tangents, Mesh _mesh, bool _bIgnoreUvs = false)
	{
		int count = _vertices.Count;
		if (count > 786432)
		{
			return;
		}
		Array.Clear(Utils.tan1Temp, 0, count);
		Array.Clear(Utils.tan2Temp, 0, count);
		int count2 = _indices.Count;
		for (int i = 0; i < count2; i += 3)
		{
			int num = _indices[i];
			int num2 = _indices[i + 1];
			int num3 = _indices[i + 2];
			Vector3 vector = _vertices[num];
			Vector3 vector2 = _vertices[num2];
			Vector3 vector3 = _vertices[num3];
			Vector2 vector4;
			Vector2 vector5;
			Vector2 vector6;
			if (_bIgnoreUvs)
			{
				vector4 = Vector2.zero;
				vector5 = Vector2.zero;
				vector6 = Vector2.zero;
			}
			else
			{
				vector4 = _uvs[num];
				vector5 = _uvs[num2];
				vector6 = _uvs[num3];
			}
			float num4 = vector2.x - vector.x;
			float num5 = vector3.x - vector.x;
			float num6 = vector2.y - vector.y;
			float num7 = vector3.y - vector.y;
			float num8 = vector2.z - vector.z;
			float num9 = vector3.z - vector.z;
			float num10 = vector5.x - vector4.x;
			float num11 = vector6.x - vector4.x;
			float num12 = vector5.y - vector4.y;
			float num13 = vector6.y - vector4.y;
			float num14 = num10 * num13 - num11 * num12;
			float num15 = ((num14 == 0f) ? 0f : (1f / num14));
			float num16 = (num13 * num4 - num12 * num5) * num15;
			float num17 = (num13 * num6 - num12 * num7) * num15;
			float num18 = (num13 * num8 - num12 * num9) * num15;
			float num19 = (num10 * num5 - num11 * num4) * num15;
			float num20 = (num10 * num7 - num11 * num6) * num15;
			float num21 = (num10 * num9 - num11 * num8) * num15;
			Vector3[] array = Utils.tan1Temp;
			int num22 = num;
			array[num22].x = array[num22].x + num16;
			Vector3[] array2 = Utils.tan1Temp;
			int num23 = num;
			array2[num23].y = array2[num23].y + num17;
			Vector3[] array3 = Utils.tan1Temp;
			int num24 = num;
			array3[num24].z = array3[num24].z + num18;
			Vector3[] array4 = Utils.tan1Temp;
			int num25 = num2;
			array4[num25].x = array4[num25].x + num16;
			Vector3[] array5 = Utils.tan1Temp;
			int num26 = num2;
			array5[num26].y = array5[num26].y + num17;
			Vector3[] array6 = Utils.tan1Temp;
			int num27 = num2;
			array6[num27].z = array6[num27].z + num18;
			Vector3[] array7 = Utils.tan1Temp;
			int num28 = num3;
			array7[num28].x = array7[num28].x + num16;
			Vector3[] array8 = Utils.tan1Temp;
			int num29 = num3;
			array8[num29].y = array8[num29].y + num17;
			Vector3[] array9 = Utils.tan1Temp;
			int num30 = num3;
			array9[num30].z = array9[num30].z + num18;
			Vector3[] array10 = Utils.tan2Temp;
			int num31 = num;
			array10[num31].x = array10[num31].x + num19;
			Vector3[] array11 = Utils.tan2Temp;
			int num32 = num;
			array11[num32].y = array11[num32].y + num20;
			Vector3[] array12 = Utils.tan2Temp;
			int num33 = num;
			array12[num33].z = array12[num33].z + num21;
			Vector3[] array13 = Utils.tan2Temp;
			int num34 = num2;
			array13[num34].x = array13[num34].x + num19;
			Vector3[] array14 = Utils.tan2Temp;
			int num35 = num2;
			array14[num35].y = array14[num35].y + num20;
			Vector3[] array15 = Utils.tan2Temp;
			int num36 = num2;
			array15[num36].z = array15[num36].z + num21;
			Vector3[] array16 = Utils.tan2Temp;
			int num37 = num3;
			array16[num37].x = array16[num37].x + num19;
			Vector3[] array17 = Utils.tan2Temp;
			int num38 = num3;
			array17[num38].y = array17[num38].y + num20;
			Vector3[] array18 = Utils.tan2Temp;
			int num39 = num3;
			array18[num39].z = array18[num39].z + num21;
		}
		if (_normals.Count == 0)
		{
			Utils.tempNormals.Clear();
			_mesh.GetNormals(Utils.tempNormals);
		}
		for (int j = 0; j < count; j++)
		{
			Vector3 vector7 = ((_normals.Count > 0) ? _normals[j] : Utils.tempNormals[j]);
			Vector3 vector8 = Utils.tan1Temp[j];
			Vector3.OrthoNormalize(ref vector7, ref vector8);
			Vector4 vector9 = new Vector4(vector8.x, vector8.y, vector8.z, (Vector3.Dot(Vector3.Cross(vector7, vector8), Utils.tan2Temp[j]) < 0f) ? (-1f) : 1f);
			_tangents.Add(vector9);
		}
	}

	// Token: 0x0600A98B RID: 43403 RVA: 0x003F38A8 File Offset: 0x003F1AA8
	public static void CalculateMeshTangents(VoxelMesh _vm, bool _bIgnoreUvs = false)
	{
		int count = _vm.m_Vertices.Count;
		if (count > 786432)
		{
			return;
		}
		Array.Clear(Utils.tan1Temp, 0, count);
		Array.Clear(Utils.tan2Temp, 0, count);
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = Vector2.zero;
		Vector2 vector3 = Vector2.zero;
		int count2 = _vm.m_Indices.Count;
		for (int i = 0; i < count2; i += 3)
		{
			int num = _vm.m_Indices[i];
			int num2 = _vm.m_Indices[i + 1];
			int num3 = _vm.m_Indices[i + 2];
			Vector3 vector4 = _vm.m_Vertices[num];
			Vector3 vector5 = _vm.m_Vertices[num2];
			Vector3 vector6 = _vm.m_Vertices[num3];
			if (!_bIgnoreUvs)
			{
				vector = _vm.m_Uvs[num];
				vector2 = _vm.m_Uvs[num2];
				vector3 = _vm.m_Uvs[num3];
			}
			float num4 = vector5.x - vector4.x;
			float num5 = vector6.x - vector4.x;
			float num6 = vector5.y - vector4.y;
			float num7 = vector6.y - vector4.y;
			float num8 = vector5.z - vector4.z;
			float num9 = vector6.z - vector4.z;
			float num10 = vector2.x - vector.x;
			float num11 = vector3.x - vector.x;
			float num12 = vector2.y - vector.y;
			float num13 = vector3.y - vector.y;
			float num14 = num10 * num13 - num11 * num12;
			float num15 = ((num14 == 0f) ? 0f : (1f / num14));
			float num16 = (num13 * num4 - num12 * num5) * num15;
			float num17 = (num13 * num6 - num12 * num7) * num15;
			float num18 = (num13 * num8 - num12 * num9) * num15;
			float num19 = (num10 * num5 - num11 * num4) * num15;
			float num20 = (num10 * num7 - num11 * num6) * num15;
			float num21 = (num10 * num9 - num11 * num8) * num15;
			Vector3[] array = Utils.tan1Temp;
			int num22 = num;
			array[num22].x = array[num22].x + num16;
			Vector3[] array2 = Utils.tan1Temp;
			int num23 = num;
			array2[num23].y = array2[num23].y + num17;
			Vector3[] array3 = Utils.tan1Temp;
			int num24 = num;
			array3[num24].z = array3[num24].z + num18;
			Vector3[] array4 = Utils.tan1Temp;
			int num25 = num2;
			array4[num25].x = array4[num25].x + num16;
			Vector3[] array5 = Utils.tan1Temp;
			int num26 = num2;
			array5[num26].y = array5[num26].y + num17;
			Vector3[] array6 = Utils.tan1Temp;
			int num27 = num2;
			array6[num27].z = array6[num27].z + num18;
			Vector3[] array7 = Utils.tan1Temp;
			int num28 = num3;
			array7[num28].x = array7[num28].x + num16;
			Vector3[] array8 = Utils.tan1Temp;
			int num29 = num3;
			array8[num29].y = array8[num29].y + num17;
			Vector3[] array9 = Utils.tan1Temp;
			int num30 = num3;
			array9[num30].z = array9[num30].z + num18;
			Vector3[] array10 = Utils.tan2Temp;
			int num31 = num;
			array10[num31].x = array10[num31].x + num19;
			Vector3[] array11 = Utils.tan2Temp;
			int num32 = num;
			array11[num32].y = array11[num32].y + num20;
			Vector3[] array12 = Utils.tan2Temp;
			int num33 = num;
			array12[num33].z = array12[num33].z + num21;
			Vector3[] array13 = Utils.tan2Temp;
			int num34 = num2;
			array13[num34].x = array13[num34].x + num19;
			Vector3[] array14 = Utils.tan2Temp;
			int num35 = num2;
			array14[num35].y = array14[num35].y + num20;
			Vector3[] array15 = Utils.tan2Temp;
			int num36 = num2;
			array15[num36].z = array15[num36].z + num21;
			Vector3[] array16 = Utils.tan2Temp;
			int num37 = num3;
			array16[num37].x = array16[num37].x + num19;
			Vector3[] array17 = Utils.tan2Temp;
			int num38 = num3;
			array17[num38].y = array17[num38].y + num20;
			Vector3[] array18 = Utils.tan2Temp;
			int num39 = num3;
			array18[num39].z = array18[num39].z + num21;
		}
		Vector3[] items = _vm.m_Normals.Items;
		int num40 = _vm.m_Tangents.Alloc(count);
		Vector4[] items2 = _vm.m_Tangents.Items;
		for (int j = 0; j < count; j++)
		{
			Vector3 vector7 = items[j];
			Vector3 vector8 = Utils.tan1Temp[j];
			Vector3.OrthoNormalize(ref vector7, ref vector8);
			Vector4 vector9;
			vector9.x = vector8.x;
			vector9.y = vector8.y;
			vector9.z = vector8.z;
			vector9.w = (float)((Vector3.Dot(Vector3.Cross(vector7, vector8), Utils.tan2Temp[j]) < 0f) ? (-1) : 1);
			items2[num40++] = vector9;
		}
	}

	// Token: 0x0600A98C RID: 43404 RVA: 0x003F3D2C File Offset: 0x003F1F2C
	public unsafe static void CalculateMeshTangents(ReadOnlySpan<Vector3> _vertices, ReadOnlySpan<int> _indices, ReadOnlySpan<Vector3> _normals, ReadOnlySpan<Vector2> _uvs, Span<Vector4> _tangents, bool _bIgnoreUvs = false)
	{
		int length = _vertices.Length;
		if (length > 786432)
		{
			return;
		}
		NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
		try
		{
			NativeArray<Vector3> nativeArray2 = new NativeArray<Vector3>(length, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			try
			{
				Span<Vector3> span = in nativeArray;
				Span<Vector3> span2 = in nativeArray2;
				int length2 = _indices.Length;
				for (int i = 0; i < length2; i += 3)
				{
					int num = *_indices[i];
					int num2 = *_indices[i + 1];
					int num3 = *_indices[i + 2];
					Vector3 vector = *_vertices[num];
					Vector3 vector2 = *_vertices[num2];
					Vector3 vector3 = *_vertices[num3];
					Vector2 vector4;
					Vector2 vector5;
					Vector2 vector6;
					if (_bIgnoreUvs)
					{
						vector4 = Vector2.zero;
						vector5 = Vector2.zero;
						vector6 = Vector2.zero;
					}
					else
					{
						vector4 = *_uvs[num];
						vector5 = *_uvs[num2];
						vector6 = *_uvs[num3];
					}
					float num4 = vector2.x - vector.x;
					float num5 = vector3.x - vector.x;
					float num6 = vector2.y - vector.y;
					float num7 = vector3.y - vector.y;
					float num8 = vector2.z - vector.z;
					float num9 = vector3.z - vector.z;
					float num10 = vector5.x - vector4.x;
					float num11 = vector6.x - vector4.x;
					float num12 = vector5.y - vector4.y;
					float num13 = vector6.y - vector4.y;
					float num14 = num10 * num13 - num11 * num12;
					float num15 = ((num14 == 0f) ? 0f : (1f / num14));
					float num16 = (num13 * num4 - num12 * num5) * num15;
					float num17 = (num13 * num6 - num12 * num7) * num15;
					float num18 = (num13 * num8 - num12 * num9) * num15;
					float num19 = (num10 * num5 - num11 * num4) * num15;
					float num20 = (num10 * num7 - num11 * num6) * num15;
					float num21 = (num10 * num9 - num11 * num8) * num15;
					span[num].x += num16;
					span[num].y += num17;
					span[num].z += num18;
					span[num2].x += num16;
					span[num2].y += num17;
					span[num2].z += num18;
					span[num3].x += num16;
					span[num3].y += num17;
					span[num3].z += num18;
					span2[num].x += num19;
					span2[num].y += num20;
					span2[num].z += num21;
					span2[num2].x += num19;
					span2[num2].y += num20;
					span2[num2].z += num21;
					span2[num3].x += num19;
					span2[num3].y += num20;
					span2[num3].z += num21;
				}
				for (int j = 0; j < length; j++)
				{
					Vector3 vector7 = *_normals[j];
					Vector3 vector8 = *span[j];
					Vector3.OrthoNormalize(ref vector7, ref vector8);
					Vector4 vector9 = new Vector4(vector8.x, vector8.y, vector8.z, (Vector3.Dot(Vector3.Cross(vector7, vector8), *span2[j]) < 0f) ? (-1f) : 1f);
					*_tangents[j] = vector9;
				}
			}
			finally
			{
				((IDisposable)nativeArray2).Dispose();
			}
		}
		finally
		{
			((IDisposable)nativeArray).Dispose();
		}
	}

	// Token: 0x0600A98D RID: 43405 RVA: 0x003F41B0 File Offset: 0x003F23B0
	public static int WrapInt(int value, int min, int max)
	{
		int num = max - min;
		while (value < min)
		{
			value += num;
		}
		while (value > max)
		{
			value -= num;
		}
		return value;
	}

	// Token: 0x0600A98E RID: 43406 RVA: 0x003F41D8 File Offset: 0x003F23D8
	public static int WrapIndex(int index, int arraySize)
	{
		while (index < 0)
		{
			index += arraySize;
		}
		while (index >= arraySize)
		{
			index -= arraySize;
		}
		return index;
	}

	// Token: 0x0600A98F RID: 43407 RVA: 0x003F41F4 File Offset: 0x003F23F4
	public static float WrapFloat(float value, float min, float max)
	{
		float num = max - min;
		if (value < min)
		{
			value += num;
		}
		else if (value > max)
		{
			value -= num;
		}
		return value;
	}

	// Token: 0x0600A990 RID: 43408 RVA: 0x003F421C File Offset: 0x003F241C
	public static void CleanupMaterialsOfRenderers<T>(T renderers) where T : IList<Renderer>
	{
		for (int i = 0; i < renderers.Count; i++)
		{
			renderers[i].GetSharedMaterials(Utils.tempMats);
			Utils.CleanupMaterials<List<Material>>(Utils.tempMats);
		}
		Utils.tempMats.Clear();
	}

	// Token: 0x0600A991 RID: 43409 RVA: 0x003F426D File Offset: 0x003F246D
	public static void CleanupMaterialsOfRenderer(Renderer renderer)
	{
		Utils.CleanupMaterials<Material[]>(renderer.sharedMaterials);
	}

	// Token: 0x0600A992 RID: 43410 RVA: 0x003F427C File Offset: 0x003F247C
	public static void CleanupMaterials<T>(T mats) where T : IList<Material>
	{
		for (int i = 0; i < mats.Count; i++)
		{
			Material material = mats[i];
			if (material && material.GetInstanceID() < 0)
			{
				global::UnityEngine.Object.Destroy(material);
			}
		}
	}

	// Token: 0x0600A993 RID: 43411 RVA: 0x003F42C7 File Offset: 0x003F24C7
	public static void MarkMaterialAsSafeForManualCleanup(Material mat)
	{
		mat.name += " (Instance)";
	}

	// Token: 0x0600A994 RID: 43412 RVA: 0x003F42E0 File Offset: 0x003F24E0
	public static void RestartGame(Utils.ERestartAntiCheatMode _antiCheatMode = Utils.ERestartAntiCheatMode.KeepAntiCheatMode)
	{
		Regex regex = new Regex("^(.*)(output_log_client__)(\\d{4}-\\d{2}-\\d{2}__\\d{2}-\\d{2}-\\d{2})(\\.txt)$");
		Regex regex2 = new Regex("^(.*)(output_log__)(\\d{4}-\\d{2}-\\d{2}__\\d{2}-\\d{2}-\\d{2})(\\.txt)$", RegexOptions.IgnoreCase);
		string[] commandLineArgs = GameStartupHelper.GetCommandLineArgs();
		string text = commandLineArgs[0];
		bool flag;
		if (_antiCheatMode != Utils.ERestartAntiCheatMode.ForceOn)
		{
			if (_antiCheatMode == Utils.ERestartAntiCheatMode.KeepAntiCheatMode)
			{
				IAntiCheatClient antiCheatClient = PlatformManager.MultiPlatform.AntiCheatClient;
				flag = antiCheatClient != null && antiCheatClient.ClientAntiCheatEnabled();
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			flag = true;
		}
		bool flag2 = flag;
		if (flag2)
		{
			RuntimePlatform platform = Application.platform;
			if (platform > RuntimePlatform.WindowsPlayer)
			{
				if (platform != RuntimePlatform.LinuxPlayer)
				{
					switch (platform)
					{
					case RuntimePlatform.LinuxServer:
						break;
					case RuntimePlatform.WindowsServer:
						goto IL_008C;
					case RuntimePlatform.OSXServer:
						goto IL_00EA;
					default:
						goto IL_0119;
					}
				}
				text = Path.GetDirectoryName(text);
				text = ((text.Length > 0) ? (text + "/") : "") + "7DaysToDie_EAC";
				goto IL_0133;
			}
			if (platform == RuntimePlatform.OSXPlayer)
			{
				goto IL_00EA;
			}
			if (platform != RuntimePlatform.WindowsPlayer)
			{
				goto IL_0119;
			}
			IL_008C:
			text = Path.GetDirectoryName(text);
			text = ((text.Length > 0) ? (text + "/") : "") + "7DaysToDie_EAC.exe";
			goto IL_0133;
			IL_00EA:
			text = Path.GetDirectoryName(text);
			text = ((text.Length > 0) ? (text + "/") : "") + "7DaysToDie_EAC";
			goto IL_0133;
			IL_0119:
			Log.Error(string.Format("Restarting the game not supported on this platform ({0})", Application.platform));
			return;
		}
		IL_0133:
		StringBuilder stringBuilder = new StringBuilder();
		if (!flag2)
		{
			stringBuilder.Append("-noeac");
		}
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (!flag2 || i > 1)
			{
				stringBuilder.Append(' ');
			}
			string text2 = commandLineArgs[i];
			if (text2.EqualsCaseInsensitive("-logfile"))
			{
				stringBuilder.Append(text2);
				stringBuilder.Append(' ');
				i++;
				text2 = commandLineArgs[i];
				Match match;
				if ((match = regex.Match(text2)).Success)
				{
					string text3 = DateTime.Now.ToString("yyyy-MM-dd__HH-mm-ss");
					text2 = match.Groups[1].Value + match.Groups[2].Value + text3 + match.Groups[4].Value;
				}
				else if ((match = regex2.Match(text2)).Success)
				{
					string text4 = DateTime.Now.ToString("yyyy-MM-dd__HH-mm-ss");
					text2 = match.Groups[1].Value + match.Groups[2].Value + text4 + match.Groups[4].Value;
				}
				else
				{
					text2 += ".restarted.txt";
				}
			}
			if (text2.IndexOf(' ') >= 0)
			{
				stringBuilder.Append('"');
				stringBuilder.Append(text2);
				stringBuilder.Append('"');
			}
			else
			{
				stringBuilder.Append(text2);
			}
		}
		stringBuilder.Append(" -skipintro");
		stringBuilder.Append(" -skipnewsscreen=true");
		Process.Start(new ProcessStartInfo(text)
		{
			UseShellExecute = true,
			WorkingDirectory = SdDirectory.GetCurrentDirectory(),
			Arguments = stringBuilder.ToString()
		});
		Log.Out("Restarting game: " + text + " " + stringBuilder.ToString());
		Application.Quit();
	}

	// Token: 0x0600A995 RID: 43413 RVA: 0x003F4614 File Offset: 0x003F2814
	public unsafe static void GetBytes(int _value, byte[] _target, int _targetOffset = 0)
	{
		Utils.GetBytes((byte*)(&_value), 4, _target, _targetOffset);
	}

	// Token: 0x0600A996 RID: 43414 RVA: 0x003F4614 File Offset: 0x003F2814
	public unsafe static void GetBytes(uint _value, byte[] _target, int _targetOffset = 0)
	{
		Utils.GetBytes((byte*)(&_value), 4, _target, _targetOffset);
	}

	// Token: 0x0600A997 RID: 43415 RVA: 0x003F4621 File Offset: 0x003F2821
	public unsafe static void GetBytes(long _value, byte[] _target, int _targetOffset = 0)
	{
		Utils.GetBytes((byte*)(&_value), 8, _target, _targetOffset);
	}

	// Token: 0x0600A998 RID: 43416 RVA: 0x003F4630 File Offset: 0x003F2830
	public unsafe static void GetBytes(byte* _ptr, int _count, byte[] _target, int _targetOffset = 0)
	{
		for (int i = 0; i < _count; i++)
		{
			_target[_targetOffset + i] = _ptr[i];
		}
	}

	// Token: 0x0600A999 RID: 43417 RVA: 0x003F4654 File Offset: 0x003F2854
	public static string MaskIp(string _input)
	{
		if (string.IsNullOrEmpty(_input))
		{
			return _input;
		}
		StringBuilder stringBuilder = new StringBuilder(_input);
		int i;
		if ((i = _input.IndexOfAny(Utils.ipSeparatorChars)) < 0)
		{
			return _input;
		}
		while (i >= 0)
		{
			if (i > 0)
			{
				stringBuilder[i - 1] = '*';
			}
			i = _input.IndexOfAny(Utils.ipSeparatorChars, i + 1);
		}
		stringBuilder[_input.Length - 1] = '*';
		return stringBuilder.ToString();
	}

	// Token: 0x0600A99A RID: 43418 RVA: 0x003F46BC File Offset: 0x003F28BC
	public static void ForceMaterialsInstance(GameObject go)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] materials = componentsInChildren[i].materials;
		}
	}

	// Token: 0x0600A99B RID: 43419 RVA: 0x003F46E8 File Offset: 0x003F28E8
	public static bool IsValidWebUrl(ref string _input)
	{
		if (string.IsNullOrEmpty(_input))
		{
			return false;
		}
		if (_input.StartsWith("http://") || _input.StartsWith("https://"))
		{
			return true;
		}
		if (_input.Contains("://"))
		{
			return false;
		}
		_input = "http://" + _input;
		return true;
	}

	// Token: 0x0600A99C RID: 43420 RVA: 0x003F473D File Offset: 0x003F293D
	public static bool OpenSystemBrowser(string _url)
	{
		if (!Utils.IsValidWebUrl(ref _url))
		{
			return false;
		}
		Application.OpenURL(_url);
		return true;
	}

	// Token: 0x0600A99D RID: 43421 RVA: 0x003F4754 File Offset: 0x003F2954
	public static bool ArrayEquals(byte[] _a, byte[] _b)
	{
		if (_a == _b)
		{
			return true;
		}
		if (_a == null || _b == null)
		{
			return false;
		}
		if (_a.Length != _b.Length)
		{
			return false;
		}
		for (int i = 0; i < _a.Length; i++)
		{
			if (_a[i] != _b[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600A99E RID: 43422 RVA: 0x003F4794 File Offset: 0x003F2994
	public static bool ArrayEquals(int[] _a, int[] _b)
	{
		if (_a == _b)
		{
			return true;
		}
		if (_a == null || _b == null)
		{
			return false;
		}
		if (_a.Length != _b.Length)
		{
			return false;
		}
		for (int i = 0; i < _a.Length; i++)
		{
			if (_a[i] != _b[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600A99F RID: 43423 RVA: 0x003F47D4 File Offset: 0x003F29D4
	public static string GenerateGuid()
	{
		byte[] array = Guid.NewGuid().ToByteArray();
		StringBuilder stringBuilder = new StringBuilder(32);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("X2"));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x17001407 RID: 5127
	// (get) Token: 0x0600A9A0 RID: 43424 RVA: 0x003F4824 File Offset: 0x003F2A24
	public static uint CurrentUnixTime
	{
		get
		{
			return (uint)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		}
	}

	// Token: 0x04007DA0 RID: 32160
	public static string[] ExcludeLayerZoom = new string[] { "VisibleOnZoom" };

	// Token: 0x04007DA1 RID: 32161
	[PublicizedFrom(EAccessModifier.Private)]
	public static CultureInfo ci;

	// Token: 0x04007DA2 RID: 32162
	public static readonly Regex hexAlphaMatcher = new Regex("[0-9a-fA-F]{2}");

	// Token: 0x04007DA3 RID: 32163
	public static readonly Regex hexRgbMatcher = new Regex("[0-9a-fA-F]{6}");

	// Token: 0x04007DA4 RID: 32164
	public static readonly Regex hexRgbaMatcher = new Regex("[0-9a-fA-F]{8}");

	// Token: 0x04007DA5 RID: 32165
	public static readonly Regex nestedEscapePattern = new Regex("(\\[+\\/c\\](?:\\/c\\])*)");

	// Token: 0x04007DA6 RID: 32166
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<Transform> setLayerRecursivelyList = new List<Transform>();

	// Token: 0x04007DA7 RID: 32167
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<Collider> setColliderLayerRecursivelyList = new List<Collider>();

	// Token: 0x04007DA8 RID: 32168
	[PublicizedFrom(EAccessModifier.Private)]
	public static Action<IntPtr, byte, int> MemsetDelegate;

	// Token: 0x04007DA9 RID: 32169
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Vector3[] tan1Temp = new Vector3[786432];

	// Token: 0x04007DAA RID: 32170
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Vector3[] tan2Temp = new Vector3[786432];

	// Token: 0x04007DAB RID: 32171
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<Vector3> tempNormals = new List<Vector3>();

	// Token: 0x04007DAC RID: 32172
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<Material> tempMats = new List<Material>();

	// Token: 0x04007DAD RID: 32173
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly char[] ipSeparatorChars = new char[] { '.', ':' };

	// Token: 0x02001525 RID: 5413
	public enum EnumHitDirection : byte
	{
		// Token: 0x04007DAF RID: 32175
		Front,
		// Token: 0x04007DB0 RID: 32176
		Back,
		// Token: 0x04007DB1 RID: 32177
		Left,
		// Token: 0x04007DB2 RID: 32178
		Right,
		// Token: 0x04007DB3 RID: 32179
		Explosion,
		// Token: 0x04007DB4 RID: 32180
		None
	}

	// Token: 0x02001526 RID: 5414
	public enum ERestartAntiCheatMode
	{
		// Token: 0x04007DB6 RID: 32182
		KeepAntiCheatMode,
		// Token: 0x04007DB7 RID: 32183
		ForceOff,
		// Token: 0x04007DB8 RID: 32184
		ForceOn
	}
}
