using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x0200152E RID: 5422
public class WaterClippingUtils
{
	// Token: 0x0600AA2A RID: 43562 RVA: 0x003F64F4 File Offset: 0x003F46F4
	public static bool GetCubePlaneIntersectionEdgeLoop(Plane plane, ref Vector3[] intersectionPoints, out int count)
	{
		count = 0;
		for (int i = 0; i < WaterClippingUtils.cubeVerts.Length; i++)
		{
			WaterClippingUtils.cubeVertDistances[i] = plane.GetDistanceToPoint(WaterClippingUtils.cubeVerts[i]);
		}
		Vector3 vector = Vector3.zero;
		for (int j = 0; j < WaterClippingUtils.cubeEdges.Length; j += 2)
		{
			float num = WaterClippingUtils.cubeVertDistances[WaterClippingUtils.cubeEdges[j]];
			float num2 = WaterClippingUtils.cubeVertDistances[WaterClippingUtils.cubeEdges[j + 1]];
			if (Mathf.Sign(num) != Mathf.Sign(num2))
			{
				Vector3 vector2 = WaterClippingUtils.cubeVerts[WaterClippingUtils.cubeEdges[j]];
				Vector3 vector3 = WaterClippingUtils.cubeVerts[WaterClippingUtils.cubeEdges[j + 1]];
				float num3 = -num2 / (num - num2);
				Vector3 vector4 = Vector3.Lerp(vector3, vector2, num3);
				intersectionPoints[count] = vector4;
				vector += vector4;
				count++;
			}
		}
		if (count < 3)
		{
			return false;
		}
		vector /= (float)count;
		Vector3 vector5 = intersectionPoints[0] - vector;
		WaterClippingUtils.hullVertAngles[0] = 0f;
		for (int k = 1; k < count; k++)
		{
			float num4 = Vector3.SignedAngle(vector5, intersectionPoints[k] - vector, plane.normal);
			WaterClippingUtils.hullVertAngles[k] = ((num4 < 0f) ? (num4 + 360f) : num4);
		}
		for (int l = count; l < 6; l++)
		{
			WaterClippingUtils.hullVertAngles[l] = 1000f + (float)l;
		}
		Array.Sort<float, Vector3>(WaterClippingUtils.hullVertAngles, intersectionPoints);
		return true;
	}

	// Token: 0x0600AA2B RID: 43563 RVA: 0x003F667C File Offset: 0x003F487C
	[Conditional("DEBUG_WATER_CLIPPING")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void DebugDrawIntersectionSurface(Plane plane, Vector3[] intersectionPoints, int count, Vector3 hullCenter)
	{
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = intersectionPoints[i];
			global::UnityEngine.Debug.DrawLine(vector + 0.1f * Vector3.down, vector + 0.1f * Vector3.up, Color.white);
			global::UnityEngine.Debug.DrawLine(vector + 0.1f * Vector3.left, vector + 0.1f * Vector3.right, Color.white);
			global::UnityEngine.Debug.DrawLine(vector + 0.1f * Vector3.forward, vector + 0.1f * Vector3.back, Color.white);
			global::UnityEngine.Debug.DrawLine(hullCenter, vector, Color.white);
			global::UnityEngine.Debug.DrawLine(vector, intersectionPoints[(i + 1) % count], Color.white);
		}
		for (int j = 0; j < WaterClippingUtils.cubeVerts.Length; j++)
		{
			Vector3 vector2 = WaterClippingUtils.cubeVerts[j] + WaterClippingUtils.cubeVertDistances[j] * -plane.normal;
			if (!WaterClippingUtils.CubeBounds.Contains(vector2))
			{
				Vector3 vector3 = GeometryUtils.NearestPointOnEdgeLoop(vector2, intersectionPoints, count);
				global::UnityEngine.Debug.DrawLine(vector2, vector3, Color.yellow);
			}
		}
	}

	// Token: 0x0600AA2C RID: 43564 RVA: 0x003F67C4 File Offset: 0x003F49C4
	[Conditional("DEBUG_WATER_CLIPPING")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void DebugDrawCubeVertPlaneOffsets(Plane plane)
	{
		for (int i = 0; i < WaterClippingUtils.cubeVerts.Length; i++)
		{
			float num = WaterClippingUtils.cubeVertDistances[i];
			global::UnityEngine.Debug.DrawRay(WaterClippingUtils.cubeVerts[i], num * -plane.normal, (Mathf.Sign(num) > 0f) ? Color.green : Color.red);
		}
	}

	// Token: 0x04007DE7 RID: 32231
	public const string PropWaterClipPlane = "WaterClipPlane";

	// Token: 0x04007DE8 RID: 32232
	public const string PropWaterFlow = "WaterFlow";

	// Token: 0x04007DE9 RID: 32233
	public static readonly Bounds CubeBounds = new Bounds(new Vector3(0.5f, 0.5f, 0.5f), Vector3.one);

	// Token: 0x04007DEA RID: 32234
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Vector3[] cubeVerts = new Vector3[]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 1f, 0f),
		new Vector3(1f, 1f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 0f, 1f),
		new Vector3(0f, 1f, 1f),
		new Vector3(1f, 1f, 1f),
		new Vector3(1f, 0f, 1f)
	};

	// Token: 0x04007DEB RID: 32235
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly int[] cubeEdges = new int[]
	{
		0, 1, 1, 2, 2, 3, 3, 0, 4, 5,
		5, 6, 6, 7, 7, 4, 0, 4, 1, 5,
		2, 6, 3, 7
	};

	// Token: 0x04007DEC RID: 32236
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly float[] cubeVertDistances = new float[8];

	// Token: 0x04007DED RID: 32237
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly float[] hullVertAngles = new float[6];
}
