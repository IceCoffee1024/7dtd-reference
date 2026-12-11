using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.DuckType.Jiggle
{
	// Token: 0x02001DE6 RID: 7654
	public static class Extensions
	{
		// Token: 0x0600E1B2 RID: 57778 RVA: 0x005063A0 File Offset: 0x005045A0
		public static Quaternion Append(this Quaternion source, Quaternion quaternion)
		{
			return quaternion * source;
		}

		// Token: 0x0600E1B3 RID: 57779 RVA: 0x005063A9 File Offset: 0x005045A9
		public static Quaternion FromToRotation(this Quaternion source, Quaternion target)
		{
			return Quaternion.Inverse(source) * target;
		}

		// Token: 0x0600E1B4 RID: 57780 RVA: 0x005063B7 File Offset: 0x005045B7
		public static Quaternion Scale(this Quaternion source, float scale)
		{
			return Quaternion.SlerpUnclamped(Quaternion.identity, source, scale);
		}

		// Token: 0x0600E1B5 RID: 57781 RVA: 0x005063C5 File Offset: 0x005045C5
		public static Quaternion Inverse(this Quaternion source)
		{
			return Quaternion.Inverse(source);
		}

		// Token: 0x0600E1B6 RID: 57782 RVA: 0x005063D0 File Offset: 0x005045D0
		public static List<Vector3> GetOrthogonalVectors(this Vector3 source, int numVectors)
		{
			Vector3 normalized = source.normalized;
			Vector3 vector = ((Mathf.Abs(source.normalized.y) != 1f) ? Vector3.Cross(source, Vector3.up) : Vector3.Cross(source, Vector3.right));
			float num = 360f / (float)numVectors;
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < numVectors; i++)
			{
				list.Add(Quaternion.AngleAxis(num * (float)i, source) * vector);
			}
			return list;
		}

		// Token: 0x0600E1B7 RID: 57783 RVA: 0x00506448 File Offset: 0x00504648
		public static bool HasLength(this Vector3 source)
		{
			return source.x != 0f || source.y != 0f || source.z != 0f;
		}

		// Token: 0x0600E1B8 RID: 57784 RVA: 0x00506476 File Offset: 0x00504676
		public static float Clamp01(this float source)
		{
			return Mathf.Max(Mathf.Min(source, 1f), 0f);
		}
	}
}
