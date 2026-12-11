using System;
using UnityEngine;

// Token: 0x020015BF RID: 5567
public static class vp_MathUtility
{
	// Token: 0x0600ADA1 RID: 44449 RVA: 0x0040C6A5 File Offset: 0x0040A8A5
	public static float NaNSafeFloat(float value, float prevValue = 0f)
	{
		value = (double.IsNaN((double)value) ? prevValue : value);
		return value;
	}

	// Token: 0x0600ADA2 RID: 44450 RVA: 0x0040C6B8 File Offset: 0x0040A8B8
	public static Vector2 NaNSafeVector2(Vector2 vector, Vector2 prevVector = default(Vector2))
	{
		vector.x = (double.IsNaN((double)vector.x) ? prevVector.x : vector.x);
		vector.y = (double.IsNaN((double)vector.y) ? prevVector.y : vector.y);
		return vector;
	}

	// Token: 0x0600ADA3 RID: 44451 RVA: 0x0040C70C File Offset: 0x0040A90C
	public static Vector3 NaNSafeVector3(Vector3 vector, Vector3 prevVector = default(Vector3))
	{
		vector.x = (double.IsNaN((double)vector.x) ? prevVector.x : vector.x);
		vector.y = (double.IsNaN((double)vector.y) ? prevVector.y : vector.y);
		vector.z = (double.IsNaN((double)vector.z) ? prevVector.z : vector.z);
		return vector;
	}

	// Token: 0x0600ADA4 RID: 44452 RVA: 0x0040C784 File Offset: 0x0040A984
	public static Quaternion NaNSafeQuaternion(Quaternion quaternion, Quaternion prevQuaternion = default(Quaternion))
	{
		quaternion.x = (double.IsNaN((double)quaternion.x) ? prevQuaternion.x : quaternion.x);
		quaternion.y = (double.IsNaN((double)quaternion.y) ? prevQuaternion.y : quaternion.y);
		quaternion.z = (double.IsNaN((double)quaternion.z) ? prevQuaternion.z : quaternion.z);
		quaternion.w = (double.IsNaN((double)quaternion.w) ? prevQuaternion.w : quaternion.w);
		return quaternion;
	}

	// Token: 0x0600ADA5 RID: 44453 RVA: 0x0040C820 File Offset: 0x0040AA20
	public static Vector3 SnapToZero(Vector3 value, float epsilon = 0.0001f)
	{
		value.x = ((Mathf.Abs(value.x) < epsilon) ? 0f : value.x);
		value.y = ((Mathf.Abs(value.y) < epsilon) ? 0f : value.y);
		value.z = ((Mathf.Abs(value.z) < epsilon) ? 0f : value.z);
		return value;
	}

	// Token: 0x0600ADA6 RID: 44454 RVA: 0x0040C894 File Offset: 0x0040AA94
	public static float SnapToZero(float value, float epsilon = 0.0001f)
	{
		value = ((Mathf.Abs(value) < epsilon) ? 0f : value);
		return value;
	}

	// Token: 0x0600ADA7 RID: 44455 RVA: 0x0040C8AA File Offset: 0x0040AAAA
	public static float ReduceDecimals(float value, float factor = 1000f)
	{
		return Mathf.Round(value * factor) / factor;
	}

	// Token: 0x0600ADA8 RID: 44456 RVA: 0x0040C8B6 File Offset: 0x0040AAB6
	public static bool IsOdd(int val)
	{
		return val % 2 != 0;
	}

	// Token: 0x0600ADA9 RID: 44457 RVA: 0x0040C8BE File Offset: 0x0040AABE
	public static float Sinus(float rate, float amp, float offset = 0f)
	{
		return Mathf.Cos((Time.time + offset) * rate) * amp;
	}
}
